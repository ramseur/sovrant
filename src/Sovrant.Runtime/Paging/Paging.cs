namespace Sovrant.Runtime.Paging;

/// <summary>
/// Phase 153 — one page of a list: an offset, a size and an optional text search. The search is applied by the store, over
/// the whole list, so the total and the page agree. Reused by every paged list (Memory now, History in Phase 154).
/// </summary>
/// <param name="Offset">Items to skip; negative values are treated as 0.</param>
/// <param name="Limit">Page size, clamped to 1-<see cref="MaxLimit"/>.</param>
/// <param name="Search">Case-insensitive "contains" text, or <c>null</c> for no search.</param>
public sealed record PageRequest(int Offset = 0, int Limit = PageRequest.DefaultLimit, string? Search = null)
{
    public const int DefaultLimit = 24;
    public const int MaxLimit = 200;

    /// <summary>The offset, never negative.</summary>
    public int SafeOffset => Math.Max(0, Offset);

    /// <summary>The page size, within 1 to <see cref="MaxLimit"/>.</summary>
    public int SafeLimit => Math.Clamp(Limit, 1, MaxLimit);

    /// <summary>The search text, trimmed; <c>null</c> when empty.</summary>
    public string? SafeSearch => string.IsNullOrWhiteSpace(Search) ? null : Search.Trim();

    /// <summary>The request for a 1-based page number.</summary>
    public static PageRequest ForPage(int page, int pageSize, string? search = null) =>
        new((Math.Max(1, page) - 1) * Math.Clamp(pageSize, 1, MaxLimit), pageSize, search);
}

/// <summary>One page of items and the total number of items that match (all pages).</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total)
{
    /// <summary>An empty result.</summary>
    public static PagedResult<T> Empty { get; } = new([], 0);

    /// <summary>
    /// Pages an in-memory list. The fallback for stores that don't page in SQL; a store that can should do it in the query.
    /// </summary>
    public static PagedResult<T> FromList(IEnumerable<T> all, PageRequest request, Func<T, string>? searchText = null)
    {
        ArgumentNullException.ThrowIfNull(all);
        ArgumentNullException.ThrowIfNull(request);
        var q = all;
        if (request.SafeSearch is { } needle && searchText is not null)
            q = q.Where(i => searchText(i).Contains(needle, StringComparison.OrdinalIgnoreCase));
        var list = q as IReadOnlyList<T> ?? q.ToList();
        return new PagedResult<T>(list.Skip(request.SafeOffset).Take(request.SafeLimit).ToList(), list.Count);
    }
}

/// <summary>Helpers for building SQL <c>LIKE</c> patterns from user text.</summary>
public static class SqlLike
{
    /// <summary>The escape character to use with <c>ESCAPE '\'</c>.</summary>
    public const char Escape = '\\';

    /// <summary>A "contains" pattern (<c>%text%</c>) with <c>%</c>, <c>_</c> and the escape character escaped.</summary>
    public static string Contains(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return "%" + text.Replace("\\", "\\\\", StringComparison.Ordinal)
                         .Replace("%", "\\%", StringComparison.Ordinal)
                         .Replace("_", "\\_", StringComparison.Ordinal) + "%";
    }
}
