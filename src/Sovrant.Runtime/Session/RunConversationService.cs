using System.Globalization;

namespace Sovrant.Runtime.Session;

/// <summary>
/// Phase 133 (option A) — gives a team or swarm run that wasn't started from a
/// chat its own conversation, the same way every workflow has one. The
/// conversation id is the run id; it's seeded with the goal, titled from it,
/// and gets the outcome appended when the run ends. Because the run records
/// this conversation in <c>agent_runs.session_id</c>, the sidebar shows it with
/// a "Team · 1 run" / "Swarm · 1 run" label and it can be filed like any chat.
/// Best-effort: a failure here never fails the run itself.
/// </summary>
public sealed class RunConversationService(ISessionStore sessions, ISessionFolderStore? folders = null)
{
    /// <summary>Longest run output copied into the conversation when the run ends.</summary>
    public const int MaxOutputChars = 4000;

    /// <summary>
    /// Creates the run's conversation. <paramref name="kind"/> is a display word
    /// such as "Team run" or "Swarm". Returns <c>false</c> if it couldn't be created.
    /// <para>Phase 154 — the conversation is stamped as a team or swarm conversation with a running status, and, when
    /// <paramref name="projectId"/> or <paramref name="folderId"/> is given, filed there. With neither it stays in
    /// "No project". Filing is best-effort: a folder that is gone or in another project leaves the run unfiled.</para>
    /// </summary>
    public Task<bool> StartAsync(string runId, string ownerUserId, string kind, string goal, CancellationToken ct = default) =>
        StartAsync(runId, ownerUserId, kind, goal, projectId: null, folderId: null, ct);

    /// <inheritdoc cref="StartAsync(string, string, string, string, CancellationToken)"/>
    public async Task<bool> StartAsync(
        string runId, string ownerUserId, string kind, string goal, string? projectId, string? folderId, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(runId);
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(goal);
        try
        {
            await sessions.SetKindAsync(runId, KindFor(kind), SessionRunStatus.Running, ownerUserId, ct).ConfigureAwait(false);
            await sessions.AppendAsync(runId,
                new SessionEntry(Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow, "user", goal),
                ownerUserId, ct).ConfigureAwait(false);
            await sessions.SetTitleAsync(runId, Title(kind, goal), ownerUserId, ct).ConfigureAwait(false);
            await FileAsync(runId, ownerUserId, projectId, folderId, ct).ConfigureAwait(false);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// Phase 154 — stamps a conversation that the run's own agent will fill (a single-agent run, whose first turn is the
    /// prompt): sets its <paramref name="kind"/> (a <see cref="SessionKind"/> value) with a running status, titles it, and files
    /// it in <paramref name="projectId"/>/<paramref name="folderId"/>. Unlike <see cref="StartAsync(string, string, string, string, string?, string?, CancellationToken)"/>
    /// it adds no message, so the prompt isn't recorded twice. Best-effort: returns <c>false</c> if it couldn't.
    /// </summary>
    public async Task<bool> StampAsync(
        string runId, string ownerUserId, string kind, string title, string? projectId, string? folderId, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(runId);
        ArgumentNullException.ThrowIfNull(title);
        try
        {
            await sessions.SetKindAsync(runId, kind, SessionRunStatus.Running, ownerUserId, ct).ConfigureAwait(false);
            await sessions.SetTitleAsync(runId, title, ownerUserId, ct).ConfigureAwait(false);
            await FileAsync(runId, ownerUserId, projectId, folderId, ct).ConfigureAwait(false);
            return true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return false;
        }
    }

    /// <summary>The conversation title for a single-agent run: "Agent: name - prompt", one line, trimmed.</summary>
    public static string AgentTitle(string agentName, string prompt)
    {
        ArgumentNullException.ThrowIfNull(prompt);
        return Title($"Agent {agentName}", prompt);
    }

    /// <summary>Appends the run's outcome to its conversation.</summary>
    public async Task CompleteAsync(
        string runId, string ownerUserId, string kind, bool succeeded, string? output, TimeSpan? duration = null, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(runId);
        var took = duration is { } d ? string.Create(CultureInfo.InvariantCulture, $" in {d.TotalSeconds:0.#}s") : string.Empty;
        var header = $"{kind} {(succeeded ? "finished" : "failed")}{took}.";
        var body = string.IsNullOrWhiteSpace(output)
            ? header
            : $"{header}\n\n{(output.Length > MaxOutputChars ? string.Concat(output.AsSpan(0, MaxOutputChars), "\n\n…(truncated)") : output)}";
        try
        {
            await sessions.AppendAsync(runId,
                new SessionEntry(Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow, "assistant", body),
                ownerUserId, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Best-effort: the run's own status in agent_runs is the source of truth.
        }
    }

    /// <summary>"Team run" is a team conversation; anything else ("Swarm") is a swarm one.</summary>
    internal static string KindFor(string kindLabel) =>
        kindLabel.StartsWith("Team", StringComparison.OrdinalIgnoreCase) ? SessionKind.Team : SessionKind.Swarm;

    private async Task FileAsync(string runId, string ownerUserId, string? projectId, string? folderId, CancellationToken ct)
    {
        if (folders is null || (projectId is null && folderId is null))
            return;
        try
        {
            await folders.MoveConversationAsync(ownerUserId, runId, projectId, folderId, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is SessionFolderException or NotSupportedException)
        {
            // Unfiled ("No project") is the safe fallback; the run itself must not fail over filing.
        }
    }

    private static string Title(string kind, string goal)
    {
        var oneLine = string.Join(' ', goal.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        var title = $"{kind}: {oneLine}";
        return title.Length > 60 ? string.Concat(title.AsSpan(0, 57), "...") : title;
    }
}
