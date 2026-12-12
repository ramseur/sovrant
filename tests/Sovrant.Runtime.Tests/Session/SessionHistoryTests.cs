using Microsoft.Extensions.Logging.Abstractions;
using Sovrant.Runtime.Paging;
using Sovrant.Runtime.Session;
using Sovrant.Runtime.Storage;

namespace Sovrant.Runtime.Tests.Session;

/// <summary>Phase 154 History: server-side filter, search, paging and per-kind counts on SQLite.</summary>
public sealed class SessionHistoryTests : IAsyncDisposable
{
    private const string Alex = "alex.morgan@example.com";
    private const string Sam = "sam.lee@example.com";

    private readonly string _dbPath;
    private readonly SqliteStorageProvider _provider;
    private readonly ISessionStore _sessions;
    private readonly ISqliteConnectionFactory _factory;

    public SessionHistoryTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"sovrant_hist_{Guid.NewGuid():N}.db");
        _provider = new SqliteStorageProvider(NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        _provider.InitializeAsync().GetAwaiter().GetResult();
        _factory = _provider;
        foreach (var u in new[] { Alex, Sam })
        {
            using var conn = _factory.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                INSERT OR IGNORE INTO users (user_id, role, status, created_at, updated_at)
                VALUES ($id, 'user', 'active', strftime('%Y-%m-%dT%H:%M:%fZ', 'now'), strftime('%Y-%m-%dT%H:%M:%fZ', 'now'))
                """;
            cmd.Parameters.AddWithValue("$id", u);
            cmd.ExecuteNonQuery();
        }
        _sessions = new SqliteSessionStore(_factory);
    }

    public async ValueTask DisposeAsync()
    {
        await _provider.DisposeAsync();
        if (File.Exists(_dbPath))
            try { File.Delete(_dbPath); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* temp file still held */ }
    }

    private async Task Add(string id, string title, string kind = SessionKind.Chat, string? status = null, string? owner = Alex, DateTimeOffset? at = null)
    {
        await _sessions.AppendAsync(id, new SessionEntry(Guid.NewGuid().ToString(), DateTimeOffset.UtcNow, "user", "hi"), owner);
        await _sessions.SetTitleAsync(id, title, owner);
        if (kind != SessionKind.Chat) await _sessions.SetKindAsync(id, kind, status, owner);
        if (at is { } when)
        {
            using var conn = _factory.CreateConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE sessions SET updated_at = $t WHERE session_id = $id";
            cmd.Parameters.AddWithValue("$t", when.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", System.Globalization.CultureInfo.InvariantCulture));
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
    }

    private Task<SessionHistoryPage> Page(SessionHistoryFilter? f = null, int offset = 0, int limit = 50, string? search = null, string? owner = Alex) =>
        _sessions.PageHistoryAsync(f ?? new SessionHistoryFilter(), new PageRequest(offset, limit, search), owner);

    [Fact]
    public async Task ListsNewestFirst_WithKindCounts()
    {
        var now = DateTimeOffset.UtcNow;
        await Add("c1", "Kickoff notes", at: now.AddHours(-3));
        await Add("a1", "Proposal draft", SessionKind.Agent, SessionRunStatus.Done, at: now.AddHours(-1));
        await Add("w1", "Weekly status", SessionKind.Workflow, SessionRunStatus.Running, at: now.AddHours(-2));

        var r = await Page();
        Assert.Equal(["a1", "w1", "c1"], r.Page.Items.Select(i => i.SessionId));
        Assert.Equal(3, r.Page.Total);
        Assert.Equal(1, r.KindCounts[SessionKind.Chat]);
        Assert.Equal(1, r.KindCounts[SessionKind.Agent]);
        Assert.Equal(3, r.AllKinds);
    }

    [Fact]
    public async Task KindFilter_NarrowsTheList_ButKindCountsStayForEveryKind()
    {
        await Add("c1", "One");
        await Add("a1", "Two", SessionKind.Agent, SessionRunStatus.Done);
        await Add("a2", "Three", SessionKind.Agent, SessionRunStatus.Failed);

        var r = await Page(new SessionHistoryFilter(Kind: SessionKind.Agent));
        Assert.Equal(2, r.Page.Total);
        Assert.All(r.Page.Items, i => Assert.Equal(SessionKind.Agent, i.Kind));
        Assert.Equal(1, r.KindCounts[SessionKind.Chat]);
        Assert.Equal(3, r.AllKinds);
    }

    [Fact]
    public async Task StatusFilter_HidesChats_AndMatchesRuns()
    {
        await Add("c1", "Chat");
        await Add("a1", "Done run", SessionKind.Agent, SessionRunStatus.Done);
        await Add("a2", "Failed run", SessionKind.Team, SessionRunStatus.Failed);

        var r = await Page(new SessionHistoryFilter(Status: SessionRunStatus.Failed));
        Assert.Equal(["a2"], r.Page.Items.Select(i => i.SessionId));
        Assert.Equal(1, r.AllKinds);
    }

    [Fact]
    public async Task SearchMatchesTitleCaseInsensitively_AndTreatsPercentLiterally()
    {
        await Add("s1", "Rotate OpenRouter key");
        await Add("s2", "100% coverage plan");
        await Add("s3", "Unrelated");

        Assert.Equal(["s1"], (await Page(search: "openrouter")).Page.Items.Select(i => i.SessionId));
        Assert.Equal(["s2"], (await Page(search: "100%")).Page.Items.Select(i => i.SessionId));
        Assert.Equal(0, (await Page(search: "%")).Page.Items.Count(i => i.SessionId == "s3"));
    }

    [Fact]
    public async Task PagesInSql_TotalIsAllMatches()
    {
        var now = DateTimeOffset.UtcNow;
        for (var i = 0; i < 7; i++) await Add($"s{i}", $"Session {i}", at: now.AddMinutes(-i));

        var p1 = await Page(offset: 0, limit: 3);
        var p3 = await Page(offset: 6, limit: 3);
        Assert.Equal(7, p1.Page.Total);
        Assert.Equal(["s0", "s1", "s2"], p1.Page.Items.Select(i => i.SessionId));
        Assert.Equal(["s6"], p3.Page.Items.Select(i => i.SessionId));
    }

    [Fact]
    public async Task OnlyTheCallersSessions_APrivateSessionStaysPrivate()
    {
        await Add("mine", "Mine");
        await Add("theirs", "Theirs", owner: Sam);

        Assert.Equal(["mine"], (await Page()).Page.Items.Select(i => i.SessionId));
        Assert.Equal(["theirs"], (await Page(owner: Sam)).Page.Items.Select(i => i.SessionId));
    }

    [Fact]
    public async Task SinceFilter_DropsOlderSessions()
    {
        var now = DateTimeOffset.UtcNow;
        await Add("old", "Old", at: now.AddDays(-30));
        await Add("new", "New", at: now.AddHours(-1));

        var r = await Page(new SessionHistoryFilter(Since: now.AddDays(-7)));
        Assert.Equal(["new"], r.Page.Items.Select(i => i.SessionId));
    }

    [Fact]
    public async Task NoProjectFilter_SelectsUnfiledSessions()
    {
        await Add("loose", "Loose");
        var r = await Page(new SessionHistoryFilter(ProjectId: SessionHistoryFilter.NoProject));
        Assert.Contains(r.Page.Items, i => i.SessionId == "loose");
        var other = await Page(new SessionHistoryFilter(ProjectId: "no-such-project"));
        Assert.Empty(other.Page.Items);
    }

    [Fact]
    public void Matches_IsTheInMemoryTwinOfTheSql()
    {
        var item = new SessionListItem("x", "T", DateTimeOffset.UtcNow, Kind: SessionKind.Team, RunStatus: SessionRunStatus.Running);
        Assert.True(new SessionHistoryFilter().Matches(item));
        Assert.True(new SessionHistoryFilter(Kind: "TEAM", Status: "running", ProjectId: SessionHistoryFilter.NoProject).Matches(item));
        Assert.False(new SessionHistoryFilter(Kind: SessionKind.Chat).Matches(item));
        Assert.False(new SessionHistoryFilter(Since: DateTimeOffset.UtcNow.AddMinutes(5)).Matches(item));
        Assert.False(new SessionHistoryFilter(ProjectId: "p1").Matches(item));
    }
}
