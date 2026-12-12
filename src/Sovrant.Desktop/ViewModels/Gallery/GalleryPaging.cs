using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Sovrant.Desktop.ViewModels;

/// <summary>One numbered button in the pager. <see cref="Number"/> is 0 for an ellipsis.</summary>
public sealed record GalleryPageNumber(int Number, bool IsCurrent)
{
    public string Text => Number == 0 ? "…" : Number.ToString(System.Globalization.CultureInfo.InvariantCulture);
    public bool IsEllipsis => Number == 0;
}

/// <summary>
/// Phase 153 - the page, page size and total behind a paged gallery or table (the Desktop twin of Web's <c>Pager</c>).
/// The owner sets <see cref="Total"/> and slices its list with <see cref="Slice{T}"/>; it listens to
/// <see cref="Changed"/> to re-slice when the person changes page or page size.
/// </summary>
public sealed partial class GalleryPaging : ObservableObject
{
    public static readonly IReadOnlyList<int> DefaultSizes = [12, 24, 48];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageCount), nameof(Range), nameof(Numbers), nameof(HasPrevious), nameof(HasNext))]
    private int _page = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageCount), nameof(Range), nameof(Numbers), nameof(HasPrevious), nameof(HasNext))]
    private int _pageSize = 12;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageCount), nameof(Range), nameof(Numbers), nameof(HasPrevious), nameof(HasNext), nameof(ShowControls))]
    private int _total;

    /// <summary>The noun in "1-12 of 32 skills".</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Range))]
    private string _noun = "items";

    public GalleryPaging(IReadOnlyList<int>? sizes = null)
    {
        PageSizes = sizes ?? DefaultSizes;
        _pageSize = PageSizes[0];
    }

    public IReadOnlyList<int> PageSizes { get; }

    /// <summary>Raised after a person changes page or page size (not when the owner changes <see cref="Total"/>).</summary>
    public event EventHandler? Changed;

    public int PageCount => Math.Max(1, (int)Math.Ceiling(Total / (double)Math.Max(1, PageSize)));
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < PageCount;

    /// <summary>The pager shows its buttons only when the list spans more than one page; otherwise just "N items".</summary>
    public bool ShowControls => Total > PageSizes[0];

    public string Range
    {
        get
        {
            if (Total == 0) return "0 " + Noun;
            if (!ShowControls) return $"{Total} {Noun}";
            var from = (Page - 1) * PageSize + 1;
            var to = Math.Min(Total, Page * PageSize);
            return $"{from}-{to} of {Total}";
        }
    }

    public IReadOnlyList<GalleryPageNumber> Numbers
    {
        get
        {
            var last = PageCount;
            var shown = new SortedSet<int> { 1, last };
            for (var p = Page - 1; p <= Page + 1; p++) if (p >= 1 && p <= last) shown.Add(p);
            var list = new List<GalleryPageNumber>();
            var prev = 0;
            foreach (var p in shown)
            {
                if (prev != 0 && p - prev > 1) list.Add(new GalleryPageNumber(0, false));
                list.Add(new GalleryPageNumber(p, p == Page));
                prev = p;
            }
            return list;
        }
    }

    /// <summary>Sets the total (after a search, filter or reload) and keeps the current page in range. Does not raise <see cref="Changed"/>.</summary>
    public void SetTotal(int total, bool resetToFirstPage = false)
    {
        Total = Math.Max(0, total);
        Page = resetToFirstPage ? 1 : Math.Clamp(Page, 1, PageCount);
    }

    /// <summary>The items on the current page.</summary>
    public IEnumerable<T> Slice<T>(IReadOnlyList<T> all)
    {
        ArgumentNullException.ThrowIfNull(all);
        return all.Skip((Page - 1) * PageSize).Take(PageSize);
    }

    [RelayCommand]
    private void GoTo(int page)
    {
        if (page < 1 || page > PageCount || page == Page) return;
        Page = page;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void Next() => GoTo(Page + 1);

    [RelayCommand]
    private void Previous() => GoTo(Page - 1);

    partial void OnPageSizeChanged(int value)
    {
        // A new size restarts at page 1 and tells the owner to re-slice.
        Page = 1;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>A category chip with a count ("Built-in 32").</summary>
public sealed partial class GalleryChip : ObservableObject
{
    public GalleryChip(string key, string label, int count = 0)
    {
        Key = key;
        _label = label;
        _count = count;
    }

    public string Key { get; }

    [ObservableProperty]
    private string _label;

    [ObservableProperty]
    private int _count;

    [ObservableProperty]
    private bool _isSelected;

}
