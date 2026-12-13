using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sovrant.Runtime.Auth;
using Sovrant.Runtime.Mcp;
using Sovrant.Runtime.Providers;
using Sovrant.Runtime.Users;
using Sovrant.Runtime.Workspaces;

namespace Sovrant.Desktop.ViewModels;

public partial class AdminViewModel : ViewModelBase
{
    private readonly IIdentityService _identity;
    private readonly IUserService _users;
    private readonly IPrincipalAccessor _principal;
    private readonly IWorkspaceService _workspaces;
    private readonly ActiveContextViewModel _activeContext;
    private readonly IWorkspaceSettingsStore _wsSettings;
    private readonly IProviderProfileStore _profileStore;
    private readonly IMcpServerStore _mcpServerStore;

    /// <summary>Set by the View to show a simple confirmation before disabling a user.</summary>
    public Func<string, string, Task<bool>>? ConfirmDisableAsync { get; set; }

    /// <summary>Set by the View to show a type-name confirmation before permanently deleting a user.</summary>
    public Func<string, string, Task<bool>>? ConfirmDeleteAsync { get; set; }

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _status = string.Empty;
    [ObservableProperty] private string _error = string.Empty;

    // Top-level section ("users" = Users/Registration/PW-Reset, "workspaces" = Workspaces).
    [ObservableProperty] private string _section = "users";
    public bool IsUsersSection => Section == "users";
    public bool IsWorkspacesSection => Section == "workspaces";

    partial void OnSectionChanged(string value)
    {
        OnPropertyChanged(nameof(IsUsersSection));
        OnPropertyChanged(nameof(IsWorkspacesSection));
        OnPropertyChanged(nameof(ShowWorkspacesModels));
        OnPropertyChanged(nameof(ShowWorkspacesMembers));
    }

    // Phase 149 - one Workspaces page, two tabs: "Models & integrations" and "Members & admin".
    [ObservableProperty] private string _workspacesTab = "models";
    public bool ShowWorkspacesModels => IsWorkspacesSection && WorkspacesTab != "members";
    public bool ShowWorkspacesMembers => IsWorkspacesSection && WorkspacesTab == "members";

    partial void OnWorkspacesTabChanged(string value)
    {
        OnPropertyChanged(nameof(ShowWorkspacesModels));
        OnPropertyChanged(nameof(ShowWorkspacesMembers));
    }

    [RelayCommand]
    private void SelectWorkspacesTab(string tab) => WorkspacesTab = tab == "members" ? "members" : "models";

    /// <summary>The members and admin tab: the same view model the Workspaces page uses.</summary>
#pragma warning disable CA1822 // bound from XAML, so it must be an instance member
    public WorkspacesViewModel? MembersPanel => App.Services?.GetService(typeof(WorkspacesViewModel)) as WorkspacesViewModel;
#pragma warning restore CA1822

    // Sub-tab state within the Users section (0 = Users, 1 = Registration, 2 = Password Reset).
    [ObservableProperty] private int _selectedTab;
    public bool IsUsersTab => SelectedTab == 0;
    public bool IsRegistrationTab => SelectedTab == 1;
    public bool IsPasswordResetTab => SelectedTab == 2;

    partial void OnSelectedTabChanged(int value)
    {
        OnPropertyChanged(nameof(IsUsersTab));
        OnPropertyChanged(nameof(IsRegistrationTab));
        OnPropertyChanged(nameof(IsPasswordResetTab));
    }

    [RelayCommand]
    private void SelectTab(string tab) => SelectedTab = int.Parse(tab, System.Globalization.CultureInfo.InvariantCulture);

    // Users tab
    [ObservableProperty] private string _userFilter = "all";
    public ObservableCollection<User> FilteredUsers { get; } = [];
    private List<User> _allUsers = [];

    // Phase 153 - Users as a table: search, status chips with counts, and a drawer for the selected person.
    [ObservableProperty] private string _userSearch = string.Empty;
    [ObservableProperty] private User? _selectedUser;
    [ObservableProperty] private bool _isUserDrawerOpen;

    public ObservableCollection<GalleryChip> UserChips { get; } = [];

    public bool SelectedUserIsPending => SelectedUser?.Status == "pending";
    public bool SelectedUserIsActive => SelectedUser?.Status == "active";
    public bool SelectedUserIsInactive => SelectedUser?.Status == "inactive";
    public bool SelectedUserIsSelf => SelectedUser is not null && SelectedUser.UserId == _principal.UserId;
    public string UserDrawerTitle => SelectedUser?.Email ?? SelectedUser?.UserId ?? string.Empty;
    public string UserDrawerSubtitle => SelectedUser is null ? string.Empty : $"{SelectedUser.Role} - {SelectedUser.Status}";

    partial void OnSelectedUserChanged(User? value)
    {
        OnPropertyChanged(nameof(SelectedUserIsPending));
        OnPropertyChanged(nameof(SelectedUserIsActive));
        OnPropertyChanged(nameof(SelectedUserIsInactive));
        OnPropertyChanged(nameof(SelectedUserIsSelf));
        OnPropertyChanged(nameof(UserDrawerTitle));
        OnPropertyChanged(nameof(UserDrawerSubtitle));
    }

    partial void OnUserSearchChanged(string value) => ApplyFilter();

    [RelayCommand]
    private void SelectUser(User user)
    {
        SelectedUser = user;
        IsUserDrawerOpen = user is not null;
    }

    [RelayCommand]
    private void CloseUserDrawer()
    {
        IsUserDrawerOpen = false;
        SelectedUser = null;
    }

    [RelayCommand]
    private void SelectUserChip(GalleryChip chip)
    {
        if (chip is not null) UserFilter = chip.Key;
    }

    // Registration tab
    [ObservableProperty] private bool _registrationOpen;
    [ObservableProperty] private bool _approvalRequired;

    // Password Reset tab
    [ObservableProperty] private User? _selectedResetUser;
    [ObservableProperty] private string _resetToken = string.Empty;
    public ObservableCollection<User> ActiveUsers { get; } = [];

    // Workspaces tab
    [ObservableProperty] private string _newWorkspaceName = string.Empty;
    [ObservableProperty] private Workspace? _selectedWorkspace;
    public ObservableCollection<Workspace> AdminWorkspaces { get; } = [];

    /// <summary>Phase 148: one row per person with a personal workspace.</summary>
    public ObservableCollection<PersonalWorkspaceRow> PersonalWorkspaceRows { get; } = [];

    [ObservableProperty]
    private string _personalWorkspacesTitle = "Personal workspaces";

    // ── Per-workspace configuration panel ────────────────────────────────────

    // Which workspace is currently being configured (null = panel hidden)
    [ObservableProperty] private Workspace? _configWorkspace;

    // General settings for the config workspace
    [ObservableProperty] private int _wsMaxTokens = 32000;
    [ObservableProperty] private bool _wsStreaming = true;
    [ObservableProperty] private bool _wsIntentRouting;
    [ObservableProperty] private string _wsWebSearchBackend = "Auto";

    // Member management
    [ObservableProperty] private string _newMemberEmail = string.Empty;
    [ObservableProperty] private string _newMemberRole = "Member"; // "Admin" or "Member"

    public ObservableCollection<ConfigWorkspaceMemberRow> ConfigWorkspaceMembers { get; } = [];
    public ObservableCollection<WorkspaceProviderToggleViewModel> ProviderToggles { get; } = [];
    public ObservableCollection<WorkspaceMcpToggleViewModel> McpToggles { get; } = [];

    public bool IsConfigPanelVisible => ConfigWorkspace is not null;

    partial void OnConfigWorkspaceChanged(Workspace? value)
    {
        OnPropertyChanged(nameof(IsConfigPanelVisible));
        OnPropertyChanged(nameof(ConfigDrawerSubtitle));
        OnPropertyChanged(nameof(IsConfigTeam));
    }

    // Phase 153: the workspace opens in a drawer with tabs; every change saves immediately.
    [ObservableProperty] private string _configTab = "general";
    [ObservableProperty] private bool _isCreateWorkspaceOpen;
    private bool _configLoading;

    public bool IsConfigGeneral => ConfigTab == "general";
    public bool IsConfigMembers => ConfigTab == "members";
    public bool IsConfigProviders => ConfigTab == "providers";
    public bool IsConfigMcp => ConfigTab == "mcp";
    public bool IsConfigTeam => ConfigWorkspace?.Type == WorkspaceType.Team;
    public string ConfigDrawerSubtitle => ConfigWorkspace is null ? string.Empty
        : $"{ConfigWorkspace.Type} workspace - changes save as you make them";

    partial void OnConfigTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsConfigGeneral));
        OnPropertyChanged(nameof(IsConfigMembers));
        OnPropertyChanged(nameof(IsConfigProviders));
        OnPropertyChanged(nameof(IsConfigMcp));
    }

    [RelayCommand]
    private void SelectConfigTab(string tab) => ConfigTab = tab;

    [RelayCommand]
    private void CloseConfig() => ConfigWorkspace = null;

    [RelayCommand]
    private void OpenCreateWorkspace()
    {
        Status = string.Empty;
        NewWorkspaceName = string.Empty;
        IsCreateWorkspaceOpen = true;
    }

    [RelayCommand]
    private void CloseCreateWorkspace() => IsCreateWorkspaceOpen = false;

    partial void OnWsMaxTokensChanged(int value) => AutoSaveGeneral();
    partial void OnWsStreamingChanged(bool value) => AutoSaveGeneral();
    partial void OnWsIntentRoutingChanged(bool value) => AutoSaveGeneral();
    partial void OnWsWebSearchBackendChanged(string value) => AutoSaveGeneral();

    private void AutoSaveGeneral()
    {
        if (_configLoading || ConfigWorkspace is null) return;
        _ = SaveWorkspaceGeneralAsync();
    }

    public IReadOnlyList<string> WebSearchBackends { get; } = ["Auto", "Brave", "Firecrawl", "Native", "Off"];
    public IReadOnlyList<string> MemberRoles { get; } = ["Member", "Admin"];

    public AdminViewModel(IIdentityService identity, IUserService users, IPrincipalAccessor principal,
        IWorkspaceService workspaces, ActiveContextViewModel activeContext,
        IWorkspaceSettingsStore wsSettings, IProviderProfileStore profileStore,
        IMcpServerStore mcpServerStore, IWebSignInService? webSignIns = null)
    {
        _webSignIns = webSignIns;
        _identity = identity;
        _users = users;
        _principal = principal;
        _workspaces = workspaces;
        _activeContext = activeContext;
        _wsSettings = wsSettings;
        _profileStore = profileStore;
        _mcpServerStore = mcpServerStore;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsLoading = true;
        Error = string.Empty;
        try
        {
            _allUsers = (await _users.ListAsync().ConfigureAwait(true)).ToList();
            ApplyFilter();
            if (SelectedUser is not null)
            {
                SelectedUser = _allUsers.FirstOrDefault(u => u.UserId == SelectedUser.UserId);
                if (SelectedUser is null) IsUserDrawerOpen = false;
            }
            ActiveUsers.Clear();
            foreach (var u in _allUsers.Where(u => u.Status == "active"))
                ActiveUsers.Add(u);
            RegistrationOpen = await _identity.IsRegistrationOpenAsync().ConfigureAwait(true);
            ApprovalRequired = await _identity.IsApprovalRequiredAsync().ConfigureAwait(true);
            await LoadWebSignInsAsync().ConfigureAwait(true);

            // Phase 148: team workspaces are listed; personal ones are a grid by person (their models
            // come from the default set), not a list of identical "Personal" rows.
            AdminWorkspaces.Clear();
            PersonalWorkspaceRows.Clear();
            var allWs = await _workspaces.ListAllAsync().ConfigureAwait(true);
            foreach (var ws in allWs.Where(w => w.Type != WorkspaceType.Personal).OrderBy(w => w.Name, StringComparer.OrdinalIgnoreCase))
                AdminWorkspaces.Add(ws);
            var owners = _allUsers.ToDictionary(u => u.UserId, StringComparer.Ordinal);
            foreach (var ws in allWs.Where(w => w.Type == WorkspaceType.Personal)
                         .Select(w => (w, u: owners.GetValueOrDefault(w.OwnerId)))
                         .OrderBy(x => x.u?.Email ?? x.w.OwnerId, StringComparer.OrdinalIgnoreCase))
                PersonalWorkspaceRows.Add(new PersonalWorkspaceRow(ws.w, ws.u?.Email ?? ws.w.OwnerId, ws.u?.Role ?? string.Empty,
                    ws.w.CreatedAt.LocalDateTime.ToString("d", System.Globalization.CultureInfo.CurrentCulture)));
            PersonalWorkspacesTitle = $"Personal workspaces — {PersonalWorkspaceRows.Count} {(PersonalWorkspaceRows.Count == 1 ? "person" : "people")}";
        }
        catch (Exception ex) { Error = $"Load failed: {ex.Message}"; }
        finally { IsLoading = false; }
    }

    partial void OnUserFilterChanged(string value) => ApplyFilter();

    // ── Phase 145: who is signed in on Web (same database), with Revoke ───────────
    private readonly IWebSignInService? _webSignIns;
    private WebSignInPolicy _webPolicy = WebSignInPolicy.Default;

    /// <summary>Every browser signed in to Sovrant Web, one row each.</summary>
    public ObservableCollection<WebSignInRow> WebSignIns { get; } = [];

    [ObservableProperty]
    private bool _hasWebSignIns;

    private async Task LoadWebSignInsAsync()
    {
        WebSignIns.Clear();
        LoadSignInSettings();
        if (_webSignIns is not null)
        {
            foreach (var s in await _webSignIns.ListAllActiveAsync(_webPolicy).ConfigureAwait(true))
                WebSignIns.Add(WebSignInRow.From(s, _webPolicy));
        }
        HasWebSignIns = WebSignIns.Count > 0;
    }

    [RelayCommand]
    private async Task RevokeWebSignInAsync(WebSignInRow row)
    {
        if (_webSignIns is null) return;
        await _webSignIns.RevokeAsync(row.SignInId, WebSignInRevokeReasons.Admin).ConfigureAwait(true);
        Status = $"Signed {row.UserId} out of {row.Browser}.";
        await LoadWebSignInsAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task SignOutWebEverywhereAsync(WebSignInRow row)
    {
        if (_webSignIns is null) return;
        var n = await _webSignIns.RevokeAllAsync(row.UserId, WebSignInRevokeReasons.Admin).ConfigureAwait(true);
        Status = $"Signed {row.UserId} out of {n} {(n == 1 ? "browser" : "browsers")}.";
        await LoadWebSignInsAsync().ConfigureAwait(true);
    }

    private void ApplyFilter()
    {
        FilteredUsers.Clear();
        var q = UserSearch.Trim();
        foreach (var u in _allUsers.Where(u =>
                     (UserFilter == "all" || u.Status == UserFilter)
                     && (q.Length == 0
                         || (u.Email ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase)
                         || u.UserId.Contains(q, StringComparison.OrdinalIgnoreCase))))
            FilteredUsers.Add(u);

        UserChips.Clear();
        UserChips.Add(new GalleryChip("all", "All", _allUsers.Count));
        UserChips.Add(new GalleryChip("active", "Active", _allUsers.Count(u => u.Status == "active")));
        UserChips.Add(new GalleryChip("pending", "Pending", _allUsers.Count(u => u.Status == "pending")));
        UserChips.Add(new GalleryChip("inactive", "Disabled", _allUsers.Count(u => u.Status == "inactive")));
        foreach (var c in UserChips) c.IsSelected = c.Key == UserFilter;
    }

    [RelayCommand]
    private async Task ApproveAsync(User user)
    {
        Status = string.Empty;
        var ok = await _identity.ApproveUserAsync(user.UserId).ConfigureAwait(true);
        Status = ok ? $"{user.Email ?? user.UserId} approved." : "Approval failed — user may no longer be pending.";
        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task DisableAsync(User user)
    {
        if (user.UserId == _principal.UserId) return;
        if (ConfirmDisableAsync is not null &&
            !await ConfirmDisableAsync("User", user.Email ?? user.UserId)) return;
        Status = string.Empty;
        await _users.DeactivateAsync(user.UserId).ConfigureAwait(true);
        Status = $"{user.Email ?? user.UserId} disabled.";
        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task HardDeleteAsync(User user)
    {
        if (user.UserId == _principal.UserId) return;
        if (ConfirmDeleteAsync is not null &&
            !await ConfirmDeleteAsync("User", user.Email ?? user.UserId)) return;
        Status = string.Empty;
        await _users.HardDeleteAsync(user.UserId).ConfigureAwait(true);
        Status = $"{user.Email ?? user.UserId} permanently deleted.";
        await LoadAsync().ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task ReactivateAsync(User user)
    {
        Status = string.Empty;
        await _users.ReactivateAsync(user.UserId).ConfigureAwait(true);
        Status = $"{user.Email ?? user.UserId} reactivated.";
        await LoadAsync().ConfigureAwait(true);
    }

    // ── Phase 145 A7: Web sign-in rules (Users → Registration & sign-in) ────────────
    public IReadOnlyList<SignInChoice> RememberDayChoices { get; } =
        [.. WebSignInSettings.RememberDayChoices.Select(d => new SignInChoice(d, WebSignInSettings.Describe(TimeSpan.FromDays(d))))];
    public IReadOnlyList<SignInChoice> IdleMinuteChoices { get; } =
        [.. WebSignInSettings.IdleMinuteChoices.Select(m => new SignInChoice(m, WebSignInSettings.Describe(TimeSpan.FromMinutes(m))))];
    public IReadOnlyList<SignInChoice> MaxHourChoices { get; } =
        [.. WebSignInSettings.MaxHourChoices.Select(h => new SignInChoice(h, WebSignInSettings.Describe(TimeSpan.FromHours(h))))];

    [ObservableProperty] private bool _rememberAllowed;

    // Phase 148: controls the server's environment sets while SOVRANT_ENV_OVERRIDE is on.
    public Sovrant.Runtime.Config.EnvLock RememberAllowedLock { get; } = Sovrant.Runtime.Config.EnvLock.ForSetting(Sovrant.Runtime.Workspaces.WorkspaceSettingsKeys.WebSignInRememberAllowed);
    public Sovrant.Runtime.Config.EnvLock RememberDaysLock { get; } = Sovrant.Runtime.Config.EnvLock.ForSetting(Sovrant.Runtime.Workspaces.WorkspaceSettingsKeys.WebSignInRememberDays);
    public Sovrant.Runtime.Config.EnvLock IdleMinutesLock { get; } = Sovrant.Runtime.Config.EnvLock.ForSetting(Sovrant.Runtime.Workspaces.WorkspaceSettingsKeys.WebSignInIdleMinutes);
    public Sovrant.Runtime.Config.EnvLock MaxHoursLock { get; } = Sovrant.Runtime.Config.EnvLock.ForSetting(Sovrant.Runtime.Workspaces.WorkspaceSettingsKeys.WebSignInMaxHours);
    public Sovrant.Runtime.Config.EnvLock RunMinutesLock { get; } = Sovrant.Runtime.Config.EnvLock.ForSetting(Sovrant.Runtime.Workspaces.WorkspaceSettingsKeys.RunMaxMinutes);
    [ObservableProperty] private SignInChoice? _selectedRememberDays;
    [ObservableProperty] private SignInChoice? _selectedIdleMinutes;
    [ObservableProperty] private SignInChoice? _selectedMaxHours;
    [ObservableProperty] private SignInChoice? _selectedRunMinutes;
    public IReadOnlyList<SignInChoice> RunMinuteChoices { get; } =
        [.. Sovrant.Runtime.Conversation.RunLimits.MinuteChoices.Select(m => new SignInChoice(m, WebSignInSettings.Describe(TimeSpan.FromMinutes(m))))];
    private bool _loadingSignInSettings;

    private void LoadSignInSettings()
    {
        var s = WebSignInSettings.Load(_wsSettings);
        _webPolicy = s.ToPolicy();
        _loadingSignInSettings = true;
        RememberAllowed = s.RememberAllowed;
        SelectedRememberDays = Pick(RememberDayChoices, s.RememberDays);
        SelectedIdleMinutes = Pick(IdleMinuteChoices, s.IdleMinutes);
        SelectedMaxHours = Pick(MaxHourChoices, s.MaxHours);
        SelectedRunMinutes = Pick(RunMinuteChoices, (int)Sovrant.Runtime.Conversation.RunLimits.Load(_wsSettings).TotalMinutes);
        _loadingSignInSettings = false;
    }

    // A value set by an env variable that isn't a standard choice shows as the nearest one until changed.
    private static SignInChoice Pick(IReadOnlyList<SignInChoice> choices, int value) =>
        choices.FirstOrDefault(c => c.Value == value) ?? choices.MinBy(c => Math.Abs(c.Value - value))!;

    partial void OnRememberAllowedChanged(bool value) => SaveSignInSettings();
    partial void OnSelectedRememberDaysChanged(SignInChoice? value) => SaveSignInSettings();
    partial void OnSelectedIdleMinutesChanged(SignInChoice? value) => SaveSignInSettings();
    partial void OnSelectedMaxHoursChanged(SignInChoice? value) => SaveSignInSettings();

    partial void OnSelectedRunMinutesChanged(SignInChoice? value)
    {
        if (_loadingSignInSettings || value is null) return;
        _ = SaveRunLimitAsync(value.Value);
    }

    private async Task SaveRunLimitAsync(int minutes)
    {
        try
        {
            await Sovrant.Runtime.Conversation.RunLimits.SaveAsync(_wsSettings, minutes).ConfigureAwait(true);
            Status = "Run time limit saved. It applies to runs that start from now on.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
        {
            Error = $"Couldn't save the run time limit: {ex.Message}";
        }
    }

    private async void SaveSignInSettings()
    {
        if (_loadingSignInSettings || SelectedRememberDays is null || SelectedIdleMinutes is null || SelectedMaxHours is null) return;
        try
        {
            var s = new WebSignInSettings(RememberAllowed, SelectedRememberDays.Value, SelectedIdleMinutes.Value, SelectedMaxHours.Value);
            await s.SaveAsync(_wsSettings).ConfigureAwait(true);
            _webPolicy = s.ToPolicy();
            Status = "Sign-in settings saved. Web applies them within about a minute.";
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Data.Common.DbException)
        {
            Error = $"Couldn't save sign-in settings: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ToggleRegistrationAsync()
    {
        await _identity.SetRegistrationOpenAsync(RegistrationOpen).ConfigureAwait(true);
        Status = RegistrationOpen ? "Registration opened." : "Registration closed.";
    }

    [RelayCommand]
    private async Task ToggleApprovalAsync()
    {
        await _identity.SetApprovalRequiredAsync(ApprovalRequired).ConfigureAwait(true);
        Status = ApprovalRequired ? "Approval requirement enabled." : "Approval requirement disabled.";
    }

    [RelayCommand]
    private async Task GenerateResetTokenAsync()
    {
        if (SelectedResetUser is null) return;
        ResetToken = string.Empty;
        Status = string.Empty;
        try
        {
            ResetToken = await _identity.GenerateResetTokenAsync(SelectedResetUser.UserId).ConfigureAwait(true);
        }
        catch (Exception ex) { Error = $"Failed: {ex.Message}"; }
    }

    [RelayCommand]
    private async Task CreateWorkspaceAsync()
    {
        var name = NewWorkspaceName.Trim();
        if (string.IsNullOrEmpty(name)) return;
        Status = string.Empty;
        try
        {
#pragma warning disable CA1308
            var slug = name.ToLowerInvariant().Replace(' ', '-');
#pragma warning restore CA1308
            await _workspaces.CreateTeamWorkspaceAsync(name, slug, _principal.UserId!).ConfigureAwait(true);
            NewWorkspaceName = string.Empty;
            IsCreateWorkspaceOpen = false;
            Status = $"Workspace '{name}' created.";
            await LoadAsync().ConfigureAwait(true);
            await _activeContext.RefreshCommand.ExecuteAsync(null).ConfigureAwait(true);
        }
        catch (Exception ex) { Error = $"Failed: {ex.Message}"; }
    }

    [RelayCommand]
    private async Task DeleteWorkspaceAsync(Workspace ws)
    {
        if (ws.Type == WorkspaceType.Personal) return;
        Status = string.Empty;
        try
        {
            await _workspaces.DeleteAsync(ws.WorkspaceId).ConfigureAwait(true);
            Status = $"'{ws.Name}' deleted.";
            if (SelectedWorkspace?.WorkspaceId == ws.WorkspaceId)
                SelectedWorkspace = null;
            await LoadAsync().ConfigureAwait(true);
            await _activeContext.RefreshCommand.ExecuteAsync(null).ConfigureAwait(true);
        }
        catch (Exception ex) { Error = $"Failed: {ex.Message}"; }
    }

    // ── Per-workspace configuration commands ──────────────────────────────────

    [RelayCommand]
    private async Task ConfigureWorkspaceAsync(Workspace ws)
    {
        if (ConfigWorkspace?.WorkspaceId == ws.WorkspaceId)
        {
            // Toggle off — hide panel
            ConfigWorkspace = null;
            return;
        }
        ConfigWorkspace = ws;
        ConfigTab = "general";
        Status = string.Empty;
        _configLoading = true;
        try
        {

        // Load general settings
        var maxRaw = await _wsSettings.GetAsync(ws.WorkspaceId, WorkspaceSettingsKeys.GeneralMaxTokens);
        WsMaxTokens = int.TryParse(maxRaw, System.Globalization.NumberStyles.Integer,
            System.Globalization.CultureInfo.InvariantCulture, out var t) ? t : 32000;
        var streamRaw = await _wsSettings.GetAsync(ws.WorkspaceId, WorkspaceSettingsKeys.GeneralStreaming);
        WsStreaming = !string.Equals(streamRaw, "false", StringComparison.OrdinalIgnoreCase);
        var intentRaw = await _wsSettings.GetAsync(ws.WorkspaceId, WorkspaceSettingsKeys.GeneralIntentRouting);
        WsIntentRouting = string.Equals(intentRaw, "true", StringComparison.OrdinalIgnoreCase);
        var wsRaw = await _wsSettings.GetAsync(ws.WorkspaceId, WorkspaceSettingsKeys.GeneralWebSearchBackend);
        WsWebSearchBackend = string.IsNullOrEmpty(wsRaw) ? "Auto" : wsRaw;

        // Load members
        await LoadConfigMembersAsync(ws.WorkspaceId);

        // Load provider toggles
        await LoadProviderTogglesAsync(ws.WorkspaceId);

        // Load MCP toggles
        await LoadMcpTogglesAsync(ws.WorkspaceId);
        }
        finally { _configLoading = false; }
    }

    [RelayCommand]
    private async Task SaveWorkspaceGeneralAsync()
    {
        if (ConfigWorkspace is null) return;
        var wsId = ConfigWorkspace.WorkspaceId;
        await _wsSettings.SetAsync(wsId, WorkspaceSettingsKeys.GeneralMaxTokens,
            WsMaxTokens.ToString(System.Globalization.CultureInfo.InvariantCulture));
        await _wsSettings.SetAsync(wsId, WorkspaceSettingsKeys.GeneralStreaming,
            WsStreaming ? "true" : "false");
        await _wsSettings.SetAsync(wsId, WorkspaceSettingsKeys.GeneralIntentRouting,
            WsIntentRouting ? "true" : "false");
        await _wsSettings.SetAsync(wsId, WorkspaceSettingsKeys.GeneralWebSearchBackend,
            WsWebSearchBackend);
        Status = "General settings saved.";
    }

    [RelayCommand]
    private async Task AddWorkspaceMemberAsync()
    {
        if (ConfigWorkspace is null || string.IsNullOrWhiteSpace(NewMemberEmail)) return;
        var allUsers = await _users.ListAsync();
        var user = allUsers.FirstOrDefault(u =>
            string.Equals(u.Email, NewMemberEmail.Trim(), StringComparison.OrdinalIgnoreCase)
            || string.Equals(u.UserId, NewMemberEmail.Trim(), StringComparison.OrdinalIgnoreCase));
        if (user is null) { Status = $"User '{NewMemberEmail}' not found."; return; }
        var role = string.Equals(NewMemberRole, "Admin", StringComparison.OrdinalIgnoreCase)
            ? WorkspaceRole.Admin : WorkspaceRole.Member;
        await _workspaces.AddMemberAsync(ConfigWorkspace.WorkspaceId, user.UserId, role);
        NewMemberEmail = string.Empty;
        await LoadConfigMembersAsync(ConfigWorkspace.WorkspaceId);
        Status = $"{user.Email ?? user.UserId} added as {role}.";
    }

    [RelayCommand]
    private async Task RemoveWorkspaceMemberAsync(ConfigWorkspaceMemberRow member)
    {
        if (ConfigWorkspace is null) return;
        await _workspaces.RemoveMemberAsync(ConfigWorkspace.WorkspaceId, member.UserId);
        await LoadConfigMembersAsync(ConfigWorkspace.WorkspaceId);
        Status = $"{member.DisplayName} removed.";
    }

    [RelayCommand]
    private async Task SaveWorkspaceProvidersAsync()
    {
        if (ConfigWorkspace is null) return;
        var enabled = string.Join(',', ProviderToggles.Where(t => t.IsEnabled).Select(t => t.ProfileId));
        await _wsSettings.SetAsync(ConfigWorkspace.WorkspaceId, WorkspaceSettingsKeys.EnabledProviderProfileIds, enabled);
        Status = "Provider availability saved.";
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task LoadConfigMembersAsync(string workspaceId)
    {
        var members = await _workspaces.ListMembersAsync(workspaceId);
        ConfigWorkspaceMembers.Clear();
        foreach (var m in members)
        {
            var user = await _users.GetAsync(m.UserId);
            ConfigWorkspaceMembers.Add(new ConfigWorkspaceMemberRow(
                UserId: m.UserId,
                DisplayName: user?.Email ?? m.UserId,
                Email: user?.Email ?? string.Empty,
                Role: m.Role));
        }
    }

    private async Task LoadProviderTogglesAsync(string workspaceId)
    {
        var allProfiles = await _profileStore.ListAsync(_principal.UserId!);
        var enabledRaw = await _wsSettings.GetAsync(workspaceId, WorkspaceSettingsKeys.EnabledProviderProfileIds);
        var enabledIds = string.IsNullOrEmpty(enabledRaw)
            ? []
            : new HashSet<string>(enabledRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        ProviderToggles.Clear();
        foreach (var p in allProfiles)
            ProviderToggles.Add(new WorkspaceProviderToggleViewModel
            {
                ProfileId = p.ProfileId,
                Name = p.Name,
                ProviderKind = p.ProviderKind,
                IsEnabled = enabledIds.Contains(p.ProfileId),
            });
        foreach (var t in ProviderToggles) t.Toggled = () => _ = SaveWorkspaceProvidersAsync();
    }

    private async Task LoadMcpTogglesAsync(string workspaceId)
    {
        var allEntries = await _mcpServerStore.GetAllEntriesAsync();
        var enabledRaw = await _wsSettings.GetAsync(workspaceId, WorkspaceSettingsKeys.EnabledMcpServerIds);
        var enabledIds = string.IsNullOrEmpty(enabledRaw)
            ? []
            : new HashSet<string>(enabledRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        McpToggles.Clear();
        foreach (var e in allEntries.OrderBy(x => x.Name, StringComparer.Ordinal))
            McpToggles.Add(new WorkspaceMcpToggleViewModel { ServerId = e.Id, Name = e.Name, IsEnabled = enabledIds.Contains(e.Id) });
        foreach (var t in McpToggles) t.Toggled = () => _ = SaveWorkspaceMcpsAsync();
    }

    [RelayCommand]
    private async Task SaveWorkspaceMcpsAsync()
    {
        if (ConfigWorkspace is null) return;
        var enabled = string.Join(',', McpToggles.Where(t => t.IsEnabled).Select(t => t.ServerId));
        await _wsSettings.SetAsync(ConfigWorkspace.WorkspaceId, WorkspaceSettingsKeys.EnabledMcpServerIds, enabled);
        Status = "MCP server availability saved.";
        if (ConfigWorkspace.WorkspaceId == _activeContext.ActiveWorkspaceId)
            await _activeContext.RefreshMcpServersAsync();
    }
}

[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "BaseUrl persisted as TEXT in SQLite.")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "BaseUrl persisted as TEXT in SQLite.")]
public sealed record WorkspaceProviderProfile(string ProfileId, string Name, string ProviderKind, string BaseUrl, string CredentialId);

public sealed record ConfigWorkspaceMemberRow(string UserId, string DisplayName, string Email, WorkspaceRole Role);

/// <summary>Phase 148 — one person's personal workspace, for Admin → Workspaces.</summary>
public sealed record PersonalWorkspaceRow(Workspace Workspace, string Email, string Role, string Created);

/// <summary>Phase 145 A7 — one choice in a sign-in limit picker.</summary>
public sealed record SignInChoice(int Value, string Label)
{
    public override string ToString() => Label;
}

/// <summary>Phase 145 — one browser signed in to Sovrant Web, for Desktop's Admin → Users.</summary>
public sealed record WebSignInRow(string SignInId, string UserId, string Browser, string Meta, string LastActive, string Expires)
{
    public static WebSignInRow From(WebSignIn s, WebSignInPolicy policy)
    {
        var ago = DateTimeOffset.UtcNow - s.LastActiveAt;
        var lastActive = ago.TotalMinutes < 1 ? "Just now" : ago.TotalMinutes < 60 ? $"{(int)ago.TotalMinutes} min ago"
            : ago.TotalHours < 24 ? $"{(int)ago.TotalHours} h ago" : s.LastActiveAt.LocalDateTime.ToString("d MMM", System.Globalization.CultureInfo.CurrentCulture);
        var expires = policy.KeepsSignedIn(s) ? policy.ExpiryOf(s).LocalDateTime.ToString("d MMM", System.Globalization.CultureInfo.CurrentCulture)
            : $"{WebSignInSettings.Describe(policy.IdleTimeout)} idle";
        var meta = $"{s.IpAddress ?? "unknown IP"} · signed in {s.CreatedAt.LocalDateTime.ToString("g", System.Globalization.CultureInfo.CurrentCulture)}"
            + (policy.KeepsSignedIn(s) ? $" · kept {WebSignInSettings.Describe(policy.RememberLifetime)}" : string.Empty);
        return new WebSignInRow(s.SignInId, s.UserId, WebSignInText.DescribeBrowser(s.UserAgent), meta, lastActive, expires);
    }
}
