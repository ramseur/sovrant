using System.Text.Json;
using Sovrant.Runtime.Session;

namespace Sovrant.Client.Remote;

/// <summary>
/// <see cref="ISessionStore"/> implementation backed by the Sovrant server REST API.
/// </summary>
public sealed class RemoteSessionStore : ISessionStore
{
    private readonly HttpClient _http;

    public RemoteSessionStore(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient("SovrantApi");
    }

    public Task AppendAsync(string sessionId, SessionEntry entry, string? ownerUserId = null, CancellationToken ct = default)
    {
        // The server handles appends internally during RunTurnAsync — this is a no-op
        // in remote mode since the client doesn't directly write session entries.
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<SessionEntry>> LoadAsync(string sessionId, string? ownerUserId = null, CancellationToken ct = default)
    {
        var response = await _http.GetAsync(new Uri($"/v1/sessions/{Uri.EscapeDataString(sessionId)}", UriKind.Relative), ct);
        if (!response.IsSuccessStatusCode)
            return [];

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);

        var entries = new List<SessionEntry>();
        if (doc.RootElement.TryGetProperty("entries", out var arr))
        {
            foreach (var item in arr.EnumerateArray())
            {
                var id = item.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString();
                var timestamp = item.TryGetProperty("timestamp", out var ts) ? ts.GetDateTimeOffset() : DateTimeOffset.UtcNow;
                var role = item.GetProperty("role").GetString() ?? "user";
                var content = item.GetProperty("content").GetString() ?? string.Empty;
                entries.Add(new SessionEntry(id, timestamp, role, content));
            }
        }

        return entries;
    }

    public async Task<IReadOnlyList<string>> ListAsync(string? ownerUserId = null, CancellationToken ct = default)
    {
        var response = await _http.GetAsync(new Uri("/v1/sessions", UriKind.Relative), ct);
        if (!response.IsSuccessStatusCode)
            return [];

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);

        var ids = new List<string>();
        if (doc.RootElement.TryGetProperty("sessions", out var arr))
        {
            foreach (var item in arr.EnumerateArray())
            {
                var id = item.GetProperty("session_id").GetString();
                if (id is not null)
                    ids.Add(id);
            }
        }

        return ids;
    }

    public async Task<bool> DeleteAsync(string sessionId, string? ownerUserId = null, CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync(new Uri($"/v1/sessions/{Uri.EscapeDataString(sessionId)}", UriKind.Relative), ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<int> DeleteAllAsync(CancellationToken ct = default)
    {
        var sessions = await ListAsync(ct: ct);
        var count = 0;
        foreach (var id in sessions)
        {
            if (await DeleteAsync(id, ct: ct))
                count++;
        }
        return count;
    }

    public Task<string?> GetOwnerAsync(string sessionId, CancellationToken ct = default)
    {
        // Owner resolution happens server-side; the client doesn't need this.
        return Task.FromResult<string?>(null);
    }

    public async Task SetTitleAsync(string sessionId, string title, string? ownerUserId = null, CancellationToken ct = default)
    {
        using var content = new StringContent(
            JsonSerializer.Serialize(new { title }),
            System.Text.Encoding.UTF8,
            "application/json");
        await _http.PatchAsync(new Uri($"/v1/sessions/{Uri.EscapeDataString(sessionId)}", UriKind.Relative), content, ct);
    }

    public async Task<string?> GetTitleAsync(string sessionId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync(new Uri($"/v1/sessions/{Uri.EscapeDataString(sessionId)}", UriKind.Relative), ct);
        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.TryGetProperty("title", out var t) ? t.GetString() : null;
    }

    public async Task<IReadOnlyList<SessionListItem>> ListWithTitlesAsync(string? ownerUserId = null, CancellationToken ct = default)
    {
        var response = await _http.GetAsync(new Uri("/v1/sessions", UriKind.Relative), ct);
        if (!response.IsSuccessStatusCode)
            return [];

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);

        var summaries = new List<SessionListItem>();
        if (doc.RootElement.TryGetProperty("sessions", out var arr))
        {
            foreach (var item in arr.EnumerateArray())
            {
                // Older servers only send "id"; Phase 133 servers add session_id, folder, and labels.
                var id = (item.TryGetProperty("session_id", out var sid) ? sid : item.GetProperty("id")).GetString();
                if (id is null) continue;
                var title = item.TryGetProperty("title", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
                var updated = item.TryGetProperty("updated_at", out var u) && u.ValueKind == JsonValueKind.String ? u.GetDateTimeOffset() : DateTimeOffset.UtcNow;
                var folderId = item.TryGetProperty("folder_id", out var f) && f.ValueKind == JsonValueKind.String ? f.GetString() : null;
                var agent = item.TryGetProperty("agent_name", out var a) && a.ValueKind == JsonValueKind.String ? a.GetString() : null;
                var isPrivate = item.TryGetProperty("is_private", out var priv) && priv.ValueKind == JsonValueKind.True;
                var labels = item.TryGetProperty("labels", out var l) && l.ValueKind == JsonValueKind.Array
                    ? l.EnumerateArray()
                        .Select(x => new SessionLabel(
                            x.GetProperty("text").GetString() ?? string.Empty,
                            x.TryGetProperty("is_active", out var act) && act.ValueKind == JsonValueKind.True))
                        .ToList()
                    : [];
                var projectId = item.TryGetProperty("project_id", out var pj) && pj.ValueKind == JsonValueKind.String ? pj.GetString() : null;
                // Phase 154 — older servers send neither; they read as a plain chat with no status.
                var kind = item.TryGetProperty("kind", out var k) && k.ValueKind == JsonValueKind.String ? SessionKind.Normalize(k.GetString()) : SessionKind.Chat;
                var runStatus = item.TryGetProperty("run_status", out var rs) && rs.ValueKind == JsonValueKind.String ? rs.GetString() : null;
                summaries.Add(new SessionListItem(id, title, updated, IsPrivate: isPrivate, FolderId: folderId, AgentName: agent, Labels: labels, ProjectId: projectId, Kind: kind, RunStatus: runStatus));
            }
        }
        return summaries;
    }

    public Task<IReadOnlyList<string>?> GetMcpConnectionsAsync(string sessionId, CancellationToken ct = default)
    {
        // Connection gating is enforced server-side; the remote client doesn't read it back.
        return Task.FromResult<IReadOnlyList<string>?>(null);
    }

    public Task SetMcpConnectionsAsync(string sessionId, IReadOnlyList<string>? servers, string? ownerUserId = null, CancellationToken ct = default)
    {
        // The web client passes mcp_connections per-request via the chat completion body,
        // not by mutating server-side session state.
        return Task.CompletedTask;
    }

    public async Task UpdatePrivacyAsync(string sessionId, string ownerUserId, bool isPrivate, CancellationToken ct = default)
    {
        using var content = new StringContent(
            JsonSerializer.Serialize(new { isPrivate }),
            System.Text.Encoding.UTF8,
            "application/json");
        await _http.PatchAsync(new Uri($"/v1/sessions/{Uri.EscapeDataString(sessionId)}/privacy", UriKind.Relative), content, ct);
    }

    public Task<bool?> GetIsPrivateAsync(string sessionId, CancellationToken ct = default)
    {
        // The remote sessions endpoint does not currently surface privacy on
        // its detail payload. Treat unknown as "use the default" (the UI
        // assumes private when null is returned).
        return Task.FromResult<bool?>(null);
    }

    public async Task<IReadOnlyList<SessionListItem>> SearchAsync(string query, string? ownerUserId = null, int limit = 50, CancellationToken ct = default)
    {
        var url = $"/v1/sessions?q={Uri.EscapeDataString(query)}";
        var response = await _http.GetAsync(new Uri(url, UriKind.Relative), ct);
        if (!response.IsSuccessStatusCode)
            return [];

        var json = await response.Content.ReadAsStringAsync(ct);
        var doc = JsonDocument.Parse(json);

        var results = new List<SessionListItem>();
        if (doc.RootElement.TryGetProperty("sessions", out var arr))
        {
            foreach (var item in arr.EnumerateArray())
            {
                var id = item.TryGetProperty("session_id", out var sid) ? sid.GetString()
                       : item.TryGetProperty("sessionId", out var sid2) ? sid2.GetString()
                       : null;
                if (id is null) continue;
                var title = item.TryGetProperty("title", out var t) ? t.GetString() : null;
                var updated = item.TryGetProperty("updated_at", out var u) ? u.GetDateTimeOffset()
                            : item.TryGetProperty("updatedAt", out var u2) ? u2.GetDateTimeOffset()
                            : DateTimeOffset.UtcNow;
                results.Add(new SessionListItem(id, title, updated));
            }
        }
        return results;
    }

    public Task SetAgentNameAsync(string sessionId, string agentName, string? ownerUserId = null, CancellationToken ct = default)
        => Task.CompletedTask;

    public Task<string?> GetAgentNameAsync(string sessionId, CancellationToken ct = default)
        => Task.FromResult<string?>(null);
}
