namespace Sovrant.Runtime.Session;

/// <summary>
/// Phase 154 — what a conversation is, stored on <c>sessions.kind</c> (V051) so History can filter and page by
/// kind in SQL. It is the conversation's origin: a chat that later launches a swarm or links a workflow stays
/// <see cref="Chat"/>, and the Phase 133 sidebar labels are still derived live.
/// </summary>
public static class SessionKind
{
    public const string Chat = "chat";
    public const string Agent = "agent";
    public const string Team = "team";
    public const string Swarm = "swarm";
    public const string Workflow = "workflow";
    public const string Webhook = "webhook";

    /// <summary>Every valid kind, in the order History lists them.</summary>
    public static readonly IReadOnlyList<string> All = [Chat, Agent, Team, Swarm, Workflow, Webhook];

    /// <summary>Kinds whose conversation belongs to a run and so carries a <see cref="SessionRunStatus"/>.</summary>
    public static bool IsRun(string? kind) => kind is Team or Swarm or Workflow or Agent;

    /// <summary>Returns <paramref name="kind"/> if valid (case-insensitive), else <see cref="Chat"/>.</summary>
    public static string Normalize(string? kind) =>
        All.FirstOrDefault(k => string.Equals(k, kind, StringComparison.OrdinalIgnoreCase)) ?? Chat;

    /// <summary>The kind of conversation a run of the given <c>agent_runs.kind</c> or orchestration mode creates.</summary>
    public static string ForRunKind(string? runKind) => runKind switch
    {
        "swarm" or "swarm-task" => Swarm,
        "delegation" or "team" or "multi-team" => Team,
        "adhoc-template" => Agent,
        _ => Swarm,
    };

    /// <summary>The kind implied by a session id alone (only webhooks are recognisable that way).</summary>
    public static string ForSessionId(string sessionId)
    {
        ArgumentNullException.ThrowIfNull(sessionId);
        return sessionId.StartsWith(SessionLabels.WebhookSessionPrefix, StringComparison.Ordinal) ? Webhook : Chat;
    }
}

/// <summary>
/// Phase 154 — the shared status vocabulary mirrored onto <c>sessions.run_status</c> (V051) for the status dot and
/// the History status filter. <c>agent_runs</c> and <c>workflows</c> use different words; both map to these.
/// </summary>
public static class SessionRunStatus
{
    public const string Running = "running";
    public const string Waiting = "waiting";
    public const string Done = "done";
    public const string Failed = "failed";
    public const string Cancelled = "cancelled";

    public static readonly IReadOnlyList<string> All = [Running, Waiting, Done, Failed, Cancelled];

    /// <summary>Maps an <c>agent_runs.status</c> or <c>workflows.status</c> value to the shared vocabulary.</summary>
    public static string FromRunOrWorkflow(string? status) => status switch
    {
        "awaiting_human" => Waiting,
        "succeeded" or "completed" => Done,
        "failed" => Failed,
        "cancelled" => Cancelled,
        _ => Running, // queued, planning, running, and anything unknown
    };
}
