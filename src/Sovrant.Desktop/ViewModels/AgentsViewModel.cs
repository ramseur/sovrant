using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sovrant.Agents.Models;
using Sovrant.Agents.Shared;
using Sovrant.Agents.Templates;
using Sovrant.Runtime.Auth;
using Sovrant.Runtime.Governance;
using Sovrant.Runtime.Storage;

namespace Sovrant.Desktop.ViewModels;

public partial class AgentsViewModel : ViewModelBase
{
    private readonly AgentTemplateRegistry _registry;
    private readonly AgentDefinitionWriter _writer;
    private readonly AdHocAgentRunner _runner;
    private readonly IAgentRunStore _runStore;
    private readonly IAuditStore _auditStore;
    private readonly ActiveContextViewModel _activeContext;
    private readonly IPrincipalAccessor _principal;
    private readonly Action<string, string?>? _launchChat;
    private readonly List<AgentTemplateItemViewModel> _allTemplates = [];

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private int _totalCount;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowDetailPane), nameof(ShowEmptyState))]
    private AgentTemplateItemViewModel? _selectedTemplate;
    [ObservableProperty] private string _detailMarkdown = string.Empty;
    [ObservableProperty] private string _runPrompt = string.Empty;
    [ObservableProperty] private bool _isRunning;
    [ObservableProperty] private string _lastRunStatus = string.Empty;
    [ObservableProperty] private string _lastRunOutput = string.Empty;

    // Editor state
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowDetailPane), nameof(ShowEmptyState))]
    private bool _isEditing;

    /// <summary>
    /// The detail pane shows for a selected agent, and also while creating a new one ("+ New" clears
    /// the selection, which used to hide the editor along with it, so New appeared to do nothing).
    /// </summary>
    public bool ShowDetailPane => SelectedTemplate is not null || IsEditing;
    public bool ShowEmptyState => !ShowDetailPane;
    [ObservableProperty] private bool _isNew;
    [ObservableProperty] private bool _isSaving;
    [ObservableProperty] private string _editError = string.Empty;
    [ObservableProperty] private string _editName = string.Empty;
    [ObservableProperty] private string _editDescription = string.Empty;
    [ObservableProperty] private string _editRole = "General";
    [ObservableProperty] private string _editLevel = "Standard";
    [ObservableProperty] private string _editTools = string.Empty;
    [ObservableProperty] private string _editPrompt = string.Empty;

    /// <summary>The agents on the current page (after search and chip).</summary>
    public ObservableCollection<AgentTemplateItemViewModel> FilteredTemplates { get; } = [];

    /// <summary>Phase 153 - All / Built-in / Yours chips with counts.</summary>
    public ObservableCollection<GalleryChip> Chips { get; } = [];

    public GalleryPaging Paging { get; } = new() { Noun = "agents" };

    [ObservableProperty] private bool _isDrawerOpen;
    [ObservableProperty] private bool _isEmpty;
    [ObservableProperty] private string _subtitle = string.Empty;

    /// <summary>Drawer tab: 0 Details, 1 Run, 2 Recent runs.</summary>
    [ObservableProperty] private int _drawerTab;

    private string _category = "all";

    public bool IsDetailsTab => DrawerTab == 0;
    public bool IsRunTab => DrawerTab == 1;
    public bool IsRunsTab => DrawerTab == 2;

    partial void OnDrawerTabChanged(int value)
    {
        OnPropertyChanged(nameof(IsDetailsTab));
        OnPropertyChanged(nameof(IsRunTab));
        OnPropertyChanged(nameof(IsRunsTab));
    }

    public double DrawerWidth => IsEditing ? 760 : 700;

    public string DrawerTitle => IsEditing ? (IsNew ? "New agent" : "Edit agent") : SelectedTemplate?.Name ?? string.Empty;
    public string DrawerSubtitle => IsEditing
        ? (IsNew ? "Saved to the installation-wide agents" : "Saves as your copy - the original is unchanged")
        : SelectedTemplate is null ? string.Empty : $"{SelectedTemplate.Role} - {SelectedTemplate.RecommendedLevel}";

    [RelayCommand]
    private void SelectTab(string tab) =>
        DrawerTab = int.Parse(tab, CultureInfo.InvariantCulture);

    [RelayCommand]
    private void SelectChip(GalleryChip chip)
    {
        if (chip is null) return;
        _category = chip.Key;
        foreach (var c in Chips) c.IsSelected = c.Key == chip.Key;
        ApplyFilter(resetPage: true);
    }

    [RelayCommand]
    private void CloseDrawer()
    {
        IsEditing = false;
        IsNew = false;
        IsDrawerOpen = false;
        SelectedTemplate = null;
    }
    public ObservableCollection<RecentAgentRunViewModel> RecentRuns { get; } = [];
    public IReadOnlyList<string> RoleNames { get; } = Enum.GetNames<AgentRole>();
    public IReadOnlyList<string> LevelNames { get; } = Enum.GetNames<RecommendedLevel>();

    public AgentsViewModel(
        AgentTemplateRegistry registry,
        AgentDefinitionWriter writer,
        AdHocAgentRunner runner,
        IAgentRunStore runStore,
        IAuditStore auditStore,
        ActiveContextViewModel activeContext,
        IPrincipalAccessor principal,
        Action<string, string?>? launchChat = null)
    {
        _registry = registry;
        _writer = writer;
        _runner = runner;
        _runStore = runStore;
        _auditStore = auditStore;
        _activeContext = activeContext;
        _principal = principal;
        _launchChat = launchChat;
        Paging.Changed += (_, _) => ApplyFilter(resetPage: false);
        LoadTemplates();
        _ = LoadRecentRunsAsync();
    }

    /// <summary>
    /// Agents are written to the installation-wide (global) tier, so they are system-wide
    /// knowledge. Per policy, only admins may create, edit, clone, or delete them.
    /// </summary>
    public bool IsAdmin => _principal.IsAdmin;

    // ── Commands ──────────────────────────────────────────────────────────

    [RelayCommand]
    private void Refresh()
    {
        LoadTemplates();
        _ = LoadRecentRunsAsync();
    }

    [RelayCommand]
    private void SelectTemplate(AgentTemplateItemViewModel template)
    {
        SelectedTemplate = template;
        IsEditing = false;
        DrawerTab = 0;
        IsDrawerOpen = template is not null;
    }

    [RelayCommand(CanExecute = nameof(IsAdmin))]
    private void NewAgent()
    {
        SelectedTemplate = null;
        IsNew = true;
        IsEditing = true;
        IsDrawerOpen = true;
        EditName = "new-agent";
        EditDescription = string.Empty;
        EditRole = "General";
        EditLevel = "Standard";
        EditTools = string.Empty;
        EditPrompt = "You are a helpful assistant.";
        EditError = string.Empty;
    }

    [RelayCommand(CanExecute = nameof(IsAdmin))]
    private void EditAgent()
    {
        if (SelectedTemplate is null || !_principal.IsAdmin) return;
        IsNew = false;
        IsEditing = true;
        EditName = SelectedTemplate.IsBuiltIn ? $"{SelectedTemplate.Name}-custom" : SelectedTemplate.Name;
        EditDescription = SelectedTemplate.Description;
        EditRole = SelectedTemplate.Role;
        EditLevel = SelectedTemplate.RecommendedLevel;
        EditTools = string.Join(", ", SelectedTemplate.AllowedTools);
        EditPrompt = SelectedTemplate.SystemPrompt;
        EditError = string.Empty;
    }

    [RelayCommand(CanExecute = nameof(IsAdmin))]
    private void CloneAgent()
    {
        if (SelectedTemplate is null || !_principal.IsAdmin) return;
        IsNew = true;
        IsEditing = true;
        EditName = $"{SelectedTemplate.Name}-copy";
        EditDescription = SelectedTemplate.Description;
        EditRole = SelectedTemplate.Role;
        EditLevel = SelectedTemplate.RecommendedLevel;
        EditTools = string.Join(", ", SelectedTemplate.AllowedTools);
        EditPrompt = SelectedTemplate.SystemPrompt;
        EditError = string.Empty;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditing = false;
        IsNew = false;
        EditError = string.Empty;
    }

    [RelayCommand]
    private async Task SaveAgentAsync()
    {
        EditError = string.Empty;
        if (!_principal.IsAdmin) { EditError = "Admin role required to modify agents."; return; }
        var name = AgentDefinitionWriter.ToKebabCase(EditName);
        if (string.IsNullOrWhiteSpace(name)) { EditError = "Name is required."; return; }
        if (string.IsNullOrWhiteSpace(EditPrompt)) { EditError = "System prompt is required."; return; }

        if (!Enum.TryParse<AgentRole>(EditRole, out var role)) role = AgentRole.General;
        if (!Enum.TryParse<RecommendedLevel>(EditLevel, out var level)) level = RecommendedLevel.Standard;

        var tools = string.IsNullOrWhiteSpace(EditTools)
            ? (IReadOnlyList<string>)[]
            : EditTools.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var template = new AgentTemplate(
            Name: name,
            Role: role,
            RecommendedLevel: level,
            AllowedTools: tools,
            SystemPrompt: EditPrompt.Trim(),
            IsBuiltIn: false,
            Description: string.IsNullOrWhiteSpace(EditDescription) ? null : EditDescription.Trim());

        IsSaving = true;
        try
        {
            await _writer.SaveAsync(template).ConfigureAwait(false);
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                LoadTemplates();
                SelectedTemplate = FilteredTemplates.FirstOrDefault(t => t.Name == name);
                // Dismiss editor only after list is confirmed updated.
                IsEditing = false;
                IsNew = false;
            });
        }
        catch (Exception ex)
        {
            EditError = ex.Message;
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteAgent))]
    private void DeleteAgent()
    {
        if (SelectedTemplate is null || SelectedTemplate.IsBuiltIn || !_principal.IsAdmin) return;
        _writer.Delete(SelectedTemplate.Name);
        SelectedTemplate = null;
        IsDrawerOpen = false;
        LoadTemplates();
    }

    private bool CanDeleteAgent() => SelectedTemplate is { IsBuiltIn: false } && _principal.IsAdmin;

    [RelayCommand(CanExecute = nameof(CanLaunchChat))]
    private void LaunchChat()
    {
        if (SelectedTemplate is null || _launchChat is null) return;
        _launchChat(SelectedTemplate.Name, SelectedTemplate.SystemPrompt);
    }

    private bool CanLaunchChat() => SelectedTemplate is not null && _launchChat is not null;

    [RelayCommand]
    private async Task RunNowAsync()
    {
        if (SelectedTemplate is null || string.IsNullOrWhiteSpace(RunPrompt) || IsRunning) return;

        IsRunning = true;
        LastRunStatus = "Starting…";
        LastRunOutput = string.Empty;

        try
        {
            var result = await _runner.RunAsync(
                templateName: SelectedTemplate.Name,
                prompt: RunPrompt,
                workspaceId: _activeContext.ActiveWorkspaceId,
                projectId: string.IsNullOrEmpty(_activeContext.ActiveProjectId) ? null : _activeContext.ActiveProjectId,
                userId: App.SovrantUserId).ConfigureAwait(false);

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                LastRunStatus = result.Success ? "Completed" : "Failed";
                LastRunOutput = result.Success ? result.Output : (result.Error ?? "(no error message)");
            });
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                LastRunStatus = "Failed";
                LastRunOutput = ex.Message;
            });
        }
        finally
        {
            IsRunning = false;
            await LoadRecentRunsAsync().ConfigureAwait(false);
        }
    }

    [RelayCommand]
    private async Task TogglePrivacyAsync(RecentAgentRunViewModel? run)
    {
        if (run is null || !run.IsOwn) return;
        var newValue = !run.IsPrivate;
        run.IsPrivate = newValue;
        try
        {
            await _runStore.UpdatePrivacyAsync(run.RunId, App.SovrantUserId, newValue).ConfigureAwait(false);
            await _auditStore.LogPrivacyChangeAsync(App.SovrantUserId, "agent_run", run.RunId, newValue).ConfigureAwait(false);
        }
        catch
        {
            await Dispatcher.UIThread.InvokeAsync(() => run.IsPrivate = !newValue);
            throw;
        }
    }

    // ── Data ──────────────────────────────────────────────────────────────

    private async Task LoadRecentRunsAsync()
    {
        try
        {
            var workspaceId = _activeContext.ActiveWorkspaceId;
            var filter = string.IsNullOrEmpty(workspaceId)
                ? null
                : new AgentRunFilter(WorkspaceId: workspaceId);
            var runs = await _runStore.ListAsync(filter, limit: 10).ConfigureAwait(false);

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                RecentRuns.Clear();
                foreach (var r in runs)
                {
                    var title = !string.IsNullOrEmpty(r.Prompt) ? r.Prompt
                        : !string.IsNullOrEmpty(r.MemberId) ? r.MemberId
                        : r.Kind;
                    RecentRuns.Add(new RecentAgentRunViewModel
                    {
                        RunId = r.RunId,
                        Title = title,
                        AgentName = r.MemberId ?? string.Empty,
                        Status = r.Status,
                        WhenLabel = FormatRelative(r.EndedAt ?? r.StartedAt),
                        IsPrivate = r.IsPrivate,
                        IsOwn = string.Equals(r.UserId, App.SovrantUserId, StringComparison.Ordinal),
                    });
                }
            });
        }
        catch { }
    }

    private void LoadTemplates()
    {
        _allTemplates.Clear();
        foreach (var t in _registry.All
            .OrderBy(t => t.IsBuiltIn ? 1 : 0)
            .ThenBy(t => t.Name))
        {
            var item = new AgentTemplateItemViewModel
            {
                Name = t.Name,
                Description = t.Description ?? string.Empty,
                Role = t.Role.ToString(),
                RecommendedLevel = t.RecommendedLevel.ToString(),
                ToolCount = t.AllowedTools.Count,
                ToolsSummary = t.AllowedTools.Count > 0
                    ? string.Join(", ", t.AllowedTools.Take(5)) + (t.AllowedTools.Count > 5 ? $" (+{t.AllowedTools.Count - 5} more)" : "")
                    : "All tools",
                AllowedTools = t.AllowedTools,
                SystemPrompt = t.SystemPrompt,
                IsBuiltIn = t.IsBuiltIn,
            };
            item.Markdown = BuildAgentMarkdown(item);
            _allTemplates.Add(item);
        }

        TotalCount = _allTemplates.Count;
        Subtitle = $"{TotalCount} agents - reusable roles with their own tools and instructions";
        Chips.Clear();
        Chips.Add(new GalleryChip("all", "All", _allTemplates.Count));
        Chips.Add(new GalleryChip("builtin", "Built-in", _allTemplates.Count(t => t.IsBuiltIn)));
        Chips.Add(new GalleryChip("yours", "Yours", _allTemplates.Count(t => !t.IsBuiltIn)));
        foreach (var c in Chips) c.IsSelected = c.Key == _category;
        ApplyFilter(resetPage: false);
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter(resetPage: true);

    partial void OnIsEditingChanged(bool value) => RaiseDrawerHeader();
    partial void OnIsNewChanged(bool value) => RaiseDrawerHeader();

    private void RaiseDrawerHeader()
    {
        OnPropertyChanged(nameof(DrawerTitle));
        OnPropertyChanged(nameof(DrawerSubtitle));
        OnPropertyChanged(nameof(DrawerWidth));
    }

    partial void OnSelectedTemplateChanged(AgentTemplateItemViewModel? value)
    {
        RaiseDrawerHeader();
        DetailMarkdown = value is null ? string.Empty : BuildAgentMarkdown(value);
        RunPrompt = string.Empty;
        LastRunStatus = string.Empty;
        LastRunOutput = string.Empty;
        IsEditing = false;
        DeleteAgentCommand.NotifyCanExecuteChanged();
        LaunchChatCommand.NotifyCanExecuteChanged();
    }

    private void ApplyFilter(bool resetPage)
    {
        var query = SearchText.Trim();
        var matched = _allTemplates.Where(t =>
            (_category == "all" || (_category == "builtin") == t.IsBuiltIn)
            && (query.Length == 0
                || t.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || t.Role.Contains(query, StringComparison.OrdinalIgnoreCase)
                || t.Description.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();

        Paging.SetTotal(matched.Count, resetPage);
        FilteredTemplates.Clear();
        foreach (var t in Paging.Slice(matched)) FilteredTemplates.Add(t);
        IsEmpty = matched.Count == 0;
    }

    private static string FormatRelative(DateTimeOffset when)
    {
        var delta = DateTimeOffset.UtcNow - when;
        if (delta.TotalSeconds < 5) return "just now";
        if (delta.TotalSeconds < 60) return $"{(int)delta.TotalSeconds}s ago";
        if (delta.TotalMinutes < 60) return $"{(int)delta.TotalMinutes}m ago";
        if (delta.TotalHours < 24) return $"{(int)delta.TotalHours}h ago";
        return when.LocalDateTime.ToString("MMM d, HH:mm", CultureInfo.InvariantCulture);
    }

    private static string BuildAgentMarkdown(AgentTemplateItemViewModel agent)
    {
        var sb = new StringBuilder();
        sb.AppendLine(CultureInfo.InvariantCulture, $"# {agent.Name}");
        if (!string.IsNullOrWhiteSpace(agent.Description))
        {
            sb.AppendLine();
            sb.AppendLine(agent.Description);
        }
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"**Role:** {agent.Role}");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"**Level:** {agent.RecommendedLevel}");
        sb.AppendLine();
        sb.AppendLine(agent.AllowedTools.Count > 0
            ? string.Create(CultureInfo.InvariantCulture,
                $"**Tools ({agent.AllowedTools.Count}):** {string.Join(", ", agent.AllowedTools)}")
            : "**Tools:** All registered tools");
        sb.AppendLine();
        if (!string.IsNullOrWhiteSpace(agent.SystemPrompt))
        {
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## System Prompt");
            sb.AppendLine();
            sb.Append(agent.SystemPrompt);
        }
        return sb.ToString();
    }
}

public partial class AgentTemplateItemViewModel : ViewModelBase
{
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string _role = string.Empty;
    [ObservableProperty] private string _recommendedLevel = string.Empty;
    [ObservableProperty] private int _toolCount;
    [ObservableProperty] private string _toolsSummary = string.Empty;
    [ObservableProperty] private bool _isBuiltIn;

    public IReadOnlyList<string> AllowedTools { get; init; } = [];
    public string SystemPrompt { get; init; } = string.Empty;
    public string Markdown { get; set; } = string.Empty;
}

public partial class RecentAgentRunViewModel : ViewModelBase
{
    [ObservableProperty] private string _runId = string.Empty;
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _agentName = string.Empty;
    [ObservableProperty] private string _status = string.Empty;
    [ObservableProperty] private string _whenLabel = string.Empty;
    [ObservableProperty] private bool _isPrivate;
    [ObservableProperty] private bool _isOwn;
}
