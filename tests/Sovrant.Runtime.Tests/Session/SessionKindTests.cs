using Microsoft.Extensions.Logging.Abstractions;
using Sovrant.Runtime.Projects;
using Sovrant.Runtime.Session;
using Sovrant.Runtime.Storage;
using Sovrant.Runtime.Workflows;
using Sovrant.Runtime.Workspaces;

namespace Sovrant.Runtime.Tests.Session;

/// <summary>Phase 154 on SQLite (V051): session kind and run status, and filing run conversations.</summary>
public sealed class SessionKindTests : IAsyncDisposable
{
    private const string Alex = "alex.morgan@example.com";

    private readonly string _dbPath;
    private readonly SqliteStorageProvider _provider;
    private readonly ISessionStore _sessions;
    private readonly ISessionFolderStore _folders;
    private readonly IAgentRunStore _runs;
    private readonly IWorkflowStore _workflows;
    private readonly IProjectService _projects;
    private readonly string _wsId;

    public SessionKindTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"sovrant_p154_{Guid.NewGuid():N}.db");
        _provider = new SqliteStorageProvider(NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        _provider.InitializeAsync().GetAwaiter().GetResult();

        var factory = (ISqliteConnectionFactory)_provider;
        using (var conn = factory.CreateConnection())
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = """
                INSERT OR IGNORE INTO users (user_id, role, status, created_at, updated_at)
                VALUES ($id, 'user', 'active', strftime('%Y-%m-%dT%H:%M:%fZ', 'now'), strftime('%Y-%m-%dT%H:%M:%fZ', 'now'))
                """;
            cmd.Parameters.AddWithValue("$id", Alex);
            cmd.ExecuteNonQuery();
        }

        IWorkspaceService workspaces = new SqliteWorkspaceStore(factory);
        _projects = new SqliteProjectStore(factory, workspaces);
        _sessions = new SqliteSessionStore(factory);
        _folders = new SqliteSessionFolderStore(factory);
        _runs = new SqliteAgentRunStore(factory);
        _workflows = new SqliteWorkflowStore(factory);
        _wsId = workspaces.CreateTeamWorkspaceAsync("Engineering", $"eng-{Guid.NewGuid():N}", Alex).GetAwaiter().GetResult().WorkspaceId;
    }

    public async ValueTask DisposeAsync()
    {
        await _provider.DisposeAsync();
        if (File.Exists(_dbPath))
            try { File.Delete(_dbPath); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* temp file still held */ }
    }

    private Task Say(string id) =>
        _sessions.AppendAsync(id, new SessionEntry(Guid.NewGuid().ToString(), DateTimeOffset.UtcNow, "user", "hi"), Alex);

    private async Task<SessionListItem> Row(string id) =>
        Assert.Single(await _sessions.ListWithTitlesAsync(Alex), s => s.SessionId == id);

    // ── Kind and status on the session row ────────────────────────────────

    [Fact]
    public async Task NewConversations_AreChats_AndWebhooksAreRecognisedByTheirId()
    {
        await Say("plain");
        await Say("webhook:github:alex");

        Assert.Equal((SessionKind.Chat, null), ((await Row("plain")).Kind, (await Row("plain")).RunStatus));
        Assert.Equal(SessionKind.Webhook, (await Row("webhook:github:alex")).Kind);
    }

    [Fact]
    public async Task BindingAnAgent_MakesAnAgentConversation_ButNeverDowngradesARunConversation()
    {
        await Say("chat1");
        await _sessions.SetAgentNameAsync("chat1", "researcher", Alex);
        await _sessions.SetKindAsync("run1", SessionKind.Team, SessionRunStatus.Running, Alex);
        await _sessions.SetAgentNameAsync("run1", "researcher", Alex);

        Assert.Equal(SessionKind.Agent, (await Row("chat1")).Kind);
        Assert.Equal(SessionKind.Team, (await Row("run1")).Kind);
    }

    [Fact]
    public async Task SetKind_CreatesTheRow_StampsStatus_AndIgnoresAnotherOwner()
    {
        await _sessions.SetKindAsync("run1", SessionKind.Swarm, SessionRunStatus.Running, Alex);
        var row = await Row("run1");
        Assert.Equal((SessionKind.Swarm, SessionRunStatus.Running), (row.Kind, row.RunStatus));

        await _sessions.SetKindAsync("run1", SessionKind.Workflow, SessionRunStatus.Failed, "someone-else@example.com");
        Assert.Equal(SessionKind.Swarm, (await Row("run1")).Kind);
    }

    [Fact]
    public async Task SetKind_DropsAStatusForKindsThatAreNotRuns_AndNormalisesUnknownKinds()
    {
        await _sessions.SetKindAsync("a", SessionKind.Webhook, SessionRunStatus.Running, Alex);
        await _sessions.SetKindAsync("b", "nonsense", null, Alex);

        Assert.Null((await Row("a")).RunStatus);
        Assert.Equal(SessionKind.Chat, (await Row("b")).Kind);
    }

    [Fact]
    public async Task SetRunStatus_OnlyTouchesRunConversations_AndACancelledRunStaysCancelled()
    {
        await Say("chat1");
        await _sessions.SetKindAsync("run1", SessionKind.Swarm, SessionRunStatus.Running, Alex);

        await _sessions.SetRunStatusAsync("chat1", SessionRunStatus.Done);
        await _sessions.SetRunStatusAsync("run1", SessionRunStatus.Cancelled);
        await _sessions.SetRunStatusAsync("run1", SessionRunStatus.Done);

        Assert.Null((await Row("chat1")).RunStatus);
        Assert.Equal(SessionRunStatus.Cancelled, (await Row("run1")).RunStatus);
    }

    // ── Run and workflow stores mirror their status ───────────────────────

    [Fact]
    public async Task AgentRunStatus_IsMirroredOntoTheRunsOwnConversation_ButNotOntoALauncherChat()
    {
        await Say("chat1");
        await _sessions.SetKindAsync("run-a", SessionKind.Swarm, SessionRunStatus.Running, Alex);
        await _runs.CreateAsync(new AgentRunRecord("run-a", null, null, null, _wsId, null, Alex, "swarm", "running", DateTimeOffset.UtcNow, SessionId: "run-a"));
        await _runs.CreateAsync(new AgentRunRecord("run-b", null, null, null, _wsId, null, Alex, "swarm", "running", DateTimeOffset.UtcNow, SessionId: "chat1"));

        await _runs.UpdateStatusAsync("run-a", "succeeded");
        await _runs.UpdateStatusAsync("run-b", "failed");

        Assert.Equal(SessionRunStatus.Done, (await Row("run-a")).RunStatus);
        Assert.Null((await Row("chat1")).RunStatus);
    }

    [Fact]
    public async Task Workflow_OwningItsConversation_IsStampedAndFollowsItsStatus()
    {
        var notifier = new WorkflowSessionNotifier(_sessions, NullLogger<WorkflowSessionNotifier>.Instance, _folders);
        var wf = await _workflows.CreateAsync("Ship it", null, _wsId, null, Alex);
        await notifier.NotifyCreatedAsync(wf);

        var created = await Row(wf.SessionId!);
        Assert.Equal((SessionKind.Workflow, SessionRunStatus.Running), (created.Kind, created.RunStatus));

        await _workflows.UpdateStateAsync(wf.Id, WorkflowStatus.AwaitingHuman);
        Assert.Equal(SessionRunStatus.Waiting, (await Row(wf.SessionId!)).RunStatus);
        await _workflows.UpdateStateAsync(wf.Id, WorkflowStatus.Completed, completedAt: DateTimeOffset.UtcNow);
        Assert.Equal(SessionRunStatus.Done, (await Row(wf.SessionId!)).RunStatus);
    }

    [Fact]
    public async Task Workflow_LinkedToAnExistingChat_LeavesThatChatAlone()
    {
        await Say("chat1");
        var notifier = new WorkflowSessionNotifier(_sessions, NullLogger<WorkflowSessionNotifier>.Instance, _folders);
        var wf = await _workflows.CreateAsync("Ship it", "chat1", _wsId, null, Alex);
        await notifier.NotifyCreatedAsync(wf);
        await _workflows.UpdateStateAsync(wf.Id, WorkflowStatus.Completed, completedAt: DateTimeOffset.UtcNow);

        var row = await Row("chat1");
        Assert.Equal((SessionKind.Chat, null), (row.Kind, row.RunStatus));
    }

    // ── Filing run conversations ──────────────────────────────────────────

    [Fact]
    public async Task StartedRun_WithNoProject_StaysInNoProject()
    {
        var svc = new RunConversationService(_sessions, _folders);
        Assert.True(await svc.StartAsync("run1", Alex, "Swarm", "goal", null, null));

        var row = await Row("run1");
        Assert.Equal((SessionKind.Swarm, SessionRunStatus.Running, null, null), (row.Kind, row.RunStatus, row.ProjectId, row.FolderId));
    }

    [Fact]
    public async Task StartedRun_IsFiledInTheCurrentProjectAndFolder_AndTeamRunsAreTeamConversations()
    {
        var project = await _projects.CreateAsync(_wsId, "Q3", "q3", null, Alex);
        var folder = await _folders.CreateInProjectAsync(Alex, "Research", null, project.ProjectId);
        var svc = new RunConversationService(_sessions, _folders);

        Assert.True(await svc.StartAsync("run1", Alex, "Team run", "goal", project.ProjectId, folder.FolderId));

        var row = await Row("run1");
        Assert.Equal((SessionKind.Team, project.ProjectId, folder.FolderId), (row.Kind, row.ProjectId, row.FolderId));
    }

    [Fact]
    public async Task StampedAgentRun_IsAnAgentConversation_FiledInTheProject_WithNoExtraMessage()
    {
        var project = await _projects.CreateAsync(_wsId, "Q3", "q3", null, Alex);
        var svc = new RunConversationService(_sessions, _folders);

        Assert.True(await svc.StampAsync("run-agent", Alex, SessionKind.Agent, RunConversationService.AgentTitle("researcher", "Summarise the vendor list"), project.ProjectId, null));

        var row = await Row("run-agent");
        Assert.Equal((SessionKind.Agent, SessionRunStatus.Running, project.ProjectId), (row.Kind, row.RunStatus, row.ProjectId));
        Assert.Equal("Agent researcher: Summarise the vendor list", row.Title);
        Assert.Empty(await _sessions.LoadAsync("run-agent", Alex)); // the agent's own first turn records the prompt
    }

    [Fact]
    public async Task AgentRunStatus_FollowsTheLedger()
    {
        var svc = new RunConversationService(_sessions, _folders);
        await svc.StampAsync("run-x", Alex, SessionKind.Agent, "Agent a: p", null, null);
        await _runs.CreateAsync(new AgentRunRecord("run-x", null, null, "a", _wsId, null, Alex, "adhoc-template", "running", DateTimeOffset.UtcNow));

        await _runs.UpdateStatusAsync("run-x", "failed");
        Assert.Equal(SessionRunStatus.Failed, (await Row("run-x")).RunStatus);
    }

    [Fact]
    public async Task StartedRun_WithAFolderFromAnotherProject_StillRuns_AndStaysUnfiled()
    {
        var q3 = await _projects.CreateAsync(_wsId, "Q3", "q3", null, Alex);
        var q4 = await _projects.CreateAsync(_wsId, "Q4", "q4", null, Alex);
        var folder = await _folders.CreateInProjectAsync(Alex, "Research", null, q4.ProjectId);
        var svc = new RunConversationService(_sessions, _folders);

        Assert.True(await svc.StartAsync("run1", Alex, "Swarm", "goal", q3.ProjectId, folder.FolderId));

        var row = await Row("run1");
        Assert.Equal((SessionKind.Swarm, null, null), (row.Kind, row.ProjectId, row.FolderId));
    }

    [Fact]
    public void KindHelpers_MapRunKindsAndNormaliseStatuses()
    {
        Assert.Equal(SessionKind.Swarm, SessionKind.ForRunKind("swarm-task"));
        Assert.Equal(SessionKind.Team, SessionKind.ForRunKind("delegation"));
        Assert.Equal(SessionKind.Agent, SessionKind.ForRunKind("adhoc-template"));
        Assert.Equal(SessionKind.Webhook, SessionKind.ForSessionId("webhook:x:y"));
        Assert.Equal(SessionKind.Chat, SessionKind.Normalize("WORKFLOWS"));

        Assert.Equal(SessionRunStatus.Waiting, SessionRunStatus.FromRunOrWorkflow("awaiting_human"));
        Assert.Equal(SessionRunStatus.Done, SessionRunStatus.FromRunOrWorkflow("succeeded"));
        Assert.Equal(SessionRunStatus.Done, SessionRunStatus.FromRunOrWorkflow("completed"));
        Assert.Equal(SessionRunStatus.Running, SessionRunStatus.FromRunOrWorkflow("planning"));
        Assert.Equal(SessionRunStatus.Running, SessionRunStatus.FromRunOrWorkflow("queued"));
    }
}
