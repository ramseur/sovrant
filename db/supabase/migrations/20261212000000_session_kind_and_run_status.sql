-- One session list (roadmap Phase 154) - mirrors the V051 block in db/postgres/PostgresSchema.sql (used by Sovrant's
-- built-in Postgres/Supabase initializer) and V051__session_kind_and_run_status.sql (SQLite). Additive only.
--
-- This file is not read by any Sovrant runtime code - it exists for anyone who set up their Supabase project via the
-- Supabase CLI's own migration history instead of Sovrant's built-in "Initialize" action. Every statement is guarded,
-- so it is safe to apply on a project that already picked these objects up through PostgresSchema.sql.

-- Phase 154 (V051 in SQLite): what a conversation is, and the run status mirrored onto run conversations.
-- kind: chat | agent | team | swarm | workflow | webhook. run_status: running | waiting | done | failed | cancelled.
ALTER TABLE sessions ADD COLUMN IF NOT EXISTS kind TEXT NOT NULL DEFAULT 'chat';
ALTER TABLE sessions ADD COLUMN IF NOT EXISTS run_status TEXT;
CREATE INDEX IF NOT EXISTS ix_sessions_kind ON sessions(user_id, kind, updated_at);
UPDATE sessions SET kind = 'webhook' WHERE kind = 'chat' AND session_id LIKE 'webhook:%';
UPDATE sessions SET kind = 'agent' WHERE kind = 'chat' AND agent_name IS NOT NULL AND agent_name <> '';
