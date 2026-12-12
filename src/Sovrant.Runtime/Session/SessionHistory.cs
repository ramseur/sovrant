using Sovrant.Runtime.Paging;

namespace Sovrant.Runtime.Session;

/// <summary>
/// Phase 154 — the filters on the History page. Every field is optional; <c>null</c> means "any". The text search is
/// carried by the <see cref="PageRequest"/> so History pages and searches like every other Phase 153 list.
/// </summary>
/// <param name="Kind">A <see cref="SessionKind"/> value, or <c>null</c> for every kind.</param>
/// <param name="Status">A <see cref="SessionRunStatus"/> value, or <c>null</c>. Chats have no status, so a status filter hides them.</param>
/// <param name="ProjectId">A project id, <see cref="NoProject"/> for the built-in "No project" bucket, or <c>null</c> for every project.</param>
/// <param name="Since">Only sessions updated at or after this moment, or <c>null</c>.</param>
public sealed record SessionHistoryFilter(string? Kind = null, string? Status = null, string? ProjectId = null, DateTimeOffset? Since = null)
{
    /// <summary><see cref="ProjectId"/> value that selects sessions filed in no project.</summary>
    public const string NoProject = "none";

    /// <summary>The same filter without its kind, used to count each kind for the chips.</summary>
    public SessionHistoryFilter WithoutKind() => this with { Kind = null };

    /// <summary>True when <paramref name="item"/> passes every filter (the in-memory twin of the SQL).</summary>
    public bool Matches(SessionListItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Kind is not null && !string.Equals(item.Kind, Kind, StringComparison.OrdinalIgnoreCase)) return false;
        if (Status is not null && !string.Equals(item.RunStatus, Status, StringComparison.OrdinalIgnoreCase)) return false;
        if (ProjectId is not null)
        {
            var none = string.Equals(ProjectId, NoProject, StringComparison.Ordinal);
            if (none ? item.ProjectId is not null : !string.Equals(item.ProjectId, ProjectId, StringComparison.Ordinal)) return false;
        }
        return Since is null || item.UpdatedAt >= Since;
    }
}

/// <summary>One page of History plus how many sessions of each kind match the other filters (for the kind chips).</summary>
/// <param name="Page">The sessions on this page and the total that match every filter.</param>
/// <param name="KindCounts">Matches per <see cref="SessionKind"/>, ignoring the kind filter itself; kinds with none are absent.</param>
public sealed record SessionHistoryPage(PagedResult<SessionListItem> Page, IReadOnlyDictionary<string, int> KindCounts)
{
    /// <summary>Every session that matches the non-kind filters.</summary>
    public int AllKinds => KindCounts.Values.Sum();
}
