-- V051: one session list (roadmap Phase 154). Additive only.
--
-- sessions.kind records what a conversation IS, so History can filter and page by kind in SQL (sessions can
-- live on Postgres while agent_runs and workflows stay in SQLite, so the kind can't be a cross-store join):
--   chat | agent | team | swarm | workflow | webhook
-- It is the conversation's origin. A chat that later launches a swarm or links a workflow stays 'chat'; the
-- sidebar labels (Phase 133) are still derived live and are unchanged. New rows default to 'chat'; webhook
-- conversations are recognised by their id at creation and run conversations are stamped by their creator.
--
-- sessions.run_status mirrors the run behind a run conversation, for the status dot and the History status
-- filter: running | waiting | done | failed | cancelled. NULL for chats, agent-scoped chats and webhooks.
ALTER TABLE sessions ADD COLUMN kind TEXT NOT NULL DEFAULT 'chat';
ALTER TABLE sessions ADD COLUMN run_status TEXT;
CREATE INDEX ix_sessions_kind ON sessions(user_id, kind, updated_at);

-- ── Backfill (existing rows) ────────────────────────────────────────────────
-- Order matters: each step only touches rows still 'chat'.

-- Webhook conversations: webhook:{source}:{user}.
UPDATE sessions SET kind = 'webhook' WHERE kind = 'chat' AND session_id LIKE 'webhook:%';

-- Run conversations: the conversation id is the run id.
UPDATE sessions SET kind = 'swarm'
 WHERE kind = 'chat'
   AND session_id IN (SELECT run_id FROM agent_runs WHERE kind IN ('swarm', 'swarm-task'));
UPDATE sessions SET kind = 'team'
 WHERE kind = 'chat'
   AND session_id IN (SELECT run_id FROM agent_runs WHERE kind = 'delegation');
UPDATE sessions SET kind = 'agent'
 WHERE kind = 'chat'
   AND session_id IN (SELECT run_id FROM agent_runs WHERE kind = 'adhoc-template');

-- Workflows that own their conversation (session_id unset, or equal to the workflow id). A workflow linked to
-- an existing chat leaves that chat as 'chat'.
UPDATE sessions SET kind = 'workflow'
 WHERE kind = 'chat'
   AND session_id IN (SELECT id FROM workflows WHERE session_id IS NULL OR session_id = id);

-- Chats bound to an agent.
UPDATE sessions SET kind = 'agent' WHERE kind = 'chat' AND agent_name IS NOT NULL AND agent_name <> '';

-- ── run_status for run conversations ────────────────────────────────────────
UPDATE sessions SET run_status = (
    SELECT CASE r.status
             WHEN 'queued'    THEN 'running'
             WHEN 'running'   THEN 'running'
             WHEN 'succeeded' THEN 'done'
             WHEN 'failed'    THEN 'failed'
             WHEN 'cancelled' THEN 'cancelled'
             ELSE 'running'
           END
      FROM agent_runs r WHERE r.run_id = sessions.session_id)
 WHERE kind IN ('team', 'swarm', 'agent')
   AND session_id IN (SELECT run_id FROM agent_runs);

UPDATE sessions SET run_status = (
    SELECT CASE w.status
             WHEN 'planning'       THEN 'running'
             WHEN 'running'        THEN 'running'
             WHEN 'awaiting_human' THEN 'waiting'
             WHEN 'completed'      THEN 'done'
             WHEN 'failed'         THEN 'failed'
             WHEN 'cancelled'      THEN 'cancelled'
             ELSE 'running'
           END
      FROM workflows w WHERE COALESCE(w.session_id, w.id) = sessions.session_id
      ORDER BY w.updated_at DESC LIMIT 1)
 WHERE kind = 'workflow';
