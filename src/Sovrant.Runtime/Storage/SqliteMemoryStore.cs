using Sovrant.Runtime.Paging;
using System.Globalization;
using System.Text.Json;
using Sovrant.Runtime.Memory;

namespace Sovrant.Runtime.Storage;

/// <summary>
/// SQLite-backed memory store for session summaries, learned patterns, and instincts.
/// </summary>
internal sealed class SqliteMemoryStore(ISqliteConnectionFactory connectionFactory) : IMemoryStore
{
    private static readonly JsonSerializerOptions s_json = new() { WriteIndented = false };

    // ── Session Summaries ──────────────────────────────────────────────────

    public async Task SaveSummaryAsync(SessionSummary summary, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT OR REPLACE INTO session_summaries
                (session_id, project, started_at, ended_at, tasks, tools_used, files_modified,
                 outcome, total_input_tokens, total_output_tokens, turn_count, error_count, owner_user_id)
            VALUES ($sid, $proj, $start, $end, $tasks, $tools, $files,
                    $outcome, $in, $out, $turns, $errors, $uid)
            """;
        cmd.Parameters.AddWithValue("$sid", summary.SessionId);
        cmd.Parameters.AddWithValue("$proj", summary.Project);
        cmd.Parameters.AddWithValue("$start", summary.StartedAt.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$end", summary.EndedAt.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$tasks", JsonSerializer.Serialize(summary.Tasks, s_json));
        cmd.Parameters.AddWithValue("$tools", JsonSerializer.Serialize(summary.ToolsUsed, s_json));
        cmd.Parameters.AddWithValue("$files", JsonSerializer.Serialize(summary.FilesModified, s_json));
        cmd.Parameters.AddWithValue("$outcome", summary.Outcome.ToString());
        cmd.Parameters.AddWithValue("$in", summary.TotalInputTokens);
        cmd.Parameters.AddWithValue("$out", summary.TotalOutputTokens);
        cmd.Parameters.AddWithValue("$turns", summary.TurnCount);
        cmd.Parameters.AddWithValue("$errors", summary.ErrorCount);
        cmd.Parameters.AddWithValue("$uid", summary.OwnerUserId);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<SessionSummary>> LoadSummariesAsync(string project, int maxCount = 5, string? ownerUserId = null, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        var userFilter = ownerUserId is not null ? "AND (owner_user_id = '' OR owner_user_id = $uid)" : string.Empty;
        cmd.CommandText = $"""
            SELECT session_id, project, started_at, ended_at, tasks, tools_used, files_modified,
                   outcome, total_input_tokens, total_output_tokens, turn_count, error_count, owner_user_id
            FROM session_summaries
            WHERE project = $proj {userFilter}
            ORDER BY ended_at DESC
            LIMIT $limit
            """;
        cmd.Parameters.AddWithValue("$proj", project);
        cmd.Parameters.AddWithValue("$limit", maxCount);
        if (ownerUserId is not null)
            cmd.Parameters.AddWithValue("$uid", ownerUserId);

        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        var results = new List<SessionSummary>();
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            results.Add(new SessionSummary
            {
                SessionId = reader.GetString(0),
                Project = reader.GetString(1),
                StartedAt = DateTimeOffset.Parse(reader.GetString(2), CultureInfo.InvariantCulture),
                EndedAt = DateTimeOffset.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                Tasks = JsonSerializer.Deserialize<List<string>>(reader.GetString(4)) ?? [],
                ToolsUsed = JsonSerializer.Deserialize<List<string>>(reader.GetString(5)) ?? [],
                FilesModified = JsonSerializer.Deserialize<List<string>>(reader.GetString(6)) ?? [],
                Outcome = Enum.TryParse<SessionOutcome>(reader.GetString(7), out var o) ? o : SessionOutcome.Unknown,
                TotalInputTokens = reader.GetInt32(8),
                TotalOutputTokens = reader.GetInt32(9),
                TurnCount = reader.GetInt32(10),
                ErrorCount = reader.GetInt32(11),
                OwnerUserId = reader.GetString(12),
            });
        }

        return results;
    }

    // ── Learned Patterns ───────────────────────────────────────────────────

    public async Task SavePatternAsync(LearnedPattern pattern, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT OR REPLACE INTO learned_patterns (id, pattern, project, source_session, confidence, created_at, last_used, owner_user_id)
            VALUES ($id, $pattern, $proj, $src, $conf, $created, $used, $uid)
            """;
        cmd.Parameters.AddWithValue("$id", pattern.Id);
        cmd.Parameters.AddWithValue("$pattern", pattern.Pattern);
        cmd.Parameters.AddWithValue("$proj", pattern.Project);
        cmd.Parameters.AddWithValue("$src", (object?)pattern.SourceSession ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$conf", pattern.Confidence);
        cmd.Parameters.AddWithValue("$created", pattern.CreatedAt.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$used", pattern.LastUsed.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$uid", pattern.OwnerUserId);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<LearnedPattern>> LoadPatternsAsync(string project, string? ownerUserId = null, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        var userFilter = ownerUserId is not null ? "AND (owner_user_id = '' OR owner_user_id = $uid)" : string.Empty;
        cmd.CommandText = $"""
            SELECT id, pattern, project, source_session, confidence, created_at, last_used, owner_user_id
            FROM learned_patterns
            WHERE project = $proj {userFilter}
            ORDER BY confidence DESC
            """;
        cmd.Parameters.AddWithValue("$proj", project);
        if (ownerUserId is not null)
            cmd.Parameters.AddWithValue("$uid", ownerUserId);

        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        var results = new List<LearnedPattern>();
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            results.Add(new LearnedPattern
            {
                Id = reader.GetString(0),
                Pattern = reader.GetString(1),
                Project = reader.GetString(2),
                SourceSession = await reader.IsDBNullAsync(3, ct).ConfigureAwait(false) ? null : reader.GetString(3),
                Confidence = reader.GetDouble(4),
                CreatedAt = DateTimeOffset.Parse(reader.GetString(5), CultureInfo.InvariantCulture),
                LastUsed = DateTimeOffset.Parse(reader.GetString(6), CultureInfo.InvariantCulture),
                OwnerUserId = reader.GetString(7),
            });
        }

        return results;
    }

    public async Task<PagedResult<LearnedPattern>> PagePatternsAsync(string project, PageRequest page, string? ownerUserId = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        using var connection = connectionFactory.CreateConnection();
        var where = new List<string> { "project = $proj" };
        if (ownerUserId is not null) where.Add("(owner_user_id = '' OR owner_user_id = $uid)");
        if (page.SafeSearch is not null) where.Add("pattern LIKE $q ESCAPE '\\'");
        var filter = string.Join(" AND ", where);

        int total;
        using (var count = connection.CreateCommand())
        {
#pragma warning disable CA2100 // the WHERE clause is built from fixed fragments; every value is a bound parameter
            count.CommandText = $"SELECT COUNT(*) FROM learned_patterns WHERE {filter}";
#pragma warning restore CA2100
            BindPageFilter(count, project, ownerUserId, page);
            total = Convert.ToInt32(await count.ExecuteScalarAsync(ct).ConfigureAwait(false), CultureInfo.InvariantCulture);
        }

        using var cmd = connection.CreateCommand();
#pragma warning disable CA2100
        cmd.CommandText = $"""
            SELECT id, pattern, project, source_session, confidence, created_at, last_used, owner_user_id
            FROM learned_patterns WHERE {filter}
            ORDER BY confidence DESC, created_at DESC LIMIT $limit OFFSET $offset
            """;
#pragma warning restore CA2100
        BindPageFilter(cmd, project, ownerUserId, page);
        cmd.Parameters.AddWithValue("$limit", page.SafeLimit);
        cmd.Parameters.AddWithValue("$offset", page.SafeOffset);

        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        var items = new List<LearnedPattern>();
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            items.Add(new LearnedPattern
            {
                Id = reader.GetString(0),
                Pattern = reader.GetString(1),
                Project = reader.GetString(2),
                SourceSession = await reader.IsDBNullAsync(3, ct).ConfigureAwait(false) ? null : reader.GetString(3),
                Confidence = reader.GetDouble(4),
                CreatedAt = DateTimeOffset.Parse(reader.GetString(5), CultureInfo.InvariantCulture),
                LastUsed = DateTimeOffset.Parse(reader.GetString(6), CultureInfo.InvariantCulture),
                OwnerUserId = reader.GetString(7),
            });
        }
        return new PagedResult<LearnedPattern>(items, total);
    }

    public async Task<PagedResult<Instinct>> PageInstinctsAsync(PageRequest page, string? ownerUserId = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        using var connection = connectionFactory.CreateConnection();
        var where = new List<string> { "confidence >= $min" };
        if (ownerUserId is not null) where.Add("(owner_user_id = '' OR owner_user_id = $uid)");
        if (page.SafeSearch is not null) where.Add("(trigger LIKE $q ESCAPE '\\' OR action LIKE $q ESCAPE '\\')");
        var filter = string.Join(" AND ", where);

        void Bind(Microsoft.Data.Sqlite.SqliteCommand c)
        {
            c.Parameters.AddWithValue("$min", Instinct.PruneThreshold);
            if (ownerUserId is not null) c.Parameters.AddWithValue("$uid", ownerUserId);
            if (page.SafeSearch is not null) c.Parameters.AddWithValue("$q", SqlLike.Contains(page.SafeSearch));
        }

        int total;
        using (var count = connection.CreateCommand())
        {
#pragma warning disable CA2100
            count.CommandText = $"SELECT COUNT(*) FROM instincts WHERE {filter}";
#pragma warning restore CA2100
            Bind(count);
            total = Convert.ToInt32(await count.ExecuteScalarAsync(ct).ConfigureAwait(false), CultureInfo.InvariantCulture);
        }

        using var cmd = connection.CreateCommand();
#pragma warning disable CA2100
        cmd.CommandText = $"""
            SELECT id, trigger, action, confidence, evidence, created_at, updated_at, owner_user_id
            FROM instincts WHERE {filter}
            ORDER BY confidence DESC, created_at DESC LIMIT $limit OFFSET $offset
            """;
#pragma warning restore CA2100
        Bind(cmd);
        cmd.Parameters.AddWithValue("$limit", page.SafeLimit);
        cmd.Parameters.AddWithValue("$offset", page.SafeOffset);

        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        var items = new List<Instinct>();
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            items.Add(new Instinct
            {
                Id = reader.GetString(0),
                Trigger = reader.GetString(1),
                Action = reader.GetString(2),
                Confidence = reader.GetDouble(3),
                Evidence = JsonSerializer.Deserialize<List<string>>(reader.GetString(4)) ?? [],
                CreatedAt = DateTimeOffset.Parse(reader.GetString(5), CultureInfo.InvariantCulture),
                UpdatedAt = DateTimeOffset.Parse(reader.GetString(6), CultureInfo.InvariantCulture),
                OwnerUserId = reader.GetString(7),
            });
        }
        return new PagedResult<Instinct>(items, total);
    }

    public async Task<PagedResult<SessionSummary>> PageSummariesAsync(string project, PageRequest page, string? ownerUserId = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        using var connection = connectionFactory.CreateConnection();
        var where = new List<string> { "project = $proj" };
        if (ownerUserId is not null) where.Add("(owner_user_id = '' OR owner_user_id = $uid)");
        if (page.SafeSearch is not null) where.Add("(session_id LIKE $q ESCAPE '\\' OR tasks LIKE $q ESCAPE '\\')");
        var filter = string.Join(" AND ", where);

        int total;
        using (var count = connection.CreateCommand())
        {
#pragma warning disable CA2100
            count.CommandText = $"SELECT COUNT(*) FROM session_summaries WHERE {filter}";
#pragma warning restore CA2100
            BindPageFilter(count, project, ownerUserId, page);
            total = Convert.ToInt32(await count.ExecuteScalarAsync(ct).ConfigureAwait(false), CultureInfo.InvariantCulture);
        }

        using var cmd = connection.CreateCommand();
#pragma warning disable CA2100
        cmd.CommandText = $"""
            SELECT session_id, project, started_at, ended_at, tasks, tools_used, files_modified,
                   outcome, total_input_tokens, total_output_tokens, turn_count, error_count, owner_user_id
            FROM session_summaries WHERE {filter}
            ORDER BY ended_at DESC LIMIT $limit OFFSET $offset
            """;
#pragma warning restore CA2100
        BindPageFilter(cmd, project, ownerUserId, page);
        cmd.Parameters.AddWithValue("$limit", page.SafeLimit);
        cmd.Parameters.AddWithValue("$offset", page.SafeOffset);

        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        var items = new List<SessionSummary>();
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            items.Add(new SessionSummary
            {
                SessionId = reader.GetString(0),
                Project = reader.GetString(1),
                StartedAt = DateTimeOffset.Parse(reader.GetString(2), CultureInfo.InvariantCulture),
                EndedAt = DateTimeOffset.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                Tasks = JsonSerializer.Deserialize<List<string>>(reader.GetString(4)) ?? [],
                ToolsUsed = JsonSerializer.Deserialize<List<string>>(reader.GetString(5)) ?? [],
                FilesModified = JsonSerializer.Deserialize<List<string>>(reader.GetString(6)) ?? [],
                Outcome = Enum.TryParse<SessionOutcome>(reader.GetString(7), out var o) ? o : SessionOutcome.Unknown,
                TotalInputTokens = reader.GetInt32(8),
                TotalOutputTokens = reader.GetInt32(9),
                TurnCount = reader.GetInt32(10),
                ErrorCount = reader.GetInt32(11),
                OwnerUserId = reader.GetString(12),
            });
        }
        return new PagedResult<SessionSummary>(items, total);
    }

    /// <summary>Binds the parameters the project / owner / search filters of the paged queries use.</summary>
    private static void BindPageFilter(Microsoft.Data.Sqlite.SqliteCommand cmd, string project, string? ownerUserId, PageRequest page)
    {
        cmd.Parameters.AddWithValue("$proj", project);
        if (ownerUserId is not null) cmd.Parameters.AddWithValue("$uid", ownerUserId);
        if (page.SafeSearch is not null) cmd.Parameters.AddWithValue("$q", SqlLike.Contains(page.SafeSearch));
    }

    public async Task RemovePatternAsync(string id, string project, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM learned_patterns WHERE id = $id AND project = $proj";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$proj", project);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    // ── Instincts ──────────────────────────────────────────────────────────

    public async Task SaveInstinctAsync(Instinct instinct, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT OR REPLACE INTO instincts (id, trigger, action, confidence, evidence, created_at, updated_at, owner_user_id)
            VALUES ($id, $trigger, $action, $conf, $evidence, $created, $updated, $uid)
            """;
        cmd.Parameters.AddWithValue("$id", instinct.Id);
        cmd.Parameters.AddWithValue("$trigger", instinct.Trigger);
        cmd.Parameters.AddWithValue("$action", instinct.Action);
        cmd.Parameters.AddWithValue("$conf", instinct.Confidence);
        cmd.Parameters.AddWithValue("$evidence", JsonSerializer.Serialize(instinct.Evidence, s_json));
        cmd.Parameters.AddWithValue("$created", instinct.CreatedAt.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$updated", instinct.UpdatedAt.ToString("o", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$uid", instinct.OwnerUserId);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Instinct>> LoadInstinctsAsync(double minConfidence = Instinct.PruneThreshold, string? ownerUserId = null, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        var userFilter = ownerUserId is not null ? "AND (owner_user_id = '' OR owner_user_id = $uid)" : string.Empty;
        cmd.CommandText = $"""
            SELECT id, trigger, action, confidence, evidence, created_at, updated_at, owner_user_id
            FROM instincts
            WHERE confidence >= $min {userFilter}
            ORDER BY confidence DESC
            """;
        cmd.Parameters.AddWithValue("$min", minConfidence);
        if (ownerUserId is not null)
            cmd.Parameters.AddWithValue("$uid", ownerUserId);

        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        var results = new List<Instinct>();
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
        {
            results.Add(new Instinct
            {
                Id = reader.GetString(0),
                Trigger = reader.GetString(1),
                Action = reader.GetString(2),
                Confidence = reader.GetDouble(3),
                Evidence = JsonSerializer.Deserialize<List<string>>(reader.GetString(4)) ?? [],
                CreatedAt = DateTimeOffset.Parse(reader.GetString(5), CultureInfo.InvariantCulture),
                UpdatedAt = DateTimeOffset.Parse(reader.GetString(6), CultureInfo.InvariantCulture),
                OwnerUserId = reader.GetString(7),
            });
        }

        return results;
    }

    public async Task ReinforceInstinctAsync(string id, string evidence, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE instincts
            SET confidence = MIN(confidence + $delta, 1.0),
                evidence = json_insert(evidence, '$[#]', $ev),
                updated_at = strftime('%Y-%m-%dT%H:%M:%fZ', 'now')
            WHERE id = $id
            """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$delta", Instinct.ReinforcementDelta);
        cmd.Parameters.AddWithValue("$ev", evidence);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task CorrectInstinctAsync(string id, string evidence, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();

        // Update confidence and add evidence.
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE instincts
            SET confidence = MAX(confidence - $delta, 0.0),
                evidence = json_insert(evidence, '$[#]', $ev),
                updated_at = strftime('%Y-%m-%dT%H:%M:%fZ', 'now')
            WHERE id = $id
            """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$delta", Instinct.CorrectionDelta);
        cmd.Parameters.AddWithValue("$ev", evidence);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);

        // Prune if below threshold.
        using var prune = connection.CreateCommand();
        prune.CommandText = "DELETE FROM instincts WHERE id = $id AND confidence < $min";
        prune.Parameters.AddWithValue("$id", id);
        prune.Parameters.AddWithValue("$min", Instinct.PruneThreshold);
        await prune.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task RemoveInstinctAsync(string id, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM instincts WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    public async Task<int> PruneInstinctsAsync(double threshold = Instinct.PruneThreshold, CancellationToken ct = default)
    {
        using var connection = connectionFactory.CreateConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM instincts WHERE confidence < $threshold";
        cmd.Parameters.AddWithValue("$threshold", threshold);
        return await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }
}
