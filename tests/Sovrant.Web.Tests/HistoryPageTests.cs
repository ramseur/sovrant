using Microsoft.Extensions.DependencyInjection;
using Sovrant.Runtime.Session;
using Sovrant.Web.Services;

namespace Sovrant.Web.Tests;

/// <summary>Phase 154 — the History page over HTTP: it lists the signed-in person's own sessions and nobody else's.</summary>
[Collection(WebCollection.Name)]
public sealed class HistoryPageTests(WebFixture web)
{
    private async Task SeedAsync(string owner, string id, string title, string kind, string? status)
    {
        var sessions = web.Services.GetRequiredService<ISessionStore>();
        await sessions.AppendAsync(id, new SessionEntry(Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow, "user", "hi"), owner);
        await sessions.SetTitleAsync(id, title, owner);
        await sessions.SetKindAsync(id, kind, status, owner);
    }

    private static async Task<string> HistoryHtmlAsync(HttpClient browser) =>
        await browser.GetStringAsync(new Uri("/history", UriKind.Relative));

    [Fact]
    public async Task History_ListsMyRuns_WithKindAndStatus_AndNeverSomeoneElses()
    {
        var alex = await web.SignedInAsync("alex.history@example.com");
        var sam = await web.SignedInAsync("sam.history@example.com");
        await SeedAsync("alex.history@example.com", "hist-alex-1", "Alex vendor review run", SessionKind.Workflow, SessionRunStatus.Waiting);
        await SeedAsync("sam.history@example.com", "hist-sam-1", "Sam private pricing run", SessionKind.Agent, SessionRunStatus.Done);

        var alexHtml = await HistoryHtmlAsync(alex);
        Assert.Contains("Alex vendor review run", alexHtml, StringComparison.Ordinal);
        Assert.Contains("Workflow run", alexHtml, StringComparison.Ordinal);
        Assert.Contains("Needs review", alexHtml, StringComparison.Ordinal);
        Assert.DoesNotContain("Sam private pricing run", alexHtml, StringComparison.Ordinal);

        var samHtml = await HistoryHtmlAsync(sam);
        Assert.Contains("Sam private pricing run", samHtml, StringComparison.Ordinal);
        Assert.DoesNotContain("Alex vendor review run", samHtml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RailHasTheHistoryLink_InBothModes()
    {
        var alex = await web.SignedInAsync("alex.rail@example.com");

        foreach (var path in new[] { "/dashboard", "/agents" })
        {
            var html = await alex.GetStringAsync(new Uri(path, UriKind.Relative));
            Assert.Contains("History →", html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void KindIconsAndLabels_CoverEveryKind()
    {
        foreach (var kind in SessionKind.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(SessionKindDisplay.Label(kind)));
            Assert.False(string.IsNullOrWhiteSpace(SessionKindDisplay.Icon(kind)));
        }
        Assert.Equal("Team run", SessionKindDisplay.Label(SessionKind.Team));
    }
}
