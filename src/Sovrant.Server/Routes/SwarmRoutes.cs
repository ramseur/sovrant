using Sovrant.Runtime.Workspaces;
using Sovrant.Runtime.Session;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Sovrant.Agents.Swarm;
using Sovrant.Agents.Swarm.Bus;
using Sovrant.Runtime.Storage;
using Sovrant.Server.Auth;
using Sovrant.Server.Middleware;

namespace Sovrant.Server.Routes;

/// <summary>
/// Registers swarm endpoints:
/// <list type="bullet">
///   <item><c>POST /v1/swarm</c> — start a swarm (SSE stream)</item>
///   <item><c>GET /v1/swarm/{id}</c> — get swarm status</item>
///   <item><c>GET /v1/swarm/{id}/events</c> — replay events from <c>swarm_events</c></item>
///   <item><c>GET /v1/swarm/sessions</c> — list all swarm sessions, optionally filtered by workspace/project</item>
///   <item><c>POST /v1/swarm/manager</c> — launch a manager-led federated swarm</item>
///   <item><c>GET /v1/swarm/openclaw/routes</c> — list OpenClaw federation routes</item>
///   <item><c>GET /v1/swarm/{id}/children</c> — list child swarms of a manager-led swarm</item>
/// </list>
/// As of Phase 37.5 these read/write through <see cref="ISwarmEventStore"/>
/// instead of the legacy JSONL files under <c>~/.sovrant/swarm/sessions/</c>.
/// As of Phase 50 the three federated routes are added.
/// </summary>
internal static class SwarmRoutes
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static void Map(WebApplication app)
    {
        // POST /v1/swarm — start a swarm with SSE streaming
        app.MapPost("/v1/swarm", async (
            SwarmRunRequest request,
            SwarmConfig config,
            ISwarmDecomposer decomposer,
            ISwarmOrchestrator orchestrator,
            SwarmQualityGate qualityGate,
            ISwarmStateTracker stateTracker,
            IAgentRunStore runStore,
            ISessionStore sessionStore,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            if (!config.Enabled)
                return Results.BadRequest(new { error = "Swarm orchestration is disabled. Enable in .sovrant/swarm.json." });

            if (string.IsNullOrWhiteSpace(request.Prompt))
                return Results.BadRequest(new { error = "prompt is required." });

            // Set SSE headers
            ctx.Response.ContentType = "text/event-stream; charset=utf-8";
            ctx.Response.Headers.CacheControl = "no-cache";
            ctx.Response.Headers["X-Accel-Buffering"] = "no";

            // Decompose
            SwarmPlan plan;
            try
            {
                plan = await decomposer.DecomposeAsync(request.Prompt, config, ct);
            }
            catch (InvalidOperationException ex)
            {
                await WriteSseEventAsync(ctx.Response, "error", new { error = ex.Message }, ct);
                await WriteSseDoneAsync(ctx.Response, ct);
                return Results.Empty;
            }

            if (!string.IsNullOrWhiteSpace(request.Team))
                plan.TeamId = request.Team;

            if (request.DryRun)
            {
                await WriteSseEventAsync(ctx.Response, "plan", plan, ct);
                await WriteSseDoneAsync(ctx.Response, ct);
                return Results.Empty;
            }

            // Build the per-run scoping context from the workspace middleware. Every
            // event written to swarm_events will be stamped with these IDs so the run
            // can later be filtered by workspace / project.
            var swarmContext = new SwarmExecutionContext(
                UserId: HttpContextAuthExtensions.GetUserId(ctx),
                WorkspaceId: ctx.GetWorkspaceId(),
                ProjectId: ctx.Request.Headers["X-Project-Id"].FirstOrDefault());

            // Phase 133 — a swarm started over the API gets its own conversation (id = run id)
            // and an agent_runs row pointing at it, so it shows up in the caller's sidebar.
            var runOwner = swarmContext.UserId ?? WorkspaceIdentity.CurrentUserId;
            // Phase 154 — filed in the caller's current project and folder (X-Project-Id / X-Folder-Id), else "No project".
            var folderStore = ctx.RequestServices.GetService<ISessionFolderStore>();
            var folderId = ctx.Request.Headers["X-Folder-Id"].FirstOrDefault();
            var linkedRun = await StartLinkedRunAsync(runStore, new RunConversationService(sessionStore, folderStore), runOwner,
                swarmContext.WorkspaceId ?? WorkspaceIdentity.DefaultPersonalFor(runOwner), swarmContext.ProjectId, folderId, request.Prompt, ct);

            // Execute with SSE streaming
            var logger = ctx.RequestServices.GetService<ILoggerFactory>()?.CreateLogger("Sovrant.Server.SwarmRoutes");
            var result = await orchestrator.ExecuteAsync(plan, config, onEvent: evt =>
            {
                // Phase I (9.4): SSE write is fire-and-forget because onEvent is sync.
                // Log failures (typically client disconnect) instead of silently swallowing.
                _ = WriteSseEventAsync(ctx.Response, evt.GetType().Name, evt, ct)
                    .ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                            logger?.LogDebug(t.Exception?.InnerException, "SSE write failed (client likely disconnected)");
                    }, TaskScheduler.Default);
            }, executionContext: swarmContext, ct: ct);

            // Quality gate
            if (config.QualityGateEnabled && result.Status == SwarmStatus.Completed)
            {
                result.Status = SwarmStatus.QualityReview;
                stateTracker.Update(result.SwarmId, result);

                var verdict = await qualityGate.ReviewAsync(
                    result.SwarmId, request.Prompt, result.CombinedOutput, ct);
                result.QualityGate = verdict;
                result.Status = SwarmStatus.Completed;
                stateTracker.Update(result.SwarmId, result);
            }

            await FinishLinkedRunAsync(runStore, new RunConversationService(sessionStore), linkedRun, runOwner, result, ct);

            await WriteSseEventAsync(ctx.Response, "result", result, ct);
            await WriteSseDoneAsync(ctx.Response, ct);
            return Results.Empty;
        });

        // GET /v1/swarm/{id} — get swarm status
        app.MapGet("/v1/swarm/{id}", async (
            string id,
            HttpContext ctx,
            ISwarmStateTracker tracker,
            ISwarmEventStore store,
            CancellationToken ct) =>
        {
            var result = tracker.Get(id);
            if (result is null)
                return Results.NotFound(new { error = $"No swarm found with ID '{id}'." });

            if (!HttpContextAuthExtensions.IsAdmin(ctx))
            {
                var callerId = HttpContextAuthExtensions.GetUserId(ctx);
                // result.UserId is null for swarms started before V025 — fall back to DB lookup
                var ownerId = result.UserId ?? await store.GetOwnerAsync(id, ct).ConfigureAwait(false);
                if (!string.Equals(ownerId, callerId, StringComparison.Ordinal))
                    return Results.Json(new { error = "Forbidden." }, statusCode: StatusCodes.Status403Forbidden);
            }

            return Results.Ok(result);
        });

        // GET /v1/swarm/{id}/events — replay events from swarm_events
        app.MapGet("/v1/swarm/{id}/events", async (
            string id,
            HttpContext ctx,
            SwarmSession session,
            ISwarmEventStore store,
            CancellationToken ct) =>
        {
            if (!await session.ExistsAsync(id, ct).ConfigureAwait(false))
                return Results.NotFound(new { error = $"No session found for swarm '{id}'." });

            if (!HttpContextAuthExtensions.IsAdmin(ctx))
            {
                var callerId = HttpContextAuthExtensions.GetUserId(ctx);
                var ownerId = await store.GetOwnerAsync(id, ct).ConfigureAwait(false);
                if (!string.Equals(ownerId, callerId, StringComparison.Ordinal))
                    return Results.Json(new { error = "Forbidden." }, statusCode: StatusCodes.Status403Forbidden);
            }

            var events = new List<object>();
            await foreach (var evt in session.ReplayAsync(id, ct))
            {
                if (evt is not null)
                    events.Add(evt);
            }
            return Results.Ok(events);
        });

        // GET /v1/swarm/sessions — list all sessions, optionally filtered by workspace/project.
        // Query params:  ?workspace_id=ws-...   ?project_id=proj-...   ?limit=50
        app.MapGet("/v1/swarm/sessions", async (HttpContext ctx, SwarmSession session, CancellationToken ct) =>
        {
            var workspaceId = ctx.Request.Query["workspace_id"].FirstOrDefault();
            var projectId = ctx.Request.Query["project_id"].FirstOrDefault();
            int? limit = int.TryParse(ctx.Request.Query["limit"].FirstOrDefault(), out var n) ? n : null;

            // Non-admin callers are scoped to their own workspace context.
            if (!HttpContextAuthExtensions.IsAdmin(ctx))
                workspaceId = ctx.GetWorkspaceId() ?? workspaceId;

            var filter = new SwarmListFilter(
                WorkspaceId: string.IsNullOrEmpty(workspaceId) ? null : workspaceId,
                ProjectId: string.IsNullOrEmpty(projectId) ? null : projectId,
                Limit: limit);

            return Results.Ok(await session.ListSessionsAsync(filter, ct).ConfigureAwait(false));
        });

        // POST /v1/swarm/manager — launch a manager-led federated swarm.
        // Identical to POST /v1/swarm but forces federation=manager_led and wires parent_swarm_id.
        app.MapPost("/v1/swarm/manager", async (
            SwarmManagerRequest request,
            SwarmConfig config,
            ISwarmDecomposer decomposer,
            ISwarmOrchestrator orchestrator,
            SwarmQualityGate qualityGate,
            ISwarmStateTracker stateTracker,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            if (!config.Enabled)
                return Results.BadRequest(new { error = "Swarm orchestration is disabled." });

            if (string.IsNullOrWhiteSpace(request.Prompt))
                return Results.BadRequest(new { error = "prompt is required." });

            ctx.Response.ContentType = "text/event-stream; charset=utf-8";
            ctx.Response.Headers.CacheControl = "no-cache";
            ctx.Response.Headers["X-Accel-Buffering"] = "no";

            SwarmPlan plan;
            try { plan = await decomposer.DecomposeAsync(request.Prompt, config, ct); }
            catch (InvalidOperationException ex)
            {
                await WriteSseEventAsync(ctx.Response, "error", new { error = ex.Message }, ct);
                await WriteSseDoneAsync(ctx.Response, ct);
                return Results.Empty;
            }

            var fedConfig = new SwarmFederationConfig
            {
                Mode = SwarmFederationMode.ManagerLed,
                ParentSwarmId = request.ParentSwarmId,
                OpenClaw = config.Federation?.OpenClaw,
            };
            var federatedConfig = new SwarmConfig
            {
                Enabled = config.Enabled,
                MaxConcurrent = config.MaxConcurrent,
                MaxTokenBudget = config.MaxTokenBudget,
                MaxRetries = config.MaxRetries,
                QualityGateEnabled = config.QualityGateEnabled,
                QualityGateThreshold = config.QualityGateThreshold,
                FileLocksEnabled = config.FileLocksEnabled,
                DecomposerLevel = config.DecomposerLevel,
                WorkerLevel = config.WorkerLevel,
                TaskTimeoutSeconds = config.TaskTimeoutSeconds,
                Permissions = config.Permissions,
                TemplateOverrides = config.TemplateOverrides,
                Federation = fedConfig,
            };

            var swarmContext = new SwarmExecutionContext(
                UserId: HttpContextAuthExtensions.GetUserId(ctx),
                WorkspaceId: ctx.GetWorkspaceId(),
                ProjectId: ctx.Request.Headers["X-Project-Id"].FirstOrDefault());

            var logger = ctx.RequestServices.GetService<ILoggerFactory>()?.CreateLogger("Sovrant.Server.SwarmRoutes");
            var result = await orchestrator.ExecuteAsync(plan, federatedConfig, onEvent: evt =>
            {
                _ = WriteSseEventAsync(ctx.Response, evt.GetType().Name, evt, ct)
                    .ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                            logger?.LogDebug(t.Exception?.InnerException, "SSE write failed (client likely disconnected)");
                    }, TaskScheduler.Default);
            }, executionContext: swarmContext, ct: ct);

            await WriteSseEventAsync(ctx.Response, "result", result, ct);
            await WriteSseDoneAsync(ctx.Response, ct);
            return Results.Empty;
        });

        // GET /v1/swarm/openclaw/routes — list routes visible on the OpenClaw bus.
        app.MapGet("/v1/swarm/openclaw/routes", async (
            OpenClawBusClient? bus,
            SwarmConfig config,
            CancellationToken ct) =>
        {
            if (bus is null)
                return Results.BadRequest(new { error = "OpenClaw bus client is not configured." });

            var serverName = config.Federation?.OpenClaw?.ServerName ?? "openclaw";
            var routes = await bus.ListRoutesAsync(serverName, ct).ConfigureAwait(false);
            return Results.Ok(new { routes });
        });

        // GET /v1/swarm/{id}/children — list child swarms of a manager-led swarm.
        app.MapGet("/v1/swarm/{id}/children", async (
            string id,
            HttpContext ctx,
            ISwarmEventStore store,
            CancellationToken ct) =>
        {
            int? limit = int.TryParse(ctx.Request.Query["limit"].FirstOrDefault(), out var n) ? n : null;
            var children = await store.ListChildrenAsync(id, limit, ct).ConfigureAwait(false);
            return Results.Ok(new { parent_swarm_id = id, children });
        });
    }

    private static async Task WriteSseEventAsync(HttpResponse response, string eventType, object data, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(data, s_jsonOptions);
        var line = $"event: {eventType}\ndata: {json}\n\n";
        await response.WriteAsync(line, Encoding.UTF8, ct).ConfigureAwait(false);
        await response.Body.FlushAsync(ct).ConfigureAwait(false);
    }

    private static async Task WriteSseDoneAsync(HttpResponse response, CancellationToken ct)
    {
        await response.WriteAsync("data: [DONE]\n\n", Encoding.UTF8, ct).ConfigureAwait(false);
        await response.Body.FlushAsync(ct).ConfigureAwait(false);
    }

    /// <summary>Phase 133 — records a <c>swarm</c> run linked to its own new conversation. Best-effort.</summary>
    private static async Task<string?> StartLinkedRunAsync(
        IAgentRunStore runStore, RunConversationService conversations, string owner, string workspaceId,
        string? projectId, string? folderId, string prompt, CancellationToken ct)
    {
        var runId = $"run-{Guid.NewGuid():N}";
        try
        {
            var linked = await conversations.StartAsync(runId, owner, "Swarm", prompt, projectId, folderId, ct).ConfigureAwait(false);
            await runStore.CreateAsync(new AgentRunRecord(
                RunId: runId, ParentRunId: null, TeamId: null, MemberId: null,
                WorkspaceId: workspaceId, ProjectId: projectId, UserId: owner,
                Kind: "swarm", Status: "running", StartedAt: DateTimeOffset.UtcNow,
                Prompt: prompt.Length > 120 ? prompt[..117] + "…" : prompt,
                SessionId: linked ? runId : null), ct).ConfigureAwait(false);
            return runId;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null; // never fail the swarm over its ledger row
        }
    }

    private static async Task FinishLinkedRunAsync(
        IAgentRunStore runStore, RunConversationService conversations, string? runId, string owner, SwarmResult result, CancellationToken ct)
    {
        if (runId is null)
            return;
        var succeeded = result.Status == SwarmStatus.Completed;
        try
        {
            await runStore.UpdateStatusAsync(runId, succeeded ? "succeeded" : "failed", result.TotalTokensUsed, 0, null, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // best-effort
        }
        await conversations.CompleteAsync(runId, owner, "Swarm", succeeded, result.CombinedOutput, result.Duration, ct).ConfigureAwait(false);
    }
}

internal sealed class SwarmRunRequest
{
    [JsonPropertyName("prompt")] public string Prompt { get; init; } = string.Empty;
    [JsonPropertyName("team")] public string? Team { get; init; }
    [JsonPropertyName("dry_run")] public bool DryRun { get; init; }
    [JsonPropertyName("budget")] public int? Budget { get; init; }
}

internal sealed class SwarmManagerRequest
{
    [JsonPropertyName("prompt")] public string Prompt { get; init; } = string.Empty;
    [JsonPropertyName("parent_swarm_id")] public string? ParentSwarmId { get; init; }
    [JsonPropertyName("dry_run")] public bool DryRun { get; init; }
}
