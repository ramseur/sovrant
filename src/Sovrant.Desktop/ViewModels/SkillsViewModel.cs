using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Sovrant.Runtime.Auth;
using Sovrant.Tools.Skills;

namespace Sovrant.Desktop.ViewModels;

public partial class SkillsViewModel : ViewModelBase
{
    private readonly SkillRegistry _registry;
    private readonly IPrincipalAccessor _principal;
    private readonly List<SkillItemViewModel> _allSkills = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    private SkillItemViewModel? _selectedSkill;

    [ObservableProperty]
    private string _detailMarkdown = string.Empty;

    [ObservableProperty]
    private MarkdownEditorViewModel? _activeEditor;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private string? _editingSlug;

    [ObservableProperty]
    private bool _canEdit;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public bool IsAdmin => _principal.IsAdmin;

    /// <summary>The skills on the current page (after search and chip filters).</summary>
    public ObservableCollection<SkillItemViewModel> FilteredSkills { get; } = [];

    /// <summary>Phase 153 - the gallery's chips (All / Built-in / Yours) with counts.</summary>
    public ObservableCollection<GalleryChip> Chips { get; } = [];

    public GalleryPaging Paging { get; } = new() { Noun = "skills" };

    [ObservableProperty]
    private bool _isDrawerOpen;

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _subtitle = string.Empty;

    private string _category = "all";

    /// <summary>The drawer is wider while editing, to give the source box room.</summary>
    public double DrawerWidth => IsEditing ? 820 : 520;

    public SkillsViewModel(SkillRegistry registry, IPrincipalAccessor principal)
    {
        _registry = registry;
        _principal = principal;
        Paging.Changed += (_, _) => ApplyFilter(resetPage: false);
        LoadSkills();
    }

    partial void OnIsEditingChanged(bool value) => OnPropertyChanged(nameof(DrawerWidth));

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
        if (IsEditing) CancelEdit();
        IsDrawerOpen = false;
        SelectedSkill = null;
    }

    private const string NewSkillTemplate = """
        ---
        name: untitled-skill
        description: Briefly describe what this skill does and when to use it.
        trigger: /untitled
        ---
        ## Steps
        1. ...
        2. ...
        """;

    [RelayCommand]
    private void Refresh() => LoadSkills();

    [RelayCommand]
    private void SelectSkill(SkillItemViewModel skill)
    {
        if (IsEditing) CancelEdit();
        SelectedSkill = skill;
        CanEdit = skill.IsUserAuthored || _principal.IsAdmin;
        IsDrawerOpen = true;
    }

    [RelayCommand]
    private void RevertSkill()
    {
        if (SelectedSkill is null || !SelectedSkill.IsUserAuthored) return;
        _registry.DeleteGlobal(SelectedSkill.Name);
        SelectedSkill = null;
        IsDrawerOpen = false;
        CanEdit = false;
        LoadSkills();
    }

    [RelayCommand(CanExecute = nameof(IsAdmin))]
    private void NewSkill()
    {
        SelectedSkill = null;
        BeginEdit(slug: string.Empty, source: NewSkillTemplate, title: "New skill");
        IsDrawerOpen = true;
    }

    [RelayCommand]
    private Task EditSkill()
    {
        if (SelectedSkill is null) return Task.CompletedTask;
        // Reconstruct full markdown from DB-backed fields (no filesystem path).
        var content = ReconstructMarkdown(SelectedSkill);
        BeginEdit(SelectedSkill.Name, content, SelectedSkill.Name);
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void DeleteSkill()
    {
        if (SelectedSkill is null || !SelectedSkill.IsUserAuthored) return;
        _registry.DeleteGlobal(SelectedSkill.Name);
        SelectedSkill = null;
        IsDrawerOpen = false;
        LoadSkills();
    }

    private static string ReconstructMarkdown(SkillItemViewModel skill)
    {
        var sb = new StringBuilder();
        sb.AppendLine("---");
        sb.AppendLine(CultureInfo.InvariantCulture, $"name: {skill.Name}");
        if (!string.IsNullOrWhiteSpace(skill.Description))
            sb.AppendLine(CultureInfo.InvariantCulture, $"description: {skill.Description}");
        if (skill.Trigger != "(none)" && !string.IsNullOrWhiteSpace(skill.Trigger))
            sb.AppendLine(CultureInfo.InvariantCulture, $"trigger: {skill.Trigger}");
        if (skill.Agents.Count > 0)
            sb.AppendLine(CultureInfo.InvariantCulture, $"agents: [{string.Join(", ", skill.Agents)}]");
        if (skill.Tools.Count > 0)
            sb.AppendLine(CultureInfo.InvariantCulture, $"tools: [{string.Join(", ", skill.Tools)}]");
        sb.AppendLine("---");
        sb.AppendLine();
        sb.Append(skill.Body);
        return sb.ToString();
    }

    private void BeginEdit(string slug, string source, string title)
    {
        DetachEditor();
        EditingSlug = slug;
        var vm = new MarkdownEditorViewModel();
        vm.Load(source, title);
        vm.Saved += OnEditorSaved;
        vm.Cancelled += OnEditorCancelled;
        ActiveEditor = vm;
        IsEditing = true;
    }

    private void OnEditorSaved(object? sender, string source)
    {
        var resolvedSlug = ExtractSlug(source) ?? EditingSlug ?? string.Empty;
        if (string.IsNullOrWhiteSpace(resolvedSlug)) return;

        ErrorMessage = string.Empty;
        try
        {
            _registry.SaveGlobal(resolvedSlug, source);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return;
        }

        var savedName = ExtractName(source);
        EndEdit();
        LoadSkills();
        SelectedSkill = _allSkills.FirstOrDefault(s =>
            string.Equals(s.Name, savedName ?? resolvedSlug, StringComparison.OrdinalIgnoreCase));
        if (SelectedSkill is null) IsDrawerOpen = false;
        else CanEdit = SelectedSkill.IsUserAuthored || _principal.IsAdmin;
    }

    private static string? ExtractName(string markdown)
    {
        if (!markdown.StartsWith("---", StringComparison.Ordinal)) return null;
        var end = markdown.IndexOf("\n---", 3, StringComparison.Ordinal);
        if (end < 0) return null;
        var fm = markdown.Substring(3, end - 3);
        foreach (var line in fm.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("name:", StringComparison.OrdinalIgnoreCase))
                return trimmed.Substring(5).Trim().Trim('"', '\'');
        }
        return null;
    }

    private void OnEditorCancelled(object? sender, EventArgs e) => EndEdit();

    private void CancelEdit() => EndEdit();

    private void EndEdit()
    {
        DetachEditor();
        IsEditing = false;
        EditingSlug = null;
    }

    private void DetachEditor()
    {
        if (ActiveEditor is null) return;
        ActiveEditor.Saved -= OnEditorSaved;
        ActiveEditor.Cancelled -= OnEditorCancelled;
        ActiveEditor = null;
    }

    private static string? ExtractSlug(string markdown)
    {
        if (!markdown.StartsWith("---", StringComparison.Ordinal)) return null;
        var end = markdown.IndexOf("\n---", 3, StringComparison.Ordinal);
        if (end < 0) return null;
        var fm = markdown.Substring(3, end - 3);
        foreach (var line in fm.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("name:", StringComparison.OrdinalIgnoreCase))
            {
                var raw = trimmed.Substring(5).Trim().Trim('"', '\'');
                return Slugify(raw);
            }
        }
        return null;
    }

    private static string Slugify(string raw)
    {
        var sb = new StringBuilder();
        foreach (var ch in raw)
        {
            var c = char.ToLower(ch, CultureInfo.InvariantCulture);
            if (char.IsLetterOrDigit(c)) sb.Append(c);
            else if (c == ' ' || c == '-' || c == '_') sb.Append('-');
        }
        return sb.ToString().Trim('-');
    }

    private void LoadSkills()
    {
        _allSkills.Clear();
        foreach (var s in _registry.All.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase))
        {
            var tier = s.Tier == "User" ? SkillTier.Global : SkillTier.BuiltIn;
            var item = new SkillItemViewModel
            {
                Name = s.Name,
                Description = s.Description,
                Trigger = string.IsNullOrEmpty(s.Trigger) ? "(none)" : s.Trigger,
                AgentCount = s.Agents.Count,
                ToolCount = s.Tools.Count,
                Agents = s.Agents,
                Tools = s.Tools,
                Body = s.Body,
                Tier = tier,
            };
            item.Markdown = BuildSkillMarkdown(item);
            _allSkills.Add(item);
        }

        TotalCount = _allSkills.Count;
        Subtitle = $"{TotalCount} skills";
        RebuildChips();
        ApplyFilter(resetPage: false);
    }

    private void RebuildChips()
    {
        Chips.Clear();
        Chips.Add(new GalleryChip("all", "All", _allSkills.Count));
        Chips.Add(new GalleryChip("builtin", "Built-in", _allSkills.Count(s => !s.IsUserAuthored)));
        Chips.Add(new GalleryChip("yours", "Yours", _allSkills.Count(s => s.IsUserAuthored)));
        foreach (var c in Chips) c.IsSelected = c.Key == _category;
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter(resetPage: true);

    partial void OnSelectedSkillChanged(SkillItemViewModel? value)
    {
        DetailMarkdown = value is null ? string.Empty : BuildSkillMarkdown(value);
    }

    private void ApplyFilter(bool resetPage)
    {
        var query = SearchText.Trim();
        var matched = _allSkills.Where(skill =>
            (_category == "all" || (_category == "builtin") != skill.IsUserAuthored)
            && (query.Length == 0
                || skill.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || skill.Description.Contains(query, StringComparison.OrdinalIgnoreCase))).ToList();

        Paging.SetTotal(matched.Count, resetPage);
        FilteredSkills.Clear();
        foreach (var skill in Paging.Slice(matched)) FilteredSkills.Add(skill);
        IsEmpty = matched.Count == 0;
    }

    private static string BuildSkillMarkdown(SkillItemViewModel skill)
    {
        var sb = new StringBuilder();
        sb.AppendLine(CultureInfo.InvariantCulture, $"# {skill.Name}");
        sb.AppendLine();
        sb.AppendLine(skill.Description);
        sb.AppendLine();

        if (skill.Trigger != "(none)")
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"**Trigger:** {skill.Trigger}");
            sb.AppendLine();
        }

        if (skill.Agents.Count > 0)
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"**Agents:** {string.Join(", ", skill.Agents)}");
            sb.AppendLine();
        }

        if (skill.Tools.Count > 0)
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"**Tools:** {string.Join(", ", skill.Tools)}");
            sb.AppendLine();
        }

        if (!string.IsNullOrWhiteSpace(skill.Body))
        {
            sb.AppendLine("---");
            sb.AppendLine();
            sb.AppendLine("## Workflow");
            sb.AppendLine();
            sb.Append(skill.Body);
        }

        return sb.ToString();
    }
}

public partial class SkillItemViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _trigger = string.Empty;

    [ObservableProperty]
    private int _agentCount;

    [ObservableProperty]
    private int _toolCount;

    public IReadOnlyList<string> Agents { get; init; } = [];
    public IReadOnlyList<string> Tools { get; init; } = [];
    public string Body { get; init; } = string.Empty;
    public string Markdown { get; set; } = string.Empty;

    [ObservableProperty]
    private SkillTier _tier;

    public bool IsUserAuthored => Tier != SkillTier.BuiltIn;
}
