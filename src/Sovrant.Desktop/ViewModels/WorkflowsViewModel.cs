using System.Collections.ObjectModel;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sovrant.Runtime.Artifacts;
using Sovrant.Runtime.Engine;
using Sovrant.Runtime.Workflows;

namespace Sovrant.Desktop.ViewModels;

public partial class WorkflowsViewModel : ViewModelBase
{
    public IReadOnlyList<string> TierOptions { get; } = ["Standard", "High", "Fast"];

    private readonly IWorkflowStore _store;
    private readonly IWorkflowExecutor _executor;
    private readonly WorkflowPlanningService _planner;
    private readonly WorkflowExportService _exporter;
    private readonly WorkflowSessionNotifier _sessionNotifier;
    private readonly IArtifactStore _artifactStore;
    private readonly ActiveContextViewModel _activeContext;

    /// <summary>Raised when the user asks to open the workflow's linked chat session — MainViewModel wires this to the same resume-session flow used elsewhere.</summary>
    public event EventHandler<string>? OpenSessionRequested;

    [ObservableProperty] private int _workflowCount;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private WorkflowItemViewModel? _selectedWorkflow;
    [ObservableProperty] private string _activeTab = "plan";

    [ObservableProperty] private bool _isCreating;
    [ObservableProperty] private string _createGoal = string.Empty;
    [ObservableProperty] private bool _isGeneratingPlan;
    [ObservableProperty] private bool _isSavingPlan;

    [ObservableProperty] private bool _isRunning;
    [ObservableProperty] private bool _showExport;
    [ObservableProperty] private string _exportText = string.Empty;

    public bool HasSelection => SelectedWorkflow is not null && !IsCreating;
    public bool HasNoSelection => SelectedWorkflow is null && !IsCreating;
    public string RunButtonLabel =>
        IsRunning ? "Running…" : SelectedWorkflow?.Status == WorkflowStatus.AwaitingHuman ? "Resume" : "Run now";

    /// <summary>
    /// True when the selected workflow has a plan waiting for human review
    /// before it has ever run — as opposed to AwaitingHuman from a post-run
    /// acceptance-gate pause, which shows the plan read-only like normal.
    /// </summary>
    public bool IsPlanReview =>
        SelectedWorkflow is { Status: WorkflowStatus.AwaitingHuman, HasRunStarted: false };

    public bool IsPlanTabActive => ActiveTab == "plan";
    public bool IsJournalTabActive => ActiveTab == "journal";

    partial void OnActiveTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsPlanTabActive));
        OnPropertyChanged(nameof(IsJournalTabActive));
    }

    [RelayCommand]
    private void SelectTab(string tab) => ActiveTab = tab;

    [RelayCommand]
    private void OpenChatSession()
    {
        if (SelectedWorkflow?.SessionId is { } sessionId)
            OpenSessionRequested?.Invoke(this, sessionId);
    }

    /// <summary>Every workflow the store returned (newest first, capped at 200); the page slices this.</summary>
    public ObservableCollection<WorkflowItemViewModel> Workflows { get; } = [];

    /// <summary>The workflows on the current page (after search and chip).</summary>
    public ObservableCollection<WorkflowItemViewModel> PageWorkflows { get; } = [];

    /// <summary>Phase 153 - All / Active / Needs review / Done / Stopped chips with counts.</summary>
    public ObservableCollection<GalleryChip> Chips { get; } = [];

    public GalleryPaging Paging { get; } = new() { Noun = "workflows" };

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _isDrawerOpen;
    [ObservableProperty] private bool _isEmpty;
    [ObservableProperty] private string _subtitle = string.Empty;

    private string _category = "all";

    public string DrawerTitle => IsCreating ? "New workflow" : SelectedWorkflow?.Goal ?? string.Empty;
    public string DrawerSubtitle => IsCreating ? "Give an AI team a goal"
        : SelectedWorkflow is null ? string.Empty : $"{SelectedWorkflow.StatusName} - {SelectedWorkflow.Subtitle}";

    partial void OnSearchTextChanged(string value) => ApplyFilter(resetPage: true);

    private static string CategoryOf(WorkflowStatus status) => status switch
    {
        WorkflowStatus.Planning or WorkflowStatus.Running => "active",
        WorkflowStatus.AwaitingHuman => "review",
        WorkflowStatus.Completed => "done",
        WorkflowStatus.Failed or WorkflowStatus.Cancelled => "stopped",
        _ => "active",
    };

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
        IsDrawerOpen = false;
        IsCreating = false;
        ShowExport = false;
        SelectedWorkflow = null;
    }

    private void ApplyFilter(bool resetPage)
    {
        var q = SearchText.Trim();
        var matched = Workflows.Where(w =>
            (_category == "all" || CategoryOf(w.Status) == _category)
            && (q.Length == 0 || w.Goal.Contains(q, StringComparison.OrdinalIgnoreCase))).ToList();

        Paging.SetTotal(matched.Count, resetPage);
        PageWorkflows.Clear();
        foreach (var w in Paging.Slice(matched)) PageWorkflows.Add(w);
        IsEmpty = matched.Count == 0;
    }

    public WorkflowsViewModel(
        IWorkflowStore store,
        IWorkflowExecutor executor,
        WorkflowPlanningService planner,
        WorkflowExportService exporter,
        WorkflowSessionNotifier sessionNotifier,
        IArtifactStore artifactStore,
        ActiveContextViewModel activeContext)
    {
        _store = store;
        _executor = executor;
        _planner = planner;
        _exporter = exporter;
        _sessionNotifier = sessionNotifier;
        _artifactStore = artifactStore;
        _activeContext = activeContext;
        Paging.Changed += (_, _) => ApplyFilter(resetPage: false);
        LoadAll();
    }

    // ── Commands ─────────────────────────────────────────────────────────

    [RelayCommand]
    private void Refresh() => LoadAll();

    [RelayCommand]
    private void SelectWorkflow(WorkflowItemViewModel workflow)
    {
        IsCreating = false;
        ShowExport = false;
        SelectedWorkflow = workflow;
        ActiveTab = "plan";
        IsDrawerOpen = workflow is not null;
    }

    // ── Create ───────────────────────────────────────────────────────────

    [RelayCommand]
    private void StartCreate()
    {
        IsCreating = true;
        SelectedWorkflow = null;
        IsDrawerOpen = true;
        ShowExport = false;
        CreateGoal = string.Empty;
        StatusMessage = string.Empty;
    }

    [RelayCommand]
    private void CancelCreate() => CloseDrawer();

    [RelayCommand]
    private async Task ConfirmCreateAsync()
    {
        var goal = CreateGoal.Trim();
        if (string.IsNullOrEmpty(goal)) return;

        var workflow = await _store.CreateAsync(
            goal,
            workspaceId: _activeContext.ActiveWorkspaceId,
            projectId: string.IsNullOrEmpty(_activeContext.ActiveProjectId) ? null : _activeContext.ActiveProjectId,
            ownerUserId: App.SovrantUserId).ConfigureAwait(true);
        await _sessionNotifier.NotifyCreatedAsync(workflow).ConfigureAwait(true);

        IsCreating = false;
        StatusMessage = "Workflow created — the scheduler will pick it up on its next poll tick.";
        LoadAll();
        SelectedWorkflow = Workflows.FirstOrDefault(w => w.Id == workflow.Id);
        IsDrawerOpen = SelectedWorkflow is not null;
        if (SelectedWorkflow is not null)
            await LoadDetailAsync(SelectedWorkflow).ConfigureAwait(true);
    }

    [RelayCommand]
    private async Task GeneratePlanAsync()
    {
        var goal = CreateGoal.Trim();
        if (string.IsNullOrEmpty(goal) || IsGeneratingPlan) return;

        IsGeneratingPlan = true;
        try
        {
            var workflow = await _planner.GenerateAsync(
                goal,
                workspaceId: _activeContext.ActiveWorkspaceId,
                projectId: string.IsNullOrEmpty(_activeContext.ActiveProjectId) ? null : _activeContext.ActiveProjectId,
                ownerUserId: App.SovrantUserId).ConfigureAwait(true);

            IsCreating = false;
            StatusMessage = "Plan generated — review the steps below, then Save or Resume to run.";
            LoadAll();
            SelectedWorkflow = Workflows.FirstOrDefault(w => w.Id == workflow.Id);
            IsDrawerOpen = SelectedWorkflow is not null;
            if (SelectedWorkflow is not null)
                await LoadDetailAsync(SelectedWorkflow).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = $"Plan generation failed: {ex.Message}");
        }
        finally
        {
            IsGeneratingPlan = false;
        }
    }

    // ── Plan review ──────────────────────────────────────────────────────

    [RelayCommand]
    private void AddStep()
    {
        if (SelectedWorkflow is null) return;
        SelectedWorkflow.Steps.Add(new PlanStepViewModel { Index = SelectedWorkflow.Steps.Count, Tier = "Standard" });
    }

    [RelayCommand]
    private void RemoveStep(PlanStepViewModel step)
    {
        if (SelectedWorkflow is null || SelectedWorkflow.Steps.Count <= 1) return;
        SelectedWorkflow.Steps.Remove(step);
    }

    [RelayCommand]
    private async Task SavePlanAsync()
    {
        if (SelectedWorkflow is null || IsSavingPlan) return;

        var steps = SelectedWorkflow.Steps
            .Where(s => !string.IsNullOrWhiteSpace(s.Intent))
            .Select((s, i) => new RuntimeStep(
                i, s.Intent.Trim(),
                string.IsNullOrWhiteSpace(s.Expected) ? "step completed successfully" : s.Expected.Trim(),
                ParseTier(s.Tier)))
            .ToList();
        if (steps.Count == 0)
        {
            StatusMessage = "Add at least one step with an intent before saving.";
            return;
        }

        IsSavingPlan = true;
        try
        {
            await _planner.SavePlanAsync(SelectedWorkflow.Id, steps).ConfigureAwait(true);
            StatusMessage = "Plan saved.";
            LoadAll();
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = $"Save failed: {ex.Message}");
        }
        finally
        {
            IsSavingPlan = false;
        }
    }

    private static RuntimeModelTier ParseTier(string tier) => tier switch
    {
        "High" => RuntimeModelTier.High,
        "Fast" => RuntimeModelTier.Fast,
        _ => RuntimeModelTier.Standard,
    };

    // ── Actions ──────────────────────────────────────────────────────────

    [RelayCommand(CanExecute = nameof(CanRunNow))]
    private async Task RunNowAsync()
    {
        if (SelectedWorkflow is null || IsRunning || SelectedWorkflow.Status == WorkflowStatus.Running) return;

        IsRunning = true;
        try
        {
            await _executor.RunAsync(SelectedWorkflow.Id).ConfigureAwait(true);
            StatusMessage = "Workflow advanced.";
        }
        catch (Exception ex)
        {
            await Dispatcher.UIThread.InvokeAsync(() => StatusMessage = $"Run failed: {ex.Message}");
        }
        finally
        {
            IsRunning = false;
            LoadAll();
        }
    }

    private bool CanRunNow() =>
        SelectedWorkflow is not null
        && !IsTerminal(SelectedWorkflow.Status)
        && SelectedWorkflow.Status != WorkflowStatus.Running
        && !IsRunning;

    [RelayCommand(CanExecute = nameof(CanCancel))]
    private async Task CancelWorkflowAsync()
    {
        if (SelectedWorkflow is null || IsTerminal(SelectedWorkflow.Status)) return;

        if (await _store.GetAsync(SelectedWorkflow.Id).ConfigureAwait(true) is { } workflow)
            await _store.CancelAsync(workflow).ConfigureAwait(true);
        StatusMessage = "Workflow cancelled.";
        LoadAll();
    }

    private bool CanCancel() => SelectedWorkflow is not null && !IsTerminal(SelectedWorkflow.Status);

    [RelayCommand]
    private async Task ToggleExportAsync()
    {
        if (SelectedWorkflow is null) return;
        ShowExport = !ShowExport;
        if (ShowExport)
            ExportText = await _exporter.ExportMarkdownAsync(SelectedWorkflow.Id).ConfigureAwait(true);
    }

    partial void OnSelectedWorkflowChanged(WorkflowItemViewModel? value)
    {
        OnPropertyChanged(nameof(DrawerTitle));
        OnPropertyChanged(nameof(DrawerSubtitle));
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasNoSelection));
        OnPropertyChanged(nameof(RunButtonLabel));
        OnPropertyChanged(nameof(IsPlanReview));
        RunNowCommand.NotifyCanExecuteChanged();
        CancelWorkflowCommand.NotifyCanExecuteChanged();
        _ = value is not null ? LoadDetailAsync(value) : Task.CompletedTask;
        UpdatePolling();
    }

    partial void OnIsCreatingChanged(bool value)
    {
        OnPropertyChanged(nameof(DrawerTitle));
        OnPropertyChanged(nameof(DrawerSubtitle));
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasNoSelection));
    }

    partial void OnIsRunningChanged(bool value) => OnPropertyChanged(nameof(RunButtonLabel));

    // ── Loading ──────────────────────────────────────────────────────────

    private DispatcherTimer? _pollTimer;

    /// <summary>
    /// Live-refreshes while the selected workflow is actively moving
    /// (Planning/Running) — otherwise watching a multi-minute run means
    /// manually clicking Refresh repeatedly to see progress. Stops itself
    /// once the workflow lands on a status that won't change without a
    /// human action (AwaitingHuman, or terminal).
    /// </summary>
    private void UpdatePolling()
    {
        var shouldPoll = SelectedWorkflow is { Status: WorkflowStatus.Planning or WorkflowStatus.Running };
        if (shouldPoll && _pollTimer is null)
        {
            _pollTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
            _pollTimer.Tick += (_, _) => LoadAll();
            _pollTimer.Start();
        }
        else if (!shouldPoll && _pollTimer is not null)
        {
            _pollTimer.Stop();
            _pollTimer = null;
        }
    }

    private void LoadAll()
    {
        var previousId = SelectedWorkflow?.Id;
        Workflows.Clear();

        var items = _store.ListAsync(App.SovrantUserId, status: null, limit: 200).GetAwaiter().GetResult();
        foreach (var w in items.OrderByDescending(w => w.CreatedAt))
        {
            Workflows.Add(new WorkflowItemViewModel
            {
                Id = w.Id,
                Goal = w.Goal,
                Status = w.Status,
                PlanJson = w.PlanJson,
                WorkspaceId = w.WorkspaceId,
                ProjectId = w.ProjectId,
                SessionId = w.SessionId,
                Subtitle = w.CompletedAt is not null
                    ? $"finished {w.CompletedAt.Value.ToLocalTime():MMM d, HH:mm}"
                    : $"started {w.CreatedAt.ToLocalTime():MMM d, HH:mm}",
            });
        }

        WorkflowCount = Workflows.Count;
        if (previousId is not null)
            SelectedWorkflow = Workflows.FirstOrDefault(w => w.Id == previousId);

        Subtitle = $"{WorkflowCount} workflows - the scheduler keeps each one moving on its own";
        Chips.Clear();
        Chips.Add(new GalleryChip("all", "All", Workflows.Count));
        Chips.Add(new GalleryChip("active", "Active", Workflows.Count(w => CategoryOf(w.Status) == "active")));
        Chips.Add(new GalleryChip("review", "Needs review", Workflows.Count(w => CategoryOf(w.Status) == "review")));
        Chips.Add(new GalleryChip("done", "Done", Workflows.Count(w => CategoryOf(w.Status) == "done")));
        Chips.Add(new GalleryChip("stopped", "Stopped", Workflows.Count(w => CategoryOf(w.Status) == "stopped")));
        foreach (var c in Chips) c.IsSelected = c.Key == _category;
        ApplyFilter(resetPage: false);
    }

    private async Task LoadDetailAsync(WorkflowItemViewModel item)
    {
        item.Steps.Clear();
        item.Events.Clear();

        var plan = WorkflowPlanJson.TryDeserialize(item.PlanJson, item.Goal);
        if (plan is not null)
            foreach (var s in plan.Steps)
                item.Steps.Add(new PlanStepViewModel { Index = s.Index, Intent = s.Intent, Expected = s.ExpectedOutcome, Tier = s.ModelTier.ToString() });

        var events = await _store.GetEventsAsync(item.Id).ConfigureAwait(true);
        item.HasRunStarted = events.Any(e => e.EventType == WorkflowEventTypes.RunStarted);
        foreach (var e in events)
        {
            item.Events.Add(new WorkflowEventItemViewModel
            {
                Timestamp = e.Timestamp.ToLocalTime().ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
                EventType = HumanizeEventType(e.EventType),
            });
        }

        var scope = new ArtifactScope
        {
            WorkspaceId = item.WorkspaceId ?? ArtifactScope.DefaultWorkspaceFor(App.SovrantUserId ?? "anon"),
            ProjectId = item.ProjectId ?? ArtifactScope.DefaultProjectId,
            RunId = item.SessionId ?? item.Id,
        };
        var artifactCount = 0;
        await foreach (var _ in _artifactStore.ListAsync(scope).ConfigureAwait(true))
            artifactCount++;
        item.ArtifactCount = artifactCount;

        if (ReferenceEquals(SelectedWorkflow, item))
            OnPropertyChanged(nameof(IsPlanReview));
    }

    // The event_type values persisted in the journal (mission_created, etc.)
    // are historical data left unrenamed on purpose -- rewriting rows for a
    // cosmetic win wasn't worth the risk. This only humanizes the display.
    private static string HumanizeEventType(string eventType) => eventType switch
    {
        WorkflowEventTypes.WorkflowCreated => "Workflow created",
        WorkflowEventTypes.PlanRevised => "Plan revised",
        WorkflowEventTypes.RunStarted => "Run started",
        WorkflowEventTypes.RunCompleted => "Run completed",
        WorkflowEventTypes.AcceptanceApproved => "Accepted",
        WorkflowEventTypes.AcceptanceRejected => "Rejected",
        WorkflowEventTypes.Paused => "Paused",
        WorkflowEventTypes.Resumed => "Resumed",
        WorkflowEventTypes.Completed => "Completed",
        WorkflowEventTypes.Failed => "Failed",
        WorkflowEventTypes.Cancelled => "Cancelled",
        _ => eventType.Replace('_', ' '),
    };

    private static bool IsTerminal(WorkflowStatus status) =>
        status is WorkflowStatus.Completed or WorkflowStatus.Failed or WorkflowStatus.Cancelled;
}

public partial class WorkflowItemViewModel : ViewModelBase
{
    [ObservableProperty] private string _id = string.Empty;
    [ObservableProperty] private string _goal = string.Empty;
    [ObservableProperty] private WorkflowStatus _status;
    [ObservableProperty] private string _subtitle = string.Empty;
    [ObservableProperty] private string _planJson = "{}";
    [ObservableProperty] private string? _workspaceId;
    [ObservableProperty] private string? _projectId;
    [ObservableProperty] private string? _sessionId;
    [ObservableProperty] private int _artifactCount;

    /// <summary>Whether a RunStarted event has ever been journaled for this workflow — distinguishes a pre-run plan review from a post-run acceptance pause, both of which report AwaitingHuman.</summary>
    [ObservableProperty] private bool _hasRunStarted;

    public string StatusName => Status.ToString();
    public bool IsTerminal => Status is WorkflowStatus.Completed or WorkflowStatus.Failed or WorkflowStatus.Cancelled;

    public ObservableCollection<PlanStepViewModel> Steps { get; } = [];
    public ObservableCollection<WorkflowEventItemViewModel> Events { get; } = [];
}

public partial class PlanStepViewModel : ViewModelBase
{
    [ObservableProperty] private int _index;
    [ObservableProperty] private string _intent = string.Empty;
    [ObservableProperty] private string _expected = string.Empty;
    [ObservableProperty] private string _tier = string.Empty;
}

public partial class WorkflowEventItemViewModel : ViewModelBase
{
    [ObservableProperty] private string _timestamp = string.Empty;
    [ObservableProperty] private string _eventType = string.Empty;
}
