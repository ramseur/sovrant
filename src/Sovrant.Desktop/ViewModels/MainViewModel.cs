using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Sovrant.Commands;
using Sovrant.Runtime.Auth;

namespace Sovrant.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;

    [ObservableProperty]
    private SidebarViewModel _sidebar;

    [ObservableProperty]
    private CommandPaletteViewModel _commandPalette;

    /// <summary>Phase 69 — currently selected rail group: chat, knowledge, agents, workspace, connect, governance. Command Center is reached via the Agents panel.</summary>
    [ObservableProperty]
    private string _selectedGroup = "dashboard";

    /// <summary>Phase 149 - the sidebar's Chat | Agents toggle: "chat" lists conversations, "agents" lists the agent pages.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsChatMode), nameof(IsAgentsMode))]
    private string _navMode = "chat";

    public bool IsChatMode => NavMode == "chat";
    public bool IsAgentsMode => NavMode == "agents";

    [RelayCommand]
    private void SetNavMode(string mode) => NavMode = mode == "agents" ? "agents" : "chat";

    public bool IsChatGroup => SelectedGroup == "chat";
    public bool IsKnowledgeGroup => SelectedGroup == "knowledge";
    public bool IsAgentsGroup => SelectedGroup == "agents";
    public bool IsWorkspaceGroup => SelectedGroup == "workspace";
    public bool IsConnectGroup => SelectedGroup == "connect";
    public bool IsDashboardGroup => SelectedGroup == "dashboard";
    public bool IsGovernanceGroup => SelectedGroup == "governance";
    public bool IsAdminGroup => SelectedGroup == "admin";
    public bool IsSettingsGroup => SelectedGroup == "settings";

    partial void OnSelectedGroupChanged(string value)
    {
        OnPropertyChanged(nameof(IsChatGroup));
        OnPropertyChanged(nameof(IsKnowledgeGroup));
        OnPropertyChanged(nameof(IsAgentsGroup));
        OnPropertyChanged(nameof(IsWorkspaceGroup));
        OnPropertyChanged(nameof(IsConnectGroup));
        OnPropertyChanged(nameof(IsDashboardGroup));
        OnPropertyChanged(nameof(IsGovernanceGroup));
        OnPropertyChanged(nameof(IsAdminGroup));
        OnPropertyChanged(nameof(IsSettingsGroup));

        // Phase 149 - landing in Chat or Agents puts the toggle on that side.
        if (value == "chat") NavMode = "chat";
        else if (value == "agents") NavMode = "agents";

        // Phase 133 — pick up folder/conversation changes made on Web (same database).
        if (value == "chat")
            _ = Sidebar.RefreshFromOtherSurfacesAsync();
    }

    private readonly IServiceProvider _services;
    private readonly IPrincipalAccessor _principal;
    private readonly ActiveSessionsViewModel _activeSessions;
    // Parked ChatViewModels whose turns are still running in background.
    private readonly Dictionary<string, ChatViewModel> _backgroundChats = [];
    private AgentsViewModel? _agentsViewModel;
    private DocumentsViewModel? _documentsViewModel;

    public bool IsAdmin => _principal.IsAdmin;

    /// <summary>Under the name in the sidebar footer: the account's role (not the workspace role, which is "owner" for everyone's personal workspace).</summary>
    public string AccountRoleLabel => _principal.IsAdmin ? "Admin" : "Member";

    [ObservableProperty]
    private bool _isNavCollapsed;

    public bool IsNavExpanded => !IsNavCollapsed;
    public double NavWidth => IsNavCollapsed ? 76 : 300;

    partial void OnIsNavCollapsedChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNavExpanded));
        OnPropertyChanged(nameof(NavWidth));
    }

    [RelayCommand]
    private void ToggleNav() => IsNavCollapsed = !IsNavCollapsed;

    public MainViewModel(SidebarViewModel sidebar, CommandPaletteViewModel commandPalette, IServiceProvider services, IPrincipalAccessor principal, ActiveSessionsViewModel activeSessions)
    {
        ArgumentNullException.ThrowIfNull(sidebar);
        _sidebar = sidebar;
        _commandPalette = commandPalette;
        _services = services;
        _principal = principal;
        _activeSessions = activeSessions;
        var cockpit = services.GetRequiredService<CommandCenterViewModel>();
        cockpit.RowSelected += OnCockpitRowSelected;

        var dashboard = services.GetRequiredService<UserDashboardViewModel>();
        _currentPage = dashboard;
        dashboard.RowSelected += OnDashboardRowSelected;

        sidebar.CanManageProviders = principal.IsAdmin;
        sidebar.NavigationRequested += OnNavigationRequested;
        commandPalette.TargetProvider = sidebar.PaletteTargets;
        commandPalette.TargetChosen += OnPaletteTargetChosen;
        sidebar.SessionResumeRequested += OnSessionResumeRequested;
        commandPalette.CommandExecuted += OnCommandExecuted;

        AppNav = new AppNavViewModel(this);

        // Phase 141 — links in Home's guide open their page (and move the rail highlight).
        dashboard.Guide.NavigateRequested += NavigateFromLink;
    }

    /// <summary>Phase 135 — collapsible nav groups (expanded rail) and flyouts (collapsed rail).</summary>
    public AppNavViewModel AppNav { get; }

    /// <summary>
    /// Bridge from the cockpit grid into the matching detail view. Sessions
    /// resume in chat; team runs open Orchestration; agent runs render inline
    /// inside the cockpit (no page swap) so /activity doesn't need to exist.
    /// Workflows/claws stay on the cockpit until a dedicated detail view exists.
    /// </summary>
    private async void OnCockpitRowSelected(object? sender, CommandCenterRowSelectedEventArgs e)
    {
        switch (e.Kind)
        {
            case "session":
                if (string.IsNullOrEmpty(e.DetailRoute)) return; // masked — private, not owned by viewer
                // Same path as the sidebar, so a conversation still running in the background is
                // picked up where it is instead of reloaded without its reply.
                OnSessionResumeRequested(this, e.Id);
                break;
            case "agent-run":
                if (string.IsNullOrEmpty(e.DetailRoute)) return; // masked — private, not owned by viewer
                if (CurrentPage is CommandCenterViewModel cockpit)
                {
                    await cockpit.OpenRunAsync(e.Id);
                }
                break;
            case "team-run":
                CurrentPage = _services.GetRequiredService<OrchestrationViewModel>();
                break;
            // workflow/claw — no dedicated detail view yet; keep cockpit visible.
            default:
                break;
        }
    }

    private async void OnDashboardRowSelected(object? sender, CommandCenterRowSelectedEventArgs e)
    {
        switch (e.Kind)
        {
            case "session":
                SelectedGroup = "chat";
                OnSelectedGroupChanged("chat");
                OnSessionResumeRequested(this, e.Id); // re-attaches a conversation still running in the background
                break;
            case "agent-run":
                var cockpit = _services.GetRequiredService<CommandCenterViewModel>();
                CurrentPage = cockpit;
                SelectedGroup = "dashboard"; // stay on dashboard group visually but show cockpit content
                await cockpit.OpenRunAsync(e.Id);
                break;
            case "team-run":
                CurrentPage = _services.GetRequiredService<OrchestrationViewModel>();
                break;
            // workflow/claw — no dedicated detail view yet
            default:
                break;
        }
    }

    [RelayCommand]
    private void SelectGroup(string group)
    {
        SelectedGroup = group;
        // Clicking a top-level icon should land on the first sub-nav item so the
        // main area is never blank. Chat starts a fresh session; admin guards on role.
        ParkCurrentChatIfRunning();
        switch (group)
        {
            case "chat":
                CurrentPage = CreateChatViewModel();
                Sidebar.SelectedNavItem = "Chat";
                break;
            case "knowledge":
                Sidebar.SelectedNavItem = "Artifacts";
                OnNavigationRequested(this, "Artifacts");
                break;
            case "agents":
                Sidebar.SelectedNavItem = "Agents";
                OnNavigationRequested(this, "Agents");
                break;
            case "workspace":
                Sidebar.SelectedNavItem = "Projects";
                OnNavigationRequested(this, "Projects");
                break;
            case "dashboard":
                CurrentPage = OpenHome();
                break;
            case "settings":
                Sidebar.SelectedNavItem = "Settings";
                OnNavigationRequested(this, "Settings");
                break;
            case "admin" when _principal.IsAdmin:
                Sidebar.SelectedNavItem = "CommandCenter";
                CurrentPage = ResetCockpitToGrid();
                break;
        }
    }

    [RelayCommand]
    private static Task LogoutAsync() => App.LogoutAsync();

    /// <summary>
    /// Called by App after a new user logs in to flush all stale per-user state.
    /// Resets the nav group, content page, and re-notifies IsAdmin so Avalonia
    /// re-evaluates the admin icon visibility binding.
    /// </summary>
    internal void ResetForUser()
    {
        Sidebar.CanManageProviders = _principal.IsAdmin;
        GoHome();
        OnPropertyChanged(nameof(IsAdmin));
    }

    /// <summary>
    /// Phase 141 — every launch and sign-in starts on Home, with the rail showing Home (it used to
    /// land on Agents after a sign-in, and the rail started out highlighting Chat).
    /// </summary>
    public void GoHome()
    {
        SelectedGroup = "dashboard";
        Sidebar.SelectedNavItem = "Dashboard";
        OnNavigationRequested(this, "Dashboard");
    }

    private void OnCommandExecuted(object? sender, SlashCommandResult result)
    {
        if (CurrentPage is not ChatViewModel chat) return;

        if (result.ShouldClearHistory)
        {
            chat.ClearChatCommand.Execute(null);
            return;
        }

        if (result.InjectAsUserMessage is { } inject)
        {
            chat.InputText = inject;
            if (chat.SendCommand.CanExecute(null))
                chat.SendCommand.Execute(null);
            return;
        }

        if (result.Output is { } output)
        {
            // Show command output as a system message in chat.
            chat.Messages.Add(new MessageViewModel { Role = "assistant", Text = output });
            chat.HasMessages = true;
        }
    }

    private void ParkCurrentChatIfRunning()
    {
        if (CurrentPage is ChatViewModel current
            && current.IsSending
            && _activeSessions.HasSession(current.SessionId))
        {
            _backgroundChats[current.SessionId] = current;
        }
    }

    /// <summary>Admin-only pages (the Admin nav group). Mirrors Web, where each page redirects non-admins.</summary>
    private static readonly HashSet<string> AdminOnlyPages = new(StringComparer.Ordinal)
    {
        "CommandCenter", "Admin", "AdminWorkspaces", "AdminProviders", "Governance", "TrustBoundary",
        "Diagnostics", "Integrations", "AdminPlatformIntegrations", "AdminSystemIntegrations",
    };

    /// <summary>
    /// Phase 140 — navigation from an in-page link (Home's guide, chat welcome cards): moves the rail's
    /// highlight to the page, then opens it. Admin pages are refused for non-admins here too.
    /// </summary>
    private void NavigateFromLink(string page)
    {
        if (IsAdminOnlyPage(page) && !_principal.IsAdmin) return;
        // Highlight the page's group (setting SelectedGroup only updates the rail; it doesn't navigate).
        if (AppNavViewModel.GroupForPage(page) is { } group)
            SelectedGroup = group;
        Sidebar.SelectedNavItem = page;
        OnNavigationRequested(this, page);
    }

    /// <summary>Phase 142 — Home always opens on its Overview tab.</summary>
    private UserDashboardViewModel OpenHome()
    {
        var home = _services.GetRequiredService<UserDashboardViewModel>();
        home.IsOverview = true;
        return home;
    }

    /// <summary>True for pages only admins may open (also used by tests).</summary>
    public static bool IsAdminOnlyPage(string pageName) =>
        AdminOnlyPages.Contains(pageName) || pageName.StartsWith("Settings:Providers", StringComparison.Ordinal);

    private void OnNavigationRequested(object? sender, string pageName)
    {
        // Phase 140: hiding the Admin group isn't enough. Any link (Home's guide, command
        // palette, events) that names an admin page must not open it for a non-admin.
        if (IsAdminOnlyPage(pageName) && !_principal.IsAdmin)
            return;
        ParkCurrentChatIfRunning();
        // Phase 140 — opening any Knowledge page ticks "Explore Knowledge" on the member checklist.
        if (pageName is "Skills" or "Guidelines" or "Memory" or "Documents" or "Tools" && _principal.UserId is { Length: > 0 } uid)
            _ = _services.GetService<Sovrant.Runtime.Onboarding.OnboardingService>()?.MarkKnowledgeVisitedAsync(uid);
        CurrentPage = pageName switch
        {
            "Chat" => CreateChatViewModel(),
            "Dashboard" => OpenHome(),
            "Settings" => _services.GetRequiredService<SettingsViewModel>(),
            var s when s.StartsWith("Settings:", StringComparison.Ordinal) => ResolveSettings(s),
            "Diagnostics" => _services.GetRequiredService<DiagnosticsViewModel>(),
            "Integrations" => _services.GetRequiredService<IntegrationsViewModel>(),
            "Artifacts" => _services.GetRequiredService<ArtifactsViewModel>(),
            "Documents" => GetOrCreateDocumentsViewModel(),

            "Tools" => _services.GetRequiredService<ToolsViewModel>(),
            "Skills" => _services.GetRequiredService<SkillsViewModel>(),
            "Guidelines" => _services.GetRequiredService<GuidelinesViewModel>(),
            "Memory" => _services.GetRequiredService<MemoryViewModel>(),
            "Governance" => _services.GetRequiredService<GovernanceViewModel>(),
            "TrustBoundary" => _services.GetRequiredService<TrustBoundaryViewModel>(),
            "Projects" => _services.GetRequiredService<ProjectsViewModel>(),
            var s when s.StartsWith("Project:", StringComparison.Ordinal) => CreateProjectPage(s["Project:".Length..]),
            "Workspaces" => _services.GetRequiredService<WorkspacesViewModel>(),
            "Agents" => GetOrCreateAgentsViewModel(),
            "Automations" => _services.GetRequiredService<AutomationsViewModel>(),
            "Orchestration" => _services.GetRequiredService<OrchestrationViewModel>(),
            "Workflows" => CreateWorkflowsViewModel(),
            "CommandCenter" => ResetCockpitToGrid(),
            "Admin" => ResolveAdmin("users"),
            "AdminWorkspaces" => ResolveAdmin("workspaces"),
            "AdminPlatformIntegrations" => _services.GetRequiredService<IntegrationsViewModel>(),
            "AdminSystemIntegrations" => _services.GetRequiredService<SystemIntegrationsViewModel>(),
            "AdminProviders" => ResolveSettings("Settings:Providers"),
            _ => CurrentPage,
        };
    }

    /// <summary>Phase 149 - a project's own page. A fresh view model per visit so it always shows current data.</summary>
    private ProjectPageViewModel CreateProjectPage(string projectId)
    {
        var page = ActivatorUtilities.CreateInstance<ProjectPageViewModel>(_services, projectId);
        page.OpenConversationRequested += id => { SelectedGroup = "chat"; OnSessionResumeRequested(this, id); };
        page.NewConversationRequested += () =>
        {
            // The project is already the current scope, so a new chat is filed in it.
            SelectGroup("chat");
        };
        page.Deleted += () =>
        {
            Sidebar.ActiveContext.SetScope(Sovrant.Runtime.Session.SidebarScope.All);
            _ = Sidebar.RefreshSessionsCommand.ExecuteAsync(null);
            Sidebar.NavigateCommand.Execute("Projects");
        };
        page.Changed += () => _ = Sidebar.RefreshSessionsCommand.ExecuteAsync(null);
        return page;
    }

    private SettingsViewModel ResolveSettings(string route)
    {
        var vm = _services.GetRequiredService<SettingsViewModel>();
        var parts = route.Split(':');
        // "Settings:Providers" or "Settings:Providers:OpenAI"
        if (parts.Length >= 2 && string.Equals(parts[1], "Providers", StringComparison.OrdinalIgnoreCase))
        {
            vm.SelectedTab = 1;
            if (parts.Length >= 3 && !string.IsNullOrWhiteSpace(parts[2]))
                vm.SelectProvider(parts[2]);
        }
        return vm;
    }

    private AdminViewModel ResolveAdmin(string section)
    {
        var vm = _services.GetRequiredService<AdminViewModel>();
        vm.Section = section;
        return vm;
    }

    /// <summary>
    /// Workflows is registered transient, so unlike the singleton widgets
    /// wired up once in the constructor, its OpenSessionRequested event has
    /// to be subscribed fresh on every navigation to the page.
    /// </summary>
    private WorkflowsViewModel CreateWorkflowsViewModel()
    {
        var vm = _services.GetRequiredService<WorkflowsViewModel>();
        vm.OpenSessionRequested += OnSessionResumeRequested;
        return vm;
    }

    private async void OnSessionResumeRequested(object? sender, string sessionId)
    {
        // If the user navigated away while a turn was running, re-attach the parked VM.
        if (_backgroundChats.TryGetValue(sessionId, out var parked))
        {
            _backgroundChats.Remove(sessionId);
            CurrentPage = parked;
            await parked.ReAttachToBackground();
            return;
        }

        var chat = CreateChatViewModel();
        CurrentPage = chat;
        await chat.LoadSessionAsync(sessionId);
    }

    /// <summary>
    /// Returns the singleton cockpit, resetting it out of focused-run mode so
    /// nav-rail re-entry always lands on the grid instead of a stale detail.
    /// </summary>
    private CommandCenterViewModel ResetCockpitToGrid()
    {
        var cockpit = _services.GetRequiredService<CommandCenterViewModel>();
        if (cockpit.BackToGridCommand.CanExecute(null))
            cockpit.BackToGridCommand.Execute(null);
        return cockpit;
    }

    private ChatViewModel CreateChatViewModel()
    {
        var chat = _services.GetRequiredService<ChatViewModel>();
        chat.TurnCompleted += () => _ = Sidebar.RefreshSessionsCommand.ExecuteAsync(null);
        // Phase 140 — the chat welcome's capability strip (role-aware) links into each area.
        chat.SetAdmin(_principal.IsAdmin);
        chat.AreaRequested += page =>
        {
            NavigateFromLink(page);
        };
        // Phase 133 — keep the sidebar's open-conversation highlight and the chat header in sync.
        chat.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ChatViewModel.SessionId) && ReferenceEquals(CurrentPage, chat))
                Sidebar.CurrentSessionId = chat.SessionId;
        };
        return chat;
    }

    partial void OnCurrentPageChanged(ViewModelBase value)
    {
        if (value is ChatViewModel chat)
            Sidebar.CurrentSessionId = chat.SessionId;
    }

    private AgentsViewModel GetOrCreateAgentsViewModel()
    {
        if (_agentsViewModel is not null) return _agentsViewModel;
        _agentsViewModel = ActivatorUtilities.CreateInstance<AgentsViewModel>(
            _services,
            (Action<string, string?>)LaunchAgentChat);
        return _agentsViewModel;
    }

    private DocumentsViewModel GetOrCreateDocumentsViewModel()
    {
        if (_documentsViewModel is not null) return _documentsViewModel;
        _documentsViewModel = ActivatorUtilities.CreateInstance<DocumentsViewModel>(
            _services,
            (Action<string>)LaunchDocumentChat);
        return _documentsViewModel;
    }

    private void LaunchAgentChat(string agentName, string? systemPrompt)
    {
        ParkCurrentChatIfRunning();
        var chat = CreateChatViewModel();
        chat.SetAgentScope(agentName, systemPrompt);
        CurrentPage = chat;
        SelectedGroup = "chat";
        OnSelectedGroupChanged("chat");
        Sidebar.SelectedNavItem = "Chat";
    }

    private void LaunchDocumentChat(string seedText)
    {
        ParkCurrentChatIfRunning();
        var chat = CreateChatViewModel();
        chat.SeedInput(seedText);
        CurrentPage = chat;
        SelectedGroup = "chat";
        OnSelectedGroupChanged("chat");
        Sidebar.SelectedNavItem = "Chat";
    }

    private void OnPaletteTargetChosen(object? sender, PaletteTarget target)
    {
        switch (target.Kind)
        {
            case "Project":
                Sidebar.OpenProject(target.Id);
                break;
            case "Conversation":
                SelectedGroup = "chat";
                OnSessionResumeRequested(this, target.Id);
                break;
            default:
                if (target.Id == "new-project") Sidebar.NewProjectCommand.Execute(null);
                else if (target.Id == "new-chat") SelectGroup("chat");
                else if (target.Id == "all-projects") { SelectedGroup = "chat"; Sidebar.NavigateCommand.Execute("Projects"); }
                else if (target.Id == "shortcuts") Sidebar.FolderDialog.OpenShortcuts();
                break;
        }
    }

    [RelayCommand]
    private void NewChat()
    {
        CurrentPage = CreateChatViewModel();
        Sidebar.SelectedNavItem = "Chat";
    }
}
