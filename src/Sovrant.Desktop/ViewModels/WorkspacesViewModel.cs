using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sovrant.Runtime.Auth;
using Sovrant.Runtime.Providers;
using Sovrant.Runtime.Users;
using Sovrant.Runtime.Workspaces;

namespace Sovrant.Desktop.ViewModels;

public partial class WorkspacesViewModel : ViewModelBase
{
    private readonly IWorkspaceService _workspaceService;
    private readonly IUserService _userService;
    private readonly ActiveContextViewModel _activeContext;
    private readonly IPrincipalAccessor _principal;
    private readonly IProviderProfileStore _profileStore;
    private readonly IWorkspaceSettingsStore _wsSettings;

    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private string _newWorkspaceName = string.Empty;
    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private WorkspaceItemViewModel? _selectedWorkspace;
    [ObservableProperty] private string _detailMarkdown = string.Empty;

    // Member panel
    [ObservableProperty] private bool _membersLoading;
    [ObservableProperty] private string _addMemberUserId = string.Empty;
    [ObservableProperty] private WorkspaceRole _addMemberRole = WorkspaceRole.Member;

    // Provider panel
    [ObservableProperty] private bool _providersLoading;

    public ObservableCollection<WorkspaceItemViewModel> Workspaces { get; } = [];
    public ObservableCollection<WorkspaceProviderToggleViewModel> ProviderToggles { get; } = [];

    /// <summary>Set by the View to show a confirmation dialog before destructive actions.</summary>
    public Func<string, string, Task<bool>>? ConfirmDeleteAsync { get; set; }
    public ObservableCollection<WorkspaceMemberViewModel> Members { get; } = [];
    public IReadOnlyList<WorkspaceRole> RoleOptions { get; } = [WorkspaceRole.Member, WorkspaceRole.Admin, WorkspaceRole.Viewer];

    public bool IsAdmin => _principal.Role == "admin";

    private static string DesktopUserId => App.SovrantUserId;

    public WorkspacesViewModel(IWorkspaceService workspaceService, IUserService userService,
        ActiveContextViewModel activeContext, IPrincipalAccessor principal,
        IProviderProfileStore profileStore, IWorkspaceSettingsStore wsSettings,
        Sovrant.Runtime.Mcp.IMcpServerStore? mcpStore = null)
    {
        _mcpStore = mcpStore;
        _workspaceService = workspaceService;
        _userService = userService;
        _activeContext = activeContext;
        _principal = principal;
        _profileStore = profileStore;
        _wsSettings = wsSettings;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync() => await LoadAsync();

    [RelayCommand]
    private async Task SelectWorkspaceAsync(WorkspaceItemViewModel workspace)
    {
        SelectedWorkspace = workspace;
        if (workspace.IsDefaultSet) Members.Clear();
        else await LoadMembersAsync(workspace);
        if (IsAdmin) await LoadProvidersAsync(workspace);
    }

    // ── Phase 145 Part B: the default model set for personal workspaces ───────────────
    private const string DefaultSetItemId = "__personal_default_set__";

    /// <summary>True when "All personal workspaces" is selected.</summary>
    public bool IsDefaultSetSelected => SelectedWorkspace?.IsDefaultSet == true;

    /// <summary>Choices for the default set's default model ("" = first allowed provider).</summary>
    public ObservableCollection<DefaultModelOption> DefaultModelOptions { get; } = [];

    [ObservableProperty]
    private DefaultModelOption? _selectedDefaultModel;

    [RelayCommand]
    private async Task CreateWorkspaceAsync()
    {
        var name = NewWorkspaceName.Trim();
        if (string.IsNullOrEmpty(name)) return;

        try
        {
#pragma warning disable CA1308
            var slug = name.ToLowerInvariant().Replace(' ', '-');
#pragma warning restore CA1308
            await _workspaceService.CreateTeamWorkspaceAsync(name, slug, DesktopUserId);
            NewWorkspaceName = string.Empty;
            StatusMessage = $"Created workspace '{name}'.";
            await LoadAsync();
            await _activeContext.RefreshCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task DeleteWorkspaceAsync(WorkspaceItemViewModel workspace)
    {
        if (workspace.IsPersonal)
        {
            StatusMessage = "Cannot delete personal workspace.";
            return;
        }

        if (ConfirmDeleteAsync is not null && !await ConfirmDeleteAsync("Workspace", workspace.Name)) return;

        var success = await _workspaceService.DeleteAsync(workspace.Id);
        if (success)
        {
            if (SelectedWorkspace == workspace) { SelectedWorkspace = null; Members.Clear(); }
            StatusMessage = $"Deleted workspace '{workspace.Name}'.";
            await LoadAsync();
            await _activeContext.RefreshCommand.ExecuteAsync(null);
        }
        else
        {
            StatusMessage = "Failed to delete workspace.";
        }
    }

    [RelayCommand]
    private async Task AddMemberAsync()
    {
        if (SelectedWorkspace is null) return;
        var input = AddMemberUserId.Trim();
        if (string.IsNullOrEmpty(input)) { StatusMessage = "Enter email address."; return; }

        try
        {
            var user = await _userService.GetByEmailAsync(input)
                       ?? await _userService.GetAsync(input);
            if (user is null) { StatusMessage = $"User '{input}' not found."; return; }

            await _workspaceService.AddMemberAsync(SelectedWorkspace.Id, user.UserId, AddMemberRole);
            AddMemberUserId = string.Empty;
            StatusMessage = $"Added {user.Email ?? user.UserId} as {AddMemberRole}.";
            await LoadMembersAsync(SelectedWorkspace);
        }
        catch (Exception ex) { StatusMessage = $"Failed to add member: {ex.Message}"; }
    }

    [RelayCommand]
    private async Task RemoveMemberAsync(WorkspaceMemberViewModel member)
    {
        if (SelectedWorkspace is null) return;
        try
        {
            await _workspaceService.RemoveMemberAsync(SelectedWorkspace.Id, member.UserId);
            StatusMessage = $"Removed {member.DisplayName}.";
            await LoadMembersAsync(SelectedWorkspace);
        }
        catch (Exception ex) { StatusMessage = $"Failed to remove member: {ex.Message}"; }
    }

    [RelayCommand]
    private async Task SaveProviderSettingsAsync()
    {
        if (SelectedWorkspace is null) return;
        var enabled = ProviderToggles.Where(t => t.IsEnabled).Select(t => t.ProfileId).ToList();
        if (SelectedWorkspace.IsDefaultSet)
        {
            var global = WorkspaceSettingsKeys.GlobalWorkspaceId;
            await _wsSettings.SetAsync(global, WorkspaceSettingsKeys.PersonalDefaultProfileIds, string.Join(',', enabled));
            var chosen = SelectedDefaultModel?.ProfileId;
            if (string.IsNullOrEmpty(chosen) || !enabled.Contains(chosen))
                await _wsSettings.DeleteAsync(global, WorkspaceSettingsKeys.PersonalDefaultProfileId);
            else
                await _wsSettings.SetAsync(global, WorkspaceSettingsKeys.PersonalDefaultProfileId, chosen);
            StatusMessage = $"Default set saved: {enabled.Count} {(enabled.Count == 1 ? "provider" : "providers")} for every personal workspace.";
            return;
        }
        await _wsSettings.SetAsync(SelectedWorkspace.Id, WorkspaceSettingsKeys.EnabledProviderProfileIds,
            string.Join(',', enabled));
        StatusMessage = "Provider availability saved.";
    }

    private async Task LoadProvidersAsync(WorkspaceItemViewModel workspace)
    {
        ProvidersLoading = true;
        try
        {
            var allProfiles = await _profileStore.ListAsync(DesktopUserId);
            var enabledRaw = workspace.IsDefaultSet
                ? await _wsSettings.GetGlobalAsync(WorkspaceSettingsKeys.PersonalDefaultProfileIds)
                : await _wsSettings.GetAsync(workspace.Id, WorkspaceSettingsKeys.EnabledProviderProfileIds);
            var defaultId = workspace.IsDefaultSet
                ? await _wsSettings.GetGlobalAsync(WorkspaceSettingsKeys.PersonalDefaultProfileId)
                : null;
            var enabledIds = string.IsNullOrEmpty(enabledRaw)
                ? []
                : new HashSet<string>(enabledRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                ProviderToggles.Clear();
                foreach (var p in allProfiles)
                    ProviderToggles.Add(new WorkspaceProviderToggleViewModel
                    {
                        ProfileId = p.ProfileId,
                        Name = p.Name,
                        ProviderKind = string.IsNullOrEmpty(p.DefaultModel) ? p.ProviderKind : $"{p.ProviderKind} · {p.DefaultModel}",
                        IsEnabled = enabledIds.Contains(p.ProfileId),
                    });
                DefaultModelOptions.Clear();
                DefaultModelOptions.Add(new DefaultModelOption(string.Empty, "First allowed provider"));
                foreach (var p in allProfiles)
                    DefaultModelOptions.Add(new DefaultModelOption(p.ProfileId,
                        string.IsNullOrEmpty(p.DefaultModel) ? p.Name : $"{p.Name} · {p.DefaultModel}"));
                SelectedDefaultModel = DefaultModelOptions.FirstOrDefault(o => o.ProfileId == (defaultId ?? string.Empty)) ?? DefaultModelOptions[0];
            });
        }
        catch (Exception ex) { StatusMessage = $"Could not load providers: {ex.Message}"; }
        finally { ProvidersLoading = false; }
    }

    partial void OnSelectedWorkspaceChanged(WorkspaceItemViewModel? value)
    {
        OnPropertyChanged(nameof(IsDefaultSetSelected));
        if (value is null) { Members.Clear(); ProviderToggles.Clear(); return; }
        DetailMarkdown = BuildWorkspaceMarkdown(value);
        if (value.IsDefaultSet) _ = LoadDefaultMcpsAsync();
    }

    // ── Phase 148: MCP servers every personal workspace gets (additive to per-person ones) ──────
    private readonly Sovrant.Runtime.Mcp.IMcpServerStore? _mcpStore;
    public ObservableCollection<WorkspaceMcpToggleViewModel> DefaultMcpToggles { get; } = [];

    private async Task LoadDefaultMcpsAsync()
    {
        if (_mcpStore is null) return;
        try
        {
            var entries = await _mcpStore.GetAllEntriesAsync();
            var raw = await _wsSettings.GetGlobalAsync(WorkspaceSettingsKeys.PersonalDefaultMcpServerIds);
            var enabled = new HashSet<string>((raw ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), StringComparer.Ordinal);
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                DefaultMcpToggles.Clear();
                foreach (var e in entries.OrderBy(e => e.Name, StringComparer.Ordinal))
                    DefaultMcpToggles.Add(new WorkspaceMcpToggleViewModel { ServerId = e.Id, Name = e.Name, IsEnabled = enabled.Contains(e.Id) });
            });
        }
        catch (Exception ex) { StatusMessage = $"Could not load integrations: {ex.Message}"; }
    }

    [RelayCommand]
    private async Task SaveDefaultMcpsAsync()
    {
        var ids = DefaultMcpToggles.Where(t => t.IsEnabled).Select(t => t.ServerId).ToList();
        await _wsSettings.SetAsync(WorkspaceSettingsKeys.GlobalWorkspaceId, WorkspaceSettingsKeys.PersonalDefaultMcpServerIds, string.Join(',', ids));
        StatusMessage = $"Integrations saved: {ids.Count} for every personal workspace.";
    }

    private async Task LoadAsync()
    {
        try
        {
            var user = await _userService.GetAsync(DesktopUserId);
            if (user is null)
                await _userService.CreateAsync(userId: DesktopUserId);

            var personal = await _workspaceService.GetPersonalAsync(DesktopUserId);
            if (personal is null)
                await _workspaceService.CreatePersonalWorkspaceAsync(DesktopUserId);

            var workspaces = await _workspaceService.ListForUserAsync(DesktopUserId);
            var roleMap = new Dictionary<string, WorkspaceRole?>();
            foreach (var ws in workspaces)
                roleMap[ws.WorkspaceId] = await _workspaceService.GetMemberRoleAsync(ws.WorkspaceId, DesktopUserId);

            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                Workspaces.Clear();
                if (IsAdmin)
                {
                    // Phase 145 Part B: the admin's default model set, one setting for every personal workspace.
                    var defaultSet = new WorkspaceItemViewModel
                    {
                        Id = DefaultSetItemId,
                        Name = "All personal workspaces",
                        Slug = "Default set",
                        IsPersonal = true, // no Delete
                        IsDefaultSet = true,
                    };
                    defaultSet.Markdown =
                        "## All personal workspaces\n\n**Everyone gets these in their personal workspace**, including people who join later. " +
                        "Change it any time: added models appear in everyone's model picker; anyone using a removed model moves to the " +
                        "default model on their next message (their conversations are kept).";
                    Workspaces.Add(defaultSet);
                }
                foreach (var w in workspaces)
                {
                    var myRole = roleMap.TryGetValue(w.WorkspaceId, out var r) ? r : null;
                    var item = new WorkspaceItemViewModel
                    {
                        Id = w.WorkspaceId,
                        Name = w.Name,
                        Slug = w.Slug,
                        IsPersonal = w.Type == WorkspaceType.Personal,
                        CreatedAt = w.CreatedAt,
                        MyRole = myRole,
                    };
                    item.Markdown = BuildWorkspaceMarkdown(item);
                    Workspaces.Add(item);
                }
                TotalCount = Workspaces.Count;
            });
        }
        catch (Exception ex)
        {
            StatusMessage = $"Load error: {ex.Message}";
        }
    }

    private async Task LoadMembersAsync(WorkspaceItemViewModel workspace)
    {
        MembersLoading = true;
        try
        {
            var list = await _workspaceService.ListMembersAsync(workspace.Id);
            var rows = new List<WorkspaceMemberViewModel>(list.Count);
            foreach (var m in list)
            {
                var user = await _userService.GetAsync(m.UserId);
                rows.Add(new WorkspaceMemberViewModel
                {
                    UserId = m.UserId,
                    Email = user?.Email ?? string.Empty,
                    DisplayName = user?.Email ?? m.UserId,
                    Role = m.Role,
                    JoinedAt = m.JoinedAt,
                });
            }
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                Members.Clear();
                foreach (var row in rows) Members.Add(row);
            });
        }
        catch (Exception ex) { StatusMessage = $"Could not load members: {ex.Message}"; }
        finally { MembersLoading = false; }
    }

    public bool CanManage(WorkspaceItemViewModel workspace) =>
        IsAdmin || workspace.MyRole is WorkspaceRole.Owner or WorkspaceRole.Admin;

    private static string BuildWorkspaceMarkdown(WorkspaceItemViewModel workspace)
    {
        var sb = new StringBuilder();
        sb.AppendLine(CultureInfo.InvariantCulture, $"# {workspace.Name}");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"**Slug:** {workspace.Slug}");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"**ID:** {workspace.Id}");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"**Type:** {(workspace.IsPersonal ? "Personal" : "Team")}");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"**Created:** {workspace.CreatedAt:yyyy-MM-dd HH:mm}");
        if (workspace.MyRole is not null)
        {
            sb.AppendLine();
            sb.AppendLine(CultureInfo.InvariantCulture, $"**Your role:** {workspace.MyRole}");
        }
        return sb.ToString();
    }
}

public partial class WorkspaceItemViewModel : ViewModelBase
{
    [ObservableProperty] private string _id = string.Empty;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _slug = string.Empty;
    [ObservableProperty] private bool _isPersonal;
    /// <summary>Phase 145 Part B: the "All personal workspaces" entry (the admin's default model set).</summary>
    [ObservableProperty] private bool _isDefaultSet;
    [ObservableProperty] private DateTimeOffset _createdAt;
    [ObservableProperty] private WorkspaceRole? _myRole;
    public string Markdown { get; set; } = string.Empty;
}

public partial class WorkspaceMemberViewModel : ViewModelBase
{
    [ObservableProperty] private string _userId = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _displayName = string.Empty;
    [ObservableProperty] private WorkspaceRole _role;
    [ObservableProperty] private DateTimeOffset _joinedAt;
}

public partial class WorkspaceProviderToggleViewModel : ViewModelBase
{
    [ObservableProperty] private string _profileId = string.Empty;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _providerKind = string.Empty;
    [ObservableProperty] private bool _isEnabled;

    /// <summary>Phase 153 - set by Admin so a toggle saves immediately.</summary>
    public Action? Toggled { get; set; }

    partial void OnIsEnabledChanged(bool value) => Toggled?.Invoke();
}

public partial class WorkspaceMcpToggleViewModel : ViewModelBase
{
    [ObservableProperty] private string _serverId = string.Empty;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private bool _isEnabled;

    /// <summary>Phase 153 - set by Admin so a toggle saves immediately.</summary>
    public Action? Toggled { get; set; }

    partial void OnIsEnabledChanged(bool value) => Toggled?.Invoke();
}

public partial class WorkspaceToggleItem : ViewModelBase
{
    [ObservableProperty] private string _workspaceId = string.Empty;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private bool _isSelected;
}

/// <summary>Phase 145 Part B — a choice for the default set's default model.</summary>
public sealed record DefaultModelOption(string ProfileId, string Label)
{
    public override string ToString() => Label;
}
