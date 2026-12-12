using System.Reflection;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging.Abstractions;
using Sovrant.Runtime.Storage;

namespace Sovrant.Runtime.Tests.Storage;

/// <summary>
/// Phase 42.5 — proves that a database created at an older schema version
/// survives an in-place upgrade to the current version with all user data
/// intact. Without these tests, the migration runner's "additive only"
/// design is an unverified claim.
/// </summary>
public sealed class OldDbUpgradeTests : IAsyncDisposable
{
    private readonly string _dbPath;

    public OldDbUpgradeTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"sovrant_upgrade_{Guid.NewGuid():N}.db");
    }

    public ValueTask DisposeAsync()
    {
        foreach (var suffix in new[] { "", "-wal", "-shm", ".bak-5", ".bak-0" })
        {
            var p = _dbPath + suffix;
            if (File.Exists(p))
            {
                try { File.Delete(p); }
                catch (IOException) { }
            }
        }
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task UpgradeFromV005_PreservesSessionsAuditAndUsage()
    {
        // ── Build a V005-era database ─────────────────────────────────────
        // V005 is the last schema version before workspaces/projects
        // (V006/V007) and before the orphan backfill (V008). Pre-V006
        // sessions had no workspace_id column — but migrations are
        // additive, so V006 adds the column with default '' rather than
        // rewriting old rows. We simulate a real V005 install by applying
        // V001..V005 by hand, inserting data with the V005 shape, then
        // running InitializeAsync to carry the DB up to current.
        ApplyMigrationsUpTo(5);
        SeedV005EraData();

        // ── Run the real initializer on the existing file ────────────────
        var provider = new SqliteStorageProvider(
            NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        await provider.InitializeAsync();
        Assert.Equal(51, provider.SchemaVersion);

        // ── Verify V005-era data survived ────────────────────────────────
        using var conn = ((ISqliteConnectionFactory)provider).CreateConnection();

        // Users: alice and bob still exist
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM users WHERE user_id IN ('alice','bob')";
            Assert.Equal(2L, (long)cmd.ExecuteScalar()!);
        }

        // Sessions: the 3 V005-era rows still exist, now carrying the new
        // workspace_id column (value defaults to '' per V006).
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT session_id, user_id FROM sessions ORDER BY session_id";
            using var r = cmd.ExecuteReader();
            var sessions = new List<(string sid, string uid)>();
            while (r.Read()) sessions.Add((r.GetString(0), r.GetString(1)));
            Assert.Equal(3, sessions.Count);
            Assert.Contains(sessions, s => s.sid == "s_alice_1" && s.uid == "alice");
            Assert.Contains(sessions, s => s.sid == "s_bob_1" && s.uid == "bob");
            Assert.Contains(sessions, s => s.sid == "s_bob_2" && s.uid == "bob");
        }

        // Session entries survive (content-level row preservation)
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM session_entries WHERE session_id = 's_alice_1'";
            Assert.Equal(2L, (long)cmd.ExecuteScalar()!);
        }

        // Token usage survives
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT SUM(input_tokens), SUM(output_tokens) FROM token_usage";
            using var r = cmd.ExecuteReader();
            Assert.True(r.Read());
            Assert.Equal(300L, r.GetInt64(0));
            Assert.Equal(150L, r.GetInt64(1));
        }

        // Audit bash survives
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM audit_bash";
            Assert.Equal(2L, (long)cmd.ExecuteScalar()!);
        }

        // ── Verify V006/V007 tables were created by the upgrade ──────────
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = """
                SELECT name FROM sqlite_master WHERE type='table'
                AND name IN ('workspaces', 'workspace_members', 'projects')
                ORDER BY name
                """;
            using var r = cmd.ExecuteReader();
            var tables = new List<string>();
            while (r.Read()) tables.Add(r.GetString(0));
            Assert.Equal(new[] { "projects", "workspace_members", "workspaces" }, tables);
        }

        await provider.DisposeAsync();
    }

    [Fact]
    public async Task UpgradeFromV005_WithBackupFlag_WritesBackupFile()
    {
        // Phase 42.5 — SOVRANT_DB_BACKUP_ON_UPGRADE=true must produce
        // {dbPath}.bak-{oldVersion} before the migration runner touches
        // the DB. The stamped version is the *pre-migration* one (V005),
        // not the post-migration one, so a rollback copies the right file
        // back.
        ApplyMigrationsUpTo(5);
        SeedV005EraData();

        Environment.SetEnvironmentVariable("SOVRANT_DB_BACKUP_ON_UPGRADE", "true");
        try
        {
            var provider = new SqliteStorageProvider(
                NullLogger<SqliteStorageProvider>.Instance, _dbPath);
            await provider.InitializeAsync();
            Assert.Equal(51, provider.SchemaVersion);
            await provider.DisposeAsync();
        }
        finally
        {
            Environment.SetEnvironmentVariable("SOVRANT_DB_BACKUP_ON_UPGRADE", null);
        }

        var backupPath = $"{_dbPath}.bak-5";
        Assert.True(File.Exists(backupPath), $"Expected backup at {backupPath}");

        // The backup should contain V005-era data and be at schema v5.
        using var conn = new SqliteConnection($"Data Source={backupPath};Mode=ReadOnly");
        conn.Open();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT MAX(version) FROM schema_version";
            Assert.Equal(5L, Convert.ToInt64(cmd.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture));
        }
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM sessions";
            Assert.Equal(3L, (long)cmd.ExecuteScalar()!);
        }
        conn.Close();

        // Clean up the backup file.
        try { File.Delete(backupPath); } catch (IOException) { }
    }

    [Fact]
    public async Task FreshInstall_WithBackupFlag_DoesNotWriteBackup()
    {
        // On a fresh install there's nothing meaningful to back up —
        // the file is brand new and holds only an empty schema_version
        // row. The flag should be a no-op here (no .bak-0 file).
        Environment.SetEnvironmentVariable("SOVRANT_DB_BACKUP_ON_UPGRADE", "true");
        try
        {
            var provider = new SqliteStorageProvider(
                NullLogger<SqliteStorageProvider>.Instance, _dbPath);
            await provider.InitializeAsync();
            Assert.Equal(51, provider.SchemaVersion);
            await provider.DisposeAsync();
        }
        finally
        {
            Environment.SetEnvironmentVariable("SOVRANT_DB_BACKUP_ON_UPGRADE", null);
        }

        Assert.False(File.Exists($"{_dbPath}.bak-0"));
    }

    [Fact]
    public async Task UpgradeFromV005_SchemaVersionRowsStamped()
    {
        ApplyMigrationsUpTo(5);
        SeedV005EraData();

        var provider = new SqliteStorageProvider(
            NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        await provider.InitializeAsync();

        using var conn = ((ISqliteConnectionFactory)provider).CreateConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT version, checksum FROM schema_version ORDER BY version";
        using var r = cmd.ExecuteReader();
        var rows = new List<(int v, string? c)>();
        while (r.Read())
            rows.Add((r.GetInt32(0), r.IsDBNull(1) ? null : r.GetString(1)));

        // V001..V005 applied manually (no checksum), V006..V051 applied
        // by the real runner (with checksum).
        Assert.Equal(51, rows.Count);
        Assert.All(rows.Where(x => x.v <= 5), x => Assert.Null(x.c));
        Assert.All(rows.Where(x => x.v >= 6), x => Assert.False(string.IsNullOrEmpty(x.c)));

        await provider.DisposeAsync();
    }

    [Fact]
    public async Task UpgradeFromV049_BackfillsVisibility_AndKeepsFoldersAsNoProjectFolders()
    {
        // A V049 install: one project with explicit members (so it already restricted access), one with none (open to the
        // workspace), a folder, and a conversation filed in it.
        ApplyMigrationsUpTo(49);
        using (var conn = new SqliteConnection($"Data Source={_dbPath};Mode=ReadWriteCreate"))
        {
            conn.Open();
            Exec(conn, "INSERT INTO users (user_id, role, status, created_at, updated_at) VALUES ('alex@example.com','user','active','2026-01-01T00:00:00Z','2026-01-01T00:00:00Z')");
            Exec(conn, "INSERT INTO workspaces (workspace_id, type, name, slug, owner_id) VALUES ('ws1','team','Team','team','alex@example.com')");
            Exec(conn, "INSERT INTO projects (project_id, workspace_id, name, slug) VALUES ('p-members','ws1','With members','with-members')");
            Exec(conn, "INSERT INTO projects (project_id, workspace_id, name, slug) VALUES ('p-open','ws1','Open','open')");
            Exec(conn, "INSERT INTO project_members (project_id, user_id, role) VALUES ('p-members','alex@example.com','contributor')");
            Exec(conn, "INSERT INTO session_folders (folder_id, owner_user_id, parent_folder_id, name) VALUES ('f1','alex@example.com',NULL,'Research')");
            Exec(conn, "INSERT INTO sessions (session_id, user_id, folder_id) VALUES ('s1','alex@example.com','f1')");
        }

        var provider = new SqliteStorageProvider(NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        await provider.InitializeAsync();
        Assert.Equal(51, provider.SchemaVersion);

        using var c = ((ISqliteConnectionFactory)provider).CreateConnection();
        Assert.Equal("private", Scalar(c, "SELECT visibility FROM projects WHERE project_id = 'p-members'"));
        Assert.Equal("team", Scalar(c, "SELECT visibility FROM projects WHERE project_id = 'p-open'"));

        // The existing folder is untouched: a top-level "No project" folder, with its conversation still filed in it.
        Assert.Null(Scalar(c, "SELECT project_id FROM session_folders WHERE folder_id = 'f1'"));
        Assert.Equal("f1", Scalar(c, "SELECT folder_id FROM sessions WHERE session_id = 's1'"));

        // The replacement name index allows the same top-level name in a different project, but not twice in one place.
        Exec(c, "INSERT INTO session_folders (folder_id, owner_user_id, parent_folder_id, name, project_id) VALUES ('f2','alex@example.com',NULL,'research','p-open')");
        Assert.Throws<SqliteException>(() => Exec(c, "INSERT INTO session_folders (folder_id, owner_user_id, parent_folder_id, name, project_id) VALUES ('f3','alex@example.com',NULL,'RESEARCH','p-open')"));
        Assert.Throws<SqliteException>(() => Exec(c, "INSERT INTO session_folders (folder_id, owner_user_id, parent_folder_id, name) VALUES ('f4','alex@example.com',NULL,'RESEARCH')"));

        await provider.DisposeAsync();
    }

    [Fact]
    public async Task UpgradeFromV050_BackfillsSessionKindAndRunStatus()
    {
        // A V050 install with one of each kind of conversation, plus a chat that merely launched a swarm and a workflow
        // linked to an existing chat (both stay 'chat').
        ApplyMigrationsUpTo(50);
        using (var conn = new SqliteConnection($"Data Source={_dbPath};Mode=ReadWriteCreate"))
        {
            conn.Open();
            Exec(conn, "INSERT INTO users (user_id, role, status, created_at, updated_at) VALUES ('alex@example.com','user','active','2026-01-01T00:00:00Z','2026-01-01T00:00:00Z')");
            foreach (var id in new[] { "plain", "webhook:github:alex", "swarm-run", "team-run", "adhoc-run", "wf-own", "wf-chat", "agent-chat", "launcher" })
                Exec(conn, $"INSERT INTO sessions (session_id, user_id) VALUES ('{id}','alex@example.com')");
            Exec(conn, "UPDATE sessions SET agent_name = 'researcher' WHERE session_id = 'agent-chat'");

            // agent_runs: top-level runs whose id is their conversation, and a run launched from a chat.
            Exec(conn, "INSERT INTO agent_runs (run_id, workspace_id, user_id, kind, status, session_id) VALUES ('swarm-run','w','alex@example.com','swarm','succeeded','swarm-run')");
            Exec(conn, "INSERT INTO agent_runs (run_id, workspace_id, user_id, kind, status, session_id) VALUES ('team-run','w','alex@example.com','delegation','running','team-run')");
            Exec(conn, "INSERT INTO agent_runs (run_id, workspace_id, user_id, kind, status) VALUES ('adhoc-run','w','alex@example.com','adhoc-template','failed')");
            Exec(conn, "INSERT INTO agent_runs (run_id, workspace_id, user_id, kind, status, session_id) VALUES ('child-run','w','alex@example.com','swarm','running','launcher')");

            // workflows: one owning its conversation, one linked to an existing chat.
            Exec(conn, "INSERT INTO workflows (id, goal, status, session_id) VALUES ('wf-own','g','awaiting_human','wf-own')");
            Exec(conn, "INSERT INTO workflows (id, goal, status, session_id) VALUES ('wf-linked','g','running','wf-chat')");
        }

        var provider = new SqliteStorageProvider(NullLogger<SqliteStorageProvider>.Instance, _dbPath);
        await provider.InitializeAsync();
        Assert.Equal(51, provider.SchemaVersion);

        using var c = ((ISqliteConnectionFactory)provider).CreateConnection();
        string? Kind(string id) => Scalar(c, $"SELECT kind FROM sessions WHERE session_id = '{id}'");
        string? Status(string id) => Scalar(c, $"SELECT run_status FROM sessions WHERE session_id = '{id}'");

        Assert.Equal("chat", Kind("plain"));
        Assert.Equal("webhook", Kind("webhook:github:alex"));
        Assert.Equal("swarm", Kind("swarm-run"));
        Assert.Equal("team", Kind("team-run"));
        Assert.Equal("agent", Kind("adhoc-run"));   // an ad-hoc agent run's own conversation
        Assert.Equal("agent", Kind("agent-chat"));  // a chat bound to an agent
        Assert.Equal("failed", Status("adhoc-run"));
        Assert.Equal("workflow", Kind("wf-own"));
        Assert.Equal("chat", Kind("wf-chat"));    // a workflow linked to a chat does not make it a workflow conversation
        Assert.Equal("chat", Kind("launcher"));   // a chat that launched a swarm stays a chat

        Assert.Equal("done", Status("swarm-run"));
        Assert.Equal("running", Status("team-run"));
        Assert.Equal("waiting", Status("wf-own"));
        Assert.Null(Status("plain"));
        Assert.Null(Status("launcher"));

        await provider.DisposeAsync();
    }

    private static void Exec(SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    private static string? Scalar(SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar() is { } v and not DBNull ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) : null;
    }

    // ── Helpers ──────────────────────────────────────────────────────────

    /// <summary>
    /// Applies V001..V{maxVersion} directly against a fresh DB file,
    /// stamping schema_version as if they had been applied normally but
    /// without a checksum (to match pre-Phase-42.5 behavior on legacy
    /// rows, and to avoid drift detection tripping on our simulated-old
    /// install).
    /// </summary>
    private void ApplyMigrationsUpTo(int maxVersion)
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath};Mode=ReadWriteCreate");
        conn.Open();

        using (var pragmas = conn.CreateCommand())
        {
            pragmas.CommandText = """
                PRAGMA journal_mode = WAL;
                PRAGMA foreign_keys = ON;
                """;
            pragmas.ExecuteNonQuery();
        }

        // Create schema_version table the way MigrationRunner does.
        using (var vt = conn.CreateCommand())
        {
            vt.CommandText = """
                CREATE TABLE IF NOT EXISTS schema_version (
                    version     INTEGER PRIMARY KEY,
                    description TEXT    NOT NULL,
                    applied_at  TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ', 'now')),
                    checksum    TEXT
                )
                """;
            vt.ExecuteNonQuery();
        }

        var assembly = typeof(MigrationRunner).Assembly;
        var prefix = "Sovrant.Runtime.Storage.Migrations.";

        for (int v = 1; v <= maxVersion; v++)
        {
            var resName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.StartsWith($"{prefix}V{v:D3}__", StringComparison.Ordinal));
            Assert.NotNull(resName);

            using var stream = assembly.GetManifestResourceStream(resName)!;
            using var reader = new StreamReader(stream);
            var sql = reader.ReadToEnd();

            using var tx = conn.BeginTransaction();
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            using (var record = conn.CreateCommand())
            {
                record.Transaction = tx;
                // Leave checksum NULL — represents a legacy install that
                // predates Phase 42.5's checksum stamping.
                record.CommandText = "INSERT INTO schema_version (version, description) VALUES ($v, $d)";
                record.Parameters.AddWithValue("$v", v);
                record.Parameters.AddWithValue("$d", $"legacy-v{v}");
                record.ExecuteNonQuery();
            }
            tx.Commit();
        }
    }

    /// <summary>
    /// Inserts rows that reflect the V005-era schema: users, sessions,
    /// session_entries, token_usage, audit_bash.
    /// </summary>
    private void SeedV005EraData()
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath};Mode=ReadWriteCreate");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO users (user_id, username, role, status)
            VALUES ('alice', 'alice', 'user', 'active'),
                   ('bob',   'bob',   'user', 'active');

            INSERT INTO sessions (session_id, user_id, status)
            VALUES ('s_alice_1', 'alice', 'ended'),
                   ('s_bob_1',   'bob',   'ended'),
                   ('s_bob_2',   'bob',   'active');

            INSERT INTO session_entries (session_id, entry_uid, timestamp, role, content)
            VALUES ('s_alice_1', 'e1', strftime('%Y-%m-%dT%H:%M:%fZ','now'), 'user',      'Hi'),
                   ('s_alice_1', 'e2', strftime('%Y-%m-%dT%H:%M:%fZ','now'), 'assistant', 'Hello');

            INSERT INTO token_usage (session_id, user_id, model, input_tokens, output_tokens)
            VALUES ('s_alice_1', 'alice', 'gpt-4o', 100, 50),
                   ('s_bob_1',   'bob',   'gpt-4o', 200, 100);

            INSERT INTO audit_bash (timestamp, command, session_id, exit_code)
            VALUES (strftime('%Y-%m-%dT%H:%M:%fZ','now'), 'ls',  's_alice_1', 0),
                   (strftime('%Y-%m-%dT%H:%M:%fZ','now'), 'pwd', 's_bob_1',   0);
            """;
        cmd.ExecuteNonQuery();
    }
}
