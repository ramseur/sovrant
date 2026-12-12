namespace Sovrant.Runtime.Session;

/// <summary>
/// Lightweight summary of a session for listing in the UI.
/// </summary>
/// <param name="FolderId">Phase 133 — the conversation folder this session is filed in, or <c>null</c> when unfiled.</param>
/// <param name="ProjectId">Phase 149 — the project the conversation lives in, or <c>null</c> for the built-in "No project" bucket.</param>
/// <param name="AgentName">The agent currently attached to the session (V031), if any.</param>
/// <param name="Kind">Phase 154 — what the conversation is (<see cref="SessionKind"/>); <c>"chat"</c> when the provider doesn't store it.</param>
/// <param name="RunStatus">Phase 154 — the run's <see cref="SessionRunStatus"/> for a run conversation, else <c>null</c>.</param>
/// <param name="Labels">
/// Phase 133 — sidebar labels derived from the session's live links (agent, workflow,
/// runs, webhook source). <c>null</c> until an <see cref="ISessionLinkResolver"/> fills them in.
/// </param>
public sealed record SessionListItem(
    string SessionId,
    string? Title,
    DateTimeOffset UpdatedAt,
    string? OwnerUserId = null,
    string? WorkspaceId = null,
    bool IsPrivate = false,
    string? FolderId = null,
    string? AgentName = null,
    IReadOnlyList<SessionLabel>? Labels = null,
    string? ProjectId = null,
    string Kind = SessionKind.Chat,
    string? RunStatus = null);

/// <summary>
/// Phase 133 — one label on a conversation row, e.g. "Agent · researcher" or
/// "Workflow · Running". <see cref="IsActive"/> marks something running right
/// now (rendered with the live/ok color).
/// </summary>
public sealed record SessionLabel(string Text, bool IsActive = false);
