using Microsoft.Extensions.Logging.Abstractions;
using Sovrant.Runtime.Memory;
using Sovrant.Runtime.Paging;
using Sovrant.Runtime.Storage;

namespace Sovrant.Runtime.Tests.Storage;

/// <summary>Phase 153 — the paged reads behind the Memory screen: totals, pages, search, owner scope, LIKE escaping.</summary>
public sealed class MemoryPagingTests : IAsyncDisposable
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"sovrant_test_{Guid.NewGuid():N}.db");
    private readonly SqliteStorageProvider _provider;
    private readonly IMemoryStore _store;

    public MemoryPagingTests()
    {
        _provider = new SqliteStorageProvider(NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        _provider.InitializeAsync().GetAwaiter().GetResult();
        _store = new SqliteMemoryStore((ISqliteConnectionFactory)_provider);
    }

    public async ValueTask DisposeAsync()
    {
        await _provider.DisposeAsync();
        if (File.Exists(_dbPath))
            try { File.Delete(_dbPath); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    private Task AddPattern(int i, string text, string owner = "") => _store.SavePatternAsync(new LearnedPattern
    {
        Id = $"p{i}", Pattern = text, Project = "/proj", Confidence = 0.5 + i / 1000.0, OwnerUserId = owner,
    });

    [Fact]
    public async Task PagePatterns_ReturnsTheRequestedSlice_AndTheFullTotal()
    {
        for (var i = 0; i < 30; i++) await AddPattern(i, $"pattern {i}");

        var first = await _store.PagePatternsAsync("/proj", PageRequest.ForPage(1, 12));
        var third = await _store.PagePatternsAsync("/proj", PageRequest.ForPage(3, 12));

        Assert.Equal(30, first.Total);
        Assert.Equal(12, first.Items.Count);
        Assert.Equal(6, third.Items.Count);
        Assert.Empty(first.Items.Select(p => p.Id).Intersect(third.Items.Select(p => p.Id)));
    }

    [Fact]
    public async Task PagePatterns_SearchNarrowsTheTotal_AndEscapesWildcards()
    {
        await AddPattern(1, "use tabs");
        await AddPattern(2, "100% coverage");
        await AddPattern(3, "a_b naming");

        Assert.Equal(1, (await _store.PagePatternsAsync("/proj", new PageRequest(Search: "TABS"))).Total);
        Assert.Equal(1, (await _store.PagePatternsAsync("/proj", new PageRequest(Search: "%"))).Total);
        Assert.Equal(1, (await _store.PagePatternsAsync("/proj", new PageRequest(Search: "_"))).Total);
    }

    [Fact]
    public async Task PagePatterns_OwnerScope_HidesOtherUsersRows()
    {
        await AddPattern(1, "mine", "alice");
        await AddPattern(2, "theirs", "bob");
        await AddPattern(3, "shared", "");

        var page = await _store.PagePatternsAsync("/proj", new PageRequest(), "alice");

        Assert.Equal(2, page.Total);
        Assert.DoesNotContain(page.Items, p => p.Pattern == "theirs");
    }

    [Fact]
    public async Task PageInstincts_PagesAndSearchesTriggerAndAction()
    {
        for (var i = 0; i < 5; i++)
            await _store.SaveInstinctAsync(new Instinct { Id = $"i{i}", Trigger = $"when {i}", Action = i == 3 ? "run lint" : "do thing", Confidence = 0.6 });

        var page = await _store.PageInstinctsAsync(PageRequest.ForPage(1, 2));
        var found = await _store.PageInstinctsAsync(new PageRequest(Search: "lint"));

        Assert.Equal(5, page.Total);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal(["i3"], found.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task PageSummaries_NewestFirst_WithTotal()
    {
        for (var i = 0; i < 7; i++)
            await _store.SaveSummaryAsync(new SessionSummary
            {
                SessionId = $"s{i}", Project = "/proj", StartedAt = DateTimeOffset.UtcNow.AddHours(-i - 1),
                EndedAt = DateTimeOffset.UtcNow.AddHours(-i), Tasks = [$"task {i}"],
            });

        var page = await _store.PageSummariesAsync("/proj", PageRequest.ForPage(1, 3));

        Assert.Equal(7, page.Total);
        Assert.Equal(["s0", "s1", "s2"], page.Items.Select(s => s.SessionId));
    }

    [Fact]
    public void PageRequest_ClampsOffsetAndLimit()
    {
        var r = new PageRequest(-5, 9999, "  ");
        Assert.Equal(0, r.SafeOffset);
        Assert.Equal(PageRequest.MaxLimit, r.SafeLimit);
        Assert.Null(r.SafeSearch);
        Assert.Equal(24, PageRequest.ForPage(3, 12).Offset);
    }
}
