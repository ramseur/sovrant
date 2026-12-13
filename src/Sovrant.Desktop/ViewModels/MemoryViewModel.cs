using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sovrant.Runtime.Memory;
using Sovrant.Runtime.Paging;
using Sovrant.Runtime.Workspaces;

namespace Sovrant.Desktop.ViewModels;

/// <summary>
/// Phase 153 - Memory as a gallery. The four tabs (Notes, Patterns, Instincts, Summaries) are chips; the active tab is paged
/// and searched by the store (<c>IMemoryStore.Page*</c>, <c>IWorkspaceService.PageMemoryAsync</c>), never loaded whole.
/// A card opens in the drawer (read and delete); "Add note" opens the drawer in add mode.
/// </summary>
public partial class MemoryViewModel : ViewModelBase
{
    private const string Notes = "notes", Patterns = "patterns", Instincts = "instincts", Summaries = "summaries";

    private readonly IMemoryStore _memoryStore;
    private readonly IWorkspaceService _workspaceService;
    private string? _workspaceId;
    private string _tab = Notes;
    private int _loadVersion;
    private CancellationTokenSource? _searchDebounce;

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isEmpty;
    [ObservableProperty] private bool _isDrawerOpen;
    [ObservableProperty] private bool _isAdding;
    [ObservableProperty] private MemoryRowViewModel? _selectedRow;

    // Add-note form
    [ObservableProperty] private string _newMemoryText = string.Empty;
    [ObservableProperty] private bool _newMemoryIsPrivate = true;

    /// <summary>The rows on the current page of the active tab.</summary>
    public ObservableCollection<MemoryRowViewModel> Rows { get; } = [];

    public ObservableCollection<GalleryChip> Chips { get; } = [];

    public GalleryPaging Paging { get; } = new() { Noun = "items" };

    public bool IsNotesTab => _tab == Notes;

    public string Subtitle { get; } = "Patterns and instincts are learned automatically. Notes are yours - they are added to every chat.";

    public string EmptyText => _tab switch
    {
        Notes => "No notes yet - add one and it will be used in every chat",
        Patterns => "No learned patterns yet",
        Instincts => "No instincts yet",
        _ => "No session summaries yet",
    };

    public string SearchPlaceholder => "Search " + _tab + "…";

    public string DrawerTitle => IsAdding ? "Add a note" : SelectedRow?.Title ?? string.Empty;

    public string DrawerSubtitle => IsAdding ? "Used in every chat" : SelectedRow?.Kind ?? string.Empty;

    public MemoryViewModel(IMemoryStore memoryStore, IWorkspaceService workspaceService)
    {
        _memoryStore = memoryStore;
        _workspaceService = workspaceService;
        Paging.Changed += (_, _) => _ = LoadPageAsync();
        _ = LoadAllAsync();
    }

    partial void OnIsAddingChanged(bool value)
    {
        OnPropertyChanged(nameof(DrawerTitle));
        OnPropertyChanged(nameof(DrawerSubtitle));
    }

    partial void OnSelectedRowChanged(MemoryRowViewModel? value)
    {
        OnPropertyChanged(nameof(DrawerTitle));
        OnPropertyChanged(nameof(DrawerSubtitle));
    }

    partial void OnSearchTextChanged(string value)
    {
        // Small debounce so typing doesn't query on every keystroke.
        _searchDebounce?.Cancel();
        var cts = _searchDebounce = new CancellationTokenSource();
        _ = Task.Delay(250, cts.Token).ContinueWith(
            _ => Dispatcher.UIThread.Post(() => _ = LoadPageAsync(resetPage: true)),
            cts.Token, TaskContinuationOptions.OnlyOnRanToCompletion, TaskScheduler.Default);
    }

    [RelayCommand]
    private async Task SelectChip(GalleryChip chip)
    {
        if (chip is null || chip.Key == _tab) return;
        _tab = chip.Key;
        foreach (var c in Chips) c.IsSelected = c.Key == chip.Key;
        OnPropertyChanged(nameof(IsNotesTab));
        OnPropertyChanged(nameof(EmptyText));
        OnPropertyChanged(nameof(SearchPlaceholder));
        await LoadPageAsync(resetPage: true);
    }

    [RelayCommand]
    private async Task Refresh() => await LoadAllAsync();

    [RelayCommand]
    private void SelectRow(MemoryRowViewModel row)
    {
        if (row is null) return;
        IsAdding = false;
        SelectedRow = row;
        IsDrawerOpen = true;
    }

    [RelayCommand]
    private void BeginAdd()
    {
        if (string.IsNullOrEmpty(_workspaceId)) return;
        SelectedRow = null;
        NewMemoryText = string.Empty;
        IsAdding = true;
        IsDrawerOpen = true;
    }

    [RelayCommand]
    private void CloseDrawer()
    {
        IsDrawerOpen = false;
        IsAdding = false;
        SelectedRow = null;
    }

    [RelayCommand]
    private async Task AddNote()
    {
        if (string.IsNullOrWhiteSpace(NewMemoryText) || string.IsNullOrEmpty(_workspaceId)) return;
        try
        {
            var now = DateTimeOffset.UtcNow;
            await _workspaceService.SaveMemoryAsync(new WorkspaceMemoryEntry
            {
                MemoryId = Guid.NewGuid().ToString("N"),
                WorkspaceId = _workspaceId,
                Layer = "note",
                Content = NewMemoryText.Trim(),
                OwnerUserId = App.SovrantUserId ?? string.Empty,
                IsPrivate = NewMemoryIsPrivate,
                CreatedAt = now,
                UpdatedAt = now,
            });
            NewMemoryText = string.Empty;
            StatusMessage = "Note saved.";
            CloseDrawer();
            await LoadAllAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to save: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task DeleteSelected()
    {
        var row = SelectedRow;
        if (row is null) return;
        try
        {
            switch (row.Kind)
            {
                case "Note": await _workspaceService.DeleteMemoryAsync(row.Id); break;
                case "Pattern": await _memoryStore.RemovePatternAsync(row.Id, row.Project); break;
                case "Instinct": await _memoryStore.RemoveInstinctAsync(row.Id); break;
                default: return; // summaries are read-only
            }

            StatusMessage = $"{row.Kind} deleted.";
            CloseDrawer();
            await LoadAllAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to delete: {ex.Message}";
        }
    }

    private async Task LoadAllAsync()
    {
        if (_workspaceId is null)
        {
            var ws = await _workspaceService.GetPersonalAsync(App.SovrantUserId ?? string.Empty);
            _workspaceId = ws?.WorkspaceId;
        }

        // Chip counts: one Limit-1 page per tab, counted in the store.
        var one = new PageRequest(0, 1);
        var project = Directory.GetCurrentDirectory();
        var owner = App.SovrantUserId;
        var notes = string.IsNullOrEmpty(_workspaceId)
            ? 0 : (await _workspaceService.PageMemoryAsync(_workspaceId, one, viewerUserId: owner)).Total;
        var patterns = (await _memoryStore.PagePatternsAsync(project, one, owner)).Total;
        var instincts = (await _memoryStore.PageInstinctsAsync(one, owner)).Total;
        var summaries = (await _memoryStore.PageSummariesAsync(project, one, owner)).Total;

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            Chips.Clear();
            Chips.Add(new GalleryChip(Notes, "Notes", notes));
            Chips.Add(new GalleryChip(Patterns, "Patterns", patterns));
            Chips.Add(new GalleryChip(Instincts, "Instincts", instincts));
            Chips.Add(new GalleryChip(Summaries, "Summaries", summaries));
            foreach (var c in Chips) c.IsSelected = c.Key == _tab;
        });

        await LoadPageAsync();
    }

    /// <summary>Loads the active tab's current page from the store (search and paging happen in the query).</summary>
    private async Task LoadPageAsync(bool resetPage = false)
    {
        var version = Interlocked.Increment(ref _loadVersion);
        var page = PageRequest.ForPage(resetPage ? 1 : Paging.Page, Paging.PageSize, SearchText);
        var project = Directory.GetCurrentDirectory();
        var owner = App.SovrantUserId;
        var rows = new List<MemoryRowViewModel>();
        int total;

        try
        {
            switch (_tab)
            {
                case Notes when !string.IsNullOrEmpty(_workspaceId):
                {
                    var r = await _workspaceService.PageMemoryAsync(_workspaceId, page, viewerUserId: owner);
                    total = r.Total;
                    rows.AddRange(r.Items.Select(e => new MemoryRowViewModel
                    {
                        Id = e.MemoryId, Kind = "Note", Title = FirstLine(e.Content), Body = e.Content,
                        Meta = (e.IsPrivate ? "Private" : "Shared") + " - " + e.CreatedAt.ToString("MMM d, yyyy", CultureInfo.CurrentCulture),
                    }));
                    break;
                }
                case Patterns:
                {
                    var r = await _memoryStore.PagePatternsAsync(project, page, owner);
                    total = r.Total;
                    rows.AddRange(r.Items.Select(p => new MemoryRowViewModel
                    {
                        Id = p.Id, Project = p.Project, Kind = "Pattern", Title = FirstLine(p.Pattern), Body = p.Pattern,
                        Meta = p.Confidence.ToString("P0", CultureInfo.CurrentCulture) + " confidence",
                    }));
                    break;
                }
                case Instincts:
                {
                    var r = await _memoryStore.PageInstinctsAsync(page, owner);
                    total = r.Total;
                    rows.AddRange(r.Items.Select(i => new MemoryRowViewModel
                    {
                        Id = i.Id, Kind = "Instinct", Title = FirstLine(i.Trigger),
                        Body = "When: " + i.Trigger + "\n\nDo: " + i.Action,
                        Meta = i.Confidence.ToString("P0", CultureInfo.CurrentCulture) + " confidence",
                    }));
                    break;
                }
                case Summaries:
                {
                    var r = await _memoryStore.PageSummariesAsync(project, page, owner);
                    total = r.Total;
                    rows.AddRange(r.Items.Select(s => new MemoryRowViewModel
                    {
                        Id = s.SessionId, Kind = "Summary",
                        Title = s.Tasks.Count > 0 ? FirstLine(s.Tasks[0]) : s.SessionId,
                        Body = (s.Tasks.Count > 0 ? string.Join("\n", s.Tasks.Select(t => "- " + t)) + "\n\n" : string.Empty)
                               + "Outcome: " + s.Outcome + "\nTurns: " + s.TurnCount
                               + (s.ToolsUsed.Count > 0 ? "\nTools: " + string.Join(", ", s.ToolsUsed) : string.Empty),
                        Meta = s.Outcome + " - " + s.StartedAt.ToString("MMM d, HH:mm", CultureInfo.CurrentCulture),
                    }));
                    break;
                }
                default:
                    total = 0;
                    break;
            }
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = $"Failed to load: {ex.Message}");
            return;
        }

        if (version != Volatile.Read(ref _loadVersion)) return; // a newer request superseded this one

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            Paging.SetTotal(total, resetPage);
            Rows.Clear();
            foreach (var row in rows) Rows.Add(row);
            IsEmpty = total == 0;
        });
    }

    private static string FirstLine(string text)
    {
        var line = text.Split('\n', 2)[0].Trim();
        return line.Length > 80 ? line[..80] + "…" : line;
    }
}

/// <summary>One card in the Memory gallery, whatever the tab.</summary>
public sealed class MemoryRowViewModel
{
    public string Id { get; init; } = string.Empty;
    public string Project { get; init; } = string.Empty;
    public string Kind { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
    public string Meta { get; init; } = string.Empty;
    public bool CanDelete => Kind != "Summary";
}
