# Sovrant — Roadmap

**Branch:** `development`
**Last updated:** 2026-12-11. What shipped and when is in the [CHANGELOG](../CHANGELOG.md). Completed phases are written up in [roadmap-archive.md](roadmap-archive.md); [roadmap-deprecated.md](roadmap-deprecated.md) is the unsplit copy from before they were moved.

This document tracks planned features, architectural decisions, and the reasoning behind them.

---

## Current Focus

What we are actively working on and shipping next, in priority order.

| Wave | Phase | What |
|---|---|---|
| **v1.0 — done** | Phase 92 | Active Sessions — up to 5 concurrent live tasks, return-anytime results ✅ |
| **v1.0 — done** | Phase 86 | Background session continuation across navigation and session switches ✅ |
| **v1.0 — done** | Phase 87 | Artifacts-by-default — finish workspace identity unification (auto-save partial ✅) ✅ |
| **v1.1 — done** | Phase 79 | Agents page — in-app create/edit of agent definitions + Launch chat button ✅ |
| **v1.1 — done** | Phase 94 | Orchestration Studio — compose and run teams from the UI without chat commands ✅ |
| **v1.1 — done** | Phase 95 | Integrations Gallery — catalog-first MCP onramp, encrypted credentials, Web + Desktop parity ✅ |
| **v1.1 — done** | Phase 50 | OpenClaw federation — `SwarmFederationMode`, bus client, manager-led + siloed routing, V029 migration ✅ |
| **v1.1 — done** | Phase 73 | Code scaffolding — 21 templates, multi-component generation, manifest validation, 235 tests ✅ |
| **v1.1 — done** | Phase 40C | Supabase backend (optional, admin-configured) — PostgreSQL stores for sessions + credentials; admin System Integrations UI; idempotent schema init; SQLite → Postgres migrator; boot-time DI switch; Web + Desktop parity ✅ |
| **v1.2 — done** | Phase 98 | User Dashboard — cross-workspace activity view; own public (Shared) + own private + teammates' public; V030 `is_private`; Web + Desktop rail nav; pagination, timestamps, 30s poll, guide panels, page-preserve on refresh ✅ |
| **v1.2 — done** | Phase 99 | Private sessions and agent runs — per-record privacy toggle on sessions, agent runs, and workflows (then called missions); masked in Command Center, excluded from User Dashboard; server-side enforcement via V030 `is_private` ✅ |
| **v1.2 — done** | Phase 96 | MCP runtime variables — inline env var editor on Web + Desktop; KEY=VALUE textarea in stdio add form; JSON paste auto-populates env vars; master key moved into DB (V039 `keystore` table); AES-256-GCM encrypted at rest ✅ |
| **v1.3 — done** | Phase 105 | MCP server permissions — workspace-level gating via V040 stable MCP IDs; `GetEnabledEntriesAsync` workspace filter; admin toggle UI on Web + Desktop; memory-gate guards at selection point ✅ (project-level deferred) |
| **v1.3 — done** | Phase 123 | Memory System — workspace memory with public/private scoping; "+Remember" button in Chat (Web + Desktop); Workspace tab on Memory page; V041/V042 migrations; per-user injection in multi-user deployments ✅ |
| **v1.3 — done** | Phase 91 *(partial)* | Knowledge Authoring — admin edit/revert on Skills and Document Templates pages; Monaco editor for prompt + JSON editing; Knowledge sub-nav sorted alphabetically (Web + Desktop); Avalonia 11 → 12 desktop migration ✅ (AvaloniaEdit Desktop fixes deferred) |
| **v1.4 — done** | V043 | Email-as-user-id — V043 migration replaces all `usr_{hex}` PKs with email across every FK and soft-reference column; `username` column dropped; `IUserService` API updated; personal workspace IDs updated in tandem ✅ |
| **v1.4 — done** | Bug fixes | Ollama provider label/routing fixed (FriendlyProviderName checks provider name before URL); FK error 19 on project creation fixed (PersonalWorkspaceId reads `App.SovrantUserId` at call time) ✅ |
| **v1.5 — done** | Phase 114 | Enrich built-in skill definitions — 2-3 sentence descriptions, agent list wiring, `verification-loop` tools fix; V044 migration; immediate quality lift for every LLM via the IKnowledgeRouter harness ✅ |
| **v1.5 — done** | Phase 74 | DB-backed document templates — 42 of 44 built-in templates in `knowledge_pages` via V037; Scriban rendering; admin Edit/Revert on Documents page (Web + Desktop); copy-on-write overlay; `sovrant document lint` CLI; authoring guide ✅ |
| **v1.5 — done** | Phase 128 | Code generation quality gates — artifact security hardening (content-security headers, API zip endpoint, RemoteArtifactStore fix, Artifacts.razor abstraction); `.sln` + `Directory.Build.props` + CI for all 21 templates (every project immediately runnable); `CodeValidateTool` (structural checks via `IArtifactStore.ListAsync`, no compiler in PATH); `CodeCreate` `next_steps` + `build_command` + LLM instruction update; `ArtifactManifest` code metadata; V045/V046 migrations ✅ |
| **v1.5 — done** | Bug fixes | Swarm file locking — `SwarmToolExecutor` now locks under the real `Write`/`Edit` tool names (was `WriteFile`/`EditFile`, so concurrent swarm workers could overwrite each other's files) and respects `FileLocksEnabled`; governance tiers — `GraduatedToolTiers` gains the 13 tools that had no entry (`LS`, `MCPTool`, code scaffolding, document, `CoordinationStatus`), guarded by `GraduatedToolTiersCoverageTests`; no permission decisions change (2026-10-02) ✅ |
| **v1.5 — done** | Phase 133 | Conversation folders — per-user folder tree (up to 5 levels, all workspaces) for every conversation type on Web + Desktop: tree, ⋯ menus, Move dialog, chat-header breadcrumb, search across folders, drag and drop with refusals while dragging; labels derived from live links; V048; 5 endpoints + SDK (2026-10-02) ✅ |
| **v1.5 — done** | Phase 135 | App sidebar — collapsible nav groups (one open at a time, pages inline), Conversations always visible on every page, keyboard-accessible flyouts on the collapsed rail (Web + Desktop) ✅ |
| **v1.5 — done** | Phase 136 | Lucide icons everywhere — one shared icon vocabulary (`IconNames`) on Web and Desktop; no emoji left in the chrome; brands use category icons ✅ |
| **v1.5 — done** | Phase 137 | Chat bubbles + icon Send/Stop — right-aligned user bubbles with avatars, 760px thread/composer column, one brand Send that becomes Stop (Esc stops) ✅ |
| **v1.5 — done** | Phase 138 | Ollama only when active on your workspace — no more calls to `localhost:11434` unless an enabled Ollama provider exists; `OLLAMA_BASE_URL` only pre-fills its address ✅ |
| **v1.5 — done** | Phase 140 | Welcome & first-run onboarding — first-run admin sign-up, a role-aware full-window Welcome page (admin-only areas described, never linked, for members), bigger chat welcome; Desktop now refuses admin pages for non-admins ✅ |
| **v1.5 — done** | Bug fixes | Prompts needing to be sent twice — OpenRouter in-stream errors and empty replies are now detected and retried by the existing backoff ✅ |
| **v1.5 — done** | PR #31 | Rahul Singh's contributions reviewed piece by piece and closed: fork PR #8 fixes (`c60f722`), Lucide icons (Phase 136), chat bubbles (Phase 137), login onboarding (#27) + bigger welcome (#28) (Phase 140). Skipped: date grouping and "+ New Chat" (superseded by conversation folders), screenshot docs (old UI) ✅ |
| **v1.5 — done** | Phase 139 | Friendly MCP connection errors — plain-language failure reasons, "Unavailable" badge + Retry, background retry for network failures (10 s / 1 min / 5 min, never for bad keys), one console line instead of stack traces ✅ |
| **v1.5 — done** | Phase 141 | Home — the Welcome page merged into the Dashboard: greeting + Get started pill, your activity, then the Get started checklist ("All set" + Dismiss when done) and "What Sovrant can do"; Dashboard renamed Home; the full-window Welcome retired ✅ |
| **v1.5 — done** | Phase 142 | Home tabs — **Overview** (default: greeting, at a glance, Get started beside What Sovrant can do, laid out like the chat welcome; fits a laptop screen) and **Activity** (the stats and activity table); admin checklist reads "Set up Sovrant for your team"; time-neutral greeting; header wrapping fixed ✅ |
| **2.0 — in progress** | Phase 143 | SDK & API parity — Part A done for 2.0 (workflow plan / edit / cancel routes, MCP status + retry over HTTP, SDK privacy setters, snake_case create fix); Part B planned (the SDK's older gaps, safe retries, SDK checks in CI) |
| **2.0 — done** | Phase 144 | Environment configuration that works everywhere — every `.env.example` variable honoured from shell, container env or `.env`; provider keys from env (seed on first boot, `SOVRANT_ENV_KEYS_OVERRIDE`); Web port, forwarded headers, `/health` + `/ready` (GitHub #33, #34, #35) ✅ |
| **2.1.0 — in progress** | Phase 134 | Postgres / Supabase — every known Postgres and Supabase issue in one phase: privacy flag missing from Postgres conversation lists (admins see private titles in Command Center), migrator copies only conversations + credentials, no Postgres test run, split SQLite/Postgres backend, Supabase RLS (was Phase 127) |
| **2.1.0 — built** | Stopgaps | Web: no automatic sign-in after a restart; Web and Server: file and shell tools off for members by default (admins can turn them on); README warns that Web is single-user until Phase 145 |
| **2.1.0 — next** | Phase 145 | Multi-user Web — teams of 10–1000 on one Web server: per-browser sign-in (cookie), per-tab state, each member picks from the workspace's admin-configured models, headless mode signs each user in to Server, safe tools on a shared server (GitHub #32) |
| **2.1.0 — next** | Phase 148 | Technical debt and improvements — flaky tests, stuck workflow status, settings precedence, compaction, port mismatch, dead code, stale debt table, README numbers, no personal data in tests/mocks/docs |
| **Next — after 145** | Phase 146 | Web in front of Server for enterprise — each Web user signs in to Server as themselves (per-browser cookie on Web, their own Server token, one SignalR connection per tab); end-to-end tests of the headless setup; audit and fix what it finds (was Phase 145 Part C) |
| **Later** | Phase 147 | Sandboxed code execution for hosted Web — when hosted users need Bash or file tools, they run in an isolated container per workspace or conversation (never on the server), like Claude Code's cloud sandboxes and claude.ai's code execution |
| **Proposed** | Phase 149 | Projects, folders and navigation consolidation - one container model (workspace > project > optional folders), a workspace picker instead of dropdowns, a real project page, fewer nav groups; OvertChat-inspired ideas, reviewed 2026-12-11 |
| **Proposed** | Phase 150 | Generative UI on OpenUI - charts, tables, forms and chat surfaces from the OpenUI open standard, through the Trust Boundary; React island in Web first, C# port of the language later |
| **Proposed** | Phase 151 | Retire the workspace Owner role - fold Owner into Admin so there is one top role; migration, permission checks, UI wording on Web, Desktop, Server and SDK |
| **Proposed** | Phase 152 | Chat and workflow polish - diagram rendering (Mermaid or similar) for agent plans and workflow graphs; message actions (regenerate, edit and branch, export, share) |
| **Approved** | Phase 153 | Screen-by-screen UI modernization - shared patterns (page header, card gallery with filters and paging, side drawer, tabbed wide detail, tables, two-column settings with a save bar) applied to Knowledge, Agents, Orchestration, Workflows and every Admin page; Web and Desktop together |
| **Approved** | Phase 154 | One session list - chats, agent runs, team runs and workflow runs in one folder-aware list with a History page, identical in every rail mode and on the project page; runs get a project and folder |
| **Planned — unscheduled** | Chat composer picker | Pick skills, agents and Knowledge items for a chat from the message box (see "Planned — unscheduled" at the end) |
| **Planned — unscheduled** | Privacy toggle in the top bar | Once privacy covers documents, agent runs and orchestrations (see "Planned — unscheduled" at the end) |
| **Planned — unscheduled** | Viewing generated documents | Preview PDFs, Word and PowerPoint files in the app instead of downloading or opening folders (see "Planned — unscheduled" at the end) |
| **v1.5 — pending UAT** | Phase 126 | Chat conversation UX — collapsed work strips replace per-tool boxes; two-level expand (strip → tool list → full detail); live "doing X" in-progress indicator; agent answer prominent, tool work subordinate; Web + Desktop parity — implemented, awaiting live UAT pass ✅(code) |
| **v1.5 — in progress** | Phase 129 | Missions → Workflows — full-stack rename (DB/API/CLI/tool/UI/SDK, clean cutover, no alias) ✅; `WorkflowSchedulerService` autonomous background execution ✅; dedicated Workflows page (Web + Desktop) ✅; chat-session status message on terminal/AwaitingHuman transitions ✅; plan generation (LLM decomposition) + human review/edit before running, with a fix so `RunAsync` reuses a reviewed plan instead of silently re-planning over edits ✅ (2026-09-05); real per-step output text + artifact count surfaced in the journal (previously only lifecycle labels, so a Completed workflow gave no signal whether real work happened), plus a concurrency fix for a live-reproduced bug where a stale UI click could race two full runs on the same workflow ✅ (2026-09-09); live auto-refresh on the detail view (4s polling while Planning/Running) ✅; Plan/Journal split into tabs, every workflow now gets a real chat session by default, Journal tab links straight to it instead of reproducing a chat UI ✅ (2026-09-09); still unplanned: positioning callout (AI workflows vs n8n/Zapier automation), team-picker/run-mode launch form, dual-path execution (Claude Agent SDK dynamic orchestration when a qualifying Claude tier is active, else Sovrant's own workflow engine — model/tier gate TBD), and originating a workflow directly from an in-progress chat (design not finalized — open question is how user input is handled while a linked workflow runs) |

> Items below v1.0 are planned but not yet scheduled. See [Still pending](#still-pending) for the full gap list.

---

## Current State

The engine is fully functional across five delivery modes with enterprise multi-tenant infrastructure:

- **60 tools** across 18 categories (core file, extended, todo, tasks, plan mode, worktree, skills, MCP, agent, team, workflows, artifacts, documents, quality, swarm, coordination, LSP, code scaffolding)
- **2,627 tests** across 12 projects, 4 skipped integration tests (counts verified 2026-12-11, per project)
- **138 server endpoints** + 1 SignalR hub (chat, sessions, session-folders, config, status, models, usage, cost, command-center, webhooks, workspaces, projects, users, teams, runs, workflows, engine, artifacts, evals, swarm, tools, skills, agents, MCP auth, knowledge, trust-rules, attributions)
- **5 delivery modes:** CLI REPL, HTTP server (:5200), desktop app (Avalonia), web app (Blazor :5100), MCP server (stdio)
- Agentic loop with up to 20 tool rounds per turn
- SQLite persistence layer with 49 versioned migrations (V001–V049) — V049 `web_sign_ins` (Phase 145, SQLite-only), V048 added conversation folders (Phase 133: `session_folders`, `sessions.folder_id`, `agent_runs.session_id`), V047 renamed the mission layer to "workflows" (Phase 129, `missions`/`mission_events`/`mission_scratchpad` → `workflows`/`workflow_events`/`workflow_scratchpad`, additive `ALTER TABLE ... RENAME`), V045 seed built-in tool guides for CodeCreate/CodeCreateMulti (Phase 128D), V046 seed CodeValidateTool guide (Phase 128E), V044 enrich built-in skill descriptions + agent/tool list fixes (Phase 114), V040 `mcp_servers.id` stable surrogate for workspace-scoped gating (Phase 105), V041 `workspace_memory` owner/privacy columns (Phase 123), V042 `session_summaries`/`learned_patterns`/`instincts` owner scoping (Phase 123), V043 email-as-user-id rewrite (replaces `usr_{hex}` PKs), V038 `knowledge_attributions` table (Phase 116F), V039 `keystore` table — master AES key in DB (Phase 96), V030 `is_private` (Phase 98), V031 `agent_name` (Phase 106), V032–V033 `knowledge_pages` + `knowledge_attributions` schema (Phase 108/116F), V034–V037 `role`/`recommended_level` + `fields_json`/`filename_template` + skill/agent/doc-template seeds (Phase 112A–D) on top of the Phase 32/42.5/51/52/57/78 foundation
- Single `.env` file configuration — `sovrant.config` removed; all bootstrap knobs are env vars; routing and swarm config fully DB-backed
- **Integrations Gallery** on Web and Desktop — catalog-first MCP onramp with Automation (Composio, n8n, Zapier, Make), Platform (GitHub, Slack, Notion, Linear, Stripe, PostgreSQL, Supabase, Filesystem), and Search (Brave, Exa, Tavily) tiers; credentials stored in encrypted keystore (Phase 95 ✅)
- **Model switcher with provider discovery** — configured providers selectable inline; unconfigured known providers shown with click-to-configure deep-link to Settings → Providers on both Web and Desktop
- **Agent run prompt titles** — one-shot agent runs store the user's prompt (V028); Recent Runs list uses prompt as title with agent name badge on both Web and Desktop
- **Command Center cockpit** at `/command` on Web and Desktop — read-only live grid aggregating active workflows, team runs, agent runs, and sessions; Owner column resolves userId → username/email; click-through to existing detail pages; paginated grid with header timestamp, 30s auto-refresh, and page-preserve on navigation (Phase 89/90/98 polish ✅)
- Workflow engine (formerly "mission engine") with durable goals, re-planning, acceptance gates, and event journal (Phase 51 ✅, renamed Phase 129)
- Unified agent orchestration: SQLite-backed teams + swarm + agent run ledger (Phase 52 ✅)
- Scoped artifact storage with workspace-first layout (Phase 53 ✅)
- Agent artifact tools — isolated produce-and-deposit pattern for team deliverables (Phase 41 ✅)
- Model capability registry with layered resolution (Phase 54 ✅)
- SmartRouter with health/latency/cost scoring + intent-aware model tier routing (Phase 48 ✅)
- Cost tracking with OpenRouter pricing, per-session/project budgets, JSONL metrics log, `/cost` CLI, `GET /v1/cost` API (Phase 55 ✅)
- Remote server mode for web frontend — SignalR streaming, bearer auth, `AddSovrantClient()` DI abstraction (Phase 61 ✅)
- Workspace/project/user hierarchy with membership, invites, config inheritance (Phases 35–37 ✅)
- Per-user token auth with API token issuance/revocation (Phase 38 ✅)
- Multi-provider support: OpenAI, Gemini, Ollama, native messages API, OpenAI Responses API — OpenAI is the default provider in setup and admin (changed from OpenRouter)
- Multi-tenant per-request credentials (`X-LLM-Api-Key` / `X-LLM-Base-Url` headers)
- Per-session config overlay, rate limiting, token usage tracking
- Session TTL eviction + LRU cap + per-session turn serialization
- Context auto-compaction at configurable token threshold
- Security hardening: BashTool 256 KB cap + env stripping, WebFetch SSRF protection, provider retry 3×
- Webhook integration (Slack, Teams, Discord, custom)
- Frontend SDK (TypeScript, ~115 endpoint methods, SSE streaming, React hook)
- MCP server mode (stdio JSON-RPC 2.0) + dynamic MCP tool proxy + MCP OAuth
- LSP integration (5 tools, 18 languages)
- CI/CD integration (`--ci` flag, GitHub Actions action, GitLab CI template)
- Database lifecycle tools: `sovrant db status/version/migrate/backup/inspect` (Phase 42.5 ✅)
- Windows PowerShell native integration with cwd persistence (Phase 43 ✅)

### Agent System: Current State

| Layer | Status | Notes |
|---|---|---|
| Ad-hoc sub-agent (`AgentTool`) | ✅ Working | Spawns a fresh `ConversationRuntime`, runs one isolated turn, returns text. Recursion depth ≤ 5. |
| Orchestration interfaces (`IAgent`, `IOrchestrationSystem`) | ✅ Complete | Both isolated and shared backends implement the same interface. |
| Shared backend (`OrchestrationCoordinator`) | ✅ Complete | Semaphore-based concurrency control, linked CTS with timeout, proper shutdown drain. |
| Isolated backend (`ProcessBasedOrchestrationSystem`) | ✅ Complete | Process spawn, stdin/stdout JSON, process tree kill on cancel. |
| `SovrantAgent` + `SovrantAgentFactory` | ✅ Complete | Runtime-backed agents with role-specific system prompts and optional tool filtering. |
| Config switch (`AGENT_MODE`) | ✅ Working | `isolated` (default, process-per-agent) or `shared` (in-process). |
| Team tools | ✅ Complete | `TeamCreate`, `TeamDelete`, `TeamStatus`, `TeamDelegate`, `TeamRun`, `TeamPublish`. SQLite-backed teams with workspace/project scoping. |
| Unified orchestration | ✅ Complete | `AgentOrchestrator` unifies teams + swarm. `agent_runs` ledger tracks all executions. Three modes: pre-existing team, composed teams, engine decomposition. |
| Workflow engine (formerly "mission engine") | ✅ Complete | `IWorkflowStore` + `LlmWorkflowPlanner` + `ParallelWorkflowExecutor` (renamed Phase 129, formerly `IMissionStore`/`LlmMissionPlanner`/`ParallelMissionExecutor`). Durable goals with re-planning, acceptance gates, event journal. |

### Completed phases (1–56)

| Phase | Summary |
|---|---|
| 1 | Tool parity — 9 new tools (EnterPlanMode, ExitPlanMode, EnterWorktree, ExitWorktree, TaskUpdate, Skill, ToolSearch, ListMcpResources, ReadMcpResource) |
| 2 | Agent memory files, token count fix, context auto-compaction |
| 3 | OpenAI Responses API (`LLM_WEB_SEARCH=true`) |
| 4–6 | Security hardening, reliability, robustness |
| 7 | Structured async logging |
| 8 | Multi-tenant per-request credentials |
| 9 | Session lifecycle (TTL eviction, LRU cap, turn serialization) |
| 10 | Small team hardening (session-scoped config, rate limiting, usage tracking) |
| 11 | LSP integration (5 tools, 18 language extensions) |
| 12 | CI/CD pipeline integration |
| 13 | Slack / webhook integration |
| 14 | Frontend SDK, diff view, session export |
| 15 | MCP server mode |
| 16 | Dynamic MCP tool proxy (`MCPTool`) |
| 17 | MCP OAuth authentication (`McpAuthTool`) |
| 18 | Dual agent architecture scaffolding |
| 19+20 | Orchestration backend + team tools (58 tests) |
| 21 | Hook lifecycle system |
| 22 | Specialized agent definitions (role templates + model routing) |
| 23 | Template externalisation (built-ins as markdown files) |
| 24 | Verification loop & quality gates |
| 25 | Governance, security monitoring & audit |
| 26 | Skills system (composable workflow packages) |
| 27 | Multi-layered memory system |
| 28 | Eval-driven development framework (3 graders, pass@k metrics, 62 tests) |
| 29 | Swarm orchestrator (auto-decomposition, DAG execution, file locking, quality gate, 62 tests) |
| 30 | Registry discovery API (tools, skills, agent templates — 11 tests) |
| 31 | Server response caching & cache infrastructure (in-memory, ETag, TTL — 32 tests) |
| 32 | SQLite persistence layer — 5 migrations, 26+ tables, 7 SQLite stores, dual-write decorators (31 tests) |
| 33 | CLI quick wins |
| 34 | CLI visual polish |
| 35 | Workspaces — CRUD, members, invites, config, memory, usage aggregation |
| 36 | Projects — workspace-scoped CRUD, archive, members, 3-tier config inheritance |
| 37 | User management API — server-generated IDs, soft-delete, profiles, derived stats |
| 37.5 | Swarm sessions into SQLite (`swarm_events` table, legacy JSONL import) |
| 38 | Per-user token auth & database hardening (V009 backfill, checksum drift enforcement) |
| 41 | Agent artifact tools — `Artifact` tool (write/read/list), isolated produce-and-deposit pattern, 100K char read cap, 14 tests |
| 42.5 | Database lifecycle — `sovrant db` CLI (status, version, migrate, backup, inspect), `/health` DB block |
| 43 | Windows PowerShell native integration (cwd persistence, version detection, elevation hints) |
| 44 | Desktop application — Avalonia, 15 pages, streaming chat, tool use, setup wizard, dark/light theme |
| 48 | Intent-aware model routing — IntentClassifier (10 classes), ModelTierResolver, free-models-only mode |
| 51 | Engine layer (IPlanner/IExecutor/IStepRunner with crash-safe traces) + mission engine (store, planner, executor, journal, API) — renamed to "workflow engine" in Phase 129 |
| 52 | Unified agent orchestration — SqliteTeamRegistry, AgentOrchestrator, agent_runs ledger, TeamRun/TeamPublish, /v1/teams + /v1/runs API |
| 53 | Scoped artifact storage — IArtifactStore, workspace-first layout, /v1/artifacts API, /artifacts CLI |
| 54 | Model capability registry — layered resolution (user > bundled > live > default), Gemma 4 support |
| 55 | Cost tracking & budgets — OpenRouter pricing, `ICostModel`, `BudgetEnforcer`, JSONL metrics log, `/cost` CLI command, `GET /v1/cost` API, cost display in Desktop + Web, `RuntimeEvent.TurnCost` |
| 56 | Web application — Blazor Server, 15 pages, streaming chat, embedded runtime, port 5100 (remote mode split to Phase 61) |
| 58 | Sovrant Trust Boundary — sanitization, ethical harness, intent verification as unified trust pipeline |
| 59 | Agentic loop hardening — intent classification, plan approval, execution governance, progress visibility |
| 57 | Inter-agent communication — PM agents, GroupMailbox, PMCoordinator, CoordinationStatus tool, V013 migration (30 tests) |
| 61 | Remote server mode — SignalR ChatHub, `RuntimeEventDto`, `AddSovrantClient()`, 8 remote service implementations, bearer auth query string for WebSocket, dual embedded/remote mode (20 tests) |
| 63 | DI audit & pluggability hardening — MCP v1.2.0 protocol additions |
| 40A | Workspace member management UI — Web inline member panel, Desktop detail pane, CLI `workspace list/members`; server-side role enforcement was already complete |
| 85 | Identity & login parity — per-user `svt_` tokens, Argon2id password hashing, admin pages (Web + Desktop), CLI login/logout/whoami, first-user admin bootstrap |
| 93 | Configuration boundary audit — `sovrant.config` removed entirely; `.env` + env vars only; `routing.json` → env vars; `swarm.json` → `workspace_settings` DB table; `config-audit.md` policy doc complete |
| 79 | Agents page — in-app create/edit of agent definitions (silent copy-on-write for built-ins), Launch chat, Run one-shot, prompt stored on agent_runs (V028), prompt as title in Recent Runs with agent badge on Web + Desktop |
| 94 | Orchestration Studio — compose and run teams from the UI; team + member create forms; Run button with task prompt on Web + Desktop |
| 95 | Integrations Gallery — catalog-first MCP onramp; 14 integrations (Automation: Composio, n8n, Zapier, Make; Platform: GitHub, Slack, Notion, Linear, Stripe, PostgreSQL, Supabase, Filesystem; Search: Brave, Exa, Tavily); encrypted credential keystore; model switcher upgrade with unconfigured-provider deep-link; Web + Desktop parity |
| 50 | OpenClaw integration & federated swarms — `SwarmFederationMode` (Silo/Federated/ManagerLed), `OpenClawBusClient`, `RouteResolver`, V029 migration (`parent_swarm_id`), `ListChildrenAsync`, `/v1/swarm/manager` + `/v1/swarm/openclaw/routes` + `/v1/swarm/{id}/children` REST endpoints, swarm-manager agent template |
| 73 | Code scaffolding — 21 project templates (Node/TS, .NET, Python, Go, Rust, Java, Kotlin, Ruby, Swift, Lua, Zig, C++), `CodeCreateTool`, `CodeCreateMultiTool` (multi-component), `CodeListTemplatesTool`, `ScaffoldManifestValidator`, 235 golden-path + manifest tests; session-level MCP opt-in lifted to context bar on Web + Desktop |

### Still pending

> **Last audited:** 2026-09-10. Shipped since prior audit (2026-06-29): Phase 96 MCP runtime variables ✅ (inline env var editor Web + Desktop, V039 keystore). Phase 105 MCP server permissions ✅ (partial — workspace-level gating via V040 stable MCP IDs, admin toggle UI on Web + Desktop; project-level restrictions remain deferred). Phase 123 Memory System ✅ (workspace memory with public/private scoping, "+Remember" button in Chat on Web + Desktop, dedicated Workspace tab on Memory page, V041/V042 migrations, per-user injection in multi-user deployments). V043 email-as-user-id migration ✅ (replaces opaque `usr_{hex}` PKs across all FK columns). Phase 40C Supabase backend ✅ (PostgreSQL stores, admin UI, SQLite→Postgres migrator, boot-time DI switch; schema split to `db/postgres/PostgresSchema.sql` + `db/supabase/migrations/`). Phase 91 Knowledge Authoring partial ✅ (Guidelines + Documents pages complete with single Edit + silent copy-on-write; Skills page Duplicate button removal + AvaloniaEdit Desktop fixes remain).
>
> Quality / polish / audit phases (62, 68, 69, 70, 71, 72, 75) and partial-completion phases (56) are tracked in their own sections below; this table is gap-only.

| Gap | Phase | Priority |
|---|---|---|
| Enterprise auth & external identity (OAuth/OIDC, SAML, SSO) | Phase 40B | Deferred |
| Supabase backend ✅ — optional Postgres backend shipped (sessions + credentials, admin UI, schema init, SQLite→Postgres migrator, boot-time DI switch, Web + Desktop parity); SSO (Supabase Auth, OAuth/OIDC, SAML) remains deferred | Phase 40C | ✅ Done — SSO deferred |
| Granular feature permissions — workspace members can be granted or denied access to specific features (Chat, Agents, Teams, Swarms, Workflows, MCP, Knowledge, Artifacts, Settings); current model is all-or-nothing per workspace role; Phase 40D adds a permission matrix admins configure per user or role | Phase 40D | Deferred |
| Request access — members ask their admin for things only admins can turn on today (a model provider, an integration / MCP server, an agent or knowledge item for the workspace); admins see pending requests and approve or decline, and approved items appear for that member. Today admins set everything up for users (Phase 141/142 keep admin-only setup off members' Get started list); this would give members a self-service "request" path and could later feed an approved list per workspace. Raised 2026-10-06 during the Phase 142 review | Unscheduled | Deferred |
| DuckDB database provider — `IStorageProvider` implementation backed by DuckDB; columnar analytics for agent runs, session history, token usage, cost aggregations, and audit queries; embedded like SQLite, analytical like a data warehouse; ideal for self-hosted deployments that need fast cross-session reporting without standing up Supabase | Phase 104 | Deferred |
| MCP server permissions — workspace-level gating ✅ shipped (V040 stable IDs, `GetEnabledEntriesAsync` workspace filter, admin toggle UI on Web + Desktop, memory-gate guards at selection point); project-level restrictions (project owners further restrict per project) remain deferred | Phase 105 | Partial ✅ — project-level deferred |
| VS Code native extension | Phase 42 | Deferred (MCP server covers MCP-aware IDEs) |
| Embedded terminal panel inside the desktop app | Phase 45 | Deferred |
| n8n automation integration (1,000+ third-party connectors via headless n8n) | Phase 46 | Medium |
| Workspace backup, import & export | Phase 47 | Medium |
| SearXNG web search backend (self-hosted, key-free) | Phase 49 | Low–Medium |
| OpenClaw integration & federated swarms over a routed bus (manager-led + siloed modes) | Phase 50 | ✅ Done |
| Hermes Agent integration via MCP — alternative claw/federation bus provider with self-improving skills | Phase 60 | Medium |
| Cloud storage backends & workspace isolation (Google Docs, Box, Amazon S3) | Phase 64 | Medium |
| Video generation — fal.ai, Kling AI, and pluggable provider support for text-to-video, image-to-video | Phase 65 | Medium |
| Autonomous agent modes (swarm autonomy & alternate claws) | Phase 67 | Medium |
| Code creation: project scaffolding & app generation | Phase 73 | ✅ Done |
| DB-backed document templates | Phase 74 | ✅ Done |
| In-app document viewing | Phase 76 | Medium |
| Project isolation with full feature parity | Phase 77 | Medium |
| Composio MCP integration — first-class platform awareness for Composio's MCP catalog (250+ apps), in-app browse/enable, managed OAuth via Composio connections, per-user/workspace credential scoping, still routed through Sovrant's `MCPTool` proxy and permission model | Phase 80 | Medium |
| OpenTelemetry observability — emit traces/metrics/logs for runs, turns, tool calls, router decisions, and provider HTTP via OTLP so operators can ship to any OTel-compatible backend (Honeycomb, Tempo, Jaeger, Datadog, etc.) | Phase 82.5 | Deferred |
| Pluggable memory backends — abstract `IMemoryStore` so the SQLite implementation can be swapped for distributed/remote stores (mem0, Pinecone-style vector DBs, Redis, Postgres+pgvector); enables shared/team memory across nodes | Phase 83 | Medium |
| Prompt library: reusable, parameterised prompt templates across CLI / Web / Desktop | Phase 84 | Medium |
| Local / remote mode selection — CLI + Desktop can run embedded (local DB) or connect to a shared `Sovrant.Server`; setup wizard mode picker; `sovrant connect <url>` | Phase 85.5 | ✅ Done |
| Background session continuation across navigation & session switches | Phase 86 | ✅ Done |
| Artifacts-by-default for code & documents (with workspace identity unification) | Phase 87 | ✅ Done |
| Knowledge Authoring Revisit — Guidelines and Documents pages complete (single Edit, silent copy-on-write, no "Duplicate" intermediate); Skills page Duplicate button removal + AvaloniaEdit Desktop fixes remain | Phase 91 | Partial ✅ — Skills + Desktop deferred |
| Active Sessions: up to 5 concurrent live tasks with return-anytime results; Settings UI on Web + Desktop, DB-backed; future admin console fallback | Phase 92 | ✅ Done |
| Agents page — in-app create/edit, Launch chat, Run one-shot, prompt titles in ledger | Phase 79 | ✅ Done |
| Orchestration Studio — compose and run teams from the UI; Run button with task prompt | Phase 94 | ✅ Done |
| Integrations Gallery — 14 integrations across Automation/Platform/Search tiers, encrypted credential keystore, Web + Desktop parity | Phase 95 | ✅ Done (Hermes pending details) |
| MCP runtime variables — per-server variable store (name, value, secret flag) injected as env vars when the MCP server process is launched; variable editor in the Integrations UI lets users add/edit/remove variables at any time without reconfiguring the connection; covers servers like Sitecore MCP that require 10–20 env vars passed at runtime; encrypted at rest via existing keystore; Web + Desktop parity | Phase 96 | ✅ Done |
| User Dashboard — personal cross-workspace activity view: own public + own private + teammates' public records in shared workspaces; other users' private records excluded entirely (no masked rows); Command Center remains unchanged as the admin-only view; V030 migration adds `is_private` to missions (now `workflows`)/agent_runs/sessions; new `UserDashboardAggregator`, `/v1/user-dashboard/state` endpoint; Web `/dashboard` + Desktop view both reached via 👤 rail nav for all signed-in users; server-side workspace gating via `IWorkspaceService.ListForUserAsync`; 8 aggregator unit tests covering own/public/private/non-member/team-run visibility; "Shared" stat redefined as own public items (not others' activity); both Command Center and Dashboard: paginated grid, header timestamp, 30s auto-refresh, page-preserve on refresh/navigation, guide panels | Phase 98 | ✅ Done |
| Private sessions and agent runs — users can mark any session or agent run as private via a toggle in the chat header and Agents UI; private records appear in the Command Center as masked rows (title and content hidden, existence acknowledged for accountability) but are completely excluded from the User Dashboard; only the owning user can see the full title, prompt, content, and run history of their private records; server-side enforcement ensures private content is never returned in any query for any other user regardless of role; audit log records the privacy toggle event | Phase 99 | ✅ Done |
| Accurate cost reporting — replace the current placeholder cost display in the Command Center with real per-session cost calculated from token counts × model pricing; pull and cache OpenRouter's public `/api/v1/models` pricing data (prompt $/1k + completion $/1k per model) on a daily schedule; apply the correct rate for the model used in each turn; surface per-session cost, per-run cost, and a workspace total in the Command Center and activity detail views; cost shown as $0.00 for free-tier and local models; cached pricing refreshed automatically so rates stay current without manual updates | Phase 100 | Medium |
| OAuth 2.1 + PKCE for MCP connections — replace API-key-only auth with a full OAuth 2.1 + PKCE flow for MCP servers that require it (Sitecore Marketer, Adobe AEM, and others); desktop uses authorization code + PKCE with loopback redirect `http://127.0.0.1:{port}/callback` via an ephemeral in-process HTTP listener; web uses ASP.NET Core OIDC middleware with an absolute redirect URI; RFC 8707 Resource Indicators bind each token to its specific MCP server so credentials cannot be replayed cross-server; tokens stored in the existing encrypted keystore (Windows Credential Manager on Desktop, encrypted DB on Web); automatic silent refresh with rotation before expiry; user-triggered revocation per server in the Integrations UI; no API keys exposed or pasted by the user — auth is entirely browser-driven on first connect | Phase 101 | ✅ Done |
| MCP quality and trust gates — add a policy layer between agents and connected MCP tools so destructive or high-impact actions require explicit approval before execution; company- or workspace-level rules define which tool call patterns are permitted, require confirmation, or are blocked outright (e.g. delete operations on more than N items, writes to production systems, bulk mutations); agents that violate a rule get a structured refusal with the policy reason so they can surface it to the user; quality gates optionally route tool call results through a validation step (schema check, output size cap, content policy) before returning to the agent; admins configure rules in the Integrations UI per MCP server; rule enforcement is server-side so no client-side bypass is possible; audit log records every gate decision (permitted, confirmed, blocked) per session | Phase 103 | ✅ Done |
| Agent identity in chat — agent name persisted to `sessions.agent_name` (V031 migration); restored on session resume; agent badge shown in chat hero state and top context bar on both Web and Desktop; `ActiveContextService` (Web) and `ActiveContextViewModel` (Desktop) carry `ActiveAgentName` so all surfaces stay in sync; context cleared on new session, restored on resume | Phase 106 | ✅ Done |
| Integration connection audit — 19 entries audited; Composio header fixed, Zapier URL replaced, GitHub env var corrected, Linear switched to remote HTTP endpoint (npm package did not exist), Snowflake package name fixed + 6-var requirement documented, Optimizely removed (no npm package); OAuth badge added to connect forms for 5 OAuth-gated entries; connection matrix at `docs/integration-connection-matrix.md` | Phase 107 | ✅ Done |
| Code template language management — surface the supported language and framework templates from Phase 73 scaffolding as editable knowledge pages; each language (TypeScript, Python, C#, Go, etc.) gets a template guideline page in the Knowledge section that defines coding conventions, preferred patterns, dependency standards, and generation hints used by the scaffolding engine; workspace admins can update guidelines to match company standards (e.g. internal package registries, required linting rules, banned dependencies); built-in guidelines are read-only with silent copy-on-write to user tier following the standard knowledge editing model; the scaffolding engine reads active guidelines at generation time so updates take effect immediately without rebuilding; Web + Desktop parity | Phase 108 | ✅ Done |
| Multi-agent session scoping — allow a user to scope more than one agent onto a single chat session; each scoped agent contributes its system prompt and tool set for the duration of the session; the chat header and top context bar show all active agents (expanding the single-agent badge from Phase 106); agents can be added or removed mid-session without clearing history; `sessions.agent_name` (V031 scalar) replaced or extended to support a list of agent IDs stored as a relation or JSON column (new migration required); `ActiveContextService` and `ActiveContextViewModel` updated to carry a collection; Web + Desktop parity | Phase 109 | Medium |
| CLI first-run experience — improve the experience for users launching `sovrant` for the first time; guided setup that detects missing configuration (no provider, no API key) and walks the user through provider selection and key entry interactively; `sovrant init` command as a standalone setup entrypoint; `sovrant doctor` command that checks health of all configuration and connectivity (provider reachable, model list accessible, DB migrations current, tool count); friendly error messages when the runtime fails to start rather than raw stack traces; color-coded status output; `--help` improvements with grouped command categories and examples; Web + Desktop parity not required — CLI-only surface | Phase 110 | High |
| Navigation overhaul — replace the current top-bar and rail navigation with a collapsible left-side panel following the modern sidebar pattern (VS Code, Linear, Notion, Slack); primary sections (Chat, Sessions, Agents, Teams, Workflows, Knowledge, Artifacts, Settings, Command Center, Dashboard) listed in the sidebar with icons and labels; sidebar collapses to icon-only mode with tooltip labels; user-resizable panel width; active section highlighted; nested expansion for sections with sub-pages (e.g. Settings → Providers / Users / Workspace / System; Knowledge → Skills / Documents / Tools); keyboard shortcut to toggle sidebar; Web and Desktop parity; Desktop uses a single `SidebarView` Avalonia control replacing the current `RailNav`; Web replaces the current `<NavMenu>` component with a new `<Sidebar>` component; breadcrumb header remains on all pages; mobile breakpoint collapses sidebar to overlay drawer | Phase 111 | Medium |
| Migrate built-in markdown knowledge into the DB — move all on-disk built-in markdown (32 skills, 25 agents) plus the 44 code-defined document templates out of the filesystem/C# and into the `knowledge_pages` table so users manage every template (base + their own) in the DB without code changes; copy-on-write overlay model (immutable base rows, user edits become `global`/project overlays that win, revert = delete overlay); built-ins seeded via SQL migration; registries flipped to read DB; document rendering becomes data-driven via a sandboxed templating engine; `.md` files and disk scans deleted once verified; SQLite-only (knowledge store is local even on Postgres backend) | Phase 112 | Done ✅ |
| Caching: DB read cache + Phase 31 invalidation fix — `CachedKnowledgeStore` decorator wraps `IKnowledgeStore` with TTL-based in-process caching for rarely-changing content (skills, agents, document templates, tool/doc guides) and fires a `KnowledgePageChanged` event on every write; repairs Phase 31's `CacheInvalidator` whose file-watcher triggers were deleted by Phase 112, restoring HTTP-cache invalidation for `skills:list`, `templates:list`, and `knowledge:*` keys; opt-out via `SOVRANT_KNOWLEDGE_CACHE_TTL=0` | Phase 113 | ✅ Done |
| Intelligent Knowledge Harness — on-demand per-turn knowledge loading via `IKnowledgeRouter` (keyword/trigger/intent scoring, no LLM call); dynamic per-turn addendum preserves stable system-prompt cache; full-round-trip PII sanitization for knowledge bodies and tool results; `knowledge_attributions` table; MCP tool relevance filtering per turn; provenance Sources section in Web + Desktop chat | Phase 116 | ✅ Done |
| Enrich built-in skill definitions — 2-3 sentence descriptions, agent list wiring, `verification-loop` tools fix; V044 additive migration updates all 32 BuiltIn base rows; user overlays unaffected | Phase 114 | ✅ Done |
| API endpoint integration — connect REST and GraphQL APIs as first-class platform integrations alongside MCP servers; harness auto-discovers endpoints via OpenAPI/Swagger spec import or GraphQL introspection, or admin can manually describe specific endpoints; discovered endpoints exposed as typed tools through the same `MCPTool` proxy layer (trust rules, session picker, `FilteredToolRegistry`); admin configures per workspace; credentials stored in encrypted keystore; Web + Desktop parity | Phase 117 | Planned |
| Bootstrap configuration — declarative YAML file (`sovrant.bootstrap.yaml`) that pre-configures a Sovrant installation before or at first run; covers providers, MCP servers, knowledge/skills, agent templates, workspace setup, admin users, permission defaults, and branding; Sovrant installs and starts normally then applies the bootstrap idempotently; enables sales-assisted and partner-delivered custom installs without code changes | Phase 118 | Planned |
| Orchestration improvements — enhanced workflow run-mode for teams and swarms; workflows get a named run-mode (autonomous, supervised, step-through) set at launch rather than inherited from global permission; Claws sourced from configured platform integrations can be added as team members if the integration is connected, giving orchestrations access to external agents alongside local ones | Phase 119 | Planned |
| Multi-user web support — `Sovrant.Web` is currently single-user: `WebSessionService`, `ActiveContextService`, `SovrantConfig`, `MutableAuthProvider`, `IPermissionPolicy`, and `IToolConfirmationHandler` are all `AddSingleton`, meaning all browser circuits share one authenticated identity and one active workspace/model/MCP state; to support concurrent users each of these must become `AddScoped` (one instance per Blazor Server circuit); `WebSessionService` is the root dependency — real per-circuit identity (cookie/JWT per connection) must land first before workspace context and config can be safely isolated; `ActiveSessionsService` and `ChatSeedService` are already scoped, showing the intent; the remote mode (`Sovrant.Server` backend) is the closer path since the server already has multi-user auth — the web frontend just needs per-circuit context; workspace MCP/provider guards added in the meantime are already circuit-local and will remain correct after the scoped refactor | Phase 120 | Deferred |
| Recent chats time grouping — organize the session list in the sidebar into labeled time buckets rather than a flat chronological list; groups: **Today**, **Previous 7 days**, **Previous 30 days**, then one collapsible group per calendar month (e.g. "May 2026", "April 2026"); group headers are sticky/pinned as the user scrolls; empty groups are hidden; the active session is highlighted within its group; Web (`Sidebar.razor`) and Desktop (`SidebarViewModel` + `SidebarView.axaml`) parity; no new API endpoint needed — `created_at` is already returned in session list queries | Phase 121 | Medium |
| Image generation and inline display — allow models that support image output (e.g. `dall-e-3`, `gpt-image-1`, `flux`, `stable-diffusion` via OpenRouter, or any provider that returns `image_url` / base64 in the response) to generate images mid-conversation; generated images are stored as chat artifacts (`Artifact` with `Kind = "image"`) and rendered inline in the chat transcript for both Web and Desktop; the message bubble shows the image directly below the assistant text that prompted it, with a "Save" button to download the full-resolution file; clicking the image opens a lightbox (Web) or a full-size viewer window (Desktop); admin configures which providers and models are image-capable; no new conversation format needed — the existing artifact pipeline handles the binary payload | Phase 122 | Medium |
| Memory system — workspace memory as a first-class user feature with public/private scoping: users can add memory notes directly from the chat "＋ Remember" button (web and desktop) or from a dedicated Workspace tab on the Memory page; notes are injected into every future chat session; private notes are only injected for their owner, public notes are injected for all workspace members; V041 migration adds `owner_user_id` and `is_private` to `workspace_memory`; `ConversationRuntime` auto-resolves the session owner's personal workspace so injection is per-user in multi-user deployments rather than relying on a global env var | Phase 123 | Done |
| File system access controls — admin-configurable directory allowlist and blocklist so Sovrant agents can only operate within declared paths; enforced at the tool level before Read/Write/Edit/Glob/Grep/Bash execute; denied accesses logged as `directory_access_denied` governance audit events; Governance page gains a "File System Access" section (Web + Desktop); V044 migration stores rules in `server_settings`; path traversal and symlink escapes are normalised before evaluation | Phase 124 | Planned |
| Chat conversation UX — collapsed work strips replace per-tool boxes; two-level expand (strip → tool list → full detail); live "doing X" in-progress indicator while agent works; clean visual hierarchy where the agent's answer is prominent and tool work is subordinate; consistent Web + Desktop parity | Phase 126 | Implemented — pending UAT |
| Web search via integrations — move web search out of the hard-coded `WebSearchBackend` enum and into the Integration Gallery; add `IntegrationKind.HttpApi` for direct REST adapters (no MCP process); define `IWebSearchProvider` interface; ship DuckDuckGo (built-in free default), Brave, FireCrawl, Exa, Tavily as `HttpApi` catalog entries; add Crawl4AI as a scraper/fetcher integration; admin picks active search provider from Integrations page; remove `WebSearchBackend` enum; existing MCP search entries remain as alternatives; unit test coverage for WebFetchTool, search providers, and dispatch | Phase 125 | Planned |
| Supabase Row Level Security — enable RLS on all privacy-sensitive tables in the Supabase migration and write policies for the `owner_user_id` model; service-role key retains full unrestricted access (Supabase bypasses RLS for service role by design); anon/authenticated JWT callers are scoped to their own data at the database layer; complements the existing application-layer query filters | Phase 127 → 134 | Merged into Phase 134 |
| Code generation quality gates — artifact security hardening; `.sln` + `Directory.Build.props` + CI for all 21 templates (every scaffold immediately runnable); `CodeValidateTool` (structural checks, no compiler in PATH); `CodeCreate` `next_steps` + `build_command` + LLM instruction update; `ArtifactManifest` code metadata | Phase 128 | ✅ Done |
| Missions → Workflows rename and UX review — full-stack rename (DB/API/CLI/tool/UI/SDK, clean cutover) ✅; dedicated Workflows page with plan review, Plan/Journal tabs, step output + artifact count, and linked chat session ✅; `WorkflowSchedulerService` background execution ✅; goal-first launch form (team picker, run-mode) still open; positioning callout distinguishing AI-driven workflows from trigger-automation (n8n/Zapier/Make); Phase 119 run-modes surfaced in the launch form; plus dual-path execution — Claude Agent SDK dynamic workflow orchestration when a qualifying Claude tier is active, otherwise Sovrant's own workflow engine as the base version (model/tier gate TBD) | Phase 129 | In progress (v1.5) — see Current Focus table above for shipped items |
| OpenRouter account registration & key issuance in-app — "Get an OpenRouter key" button on the Providers setup flow (Web + Desktop) drives OpenRouter's OAuth PKCE flow (`openrouter.ai/auth`) so a user can register a new OpenRouter account or sign into an existing one and receive a working API key without ever leaving Sovrant or hand-copying a key; reuses the PKCE code-challenge/verifier plumbing and loopback callback listener built for Phase 101's MCP OAuth; issued key is written straight into the encrypted keystore and activated as a provider profile like a manually-entered key | Phase 130 | Planned |
| Skill import from git repo / URL — Skills page gains an import action that fetches `.md` skill files from a git repo URL (optional subpath/ref) or a single raw file URL, validates each against the skill frontmatter schema, previews the batch with per-file pass/fail reasons and slug-collision handling, and writes accepted items as `User`-tier `knowledge_pages` overlay rows (never mutating `BuiltIn` rows); records source URL for a later "check for updates" re-import; private repos take an optional token in the encrypted keystore; one-directional ingestion only, no marketplace browsing, no scheduled auto-sync | Phase 131 | Planned |
| Durable streams for agent-to-agent communication — evolve Phase 57's `coordination_events` mailbox from a single-row-per-message, single-target queue into an append-only, sequence-numbered stream per channel with per-consumer offset tracking so a crashed or restarted agent resumes exactly where it left off instead of losing or re-processing messages; adds multi-subscriber fan-out (more than one agent can tail the same channel independently), optional live push over the existing SignalR hub for in-process consumers alongside the current poll-on-turn-start path, bounded retry with dead-lettering after N failed acknowledgements, and configurable retention; extends to claw-to-claw coordination over the Phase 50 federation bus, where network drops make resumable offsets especially valuable | Phase 132 | Planned |
| Conversation folders — per-user folder tree (up to 5 levels, across all workspaces) for every conversation type; adjacency-list `session_folders` table + `sessions.folder_id` (V048, additive); no stored conversation type — sidebar labels derived from live links (agent, workflow, swarm/team runs via new `agent_runs.session_id`, webhook); work not started in chat gets a linked conversation (option A); deleting a folder never deletes conversations; Web + Desktop rail tree, ⋯ menus, Move dialog, chat-header breadcrumb | Phase 133 | ✅ Built — Postgres check moved to Phase 134 |
| Postgres / Supabase — the single home for every Postgres and Supabase issue: privacy and missing columns in Postgres conversation lists, migrator completeness, real Postgres test target, store-by-store parity, schema diff V001–V048, split-backend audit, Supabase RLS (was Phase 127); closes Phase 133's open Postgres criterion | Phase 134 | Planned — next (2.1.0) |
| App sidebar — collapsible nav groups (one open at a time, sub-pages inline) + always-visible Conversations section pinned below the nav on every page; collapsed rail uses keyboard-accessible flyouts for sub-pages | Phase 135 | Built |
| Lucide icons everywhere — one shared icon vocabulary (`SovrantIcon` name → Lucide icon) on Web (`Blazicons.Lucide`) and Desktop (`Lucide.Avalonia`); replace the remaining emoji and move every hand-copied SVG/geometry icon onto the same map; render test guards the Avalonia 11-built Desktop package | Phase 136 | Built |
| Chat bubbles + icon Send/Stop — user messages as right-aligned brand bubbles with initials avatar, assistant messages flat beside a neutral avatar tile, thread + composer centred at 760px; one composer box with a 32px brand Send that becomes Stop (same spot) while streaming, Esc stops (Web + Desktop) | Phase 137 | Built |
| Ollama only when active on your workspace — an admin-added Ollama provider enabled for the active workspace is the only way Sovrant contacts Ollama (`OLLAMA_BASE_URL`, documented in `.env.example`, only sets its default address); no default `localhost:11434`, no pings/cost-pick/fallback otherwise; pin by the profile's provider kind instead of "base URL is localhost" (fixes LM Studio and other local endpoints being sent to Ollama's port) | Phase 138 | Built |
| Friendly MCP connection errors — classify failures (DNS, refused/timeout, 401/403 credentials, TLS) into one plain sentence with what to do; "Unavailable" badge + Retry in Integrations and a warning in the top-bar Integrations menu; one-line log entries instead of stack traces; automatic background retry (≈10 s, 1 min, 5 min) for network failures, none for credential errors | Phase 139 | Built |
| Welcome & first-run onboarding — first-run admin sign-up on the login screen; a full-window, role-aware "Welcome to Sovrant" page on every user's first sign-in (what Sovrant is, info bubbles for each area, a get-started checklist ticked from real state); a bigger chat welcome that uses the whole main area (Web + Desktop) | Phase 140 | Built |
| Home — one page to see what's going on and how Sovrant can help: greeting + "Get started" pill, the current dashboard stats and activity, then the role-aware Get started checklist (collapses to "All set" and can be dismissed) and the "What Sovrant can do" cards; Dashboard → Home in the nav (URL unchanged); retires Phase 140's full-window Welcome (Web + Desktop) | Phase 141 | Built |
| Home tabs — Overview (guide first, centred like the chat welcome, fits a laptop screen) and Activity (today's stats + activity table); always opens on Overview; header text wraps at any width (Web + Desktop) | Phase 142 | Built |
| SDK & API parity — every app feature reachable over HTTP and the JS SDK. Part A (2.0, built): workflow plan / edit / cancel, MCP status + retry, privacy setters. Part B (planned): ~14 older server routes the SDK never wrapped, idempotent-only SDK retries, workflow left behind when planning fails, SDK type check + tests in CI | Phase 143 | Part A Built · Part B Planned |
| Environment configuration that works everywhere — every documented env variable works from the shell, container env or `.env` on every app it applies to; provider API keys from env (seed on first boot, `SOVRANT_ENV_KEYS_OVERRIDE=true` to re-apply every start); Web hosting parity (`SOVRANT_WEB_PORT`, forwarded headers, `/health` + `/ready`); docs match the code | Phase 144 | Built |
| Multi-user Web — per-browser sign-in (HttpOnly cookie, 1 h idle + 12 h absolute + 30-day "Remember me", all env-settable), per-tab services instead of process-wide singletons, per-member choice of the workspace's admin-configured models (no personal providers or keys), headless mode with per-user Server sign-in, per-conversation Bash and a path to safe file/shell tools for members (with Phase 124), multi-user tests + load test (GitHub #32) | Phase 145 | Planned — next (2.1.0) |

### v1.0 release polish ✅

A focused subset of Phase 69 / Phase 70 acceptance work that must land
before the public release. Tracked here rather than reopening the parent
phases — the rest of those phases stays deferred to v1.1.

- [x] **Activity pages — wire to real data** (Desktop + Web). Replaced the
  "Coming soon" placeholders in `ActivityView.axaml` and `Activity.razor`
  with a session-history list backed by `IMemoryStore.LoadSummariesAsync`
  (outcome, duration, turns, tokens, tools, files). Includes
  loading / empty / error states.
- [x] **Standardize Desktop markdown rendering on `SafeMarkdownPresenter`**.
  Swapped 7 views (Agents, Artifacts, Integrations, Projects, Skills, Tools,
  Workspaces) from `MarkdownScrollViewer` to `SafeMarkdownPresenter` and
  removed the `SanitizeForMarkdown` workaround that stripped code fences
  and backticks. Code blocks now render properly across the whole app.
- [x] **Web Chat error handling**. Stream/SSE errors already routed to
  `ChatMessageModel.SetError` (catch in `SendToRuntimeAsync` + `RuntimeError`
  event); added a top-level `.chat-error-banner` for page-level failures
  not tied to a single message (session load failure, runtime warmup,
  slash-command catalog load) and wrapped `LoadSessionAsync` in a
  try/catch that surfaces through it.
- [x] **Phase 69 subset — empty/loading/error states on async list pages**:
  added `_isLoading` + `_loadError` + `.page-error-banner` (with Retry)
  pattern to Web `Memory.razor`, `Workspaces.razor`, `Projects.razor`,
  `Artifacts.razor`. Sync in-memory pages (Agents, Skills, Tools,
  Documents) skipped — they render instantly. New `.page-error-banner`
  CSS class in `sovrant.css` for reuse.
- [x] **Phase 70 subset — CLI polish**: `NO_COLOR` env var honored at
  startup (also new global `--no-color` flag), `--json` flag added to
  `sovrant status` (existing `sovrant document` subcommands already had
  `--json`; `sovrant prompt --ci` already emits JSON for automation).
  Streaming chat-output markdown rendering deferred — raw streaming
  text remains acceptable for v1.0.

---

## Roadmap

### Phase 40B — Enterprise Auth & External Identity ⏸️ Deferred

**Depends on:** Phase 40A (workspace roles enforced), Phase 85 (per-user tokens)

**Goal:** Add external identity providers (OAuth/OIDC, SAML), replace the token-carried role flag with DB-evaluated roles, and add enterprise SSO enforcement and billing isolation on top of the Phase 40A workspace model.

#### Current limitation — role stored on the token, not in the DB

`IsAdmin()` reads the `role` field carried on the `svt_` token, set at issuance time. Role changes require re-issuing a token. Phase 40B moves role evaluation to a DB lookup at request time so changes take effect immediately.

#### When to implement

Add this phase when:
- External identity providers (Google, GitHub, Azure AD, Okta) are required for login, **or**
- Fine-grained tool-level permissions beyond workspace roles are needed (e.g., "can use tool X but not Y"), **or**
- Enterprise SSO with SAML is required by a customer

#### What it adds on top of Phase 40A

| Item | Detail |
|---|---|
| External IdP | OAuth 2.0 / OIDC — login via Google, GitHub, Azure AD, Okta. Maps external identity to `users.user_id`. |
| SAML | Enterprise SSO via SAML 2.0 for customers with existing IdP infrastructure. |
| DB-stored role evaluation | Replace token-carried `role` with a DB lookup in `BearerTokenMiddleware` so role changes are immediate. |
| Granular RBAC | Populate `roles` + `permissions` + `role_permissions` + `user_roles` tables. Define `tools:execute`, `config:write`, `sessions:read-all`, etc. |
| SSO enforcement | Workspace admins can require SSO login — disable token-only access for their workspace. |
| JWT coexistence | `BearerTokenMiddleware` accepts both `svt_` tokens and JWTs from external IdP. |
| Billing isolation | Per-workspace billing plan association and usage alerts on top of Phase 35 usage aggregation. |
| Hot reload | `POST /v1/admin/reload` to refresh token registry without restart. |
| Audit | All auth events (login, token issue, token revoke, permission change) logged to `audit_events`. |

#### Implementation plan

1. Add OAuth/OIDC middleware — `Microsoft.AspNetCore.Authentication.OpenIdConnect`
2. Add SAML middleware for enterprise customers
3. Move role evaluation from token payload to DB lookup in `BearerTokenMiddleware`
4. Populate `roles`, `permissions`, `role_permissions`, `user_roles` tables
5. Implement `IRbacService` — permission checks at endpoint and tool-execution level
6. Add SSO enforcement flag on `workspace_config`
7. Add `POST /v1/admin/reload`
8. Tests: OAuth flow, SAML flow, DB role evaluation, RBAC permission checks, SSO enforcement, JWT + svt_ coexistence

---

### Phase 40D — Granular Feature Permissions ⏸️ Deferred

**Depends on:** Phase 40A (workspace roles), Phase 40C (Supabase auth + DB)

**Goal:** Move beyond the current all-or-nothing workspace role model (Owner / Admin / Member) and let workspace admins grant or deny access to individual product features per user or per role. A member can have access to the workspace but be restricted to Chat only — no Agents, no Teams, no MCP connections, no Settings.

#### Current limitation

Today `Member` role grants access to everything inside a workspace. There is no way to say "this contractor can chat but cannot create agents or run swarms" without removing them from the workspace entirely.

#### Feature permission model

Features are grouped into discrete capabilities. Each can be `allow` or `deny` per user (overrides role default) or per role (applies to all members of that role):

| Feature key | Covers |
|---|---|
| `chat` | Chat sessions — send messages, view history |
| `agents` | Agent creation, editing, and execution |
| `teams` | Team creation and TeamRun orchestration |
| `swarms` | Swarm tool and swarm pipeline execution |
| `workflows` | Workflow creation and management |
| `mcp` | MCP server connections and tool proxy |
| `knowledge` | Knowledge page authoring and browsing |
| `artifacts` | Artifact read/write access |
| `projects` | Project creation and management |
| `settings.workspace` | Workspace settings (TTL, limits, etc.) |
| `settings.providers` | LLM provider configuration |
| `settings.identity` | Identity provider / SSO configuration |
| `admin` | User management, approval, role changes |

#### Resolution order

```
User-level grant/deny  (highest — explicit per-user override)
    ↓
Role-level grant/deny  (applies to all members of the role)
    ↓
Workspace default       (Member: allow all by default)
```

#### What it adds

| Item | Detail |
|---|---|
| `feature_permissions` table | `(workspace_id, subject_type [role/user], subject_id, feature, effect [allow/deny])` |
| `IFeaturePermissionService` | `CanAsync(userId, workspaceId, feature)` — evaluates the resolution chain above |
| Route-level enforcement | Each feature area's API routes check `IFeaturePermissionService` before handler logic; return 403 with `"feature_denied"` error code |
| UI gating | Web + Desktop hide or disable nav items and action buttons for denied features; denial is enforced server-side regardless |
| Admin UI — Permission Matrix | Settings → Members → select user → permission matrix table; toggle allow/deny per feature; role-level defaults shown as background |
| Role defaults editor | Settings → Roles → edit role → feature defaults toggle matrix |
| Audit | Permission grant/deny changes logged to `audit_events` |

#### Implementation plan

1. Add `feature_permissions` DB migration
2. Implement `IFeaturePermissionService` + `FeaturePermissionStore`; register in DI
3. Add `[RequireFeature("chat")]` middleware/attribute applied to route groups
4. Web: hide/disable nav items and action buttons based on feature check (server-rendered initial state + client guard)
5. Desktop: same guard on nav items and command bindings
6. Admin UI: permission matrix in Members settings page (web + desktop)
7. Role defaults editor in Roles settings
8. Tests: resolution order (user override beats role), 403 enforcement, UI gating, audit trail

---

### Phase 42 — IDE Extension (VS Code) ⏸️ Deferred (nice-to-have)

**Competitor precedent:** Claude Code ✅ · opencode ✅ (beta)
**Depends on:** Phase 15 (MCP server mode) — once Sovrant exposes an MCP server, MCP-aware IDEs (VS Code with GitHub Copilot, Cursor, Windsurf) can connect without a bespoke extension.
**Status:** Deferred. MCP-based IDE integration (Phase 15) covers the core use case. A native extension adds polish but is not required for the core product.

**Goal:** Embed Sovrant into VS Code as a sidebar panel — chat interface, inline diff approval, tool event rendering, permission dialogs with file highlighting.

#### Architecture

Two-layer approach:
1. **Phase 15 (MCP):** Zero-code IDE integration for MCP-aware clients. Sovrant appears as an MCP tool server. No extension required.
2. **Phase 42 (native extension):** A dedicated VS Code extension that connects to `Sovrant.Server` via HTTP/SSE for richer UX — inline diffs, file decorations, permission dialogs anchored to the relevant file.

#### Implementation Plan

1. Publish `Sovrant.Server` as a local background service (`sovrant serve` command) with auto-start on VS Code activation
2. Implement the VS Code extension (`vscode-sovrant`) — TypeScript, connects to `Sovrant.Server` via the Phase 14 frontend SDK
3. Sidebar: chat panel backed by `useChat()` hook
4. Inline diffs: intercept `Edit`/`Write` tool events, show diff decoration in the editor
5. Permission dialogs: VS Code `window.showInformationMessage` with approve/deny buttons
6. Publish to VS Code Marketplace

---

### Phase 45 — Embedded Terminal Panel ⏸️ Deferred

**Depends on:** Phase 44 (Desktop application)
**Difficulty:** Medium

**Goal:** Add an integrated terminal panel within the Sovrant desktop app, similar to VS Code's integrated terminal or Windows Terminal's tab system. Power users can drop into a full Sovrant CLI session without leaving the app, or open a raw shell for system commands.

#### Items

| # | Item | Description |
|---|---|---|
| 1 | Terminal emulator control | Embed a VT100/xterm-compatible terminal emulator as an Avalonia control. Evaluate existing .NET terminal libraries (e.g., Terminal.Gui, XtermSharp) or implement a minimal VT parser. |
| 2 | Sovrant CLI integration | Launch `sovrant` CLI as a child process with stdin/stdout piped to the terminal control. Full REPL experience — banner, sticky input bar, thinking spinner, tool diffs — rendered natively in the terminal panel. |
| 3 | Shell tab support | Support multiple terminal tabs: Sovrant CLI sessions, PowerShell/bash shells, or any arbitrary command. Tab management with keyboard shortcuts (Ctrl+` to toggle, Ctrl+Shift+T for new tab). |
| 4 | Split panes | Horizontal/vertical split within the terminal area. Run a Sovrant session alongside a shell for manual verification. |
| 5 | Shared context | Terminal sessions can reference files and sessions visible in the main desktop UI. Copy file paths, session IDs, or tool outputs between the GUI and terminal with a click. |

#### Acceptance Criteria

- Terminal panel toggles with a keyboard shortcut, docks to bottom or side
- Sovrant CLI renders correctly in the embedded terminal (ANSI colors, cursor positioning, input bar)
- Multiple tabs supported with independent sessions
- Split pane layout with drag-to-resize
- Works on Windows (PowerShell), macOS (zsh), Linux (bash)

---

---

## Phase 46 — n8n Automation Integration

**Goal:** Give Sovrant access to 1,000+ third-party integrations (Slack, Gmail, Sheets, Salesforce, Jira, etc.) by integrating with n8n as a headless automation engine. The runtime orchestrates n8n workflows via API, turning Sovrant agents into automation controllers that can trigger and receive data from external services without building each integration from scratch.

**Integration approaches (not mutually exclusive):**

| Approach | How It Works | Best For |
|---|---|---|
| **API-First** | `HttpClient` triggers n8n workflows via Webhook nodes; n8n returns data to the calling agent | Simple request/response automations, synchronous tool use |
| **Headless Orchestration** | n8n runs in a Docker container alongside Sovrant; the runtime acts as the "brain", n8n as a "worker" for third-party APIs | Complex multi-step workflows, scheduled automations |
| **.NET Aspire Composition** | Aspire orchestrates Sovrant services + n8n container as a managed distributed app | Cloud-native deployments, dev/test parity, health monitoring |

**Items:**
1. `AutomationTool` — agent-callable tool that triggers n8n workflows by name/ID via webhook, returns the result
2. `AutomationListTool` — lists available n8n workflows the agent can trigger
3. n8n Docker Compose profile — `docker-compose.automation.yml` with n8n container, shared network, volume for workflow persistence
4. Webhook callback endpoint — `POST /v1/automation/callback` so n8n can push async results back to Sovrant
5. Workflow template library — starter n8n workflows for common patterns (Slack notify, email send, spreadsheet update, Jira ticket create)
6. .NET Aspire resource definition — `AddN8nContainer()` extension for orchestrated deployments
7. Credential bridging — securely pass API keys from Sovrant's credential store to n8n at container startup
8. `/automation` slash command — list, trigger, and check status of n8n workflows from the CLI
9. Rate limiting and circuit breaker — protect against n8n overload or downstream service failures
10. Documentation — setup guide, workflow authoring, security model

**Verification:**
- `dotnet build` exits 0
- Agent can trigger an n8n workflow via the `Automation` tool and receive structured results
- n8n container starts via Docker Compose with persistent workflow storage
- Webhook callback delivers async results to the correct session
- Aspire orchestration starts both Sovrant and n8n with health checks

---

## Phase 47 — Workspace Backup, Import & Export

> **Status: Post-Beta** — Intentionally deferred past initial public release. The value is clear and the spec is solid, but workspace portability is not a launch blocker. Implement once the beta cohort is established and users start asking for it.

**Depends on:** Phase 35 (Workspaces), Phase 32 (SQLite persistence)

**Goal:** Enable full backup, restore, import, and export of Sovrant workspaces so users can snapshot their work, migrate between machines, share workspace templates, and recover from data loss. A workspace export is a self-contained portable archive containing all sessions, memory, config, credentials (encrypted), agent templates, skills, and audit history.

#### Motivation

As workspaces accumulate sessions, learned patterns, custom agents, and configuration, they become valuable intellectual property. Users need to:
- **Back up** before risky operations or machine migrations
- **Restore** a workspace to a known-good state after corruption or accidental deletion
- **Export** a workspace to share with teammates or move to another Sovrant instance
- **Import** a workspace archive received from another user or CI pipeline
- **Template** a workspace setup (agents, skills, config) for repeatable project bootstrapping

#### Archive format

A workspace export is a `.sovrant-workspace` file (ZIP archive) with a deterministic internal layout:

```
workspace-export/
├── manifest.json          # version, workspace metadata, export timestamp, checksums
├── sessions/              # session history (JSONL per session)
│   ├── session-abc.jsonl
│   └── session-def.jsonl
├── memory/
│   ├── summaries.json     # session summaries
│   ├── patterns.json      # learned patterns
│   └── instincts.json     # instinct rules
├── config/
│   ├── workspace.json     # workspace-level settings
│   └── sovrant.json       # project-level config snapshot
├── agents/                # custom agent templates (.md files)
├── skills/                # custom skills (.md files)
├── commands/              # custom slash commands (.md files)
├── credentials.enc        # encrypted credential vault (AES-256-GCM, key derived from user passphrase)
└── audit/
    └── audit-log.jsonl    # governance and tool audit events
```

#### Core operations

| Operation | CLI | API | Description |
|---|---|---|---|
| **Backup** | `sovrant backup [--output path]` | `POST /v1/workspaces/{id}/backup` | Full snapshot of current workspace to `.sovrant-workspace` archive |
| **Restore** | `sovrant restore <archive>` | `POST /v1/workspaces/{id}/restore` | Replace current workspace data with archive contents |
| **Export** | `sovrant export [--exclude sessions,audit]` | `POST /v1/workspaces/{id}/export` | Selective export with optional exclusions |
| **Import** | `sovrant import <archive> [--merge\|--replace]` | `POST /v1/workspaces/import` | Import archive as new workspace or merge into existing |
| **Schedule** | `/backup schedule daily 02:00` | `POST /v1/workspaces/{id}/backup/schedule` | Automated periodic backups with retention policy |

#### Import modes

- **Replace** (default for restore): Drops existing workspace data and replaces with archive contents. Destructive — requires confirmation.
- **Merge**: Adds archive data alongside existing data. Sessions are deduplicated by ID. Config values from the archive override existing where keys collide. Memory entries are merged (no duplicates by content hash). Agent/skill/command files are overwritten if names match.

#### Security

- Credential vault is encrypted with AES-256-GCM; passphrase required on export and import
- Archives can optionally exclude credentials entirely (`--no-credentials`)
- Manifest includes SHA-256 checksums for every file — import validates integrity before applying
- Audit log records all backup/restore/import/export operations with timestamp and user

#### Scheduled backups

- Configurable via workspace config or CLI slash command
- Retention policy: keep last N backups, or backups from last N days
- Storage: local filesystem (`~/.sovrant/backups/`) or configurable path
- Backup rotation: oldest archives pruned when retention limit is exceeded

#### Implementation plan

1. Define `WorkspaceArchive` model — manifest schema, file layout, version numbering
2. Implement `IWorkspaceExporter` — reads workspace data from SQLite/filesystem, writes ZIP archive
3. Implement `IWorkspaceImporter` — reads ZIP archive, validates manifest checksums, applies data
4. Implement credential encryption/decryption with passphrase-derived key (PBKDF2 + AES-256-GCM)
5. Add `sovrant backup` / `sovrant restore` / `sovrant export` / `sovrant import` CLI subcommands
6. Add `/backup` slash command for in-session backup/schedule management
7. Add API endpoints: backup, restore, export, import (streaming file upload/download)
8. Implement merge logic — session dedup, config merge, memory content-hash dedup
9. Implement scheduled backup service with retention policy and rotation
10. Tests: round-trip export→import, merge vs replace modes, credential encryption, checksum validation, scheduled backup trigger, retention pruning

**Verification:**
- `dotnet build` exits 0
- `sovrant backup` produces a valid `.sovrant-workspace` archive
- `sovrant restore <archive>` restores all workspace data
- `sovrant export --exclude credentials` omits credential vault
- `sovrant import <archive> --merge` merges without data loss
- Round-trip: export workspace A → import into workspace B → B has identical data
- Credential vault requires passphrase and is AES-256-GCM encrypted
- Scheduled backup fires at configured time and prunes old archives

---

## Phase 49 — SearXNG Web Search Backend

**Depends on:** existing `WebSearch` tool, multi-provider infrastructure

**Goal:** Add a self-hosted, key-free, privacy-preserving web search backend by integrating [SearXNG](https://github.com/searxng/searxng) as a `WebSearch` provider option. Lets users running a local-first stack (Ollama + SQLite + local memory) close the last cloud dependency in the agent loop without paying for Brave / Tavily / SerpAPI keys.

#### Motivation

Today `WebSearch` requires either the OpenAI Responses API native tool (`LLM_WEB_SEARCH=true`, paid) or one of the configured external search APIs. For users who:
- run Ollama for the LLM
- run Sovrant Server locally
- already self-host other infra in a homelab

…there is no fully-offline-capable search option. SearXNG is the natural fit: a single Docker container that aggregates 70+ upstream search engines (Google, Bing, DuckDuckGo, Brave, Wikipedia, GitHub, Stack Overflow, arXiv, …) behind a clean JSON API, with no API keys, no tracking, and per-category source selection.

#### Core concepts

- **`SearxngSearchProvider`** — implements the same internal search-provider interface used by the existing `WebSearch` tool. Calls `GET {SEARXNG_BASE_URL}/search?q=...&format=json` and maps the result list (`title`, `url`, `content`, `engine`, `category`) to Sovrant's existing `WebSearchResult` shape.
- **Selection via env var** — `SOVRANT_WEB_SEARCH=searxng` (alongside the existing `brave`, `tavily`, etc. options) plus `SEARXNG_BASE_URL=http://localhost:8080`. No code changes required for users on other backends.
- **Category filtering** — the `WebSearch` tool gains an optional `category` argument (`general`, `code`, `news`, `science`, `images`, `files`). Maps to SearXNG's `categories=` query param. Other backends ignore the argument.
- **Rate-limit hygiene** — local SearXNG instances are rate-limited by their *own* IP against upstream engines. Provider applies a small per-request delay budget (configurable via `SEARXNG_MIN_INTERVAL_MS`) and surfaces 429s clearly so users learn to back off rather than burn upstream goodwill.
- **Health check** — registered with `SmartRouter`'s health-ping framework so a dead SearXNG container shows up in `/v1/router/status` instead of failing silently mid-conversation.
- **No public-instance default** — `SEARXNG_BASE_URL` must be set explicitly. We will not ship a default pointing at `searx.space` instances; they have their own rate limits and reliability varies.

#### Configuration

```bash
# Self-hosted SearXNG (recommended)
docker run -d --name searxng -p 8080:8080 searxng/searxng

# Sovrant
export SOVRANT_WEB_SEARCH=searxng
export SEARXNG_BASE_URL=http://localhost:8080
export SEARXNG_MIN_INTERVAL_MS=500   # optional, default 0
```

#### Implementation plan

1. Add `SearxngSearchProvider` under `src/Sovrant.Tools/Web/Providers/` (or wherever the existing `BraveSearchProvider` / equivalent lives)
2. Wire selection in the `WebSearch` tool's provider factory keyed on `SOVRANT_WEB_SEARCH=searxng`
3. Add `category` argument to the `WebSearch` tool schema (optional, defaults to `general`)
4. Register a health-check ping (`GET /healthz`) with `SmartRouter` so status shows up in `/v1/router/status`
5. Document the Docker one-liner and env vars in `README.md` § Web Search and `docs/configuration.md`
6. Tests: provider unit tests with a mocked HTTP client, category mapping, error path on 429, health-check integration

**Verification:**
- `dotnet build` exits 0
- With a local SearXNG container running, `WebSearch` returns aggregated results from multiple engines
- `SOVRANT_WEB_SEARCH=searxng` with no `SEARXNG_BASE_URL` fails fast with a clear error
- `category=code` returns developer-oriented results (GitHub, Stack Overflow, etc.)
- `/v1/router/status` shows SearXNG health when configured
- Other web search backends (Brave, Tavily, OpenAI Responses) continue to work unchanged

**Non-goals:**
- Shipping a bundled SearXNG container (users self-host)
- Crawling / indexing — this is purely query-time aggregation; tools like Crawl4AI / Firecrawl are out of scope
- Public-instance fallback — explicitly not provided for rate-limit hygiene reasons

---

## Phase 60 — Hermes Agent Integration via MCP (Alternative Claw Provider)

**Depends on:** Phase 16 (Dynamic MCP Tool Proxy), Phase 50 (OpenClaw integration — establishes the `IFederationBus` abstraction this phase implements a second backend for)
**Difficulty:** Medium

**Goal:** Add [Hermes Agent](https://github.com/NousResearch/hermes-agent) (by Nous Research) as a second federation bus provider alongside OpenClaw. Hermes Agent is an open-source, self-improving AI agent framework that ships an **MCP server mode** (`hermes mcp serve`) and an **OpenAI-compatible API**. Where OpenClaw is a routing gateway bridging messaging platforms to agents, Hermes is a full agent execution engine with its own planning loop, skill learning, and orchestration. Together they give Sovrant two complementary federation options: OpenClaw for human-reachable chat-channel routing, Hermes for agent-to-agent delegation with adaptive skill acquisition.

#### What Hermes Agent is

Hermes Agent (MIT license, Python, ~65K GitHub stars) is a self-improving agent framework built by Nous Research. Key capabilities:

| Feature | Description |
|---|---|
| **Self-improving skills** | Closed learning loop — agent creates reusable "skills" from experience, refines them over use |
| **MCP client** | Connects to any MCP server at startup, discovers tools, registers with namespaced prefixes (`mcp_<server>_<tool>`) |
| **MCP server mode** | `hermes mcp serve` exposes conversations, sessions, and messaging tools to any MCP client |
| **Sampling support** | MCP servers can request LLM inference from Hermes via `sampling/createMessage` |
| **OpenAI-compatible API** | HTTP server exposing standard `/v1/chat/completions` endpoint backed by the Hermes agent loop |
| **Subagent delegation** | Parent agents spawn child agents in isolated terminals, fan out work, collect results |
| **5 sandbox backends** | Local, Docker, SSH, Singularity, Modal — agent execution isolation at every level |

#### How Hermes compares to OpenClaw

| Dimension | OpenClaw (Phase 50) | Hermes Agent (this phase) |
|---|---|---|
| **Role** | Message routing gateway | Agent execution engine |
| **Strength** | Bridges 8+ messaging platforms (Discord, Slack, Telegram, WhatsApp, Signal, iMessage, Matrix) — every swarm becomes reachable from a phone | Self-improving skills, deep agent-to-agent delegation, adaptive planning |
| **Integration surface** | 9 MCP tools (conversations, messages, events, permissions) | MCP server mode + OpenAI-compatible HTTP API |
| **Orchestration model** | Route-based pub/sub — agents publish events, operators subscribe from chat channels | Subagent delegation (L0), proposed DAG workflows (L1), shared scratchpad (L2), live dialogue (L3) |
| **When to use** | Human-in-the-loop, cross-platform notifications, approval routing | Agent-to-agent task delegation where the remote agent has specialised skills or domain knowledge |

**They are complementary, not competing.** A Sovrant swarm could use OpenClaw for human approval routing while delegating specialised subtasks to a Hermes agent that has learned domain-specific skills.

#### Architecture

The key insight: Phase 50 introduces `OpenClawBusClient` as a concrete implementation. This phase extracts the federation bus abstraction (`IFederationBus`) and adds `HermesBusClient` as a second implementation. Sovrant agents don't care which bus they're talking to — they call `PublishAsync`, `DelegateAsync`, `SubscribeAsync`.

```
src/Sovrant.Agents/Swarm/Bus/
  IFederationBus.cs                    ← abstraction extracted from Phase 50's OpenClawBusClient
  OpenClaw/
    OpenClawBusClient.cs               ← Phase 50's implementation (refactored to implement IFederationBus)
  Hermes/
    HermesBusClient.cs                 ← MCP-backed client wrapping `hermes mcp serve`
    HermesApiClient.cs                 ← optional: OpenAI-compatible HTTP client for direct API mode
    HermesSkillDiscovery.cs            ← queries Hermes for its learned skills, surfaces them as delegatable capabilities
```

#### Integration modes

Sovrant can talk to Hermes in two ways:

**Mode 1 — MCP (recommended):** Sovrant launches `hermes mcp serve` as a managed MCP child process (same pattern as OpenClaw). Hermes tools surface in the Sovrant tool registry via Phase 16's `MCPTool` proxy. `HermesBusClient` wraps these tools into the `IFederationBus` interface. Transport: stdio or StreamableHTTP.

**Mode 2 — OpenAI-compatible API:** Sovrant treats a running Hermes instance as an OpenAI-compatible endpoint. Useful when Hermes is deployed as a remote service. Sovrant's existing `OpenAiCompatProvider` can route requests to it, but `HermesApiClient` adds agent-specific capabilities (session management, skill queries) on top.

#### Configuration

```jsonc
// .sovrant/swarm.json — federation bus providers
{
  "federation": {
    "mode": "manager-led",
    "providers": {
      "openclaw": {
        "enabled": true,
        "mcpServerName": "openclaw"
        // ... existing Phase 50 config
      },
      "hermes": {
        "enabled": true,
        "mode": "mcp",                              // "mcp" | "api"
        "mcpServerName": "hermes",                   // references entry in mcp.json
        "api": {                                     // only used when mode = "api"
          "baseUrl": "http://localhost:8080",
          "apiKey": "${HERMES_API_KEY}"
        },
        "skillDiscovery": true,                      // query Hermes for learned skills on connect
        "delegationRoutePrefix": "sovrant/hermes"
      }
    },
    "defaultProvider": "openclaw",                   // which bus handles unqualified PublishAsync calls
    "managerAgent": "swarm-manager",
    "maxChildSwarms": 8
  }
}
```

```jsonc
// .sovrant/mcp.json — Hermes as a managed MCP server
{
  "mcpServers": {
    "hermes": {
      "command": "hermes",
      "args": ["mcp", "serve", "--host", "localhost", "--port", "8765"],
      "env": {
        "HERMES_MODEL": "openrouter/anthropic/claude-sonnet-4-6:free"
      }
    }
  }
}
```

#### Components

| Component | What it does |
|---|---|
| **`IFederationBus`** | Abstraction over federation bus providers: `PublishAsync`, `SubscribeAsync`, `DelegateAsync`, `QueryCapabilitiesAsync`. Extracted from Phase 50's `OpenClawBusClient`. |
| **`HermesBusClient`** | `IFederationBus` implementation backed by Hermes MCP tools. Translates Sovrant swarm events into Hermes conversations/messages. |
| **`HermesApiClient`** | Optional HTTP client for Hermes's OpenAI-compatible API. Used when `mode = "api"`. |
| **`HermesSkillDiscovery`** | Queries Hermes for its learned skill catalogue on connection. Surfaces skills as delegatable capabilities so the swarm manager can route subtasks to Hermes when it has a relevant skill. |
| **`FederationBusRouter`** | Routes `PublishAsync`/`DelegateAsync` calls to the correct provider based on route prefix or explicit provider hint. Supports fan-out (publish to both OpenClaw and Hermes simultaneously). |
| **`CompositeFederationBus`** | Wraps multiple `IFederationBus` instances. Manager agents can use OpenClaw for human notifications while delegating compute-heavy subtasks to Hermes — same swarm, two buses. |

#### Implementation plan

1. Extract `IFederationBus` interface from Phase 50's `OpenClawBusClient`. Methods: `PublishAsync`, `SubscribeAsync`, `DelegateAsync(task, capabilities?)`, `QueryCapabilitiesAsync`, `HealthCheckAsync`. Refactor `OpenClawBusClient` to implement the new interface — zero behavior change.
2. Implement `HermesBusClient : IFederationBus` backed by Phase 16's MCP tool proxy. On connect, discover Hermes's available tools and map them to `IFederationBus` operations. `DelegateAsync` creates a Hermes conversation, sends the task, polls for completion, returns the result.
3. Implement `HermesSkillDiscovery` — on startup (and periodically), query Hermes for its learned skills. Cache the skill catalogue locally. The swarm manager can inspect this to decide whether to delegate a subtask to Hermes vs. running it in-process.
4. Implement `FederationBusRouter` — given a `PublishAsync` call with a route, determine which provider handles it based on route prefix or explicit `provider: "hermes"` hint. Default provider from config.
5. Implement `CompositeFederationBus` — the DI-registered `IFederationBus` that wraps all enabled providers. Supports parallel fan-out for publish operations.
6. Optional: `HermesApiClient` for API mode — thin OpenAI-compatible HTTP client with Hermes-specific extensions (session management, skill listing).
7. Extend `SwarmConfig.Federation.Providers` to accept multiple named providers with per-provider config.
8. Wire into DI: register `IFederationBus` → `CompositeFederationBus` when multiple providers enabled, or the single concrete client when only one is configured.
9. Extend `SwarmManagerAgent` template to be provider-aware — can route different subtasks to different bus providers based on the task's nature and Hermes's skill catalogue.
10. New endpoints:
    - `GET /v1/swarm/hermes/skills` — cached Hermes skill catalogue
    - `GET /v1/swarm/hermes/status` — Hermes connection health + MCP tool list
    - `GET /v1/swarm/federation/providers` — all registered providers and their status
11. CLI: `sovrant federation providers` (list), `sovrant federation skills hermes` (Hermes skill catalogue)
12. Tests:
    - `IFederationBus` contract tests run against both `OpenClawBusClient` and `HermesBusClient` (shared test suite, parameterized by provider)
    - `FederationBusRouter`: route prefix matching, default provider fallback, explicit provider hint
    - `CompositeFederationBus`: fan-out publishes to both, `DelegateAsync` routes to the correct provider
    - `HermesSkillDiscovery` against a mock MCP server returning a skill catalogue
    - Manager-led swarm with mixed delegation: human approval via OpenClaw, subtask execution via Hermes
    - Integration test gated behind `HERMES_E2E=1`: real `hermes mcp serve` → delegate task → collect result

#### Acceptance criteria

- `dotnet build` exits 0
- Phase 50's `OpenClawBusClient` refactored to `IFederationBus` with zero behavior change (existing tests pass)
- With Hermes configured, `sovrant federation providers` shows both OpenClaw and Hermes with health status
- `DelegateAsync` to Hermes sends a task, Hermes processes it with its agent loop, Sovrant receives the result
- `sovrant federation skills hermes` lists Hermes's learned skills
- A manager-led swarm can use OpenClaw for human notifications while delegating subtasks to Hermes
- Disabling Hermes in config falls back to OpenClaw-only with no errors

#### Non-goals

- Running Hermes in-process. Hermes is a Python application — Sovrant communicates with it over MCP (stdio/HTTP) or its OpenAI-compatible API. No Python embedding.
- Replacing OpenClaw. Hermes and OpenClaw serve different purposes. OpenClaw remains the primary choice for human-reachable routing.
- Managing Hermes's internal skill library. Sovrant reads Hermes's skills for routing decisions but does not write, edit, or delete them.
- A2A (Agent-to-Agent Protocol) support. Google's A2A is a promising standard but not yet mature enough to build on. MCP is the integration protocol for this phase; A2A can be evaluated as a future addition.

---

## Phase 62 — Sophisticated Conversational UX Across CLI, Desktop & Web (Intent-Driven Interaction & Voice)

**Depends on:** Phase 59 (intent classification + semantic gate), Phase 56 (web frontend), Phase 61 (remote mode), Phase 55 (cost tracking — for cost dashboard and budget UI)
**Difficulty:** High

**Goal:** Elevate the user experience across all three surfaces (CLI, Desktop, Web) from "chat box that calls tools" to a sophisticated, intent-aware conversational interface. The system should feel like speaking with an intelligent collaborator — understanding nuance, adapting its interaction style to the prompt's intent, surfacing the right UI affordances at the right time, and supporting voice as a first-class input/output channel.

**Why this matters:** Today all three surfaces share the same flat chat UX — a text box, a streaming response, and optional tool confirmations. But the intent classifier (Phase 59) already knows *what the user wants* before the LLM responds. That signal should drive the entire interaction: the UI layout, the response format, the confirmation flow, and the level of autonomy. A user asking "explain monads" should get a clean reading experience; a user saying "refactor auth.cs" should see a diff view with approve/reject; a user saying "build me an expense tracker" should see a project plan with checkboxes. Same runtime, different presentations.

### Components

| Component | Surface | What it does |
|---|---|---|
| **Intent-Adaptive Response Rendering** | All | Maps `IntentClass` to a response renderer: `Explain` → rich markdown with syntax highlighting and collapsible sections; `CodeGeneration`/`CodeEdit`/`Refactor` → side-by-side diff view; `Planning` → interactive checklist; `Debugging` → error trace with highlighted lines; `Compare` → comparison table; `Conversation` → plain chat bubble |
| **Contextual Input Affordances** | Desktop, Web | The input area adapts based on conversation state: shows file drop zone when intent is code-related; shows "Attach context" button for explain/research intents; shows quick-action chips ("Run tests", "Apply changes", "Show diff") after code generation turns |
| **Smart Suggestions & Follow-ups** | All | After each response, the system suggests 2–3 contextual follow-up actions based on the intent and result. After a code review: "Apply suggestions", "Explain issue #2", "Write tests for flagged code". After a plan: "Start execution", "Modify step 3", "Export as markdown" |
| **Conversational Memory Indicators** | Desktop, Web | Visual indicators showing the system remembers context: "Continuing from your auth refactor discussion", session topic tags, pinned context items the user can see and dismiss |
| **Voice Input/Output** | Desktop, Web | Speech-to-text for input (browser Web Speech API / desktop native), text-to-speech for responses (configurable, off by default). Voice mode adapts: shorter responses, confirmation prompts before destructive actions, audio cues for tool execution status |
| **Prompt Composition Assistant** | All | When the intent classifier returns low confidence or `NeedsClarification`, instead of a generic "Could you clarify?", the UI shows structured options: radio buttons for likely intents, a template prompt the user can edit, or a guided wizard for complex multi-step requests |
| **Thinking/Reasoning Transparency** | All | Show the intent classification, model tier selection, and routing decision in a collapsible "thinking" panel. Users see: "Intent: CodeGeneration (0.85 confidence) → Model: claude-sonnet → Tools: enabled". Builds trust and helps users learn to write better prompts |
| **Token Usage Display** | Desktop, Web | Show input and output token counts per turn and cumulative per session. Rendered inline below each assistant message (e.g., "↑ 1,204 tokens · ↓ 832 tokens") and as a running total in the session header/sidebar. When Phase 55 cost tracking is active, also shows estimated cost per turn and session total (e.g., "↑ 1,204 · ↓ 832 · $0.003"). CLI surfaces this via `--verbose` flag or `sovrant dashboard` command |
| **Unified Dashboard** | All | A multi-tab dashboard view that aggregates operational visibility into one place. Desktop: full Avalonia view navigable from sidebar or `Ctrl+Shift+D`. Web: `/dashboard` Blazor page with tab navigation. CLI: `sovrant dashboard` command that prints a combined status table. Tabs described below — cost is one tab, not the whole dashboard. The dashboard consumes existing endpoints (`GET /v1/status`, `GET /v1/usage`, `GET /v1/cost`) so the data layer is already built. Tabs: **Overview** (active model, provider health, active sessions, quick spend summary), **Cost & Budget** (Phase 55 — daily/weekly/monthly spend, per-model and per-session breakdowns, budget gauges, budget configuration), **Sessions** (active sessions with token counts, resume links, session timeline), **Providers** (provider health, latency, error rates, routing scores — data from `/v1/status`), **Models** (available models, pricing snapshot age, per-model usage stats). Additional tabs can be added by future phases (e.g. Evals, Workflows, Team activity) |
| **Budget Inline Warnings** | Desktop, Web | When `BudgetEnforcer` hits 80% or 100% threshold, display an inline warning banner in the chat area: amber for 80% ("You've used 80% of your $5.00 session budget"), red for 100% with a "Budget exceeded" blocking message. Dismissible for 80%, non-dismissible for 100% |
| **Tone & Personality Adaptation** | All | Configurable interaction style per workspace: "concise" (terse, code-focused), "mentor" (explains reasoning, suggests learning resources), "pair programmer" (collaborative, asks clarifying questions), "executive" (summaries and decisions only). Injected into system prompt based on user preference |

### CLI-Specific Enhancements

| Feature | What it does |
|---|---|
| **Rich terminal rendering** | Intent-aware output: `Explain` → boxed markdown with Spectre.Console panels; `CodeGeneration` → syntax-highlighted code blocks with copy hints; `Planning` → numbered task list with status markers; `Diff` → colored unified diff |
| **Interactive confirmation flows** | Multi-step plans show a numbered list → user types step number to approve/skip/modify individual steps instead of all-or-nothing |
| **Progress spinners with context** | During tool execution: `[2/5] Reading auth.cs...` with elapsed time, not just a generic spinner |
| **Command completion** | Shell completion that understands Sovrant-specific patterns: `sovrant chat "fix the bug in` → suggests recent file names from the project |

### Desktop-Specific Enhancements

| Feature | What it does |
|---|---|
| **Split-pane response view** | Code intents automatically open a split view: chat on left, code/diff/artifact on right. Resizable, collapsible |
| **Inline code actions** | Hover actions on generated code: "Copy", "Apply to file", "Open diff", "Run". No need to copy-paste from chat |
| **Artifact preview panel** | When the intent produces an artifact (file, document, plan), it renders live in the artifact panel with syntax highlighting, not just a chat message |
| **Session timeline** | Visual timeline showing conversation flow: messages, tool calls, artifacts created, decisions made. Clickable to jump to any point |
| **Dashboard (Desktop)** | Full Avalonia view (`Ctrl+Shift+D` or sidebar icon) with tab strip matching the Unified Dashboard component. **Overview tab:** active model, provider health indicators, session count, quick spend counter. **Cost tab:** summary cards (today/week/month), per-model and per-session cost tables, daily spend bar chart (LiveCharts2 or OxyPlot), budget gauge bars with color thresholds, budget configuration panel (slider + text input, presets $1/$5/$10/$50/unlimited) that writes to `.sovrant/cost.json` and hot-reloads `BudgetEnforcer`. **Sessions tab:** active sessions list with token counts, resume buttons, and mini timeline. **Providers tab:** provider cards with latency/error rate/score from `/v1/status`. The sidebar also shows a mini spend counter that links into the dashboard |
| **Keyboard-driven workflow** | `Ctrl+Enter` to send, `Ctrl+Shift+Enter` to send and auto-approve all tools, `Ctrl+D` to toggle diff view, `Ctrl+P` to toggle plan view |

### Web-Specific Enhancements

| Feature | What it does |
|---|---|
| **Responsive intent layout** | Mobile: stacked chat; tablet: side panel for artifacts; desktop: full split-pane with resizable columns |
| **Collaborative indicators** | When connected to a shared server (Phase 61), show who else is in the workspace, their active sessions, and allow session sharing |
| **Dashboard (Web)** | `/dashboard` Blazor page with tab navigation matching the Unified Dashboard component. Same tabs as Desktop (Overview, Cost, Sessions, Providers, Models) rendered with Blazor components. Responsive layout: mobile collapses tabs to dropdown, tablet shows two-column cards, desktop shows full tab strip with data tables. Cost tab includes daily spend sparkline (lightweight SVG or Chart.js interop). Budget configuration via `PUT /v1/cost/config` with hot-reload. Deep-linkable tabs via URL hash (`/dashboard#cost`, `/dashboard#sessions`) |
| **Export & share** | One-click export of a conversation thread as markdown, PDF, or shareable link |
| **Notification system** | Browser notifications for long-running tasks: "Your refactor plan is ready for review", "Build completed with 2 warnings" |

### Voice Architecture

```
User speaks → Browser/Desktop Speech-to-Text → Text prompt
                                                    ↓
                                           IntentClassifier (Phase 59)
                                                    ↓
                                           ConversationRuntime
                                                    ↓
                                           Response text
                                                    ↓
                          Text-to-Speech (optional) ← Response rendered in UI
```

- **Input:** Web Speech API (browser), Windows Speech Recognition / whisper.cpp (desktop)
- **Output:** Web Speech Synthesis API (browser), Windows SAPI / configurable TTS engine (desktop)
- **Voice mode toggle:** `SOVRANT_VOICE=true` env var or UI toggle
- **Safety:** Voice mode always requires explicit confirmation for destructive tool actions (no auto-approve via voice)
- **CLI:** No voice support (terminal has no audio context). Users who want voice + CLI can use a desktop app as input and pipe to CLI

### Prompt Composition Templates

When `NeedsClarification` is true, the UI presents structured alternatives rather than free-text:

```
You said: "test"

What would you like to do?
  ○ Run the test suite          → "run dotnet test"
  ○ Create a new test file      → "create unit tests for [file]"
  ○ Test the chat connection    → (just chatting)
  ○ Something else              → [free text input]
```

Templates are driven by the `IntentClass` + `SuggestedClarification` from `SemanticIntentGate` (Phase 59a), extended with per-intent option sets.

### Tone Profiles (System Prompt Injection)

```json
{
  "concise": "Be brief. Lead with code or actions. Skip explanations unless asked.",
  "mentor": "Explain your reasoning. Suggest learning resources. Ask if the user wants deeper explanation.",
  "pair_programmer": "Think out loud. Ask clarifying questions. Propose alternatives before committing.",
  "executive": "Summarize decisions and outcomes. Skip implementation details. Highlight risks and trade-offs."
}
```

Stored per-workspace in user settings. Injected into system prompt by `ConversationRuntime` alongside intent context.

### Implementation Plan

1. **Intent-to-renderer mapping** — Create `IResponseRenderer` interface with implementations per intent class. CLI uses Spectre.Console, Desktop uses Avalonia views, Web uses Blazor components. The runtime emits `RuntimeEvent.IntentClassified` at turn start so the UI can pre-configure.
2. **Smart suggestions engine** — After each turn, generate 2–3 follow-up suggestions based on intent + result. Rule-based initially (Phase 59 classifier), LLM-generated later. Emit as `RuntimeEvent.SuggestedActions`.
3. **Prompt composition UI** — Extend `SemanticIntentGate.BuildClarification()` to return structured options (not just a string). Desktop and Web render as radio buttons; CLI renders as numbered list.
4. **Thinking panel** — Add `RuntimeEvent.RoutingDecision` event with intent, confidence, model, tier. All three surfaces render it in a collapsible/debug panel.
5. **Token usage display** — Subscribe to `TurnComplete` events (already carry `InputTokens`/`OutputTokens`). Desktop: add a `TokenUsageBadge` control below each assistant message showing "↑ N · ↓ N" with optional cost from `ICostModel` (Phase 55). Web: Blazor `<TokenBadge>` component. Session totals accumulated in a `SessionTokenTracker` and shown in sidebar. CLI: print token line when `--verbose`.
6. **Unified dashboard shell** — Define `IDashboardTab` interface with `Name`, `Icon`, and `Render()` method. Desktop: `DashboardView` Avalonia view with `TabStrip` + `ContentControl`, navigable via sidebar icon or `Ctrl+Shift+D`. Web: `/dashboard` Blazor page with `<TabNavigation>` component and deep-linkable hash routes. CLI: `sovrant dashboard` command that prints a combined Spectre.Console table. Each tab is a self-contained component that can be developed independently.
7. **Dashboard — Overview tab** — Summary view consuming `GET /v1/status`. Shows: active model badge, provider health cards (green/amber/red dots), active session count, quick spend counter (from `CostDashboardService` if enabled). Desktop: Avalonia `UniformGrid` of status cards. Web: Blazor `<OverviewTab>`. CLI: single-table summary.
8. **Dashboard — Cost & Budget tab** — Consumes `GET /v1/cost?range=...` and `CostDashboardService`. Summary cards (today/week/month), per-model and per-session cost tables (sortable), budget gauge bars with color thresholds, budget configuration panel (slider + text input, presets, writes to `.sovrant/cost.json` via `PUT /v1/cost/config`, hot-reloads `BudgetEnforcer`). Desktop: daily spend bar chart (LiveCharts2 or OxyPlot). Web: daily sparkline (SVG or Chart.js interop). Budget inline warnings injected into chat `ItemsControl` at 80%/100% thresholds.
9. **Dashboard — Sessions tab** — Consumes `GET /v1/usage`. Active sessions list with token counts, resume buttons, per-session cost if Phase 55 is active. Desktop: `DataGrid` with session resume action. Web: sortable table with session links.
10. **Dashboard — Providers tab** — Consumes `GET /v1/status`. Provider cards with latency/error rate/score/health. Desktop: `ItemsRepeater` with provider cards. Web: responsive card grid.
11. **Dashboard — Models tab** — Consumes `GET /v1/models`. Available models with pricing snapshot age (if Phase 55), per-model usage stats from cost log. Desktop + Web: sortable table.
12. **Tone profiles** — Add `ToneProfile` to workspace settings. `ConversationRuntime` reads it and appends to system prompt.
13. **Voice input (Web)** — Add `SpeechInputService` using Web Speech API. Blazor interop via JS. Toggle button in chat input area.
14. **Voice input (Desktop)** — Add `DesktopSpeechService` using Windows Speech Recognition or whisper.cpp via P/Invoke.
15. **Voice output** — Add `SpeechOutputService` (Web Speech Synthesis / Windows SAPI). Configurable per-session.
16. **CLI rich rendering** — Add Spectre.Console renderers for each intent class. Progress bars for multi-step plans.
17. **Desktop split-pane** — Add `SplitPaneView` that activates automatically for code/artifact intents.
18. **Session timeline (Desktop)** — Visual timeline component fed by `RuntimeEvent` stream.
19. **Web responsive layout** — CSS grid breakpoints for mobile/tablet/desktop with intent-aware panel allocation.
20. **Follow-up action chips** — Clickable UI elements after each response that populate the input with the suggested follow-up.

### Acceptance Criteria

- All three surfaces (CLI, Desktop, Web) render responses differently based on intent class
- `Explain` intent → rich markdown rendering (not raw text)
- `CodeGeneration` intent → syntax-highlighted code with "Apply" action
- `Planning` intent → interactive checklist
- `NeedsClarification` → structured options UI (not just a text question)
- Voice input works on Desktop and Web (opt-in)
- Tone profiles affect system prompt and response style
- Thinking/routing panel shows intent, model, and confidence
- Token usage (input/output) displayed per turn on Desktop and Web; session total visible in header/sidebar
- When cost tracking (Phase 55) is enabled, estimated cost shown alongside token counts
- Unified dashboard accessible on all three surfaces: Desktop (`Ctrl+Shift+D`), Web (`/dashboard`), CLI (`sovrant dashboard`)
- Dashboard Overview tab shows active model, provider health, session count, and quick spend summary
- Dashboard Cost tab shows daily/weekly/monthly spend, per-model and per-session breakdowns, budget gauges, and budget configuration
- Dashboard Sessions tab shows active sessions with token counts and resume links
- Dashboard Providers tab shows provider health, latency, error rates from `/v1/status`
- Budget warnings appear inline in chat at 80% (amber, dismissible) and 100% (red, blocking)
- Budget caps configurable from the dashboard Cost tab on Desktop and Web with immediate effect
- Dashboard is extensible — future phases can add tabs (Evals, Workflows, Teams) without restructuring
- Smart follow-up suggestions appear after each turn
- `dotnet build Sovrant.slnx` exits 0
- All existing tests pass (no regressions)

### Non-goals

- Real-time multi-user collaboration (beyond session sharing indicators)
- Custom voice model training or voice cloning
- Non-English voice support (English-only in first iteration)
- Plugin/extension system for custom renderers (future phase)

---

## Phase 64 — Cloud Storage Backends & Workspace Isolation (Google Docs, Box, Amazon S3)

**Depends on:** Phase 53 (scoped artifact storage — `IArtifactStore` + `IArtifactStoreFactory`), Phase 35 (workspaces), Phase 36 (projects)
**Relates to:** Phase 47 (workspace backup/export), Phase 38 (per-user auth)
**Difficulty:** Large

**Goal:** Extend the artifact and workspace storage layer to support cloud backends — Amazon S3, Google Drive/Docs, and Box — as first-class storage providers. Each workspace or project can independently select a storage backend, enabling true multi-tenant isolation where different teams, clients, or projects keep their work areas in separate cloud accounts.

### Motivation

Phase 53 shipped `IArtifactStore` and `IArtifactStoreFactory` with a `LocalArtifactStore` implementation and a factory that recognizes `"local"` as the backend key. The abstraction was explicitly designed for cloud follow-up: `GetAccessUrlAsync` returns presigned URLs for cloud stores and `file://` for local. The `{workspace_id}/{project_id}/{run_id}/` path layout maps directly to S3 prefixes, Google Drive folder hierarchies, and Box folder trees.

What's missing:
- No cloud `IArtifactStore` implementations exist yet.
- Workspace/project config doesn't carry a `storage_backend` setting — all tenants share the local filesystem.
- No document-aware integration (Google Docs, Box Notes) for structured output beyond raw files.
- No credential management for per-workspace cloud accounts (OAuth flows for Google/Box, IAM roles or access keys for S3).

### Target Architecture

#### Storage Backend Registry

```
IArtifactStoreFactory
  ├── "local"    → LocalArtifactStore (existing)
  ├── "s3"       → S3ArtifactStore (new)
  ├── "gcs"      → GcsArtifactStore (new, Google Cloud Storage)
  ├── "gdrive"   → GoogleDriveArtifactStore (new)
  ├── "box"      → BoxArtifactStore (new)
  └── "azure"    → AzureBlobArtifactStore (future)
```

Each backend implements `IArtifactStore`. The factory reads per-workspace config to select the backend. A workspace without explicit config falls back to the global default (`SOVRANT_ARTIFACTS_BACKEND` env var, default `"local"`).

#### Per-Workspace Storage Config

Add `storage_backend` and `storage_config` columns to the `workspaces` table:

```sql
ALTER TABLE workspaces ADD COLUMN storage_backend TEXT DEFAULT 'local';
ALTER TABLE workspaces ADD COLUMN storage_config TEXT; -- JSON blob for backend-specific settings
```

`storage_config` holds backend-specific settings as JSON:

| Backend | `storage_config` schema |
|---|---|
| `s3` | `{ "bucket": "sovrant-ws-acme", "region": "us-east-1", "prefix": "artifacts/", "role_arn": "arn:aws:iam::..." }` |
| `gdrive` | `{ "folder_id": "1abc...", "service_account_key_ref": "cred:gdrive-acme" }` |
| `box` | `{ "folder_id": "12345", "client_id": "...", "client_secret_ref": "cred:box-acme" }` |
| `gcs` | `{ "bucket": "sovrant-acme", "prefix": "artifacts/" }` |
| `local` | `null` (uses default `SOVRANT_ARTIFACTS_ROOT`) |

Credentials are stored via the existing `ICredentialStore` (SQLite `credentials` table, encrypted at rest) — `storage_config` only holds references, never raw secrets.

#### Amazon S3 Backend (`S3ArtifactStore`)

- Uses the AWS SDK for .NET (`AWSSDK.S3`).
- Bucket per deployment or per workspace (configurable).
- Object key layout: `{workspace_id}/{project_id}/{run_id}/{relative_path}`.
- `GetAccessUrlAsync` returns presigned GET URLs with configurable TTL.
- `WriteAsync` uses multipart upload for files > 5 MB.
- `DeleteAsync` uses `DeleteObjectsAsync` with batched keys.
- Supports IAM roles (for EC2/ECS/Lambda), access keys, and assumed roles (for cross-account).
- `ListAsync` uses `ListObjectsV2` with prefix filtering.

#### Google Drive Backend (`GoogleDriveArtifactStore`)

- Uses the Google Drive API v3 via `Google.Apis.Drive.v3`.
- Workspace → top-level Drive folder. Projects → subfolders. Runs → leaf folders.
- `WriteAsync` creates files; for `.md`/`.txt` content, optionally converts to Google Docs format for native editing.
- `ReadAsync` exports Google Docs back to markdown/plain text.
- `GetAccessUrlAsync` returns shareable Drive links with domain-scoped ACLs.
- Auth: OAuth 2.0 consent flow (interactive) or service account key (headless).
- Supports shared drives (Team Drives) for workspace-level isolation.

#### Box Backend (`BoxArtifactStore`)

- Uses the Box .NET SDK (`Box.V2`).
- Folder hierarchy mirrors S3 key layout: workspace → project → run → files.
- `WriteAsync` uploads files; for `.md`/`.txt`, optionally creates Box Notes.
- `GetAccessUrlAsync` returns shared links with password/expiry.
- Auth: OAuth 2.0 (user context) or JWT (server-to-server for enterprise).
- Supports Box metadata templates for tagging artifacts with run context.

#### Google Cloud Storage Backend (`GcsArtifactStore`)

- Uses `Google.Cloud.Storage.V1`.
- Same prefix layout as S3 (`{workspace_id}/{project_id}/{run_id}/`).
- `GetAccessUrlAsync` returns signed URLs.
- Auth: application default credentials, service account key, or workload identity.

### Workspace Isolation Model

```
Workspace "Acme Corp"
  ├── storage_backend: "s3"
  ├── storage_config: { bucket: "acme-sovrant", region: "us-east-1" }
  ├── Project "Backend API"
  │     └── runs/ → s3://acme-sovrant/ws-acme/proj-api/{run_id}/
  └── Project "Mobile App"
        └── runs/ → s3://acme-sovrant/ws-acme/proj-mobile/{run_id}/

Workspace "Personal"
  ├── storage_backend: "local"  (default)
  └── Project "experiments"
        └── runs/ → ~/.sovrant/artifacts/ws-personal/proj-experiments/{run_id}/

Workspace "Client XYZ"
  ├── storage_backend: "gdrive"
  ├── storage_config: { folder_id: "1abc...", service_account_key_ref: "cred:gdrive-xyz" }
  └── Project "Audit Report"
        └── runs/ → Google Drive: Client XYZ/Audit Report/{run_id}/
```

Each workspace is hermetically sealed — artifacts in workspace A are never accessible from workspace B, enforced at the storage backend level (separate buckets, folders, or credentials).

### API Surface

| Endpoint | Method | Description |
|---|---|---|
| `PUT /v1/workspaces/{id}/storage` | PUT | Configure storage backend for a workspace (admin only) |
| `GET /v1/workspaces/{id}/storage` | GET | Read current storage config (redacted credentials) |
| `POST /v1/workspaces/{id}/storage/test` | POST | Verify connectivity to the configured backend |
| `POST /v1/workspaces/{id}/storage/migrate` | POST | Migrate artifacts from one backend to another |

### Implementation Plan

1. **Database migration (V013)** — add `storage_backend` + `storage_config` columns to `workspaces`.
2. **Scoped factory** — `IArtifactStoreFactory.Create(string backend, string? configJson)` overload that accepts backend-specific config. `DefaultArtifactStoreFactory` dispatches to the correct implementation.
3. **S3 backend** — `S3ArtifactStore` in `Sovrant.Runtime.Artifacts.Cloud`. New NuGet: `AWSSDK.S3`.
4. **Google Drive backend** — `GoogleDriveArtifactStore`. New NuGet: `Google.Apis.Drive.v3`.
5. **Box backend** — `BoxArtifactStore`. New NuGet: `Box.V2`.
6. **GCS backend** — `GcsArtifactStore`. New NuGet: `Google.Cloud.Storage.V1`.
7. **Storage routes** — `PUT/GET /v1/workspaces/{id}/storage` in `WorkspaceRoutes`.
8. **Migration tool** — `POST /v1/workspaces/{id}/storage/migrate` streams artifacts from source to destination backend.
9. **Tests** — integration tests with mocked cloud SDK clients; contract tests verifying all backends produce identical behavior for the `IArtifactStore` interface.

### Acceptance Criteria

- [ ] `IArtifactStoreFactory.Create("s3", configJson)` returns a working `S3ArtifactStore`
- [ ] `IArtifactStoreFactory.Create("gdrive", configJson)` returns a working `GoogleDriveArtifactStore`
- [ ] `IArtifactStoreFactory.Create("box", configJson)` returns a working `BoxArtifactStore`
- [ ] Workspace storage config persisted in SQLite, credentials stored via `ICredentialStore`
- [ ] `PUT /v1/workspaces/{id}/storage` configures backend; `POST .../test` verifies connectivity
- [ ] Artifacts written by agents in workspace A are stored in workspace A's configured backend
- [ ] Artifacts in workspace B are unreachable from workspace A (isolation verified by test)
- [ ] Migration endpoint copies all artifacts from one backend to another without data loss
- [ ] `LocalArtifactStore` remains the default — no cloud dependency for single-user/self-hosted deployments
- [ ] All existing tests continue to pass (cloud backends do not affect local-only code paths)

---

## Phase 65 — Video Generation (fal.ai, Kling AI & Pluggable Providers)

**Depends on:** Phase 53 (artifact storage), Phase 54 (model capability registry), Phase 64 (cloud storage backends — for large video files)

**Goal:** Give Sovrant the ability to generate, preview, and manage video content through external video generation APIs. Users can request video creation from chat across all delivery modes (CLI, Desktop, Web), with results stored as workspace-scoped artifacts.

### Why

Video generation is rapidly becoming a core creative capability. Services like fal.ai and Kling AI expose text-to-video and image-to-video APIs that can be orchestrated by an agentic coding assistant. Use cases include:

- Generating demo videos from text descriptions
- Creating animated content from static images or diagrams
- Producing short explainer or marketing clips as part of a project workflow
- Agent-driven video pipelines where the agent scripts, generates, and iterates on video content

### Provider Architecture

```
IVideoProvider (interface)
  ├── FalAiVideoProvider        — fal.ai (text-to-video, image-to-video, lip-sync, etc.)
  ├── KlingAiVideoProvider      — Kling AI (text-to-video, image-to-video)
  └── (future: Runway, Pika, Luma, Stability Video, etc.)

IVideoProviderFactory
  └── Resolves provider by name from DI, reads config from providers.json
```

Each provider implements a common interface:

```csharp
public interface IVideoProvider
{
    string Name { get; }
    Task<VideoGenerationResult> GenerateAsync(VideoRequest request, CancellationToken ct);
    Task<VideoStatus> CheckStatusAsync(string jobId, CancellationToken ct);
    Task<Stream> DownloadAsync(string videoUrl, CancellationToken ct);
}

public record VideoRequest(
    string Prompt,
    string? ImageUrl = null,          // for image-to-video
    string? Model = null,             // provider-specific model (e.g., "kling-v2", "minimax-video")
    int? DurationSeconds = null,
    string? AspectRatio = null,       // "16:9", "9:16", "1:1"
    string? Style = null              // provider-specific style hints
);

public record VideoGenerationResult(
    string JobId,
    VideoStatus Status,
    string? VideoUrl = null,
    TimeSpan? EstimatedTime = null
);

public enum VideoStatus { Queued, Processing, Completed, Failed }
```

### Tool: `VideoGenerateTool`

A new tool in `Sovrant.Tools.Media` that agents can invoke:

| Parameter | Type | Required | Description |
|---|---|---|---|
| `prompt` | string | Yes | Text description of the video to generate |
| `image_path` | string | No | Path to an input image for image-to-video |
| `provider` | string | No | Provider name (`fal`, `kling`). Defaults to first configured video provider |
| `model` | string | No | Provider-specific model identifier |
| `duration` | int | No | Target duration in seconds |
| `aspect_ratio` | string | No | Aspect ratio (`16:9`, `9:16`, `1:1`) |
| `wait` | bool | No | If true, poll until complete. If false, return job ID for async checking |

Returns: artifact path to the generated video file, stored in the workspace artifact store.

### Tool: `VideoStatusTool`

Check the status of an async video generation job:

| Parameter | Type | Required | Description |
|---|---|---|---|
| `job_id` | string | Yes | The job ID returned by `VideoGenerateTool` |
| `provider` | string | No | Provider name |

### UI Integration

| Mode | Behavior |
|---|---|
| **CLI** | Show progress bar with estimated time, open video in default player on completion |
| **Desktop** | Inline video player in chat (Avalonia `MediaElement` or `LibVLCSharp`), download button |
| **Web** | HTML5 `<video>` tag in chat message, download link, preview thumbnail |

### Provider Configuration

Video providers are configured alongside LLM providers in `~/.sovrant/providers.json`:

```json
{
  "videoProviders": [
    {
      "name": "fal",
      "provider": "fal.ai",
      "apiKey": "fal-...",
      "baseUrl": "https://fal.run"
    },
    {
      "name": "kling",
      "provider": "kling",
      "apiKey": "sk-...",
      "baseUrl": "https://api.klingai.com"
    }
  ]
}
```

Settings page (Desktop + Web) gets a "Video Providers" section similar to the existing LLM provider cards.

### Implementation Plan

1. **`IVideoProvider` interface + factory** — `Sovrant.Runtime.Video` namespace. Register in DI via `AddVideoProviders()`.
2. **fal.ai provider** — REST client for fal.ai queue API (`POST /fal-ai/{model}`, `GET /requests/{id}/status`). Supports text-to-video and image-to-video.
3. **Kling AI provider** — REST client for Kling API. Supports text-to-video and image-to-video models.
4. **`VideoGenerateTool` + `VideoStatusTool`** — new tools in `Sovrant.Tools.Media`. Registered in tool registry with capability gate (only available when a video provider is configured).
5. **Artifact integration** — generated videos saved to workspace artifact store with metadata (prompt, provider, model, duration, resolution).
6. **Web UI** — `<video>` element in `ChatMessage.razor` for video artifacts. Thumbnail extraction via first-frame capture.
7. **Desktop UI** — video player control in chat view. Fallback: "Open in player" button using `Process.Start`.
8. **CLI** — progress display during generation, auto-open on completion.
9. **Settings UI** — video provider cards in Settings page for both Desktop and Web.
10. **Tests** — unit tests with mocked provider responses, integration test for artifact storage flow.

### Acceptance Criteria

- [ ] `IVideoProvider` interface defined with `GenerateAsync`, `CheckStatusAsync`, `DownloadAsync`
- [ ] `FalAiVideoProvider` generates video from text prompt and returns downloadable URL
- [ ] `KlingAiVideoProvider` generates video from text prompt and returns downloadable URL
- [ ] Image-to-video works for both providers when `image_path` is supplied
- [ ] `VideoGenerateTool` available in tool registry when a video provider is configured
- [ ] Generated videos stored as workspace-scoped artifacts with metadata
- [ ] Web UI renders inline `<video>` player for video artifacts in chat
- [ ] Desktop UI provides video playback or "open in player" for video artifacts
- [ ] CLI shows generation progress and opens completed video
- [ ] Video providers configurable in `~/.sovrant/providers.json` and Settings UI
- [ ] Async job polling works — agent can start generation, do other work, and check status later
- [ ] All existing tests continue to pass

---

## Phase 67 — Autonomous Agent Modes (Swarm Autonomy & Alternate Claws)

### Why

Today Sovrant's autonomous capability lives primarily in the Claw integration
(OpenClaw via Phase 50, Hermes via Phase 60). For long-running unsupervised
workflows we need **at least one alternate autonomous backend** so users are not
locked to a single external dependency, and so the **Swarm** subsystem can be
driven in an autonomous mode without an external Claw process.

### Scope

- **Swarm autonomous mode** — extend `SwarmCoordinator` so a swarm can accept a
  high-level goal and self-plan/re-plan across agents without an external Claw,
  reusing `LlmWorkflowPlanner` + `ParallelWorkflowExecutor`. Gated on the Phase 58
  Trust Boundary (sanitization, ethics, intent verification).
- **Alternate autonomous providers** — add a pluggable `IAutonomousDriver`
  abstraction so OpenClaw, Hermes, Swarm-autonomous, and future providers
  (e.g. SWE-agent, OpenHands, AutoGen studio, crewAI) are swappable per
  workflow/workspace.
- **Provider selection** — config + CLI flag + per-workflow override. Registry
  reports per-provider capabilities (tool support, model family, cost tier).
- **Shared workflow contract** — single `Workflow` / `WorkflowEvent` schema
  already used by Phase 51 extended to cover all drivers, so workflows are
  observable and auditable regardless of provider.

### Acceptance Criteria

- [x] `IAutonomousDriver` abstraction shipped; `LlmAutonomousDriver`
      (default) + `SwarmAutonomousDriver` registered through `DriverRegistry`.
      OpenClaw and Hermes drivers intentionally deferred — neither Phase 50
      nor Phase 60 actually shipped production code to wrap.
- [x] Swarm can run a workflow to completion with no external Claw
      (`SwarmAutonomousDriver.AdvanceAsync` decomposes → orchestrates →
      writes terminal state)
- [x] Workflows emit the same event journal regardless of driver — swarm
      events are projected onto `workflow_events` via a stable
      `swarm_*` type vocabulary
- [ ] Driver selectable at workflow-create time (CLI, API, Web, Desktop) —
      deferred; the seam exists but no UI writes a driver name onto the
      workflow row yet
- [ ] Trust Boundary sanitization + ethics + intent checks apply to all
      drivers — blocked on Phase 58 wiring
- [ ] Integration tests exercise Swarm-autonomous driver end-to-end —
      unit-level coverage only (7 tests with fake decomposer/orchestrator
      against a real `SqliteWorkflowStore`)

### Phase 67.1 — `IAutonomousDriver` abstraction

Purely additive seam in `src/Sovrant.Runtime/Missions/`:

- `IAutonomousDriver` — `Name`, `Capabilities`, `AdvanceAsync(missionId, ct)`
- `DriverCapabilities` record — `SupportsReplanning`, `SupportsParallelSteps`,
  `SupportsHumanAcceptance`, `MaxStepsPerCycle`
- `DriverRegistry` — `ConcurrentDictionary`-backed lookup by name
  (case-insensitive)
- `LlmAutonomousDriver` — thin adapter over the existing `IMissionExecutor`;
  registered as the default driver (`Name = "llm"`)

No existing code path changes — mission routes and `MissionCommand` keep
consuming `IMissionExecutor` directly.

### Phase 67.2 — `SwarmAutonomousDriver`

First non-default driver, in `src/Sovrant.Agents/Swarm/`:

- Loads the mission, decomposes its goal via `ISwarmDecomposer`, runs the
  plan through `ISwarmOrchestrator`
- Buffers `SwarmEvent`s during execution and flushes them onto
  `mission_events` after the run completes, under a stable `swarm_*` type
  vocabulary (`swarm_task_started`, `swarm_task_completed`, `swarm_wave_completed`,
  etc.) so downstream consumers can match on it
- Terminal swarm status (`Completed` / `Failed` / `Cancelled`) maps directly
  to the corresponding `MissionStatus` and writes the matching event
- Driver name: `"swarm"`. Registered alongside `LlmAutonomousDriver` in DI
  so `DriverRegistry.TryGet("swarm")` resolves it.

Commits: `64223b6` (67.1), `8341b79` (67.2).

---

## Phase 68 — Foundations Hardening

### Why

After 66 phases, the engine has grown fast. Before shipping more surface area,
we should pay down foundation-level debt: DI consistency, error shape, logging
taxonomy, cancellation propagation, async disposal, thread-safety of shared
singletons, startup cost, and test layering. This is an internal quality pass,
not a feature phase — the output is a measurably-tighter engine.

### Scope

- **DI audit pass 2** — building on Phase 63, verify lifetimes, captive
  dependencies, and proper `IAsyncDisposable` across every singleton/scope.
- **Error shape unification** — single `SovrantException` hierarchy with error
  codes; map to consistent HTTP/JSON-RPC responses; audit `catch (Exception)`
  sites.
- **Cancellation propagation** — every public async method takes and honors a
  `CancellationToken`; ensure tool executors propagate cancellation to LLM
  calls and subprocesses.
- **Logging taxonomy** — unify `EventId` registry, scope fields
  (workspace/project/session/run/workflow), and redaction rules.
- **Startup profiling** — measure cold-start cost of CLI, Desktop, Web, MCP;
  remove unnecessary reflection/scan work on the hot path.
- **Thread-safety sweep** — identify shared mutable state in
  coordinators/registries; convert to immutable or properly guarded.
- **Test layering** — separate unit/integration/e2e tiers; reduce overall
  suite runtime; clarify which projects block CI.

### Acceptance Criteria

- [x] All public async methods in `Sovrant.Runtime` take `CancellationToken`
      and honor it — full-source audit found zero missing
- [x] Single exception base — `SovrantException` in `Sovrant.Api.Errors`;
      `ApiError`, `MacroExpansionException`, `TemplateValidationException`,
      `MigrationDriftException` re-parented. Tool error-shape unification
      (coded errors, consistent JSON-RPC / HTTP mapping) remains.
- [ ] Cold-start latency dashboarded and reduced from baseline
- [x] DI-singleton registries (`InMemoryToolRegistry`,
      `AgentTemplateRegistry`) converted to `ConcurrentDictionary` with
      concurrent-writer tests; broader shared-state sweep still pending
- [ ] Logging scope taxonomy documented and enforced by an analyzer or test
- [ ] Test tiers wall-clocked and under target budgets

### Phase 68.1 — Thread-safe singletons

Two DI singletons were holding mutable `Dictionary<,>` — silent corruption
waiting to happen under concurrent requests:

- `InMemoryToolRegistry` in `src/Sovrant.Runtime/Tools/`
- `AgentTemplateRegistry` in `src/Sovrant.Agents/Templates/`

Both now use `ConcurrentDictionary<,>` (keeping `OrdinalIgnoreCase` for
the template registry). A `Parallel.For` concurrent-writer test was added
to each (16×64 writers on the tool registry, 8×24 on the template
registry) to prove the fix.

### Phase 68.2 — `SovrantException` base

New `SovrantException : Exception` in `src/Sovrant.Api/Errors/`. Four
existing ad-hoc exception types were re-parented:

- `ApiError`
- `MacroExpansionException` (`Sovrant.Runtime/Engine/`)
- `TemplateValidationException` (`Sovrant.Runtime.Documents/Templates/`)
- `MigrationDriftException` (`Sovrant.Runtime/Storage/`) — also drops its
  previous `InvalidOperationException` parent, which was never caught
  specifically

Callers can now distinguish Sovrant-originated errors from framework
exceptions (`HttpRequestException`, `IOException`, `JsonException`)
without `catch (Exception)`. The 253 existing `catch (Exception)` sites
are explicitly out of scope — that sweep is tracked separately.

### Phase 68.3 — Cancellation audit

Full-source audit of `src/Sovrant.Runtime/`: every public async method
(including ones returning `Task`, `Task<T>`, `ValueTask`, `ValueTask<T>`,
or `IAsyncEnumerable<T>`) already takes a `CancellationToken`. No code
changes needed. An older plan estimated ~30 missing methods; that
estimate was stale.

Commits: `b730a02` (68.1), `ab2acde` (68.2).

---

## Phase 69 — Desktop & Web UI Polish

### Why

The Avalonia desktop and Blazor web frontends are functional but feel
utility-grade next to the class of apps they're expected to compete with
(Cursor, Claude Desktop, Linear, Raycast). This phase is a deliberate UI
polish pass — not new features, but the visual, interactional, and
performance quality of the existing surface.

### Scope

- **Design system** — shared tokens (color, type, space, motion) consumed by
  Avalonia `ResourceDictionary` and Blazor CSS custom properties. Dark + light.
- **Conversation surface** — message grouping, tool-call cards with
  expand/collapse, inline artifact previews (image, PDF, code diff),
  streaming cursor, keyboard-first navigation.
- **Empty, loading, error states** — every screen has deliberate copy and art;
  no silent failures.
- **Command palette** — Raycast-style palette in both desktop and web for
  skills, tools, sessions, workspaces.
- **Artifact gallery** — unified view of documents, images, videos generated in
  the current run / session, with download + re-open.
- **Performance** — virtualize long conversations; tighten SignalR reconnect
  UX; eliminate layout jank during streaming.
- **Accessibility** — keyboard traversal, screen-reader labels, contrast
  targets.

### Acceptance Criteria

- [ ] Shared design-token source consumed by both frontends
- [ ] Every screen has loading / empty / error states with written copy
- [ ] Tool-call cards render with consistent affordances in desktop + web
- [ ] Command palette reaches skills, tools, sessions, workspaces
- [ ] Artifact gallery present in both frontends
- [ ] Conversation virtualized; no measurable jank on 500-message sessions
- [ ] WCAG 2.1 AA target met on critical flows

---

## Phase 70 — CLI UX Overhaul

### Why

The CLI REPL is the original delivery mode and still the most-used surface for
power users. It should set the bar, not lag behind the GUIs. Today's UX is
adequate but terse — we want the CLI to feel as carefully considered as the
desktop app, while staying keyboard-native and scriptable.

### Scope

- **Rich rendering** — Markdown, tables, code fences with syntax highlighting;
  tool-call blocks with consistent structure; inline artifact links that the
  terminal can resolve (OSC 8 hyperlinks, or path + copy-to-clipboard).
- **Prompt shell** — multi-line input, history, search (Ctrl+R), slash-command
  autocomplete, skill picker, session picker, workspace switcher.
- **Status line** — persistent bottom line showing workspace/project/session,
  active model, token usage, cost so far — matching Claude Code's statusline.
- **Progress affordances** — per-turn progress, per-tool spinners, cancellable
  tool calls, streaming token counter.
- **Output modes** — `--plain`, `--json`, `--ndjson`, `--ci` flags with stable
  contracts for scripting.
- **Session UX** — `:` commands to list/switch/fork sessions, rename, pin,
  delete; rich `/help` with examples.
- **Theming** — respects `NO_COLOR`, 256-color + truecolor, per-theme token
  set shared with desktop/web where it makes sense.

### Acceptance Criteria

- [ ] Markdown, tables, syntax-highlighted code all render in the terminal
- [ ] Persistent status line with workspace/model/cost
- [ ] Slash-command autocomplete + history search
- [ ] Scriptable `--json` / `--ndjson` outputs with documented schema
- [ ] `NO_COLOR` honored; truecolor detected when available
- [ ] New CLI walkthrough in docs with screenshots/asciinema

---

## Phase 71 — Industry-Standard Feature Audit

### Why

We need an honest, written comparison between Sovrant and the feature bar set
by leading agentic coding and workflow platforms (Claude Code, Cursor,
Cline, Aider, OpenHands, Copilot Workspace, Devin, crewAI, Zed). The goal is
to catalogue every feature we have vs. what the market expects, and produce a
prioritized gap list.

### Scope

- **Feature catalogue** — export a structured inventory of every Sovrant
  capability (tool, delivery mode, integration, agent behavior, storage
  backend, security control).
- **Comparator set** — define 6–10 competitive products and their published
  feature sets.
- **Scoring rubric** — per feature: parity (we have it), partial, missing,
  and quality score (1–5) vs best-in-class.
- **Gap report** — markdown + spreadsheet under `docs/audits/phase-71/`,
  grouped by subsystem; each gap has an owner and suggested phase target.
- **Security / compliance lane** — explicit pass for SOC 2-adjacent controls,
  tenant isolation, prompt injection defenses, data retention, audit logging.
- **Output feeds the next phase** — gap items become phase candidates.

### Acceptance Criteria

- [ ] Feature inventory generated from code + docs (scripted where possible)
- [ ] Comparator matrix checked into `docs/audits/phase-71/`
- [ ] Prioritized gap list with owners and proposed phases
- [ ] Security/compliance lane covered in its own section
- [ ] Review sign-off from user recorded in the audit doc

---

## Phase 72 — Internal Quality Audit: "Where Can We Be Better?"

### Why

Separate from the market-comparison audit, we need an **internal** audit that
asks: *of the features we already have, which are weakest on their own
merits?* This is the pass where we look at features that shipped quickly,
areas users keep complaining about, flaky tests, high-churn modules, and
surfaces that feel half-finished.

### Scope

- **Signal gathering** — user feedback (memory notes, past conversations),
  GitHub issues (if applicable), test flake rate, code churn, coverage gaps,
  performance hotspots, error telemetry.
- **Per-subsystem deep-reads** — one short write-up per subsystem: what's
  good, what's weak, what would 10× quality look like.
- **Prioritization** — effort × user impact × strategic importance; produces
  a ranked list of improvements.
- **Quick wins lane** — improvements achievable in ≤1 day each, batched for
  immediate execution after the audit.
- **Bigger bets** — larger improvements become their own future phases.

### Acceptance Criteria

- [ ] Per-subsystem audit notes under `docs/audits/phase-72/`
- [ ] Signal summary (feedback, churn, flake, coverage, perf, errors) attached
- [ ] Prioritized backlog with effort × impact × strategy scoring
- [ ] Quick-wins batch identified and scheduled
- [ ] Bigger bets converted into proposed future phases in this document

---

## Phase 75 — Documents Surface Re-evaluation

### Why

Phase 66 shipped a dedicated **Documents** page (Web + Desktop) that lets users
browse templates, fill in fields, and generate documents through a standalone
UI surface. That came out of the package/template work, but the original intent
behind document templates was simpler: **give chats and agents a clean way to
turn structured data into deliverable artifacts** (PDF, Word, Excel) on demand.

Sitting with the experience after the Phase 69 nav redesign, the standalone
Documents UI feels heavier than the original goal. Templates may be more
valuable as **invisible infrastructure** — discoverable to the agent layer via
`DocumentListPackages` / `DocumentFromTemplate`, surfaced in chat as artifact
cards (Phase 66.5), but not necessarily a top-level human-driven surface of
their own.

This phase is a **review-and-decide**, not a rewrite. We use the surface for a
while, then take an honest look.

### Questions to answer

1. Who actually opens the Documents page in normal use, and what do they do
   there that they couldn't do in chat with `"generate a closing disclosure
   for ..."`?
2. Does the form-fill UX add real value, or does it just duplicate what an
   agent could collect via conversation?
3. Are document **packages** (multi-template bundles) a chat-driven or
   browse-driven feature in practice?
4. If the standalone UI is removed, what's the discoverability story for
   "what templates exist" — a `/templates` slash command, an agent intro,
   or something else?
5. Is the Knowledge → Documents nav slot the right home if we keep it, or
   does it belong under a different group?

### Possible outcomes

- **Keep as-is** — usage data shows the standalone UI earns its keep.
- **Demote to a lightweight picker** — replace the full page with a slim
  template-browser inside chat (slash command or `/` mention), and remove the
  dedicated nav entry.
- **Remove the surface entirely** — templates remain a runtime capability
  consumed by agents and the chat artifact card, with no first-class human
  UI. Authoring (Phase 74 markdown templates) handles the human side.

### Acceptance criteria

- [ ] 2–4 weeks of real usage observed (sessions opened, templates rendered,
      packages run) before deciding
- [ ] Decision documented in `docs/engine-status.md` with rationale
- [ ] If outcome is "demote" or "remove": migration plan + removal PR;
      `DocumentArtifactCard` remains the chat-side surface
- [ ] If outcome is "keep": short polish pass to address the most common
      friction observed during the review window

## Phase 76 — In-App Document Viewing

### Why

Phase 66 gave chat a `DocumentArtifactCard` that surfaces generated PDFs,
Word, Excel, and PowerPoint files. Today both shells expose only a pair of
out-of-app handoffs:

- **Desktop** — `Open` (launches the OS default handler via
  `Process.Start`) and `RevealInFolder` (Explorer/Finder). No in-app
  preview at all.
- **Web** — a `Download` anchor plus an optional `<iframe>` that points at
  `art.AccessUrl` for PDFs. In the default deployment,
  `LocalArtifactStore.GetAccessUrlAsync` returns a `file:///…` URI,
  which every modern browser refuses to render inside an iframe on a
  non-`file://` origin — so **the PDF preview is effectively unavailable
  out of the box today**. The "preview" box renders empty or blocked, and
  users have to fall back to `Download`.

The user ask is twofold: (1) be able to **click over to the document from
the app** (reliable handoff that actually opens it), and (2) be able to
**open it within the app** (true in-surface viewer for at least PDF, and
ideally Word/Excel/PowerPoint). This phase studies what's feasible,
cross-shell, before committing to an implementation.

### Questions to answer

1. What's the minimum fix to make the Web preview actually work? Options:
   - Serve artifacts through an authenticated controller endpoint
     (`/artifacts/{handle}/{path}`) instead of `file:///` URLs, so the
     iframe has a same-origin source the browser will render.
   - Keep `LocalArtifactStore` for on-disk layout but have the Web host
     expose a streaming controller that resolves the file path and sets
     `Content-Disposition: inline` with the right `Content-Type`.
2. For Desktop, is the right move an **embedded PDF viewer** (e.g.,
   PDFium via `PdfiumViewer`/`PDFtoImage`, or a rendered-to-bitmap preview
   pane) or a **click-to-open** polish pass that just makes `Open` /
   `RevealInFolder` more discoverable? What's the Avalonia story for
   embedding a PDF view on Windows vs. macOS vs. Linux?
3. Do Word / Excel / PowerPoint need in-app viewers at all, or is
   "Open in system default" good enough for those formats since they have
   excellent native viewers on every OS we target?
4. How does in-app viewing interact with the future remote/hosted
   `RemoteArtifactStore` path? A browser-native iframe PDF viewer is
   cheap and works anywhere a signed URL works; a Desktop-embedded viewer
   has to download the bytes locally first.
5. Should the chat artifact card grow a third affordance ("Preview") in
   addition to Open/Download/Reveal, or should preview be the default
   when the card is expanded?

### Possible outcomes

- **Web-only fix, Desktop stays handoff** — ship an authenticated
  artifact controller so `<iframe>` preview actually renders PDFs in the
  browser; Desktop keeps `Open` / `RevealInFolder`. Lowest effort, resolves
  the immediate "preview is unavailable" problem.
- **Cross-shell PDF preview** — add a PDFium-backed viewer component to
  Desktop alongside the Web iframe fix. Word/Excel/PowerPoint continue to
  use `Open` in their native apps.
- **Full in-app viewer suite** — embed viewers for PDF and Office formats
  in both shells (likely via server-side rendering to HTML/images). High
  effort; only pursue if usage data shows users staying in-app is
  genuinely valuable.

### Acceptance criteria

- [ ] Web `DocumentArtifactCard` iframe preview renders PDFs without
      requiring the user to click Download (i.e., `AccessUrl` resolves
      to a same-origin HTTP(S) URL the browser will embed)
- [ ] Decision recorded in `docs/engine-status.md` on whether Desktop
      gets an embedded viewer or stays with `Open` / `RevealInFolder`
- [ ] If Desktop embedded viewer is adopted: PDF preview works on
      Windows at minimum; macOS/Linux behavior documented
- [ ] `LocalArtifactStore.GetAccessUrlAsync` path and any new controller
      endpoint enforce the existing workspace/project scope guard — no
      cross-tenant path traversal
- [ ] Remote artifact store path (future) does not regress; preview
      works through signed HTTPS URLs without code changes in the card

### Related: team-ready artifact storage (follow-on)

Today `LocalArtifactStore` writes to `~/.sovrant/artifacts/` — the
*invoking user's* home directory. That is single-user by design: anyone
else on a shared host can't see those files, and a cloud deployment has
no per-user home. When Phase 76 study completes, the follow-on should:

- Replace the user-home default with a **workspace-scoped root** (e.g.,
  `{deployment_root}/{workspace}/{project}/{run}/`) under a path the
  host controls, not the OS user.
- Gate `/artifacts/...` behind authentication (bearer token / cookie)
  with workspace membership checks — not just traversal guards.
- Make the URL contract match signed-URL semantics so
  `LocalArtifactStore` (dev) and a future `S3ArtifactStore` / SMB-mounted
  backend (team) are drop-in compatible.


## Phase 77 — Project Isolation With Full Feature Parity

### Why

Workspaces today are the real top-level partition — they scope artifacts,
teams, sessions, and (post-Phase 64) cloud backends. Projects exist as a
nested label under a workspace, but most features treat them as a
secondary filter, not a first-class isolation boundary:

- Artifact layout is `{workspace}/{project}/{run}/` but URL ACLs and
  the planned remote backends key on the workspace only.
- Teams carry a nullable `project_id` but registry listing defaults to
  workspace scope; members from one project can be seen from another.
- Sessions, knowledge pages (Phase 54), and document templates have no
  hard project boundary — they are workspace-scoped and filtered in UI.

For teams working on unrelated client engagements inside the same
workspace, this is the wrong default. A user who switches the active
project should not see teams, artifacts, sessions, or secrets from a
sibling project unless they explicitly escalate to workspace scope.

### Goals

- **Project = isolation boundary** with the same feature surface as a
  workspace: artifacts, teams, sessions, knowledge pages, skill
  registry, document templates, and provider/model overrides.
- **Workspace = org / tenant**; project ≈ "dedicated room" inside it.
- UI context switch (project dropdown) instantly re-scopes every list
  in sidebar, Artifacts, Documents, Team, Knowledge — no stray cross-
  project items.
- Tools that accept workspace/project context (TeamCreate, SkillCreate,
  ArtifactWrite) default to the active project and never silently fall
  back to workspace scope.

### Study questions

- Do we migrate the existing `project_id`-nullable rows to a mandatory
  `project_id` (auto-assigning a `default` project per workspace), or
  keep nullable for "workspace-wide" items?
- Does every feature need *both* project-scoped and workspace-scoped
  variants (e.g. a workspace-wide knowledge page shared across all
  projects), or is project-only the cleaner default with explicit
  "share up" escalation?
- Remote backends (S3, Google Docs, Box from Phase 64): do project
  boundaries map to subfolders, prefixes, or separate buckets?
- How does project isolation compose with Phase 58 trust boundary —
  does an ethics verdict apply at workspace or project scope?

### Acceptance

- [ ] Switching the active project refreshes all sidebar lists with
      project-scoped items only (Artifacts, Team, Sessions, Knowledge,
      Documents)
- [ ] `TeamCreate` tool scopes the ensured default team to the current
      workspace + project (not just workspace)
- [ ] Artifact URL resolver rejects `{workspace}/{other_project}/*`
      access when the active project is `{project_a}`
- [ ] Knowledge pages created in project A do not surface in project B
- [ ] Desktop and Web both honor the project switch identically — no
      shell-specific fallbacks
- [ ] Documented migration path for existing installs with nullable
      `project_id` rows (backfill to `default` or preserve as workspace-
      wide — explicit choice recorded in `docs/engine-status.md`)

---

## Phase 80 — Composio MCP Integration (Platform-Aware App Catalog, Managed OAuth, Sovrant-Standard Tool Proxy)

**Depends on:** Phase 15 (MCP server mode), Phase 16 (dynamic MCP tool proxy — `MCPTool`), Phase 17 (MCP OAuth — `McpAuthTool`), Phase 35–38 (workspaces, projects, users, per-user tokens)
**Difficulty:** Medium

### Why

Sovrant can **already** connect to Composio today — add a remote MCP
entry in `.sovrant/mcp.json`, run the OAuth flow via `McpAuthTool`,
and the tools surface through Phase 16's `MCPTool` proxy. That works,
but it treats Composio like any other opaque MCP endpoint. The user
has to know which servers exist, paste URLs, and manage auth out of
band.

This phase makes the platform **Composio-aware** — the same way
Phase 48/55 made it **OpenRouter-aware**. OpenRouter is still just an
OpenAI-compatible provider under the hood, but Sovrant knows about
its model catalog, pricing metadata, and routing quirks as a
first-class thing. Composio gets the equivalent treatment: Sovrant
understands that Composio is a *registry of MCP servers* (GitHub,
Gmail, Slack, Linear, Notion, Jira, HubSpot, Calendar, etc. — 250+
apps), knows how to browse it, knows how its managed-OAuth
"connections" model works, and surfaces the whole thing in the UI so
the user never has to hand-edit `mcp.json`.

Crucially, Composio's tools still flow through **our** standards:
the existing `MCPTool` proxy, scoped credentials from Phase 38, the
workspace/project/user hierarchy from Phases 35–37, and the intent-
and permission-aware runtime. Composio is a *source* of MCP servers,
not a replacement for our tool architecture.

### Goals

- **Composio catalog discovery** — query Composio's app/server
  registry at startup (and on demand) and cache a normalized catalog
  of available apps: name, category, description, icon URL, tool
  count, auth type (OAuth / API key / no-auth).
- **Browse & enable in-app** — a "Composio Apps" page (Desktop +
  Web) lists the catalog, supports search and category filters, and
  has an **Enable** action per app that writes a managed entry to
  the scoped `mcp.json` without the user touching JSON.
- **Managed OAuth via Composio connections** — for apps that need
  OAuth, kick off Composio's connection flow (the user authorizes
  once with GitHub/Gmail/etc. through Composio's hosted UI), store
  the returned connection ID in our existing credential store,
  scoped to user/workspace/project following Phase 38 precedence.
- **Per-user / per-workspace credential scoping** — two users in the
  same workspace can each have their own Gmail connection; a
  workspace can share a read-only GitHub connection. The scope
  follows the same precedence rules as `X-LLM-Api-Key` today
  (request > session > user > workspace > project > global).
- **Sovrant-standard tool proxy** — Composio tools register through
  Phase 16's `MCPTool` with `composio_<app>_<tool>` naming. They
  respect permission mode, hooks, rate limits, cost tracking, and
  every other runtime rail that applies to all tools. Composio is
  invisible to the agent loop except for the namespace prefix.
- **Tool-level enablement (not just server-level)** — Composio
  servers can expose hundreds of tools. Enabling "Gmail" should not
  dump 30 tools into the registry. The Composio Apps page lets the
  user pick which tools to enable per app; the rest stay latent.
  Default selection is a curated subset per app.
- **Intent-aware routing hint** — `IntentClassifier` (Phase 48)
  already tags `tool_heavy`; when a turn's intent implies a specific
  Composio app (e.g. "send an email" → Gmail), surface the relevant
  tools first in the tool list so the model picks them without
  sifting through the whole catalog.
- **Budget & quota awareness** — Composio's free tier has call
  quotas; paid tiers have tool-call pricing. Read the account's
  current quota/usage from Composio's API on startup and on
  `/v1/composio/status`; feed per-call cost estimates into Phase
  55's `ICostModel` so `BudgetEnforcer` can gate Composio calls
  the same way it gates model calls.
- **Connection health surface** — a Composio Apps page shows each
  enabled app's connection status (connected / needs re-auth /
  error / rate-limited) and a **Reconnect** action that kicks off
  the OAuth flow again.
- **Config UI for Composio credentials** — in the setup wizard and
  Settings page, "Connect Composio" asks for the Composio API key
  once. Stored in our credential store, not in `mcp.json`.

### Non-goals

- Replacing `McpAuthTool` or the MCP tool proxy. Composio rides on
  top of the existing MCP infrastructure.
- Proxying Composio tools through a Sovrant-owned server. Composio
  remains the OAuth broker and upstream executor.
- Building a generic "MCP app store" UI. This phase is Composio-
  specific because that catalog is the one the user actually wants.
  A generic MCP server marketplace can be a later phase if demand
  exists.
- Writing tools back to Composio's registry. We only consume.

### Architecture

```
src/Sovrant.Integrations/Composio/
  IComposioClient.cs               ← HTTP client for Composio API (catalog, connections, quotas)
  ComposioClient.cs                ← concrete impl
  ComposioCatalogCache.cs          ← cached app/tool catalog, refresh on demand
  ComposioConnectionStore.cs       ← maps Composio connection IDs to our user/workspace/project scope
  ComposioMcpProvisioner.cs        ← on Enable, writes managed mcp.json entry + registers with MCP registry
  ComposioCostModelAdapter.cs      ← surfaces Composio quota/pricing into Phase 55's ICostModel

src/Sovrant.Api/Endpoints/
  ComposioEndpoints.cs             ← /v1/composio/catalog, /v1/composio/connections, /v1/composio/apps/{app}/enable, /v1/composio/status

src/Sovrant.Desktop/Views/ComposioAppsPage.axaml
src/Sovrant.Web/Pages/ComposioApps.razor
```

### Key design decisions

- **Composio entries in `mcp.json` are marked as managed.** A
  `"source": "composio"` field plus a `composioAppId` identifies
  entries written by the provisioner. Manual edits to those entries
  get overwritten on re-provision; users hand-edit at their own
  risk and a UI warning flags manual drift.
- **Connections live in our credential store, not in `mcp.json`.**
  The managed entry references a connection by ID; the runtime
  resolves the ID to a Composio session token at request time,
  scoped by the current user/workspace. This is how we avoid
  leaking connection tokens into the file that might end up in git.
- **Tool enablement is stored per scope** in a new
  `composio_tool_enablement` table (`scope_type`, `scope_id`,
  `app_id`, `tool_name`, `enabled`). Falls back to the curated
  per-app default when no row exists.
- **Catalog refresh is debounced.** Fetch on startup, cache for 24h
  by default, manual refresh via `POST /v1/composio/catalog/refresh`
  and a button in the UI.
- **Composio API key is per-user**, not per-workspace by default —
  matches how users think about their own Composio account. A
  workspace-level override lets teams share a single Composio
  account when they want to.

### API surface

| Endpoint | Method | Description |
|---|---|---|
| `/v1/composio/catalog` | GET | Normalized catalog (apps + tools). Supports `?category=`, `?q=`, `?enabled=true`. |
| `/v1/composio/catalog/refresh` | POST | Force-refresh the catalog from Composio. |
| `/v1/composio/connections` | GET | Current user's/workspace's Composio connections with status. |
| `/v1/composio/apps/{app}/enable` | POST | Write managed `mcp.json` entry, register MCP server, optionally kick off OAuth. Body: `{ tools?: string[], scope?: "user"|"workspace"|"project" }`. |
| `/v1/composio/apps/{app}/disable` | POST | Remove managed entry and unregister from MCP registry. |
| `/v1/composio/apps/{app}/reconnect` | POST | Re-initiate OAuth for an app whose connection expired. |
| `/v1/composio/status` | GET | Composio account info, quota, enabled apps, connection health. |

### CLI surface

- `sovrant composio login` — prompts for Composio API key, stores it.
- `sovrant composio apps` — table of enabled apps with status.
- `sovrant composio enable <app>` — enable an app non-interactively.
- `sovrant composio browse [--category=<cat>] [--search=<q>]` — catalog browse in terminal.
- `sovrant composio status` — quota, usage, connection health.

### Implementation plan

1. Add `Sovrant.Integrations.Composio` project. Implement
   `IComposioClient` with methods: `ListAppsAsync`,
   `GetAppAsync(appId)`, `ListConnectionsAsync`,
   `CreateConnectionAsync(appId, authData)`,
   `GetQuotaAsync`, `ExecuteToolAsync` (for direct-mode fallback).
2. Implement `ComposioCatalogCache` — SQLite-backed (new
   `composio_app_catalog` table), 24h TTL, manual refresh hook.
3. Implement `ComposioConnectionStore` — links Composio connection
   IDs to `(user_id, workspace_id?, project_id?)` rows in a new
   `composio_connections` table. Resolution follows Phase 38
   precedence.
4. Implement `ComposioMcpProvisioner` — on `Enable`, write a
   managed entry to the scope's `mcp.json` (or insert into a new
   `mcp_servers` table if we've migrated MCP config to SQL by
   then), call `McpClientRegistry.RegisterAsync`, and trigger tool
   discovery. Tool names get the `composio_<app>_<tool>` prefix so
   they don't collide with other MCP servers.
5. Implement `ComposioCostModelAdapter` — registers as a secondary
   `ICostModel` source keyed by tool name prefix; `BudgetEnforcer`
   gates Composio calls against the same per-project/per-session
   budgets it already enforces for model calls.
6. Add `Sovrant.Api.Endpoints.ComposioEndpoints` and wire the
   routes listed above. Bearer-auth protected via Phase 38.
7. Add the Desktop + Web Composio Apps page (shared view model,
   two renderers, consistent with how other pages are built).
   Search, category filter, enable/disable, per-tool toggles,
   connection status, reconnect action.
8. Extend the setup wizard with a "Connect Composio (optional)"
   step that captures the API key and offers to enable a curated
   starter set (GitHub, Gmail, Slack, Calendar, Linear).
9. New migration `V017__composio_tables.sql` — adds
   `composio_connections`, `composio_tool_enablement`, and
   `composio_app_catalog` tables.
10. CLI commands above, under `sovrant composio`.
11. Tests:
    - `ComposioClient` against a mock HTTP handler covering
      catalog, connections, quota, reauth flows.
    - `ComposioCatalogCache` TTL + manual refresh.
    - `ComposioConnectionStore` scope resolution mirrors Phase 38
      precedence (dedicated parametric tests).
    - `ComposioMcpProvisioner` enable → `mcp.json` entry written →
      MCP registry gains tools → disable → reverse.
    - `ComposioCostModelAdapter` routes tool-name-prefixed calls
      through Composio pricing; budget enforcer blocks over-quota.
    - API endpoint tests for the full CRUD surface.
    - Integration test gated behind `COMPOSIO_E2E=1`: real API key
      → enable GitHub app → OAuth stub → invoke `composio_github_list_repos` →
      observe result.

### Acceptance criteria

- `dotnet build` exits 0
- Composio catalog loads and displays ≥ 100 apps in Desktop + Web
- Enabling an app writes an `mcp.json` entry marked `"source":
  "composio"` and its tools appear in `/v1/tools` prefixed
  `composio_<app>_`
- OAuth flow for a managed app completes end-to-end; connection ID
  stored in `composio_connections`, scoped per Phase 38 precedence
- A second user in the same workspace has an independent Gmail
  connection without seeing the first user's tokens
- Tool-level enablement works: enabling Gmail with only `send_email`
  and `list_messages` keeps the rest latent
- `BudgetEnforcer` halts a Composio-heavy run when the project
  budget is exhausted, emitting the same `RuntimeEvent.BudgetExceeded`
  it already emits for model calls
- `sovrant composio status` shows account, quota, usage, enabled apps
  with connection health
- Disabling an app removes its entry and its tools disappear from
  the registry without restarting the runtime
- Manual edits to a managed entry surface a UI warning on next
  refresh but do not crash the runtime

## Phase 82.1 — DuckDuckGo Free-Tier Web Search + WebFetch Audit

> **Status:** Pending.

**Depends on:** Phase 82 (Web Search Architecture Overhaul ✅)

**Goal:** Let users with no API keys get useful web search results out of the box. DuckDuckGo's HTML search endpoint is publicly accessible with no key, no account, and no usage caps — it's the natural zero-config fallback below Brave/Tavily in the search backend hierarchy. This phase also audits the existing `WebFetch` tool to confirm proxy, redirect, and content-type handling are production-ready.

### Items

| # | Item | Notes |
|---|---|---|
| 1 | `DuckDuckGoSearchProvider` | Scrapes/parses DDG HTML (`https://html.duckduckgo.com/html/?q=...`) or uses the unofficial JSON endpoint. Maps to `WebSearchResult` (title, url, snippet). Rate-limit hygiene: respect DDG's rate window; surface 429s clearly. |
| 2 | Wire into backend selector | `SOVRANT_WEB_SEARCH=duckduckgo` plus automatic selection when no other backend is configured and `LLM_WEB_SEARCH` is false. Visible in Settings backend dropdown. |
| 3 | WebFetch audit | Confirm: redirect following (3xx chains), timeout per-request, content-type sniffing (HTML → strip tags, JSON → pass-through, binary → refuse gracefully), proxy env var support (`HTTP_PROXY`, `HTTPS_PROXY`). File any gaps as follow-on issues. |
| 4 | Health check | Add DDG reachability check to `/v1/router/status` alongside existing search backend pings. |
| 5 | Docs update | `docs/web-search.md` backend matrix: add DDG row. `.env.example`: note DDG as the zero-key option. |

### Acceptance Criteria

- `SOVRANT_WEB_SEARCH=duckduckgo` (or no search env at all) returns results without any API key
- DDG backend appears in Web/Desktop Settings dropdown and hot-swaps without restart
- Existing backends (Brave, Tavily, OpenAI Responses, SearXNG) continue to work unchanged
- `WebFetch` audit produces a written findings list; any Critical/High gaps filed as issues

---

## Phase 82.5 — OpenTelemetry Observability

> **Status:** Pending. Adds first-class OTel emission so operators can ship Sovrant
> traces, metrics, and logs to any OTel-compatible backend (Honeycomb, Tempo,
> Jaeger, Datadog, Dynatrace, Grafana Cloud, self-hosted OTel Collector) without
> us picking a vendor.

### Goal

Replace ad-hoc logging and the `RuntimeTraceWriter` JSONL stream with a real
OpenTelemetry pipeline. Every meaningful unit of work — engine run, turn, tool
call, router decision, provider HTTP request, swarm wave, workflow step — emits
spans, metrics, and structured log records via the OTel SDK. Export is OTLP by
default; the existing JSONL writer stays as an optional console exporter for
local debugging.

### Why now

- Operators running Sovrant.Server in production need standard observability,
  not bespoke log files. The `/v1/runs/...` and `/v1/workflows/...` surfaces
  already correlate by run/session/workspace IDs — those become trace
  attributes "for free".
- Cost tracking (Phase 55) and budgets (V018) are already collected per
  session/project; emitting them as OTel metrics gives a single dashboard for
  $/run, latency, error rates.
- Required for Phase 40 (enterprise auth & multi-tenancy) — auditors expect
  per-tenant trace sampling and metric tagging.

### Scope

- **Tracing**: Wrap top-level operations as spans (`engine.run`, `turn`,
  `tool.invoke`, `router.route`, `provider.http`, `swarm.wave`,
  `workflow.step`). Attach `workspace.id`, `project.id`, `session.id`,
  `run.id`, `model`, `provider`, `tier`, `intent`, `tools.invoked` as
  attributes.
- **Metrics**: Counters / histograms / gauges for `sovrant.runs.total`,
  `sovrant.turns.duration`, `sovrant.tool.invocations`,
  `sovrant.tokens.input` / `.output`, `sovrant.cost.usd`,
  `sovrant.router.decisions`, `sovrant.provider.errors`,
  `sovrant.sessions.active`. All tagged with the same dimensions as spans.
- **Logs**: Bridge `ILogger` records into the OTel logs signal so existing
  log lines flow through OTLP with trace correlation. Keep the file logger
  for local dev.
- **Exporters**: OTLP (HTTP and gRPC) by default; optional console exporter
  enabled via `SOVRANT_OTEL_CONSOLE=true`. Resource attributes seeded from
  `service.name=sovrant`, `service.version`, `deployment.environment`.
- **Sampling**: Default to parent-based + ratio (`SOVRANT_OTEL_TRACE_RATIO`,
  default `1.0` for dev, `0.1` recommended in prod). Workflow/team runs always
  sampled to preserve audit completeness.
- **Surfaces**: Activate in CLI/Server/Web/Desktop. CLI gets a simple
  `--otel-endpoint` flag; the rest read `OTEL_EXPORTER_OTLP_ENDPOINT` per
  the standard OTel env-var contract.

### Implementation sketch

| Component | File | Notes |
|---|---|---|
| `SovrantOtelExtensions.AddSovrantOtel(...)` | `src/Sovrant.Runtime/Observability/` | Wires `OpenTelemetry.Trace` / `.Metrics` / `.Logs`; reads `BootstrapConfig` + standard `OTEL_*` env vars |
| `SovrantActivitySource` | `src/Sovrant.Runtime/Observability/` | Single `ActivitySource("Sovrant")` shared by all instrumentation |
| `SovrantMeter` | `src/Sovrant.Runtime/Observability/` | Single `Meter("Sovrant")` exposing the metric set above |
| `RuntimeTraceWriter` | existing | Stays — JSONL becomes an opt-in custom exporter when OTel is disabled |
| `ConversationRuntime` | `src/Sovrant.Runtime/Conversation/` | Open `engine.run` / `turn` spans; record token counts as metric instruments |
| `ToolRegistry.InvokeAsync` | `src/Sovrant.Runtime/Tools/` | `tool.invoke` span + counter |
| `SmartRouter.RouteAsync` | `src/Sovrant.Api/Routing/` | `router.route` span with provider/tier attributes |
| Provider HTTP clients | `src/Sovrant.Api/Providers/*` | `HttpClient` instrumentation via `AddHttpClientInstrumentation()` |
| `Sovrant.Server/Program.cs` | existing | `AddAspNetCoreInstrumentation()` for endpoint spans |

### Acceptance Criteria

- [ ] Local dev with `SOVRANT_OTEL_CONSOLE=true` prints structured spans to stdout
- [ ] OTLP export to a Collector reachable at `OTEL_EXPORTER_OTLP_ENDPOINT`
- [ ] All spans correlated by trace ID across server endpoints, runtime, and
      provider HTTP calls (single trace per `engine.run`)
- [ ] Metrics include token counts, cost USD, tool invocations, router decisions
- [ ] Existing JSONL writer still works when OTel is disabled (no regression)
- [ ] CLI `--otel-endpoint` flag and standard `OTEL_*` env vars both honored
- [ ] Documentation: new `docs/observability.md` with example Collector config
      and dashboards (Tempo / Jaeger / Honeycomb) plus README env-table refresh

### Deferred

- Vendor-specific exporters beyond OTLP (Datadog/New Relic native exporters) —
  users can plug them into their Collector instead.
- Continuous profiling (pprof) — separate concern; OTel profiling signal is
  still stabilizing.

---

## Phase 83 — Pluggable Memory Backends (mem0, Vector DBs, Redis, Postgres)

> **Status:** Pending. Generalises the SQLite memory store behind an interface
> so deployments can swap to a distributed/remote backend (mem0, Pinecone-style
> vector DBs, Redis, Postgres+pgvector) without changing call sites. Enables
> shared/team memory across nodes and large-scale semantic recall.

### Goal

Today `IMemoryStore` is implemented only by the SQLite-backed
`SqliteMemoryStore`. That works great for single-node CLI / Desktop / single
Server installs but doesn't support:

- A team running Sovrant across many server replicas that all share memory
- A workspace with thousands of memories where semantic recall (embedding
  similarity) outperforms keyword/FTS5 matching
- Cross-tenant managed deployments where memory is its own service

The phase introduces a small provider abstraction so the SQLite backend stays
the default but operators can drop in alternatives via configuration.

### Why now

- Phase 81 (unified memory) shipped: every saved memory now flows into the
  system prompt via `MemoryInjector`. Scaling that to thousands of memories
  per workspace is the obvious next pain point.
- mem0 is gaining traction as a hosted memory layer with semantic recall,
  decay, and contradiction handling out of the box — exactly the
  capabilities we'd otherwise have to rebuild.
- The bucket-A consolidation work (config-audit Phase 1) means the storage
  layer's bootstrap path is already pluggable; adding a second store is a
  natural follow-on.

### Scope

- **Provider interface refresh**: extend `IMemoryStore` with optional
  semantic methods (`SearchSimilarAsync`, `EmbedAsync`) gated behind a
  capability check so SQLite implementations aren't forced to add vector
  support.
- **Built-in providers**:
  - `SqliteMemoryStore` (existing, default) — keyword + FTS5 recall
  - `Mem0MemoryStore` — HTTP wrapper around mem0's API, supports semantic
    recall, decay, contradictions
  - `PgVectorMemoryStore` — Postgres + `pgvector` for self-hosted semantic
    recall (workspace-scoped tables)
  - `RedisMemoryStore` — Redis Search + RedisVL for distributed in-cache
    memory with TTL
- **Selector**: `SOVRANT_MEMORY_BACKEND` env var (`sqlite` (default) /
  `mem0` / `pgvector` / `redis`); credentials via the credential store
  (`memory.{backend}.api_key` / `memory.{backend}.connection_string`).
- **Embedding strategy**: Reuse the configured LLM provider's embeddings
  endpoint when the backend needs vectors (`text-embedding-3-small` for
  OpenAI, etc.). Backends that produce their own embeddings (mem0) skip
  this path.
- **Migration tooling**: `sovrant memory migrate --from sqlite --to mem0`
  CLI command that streams all memories from one provider to another with
  workspace/project scoping preserved.
- **Hybrid mode** (stretch): Two backends chained — local SQLite for
  instant lookups, remote backend for shared/semantic recall — merged at
  query time.

### Implementation sketch

| Component | File | Notes |
|---|---|---|
| `IMemoryStore` extensions | `src/Sovrant.Runtime/Memory/` | Add optional `SearchSimilarAsync`, `IMemoryCapabilities` |
| `Mem0MemoryStore` | `src/Sovrant.Runtime/Memory/Backends/` | Typed HTTP client, retries, OAuth/API key via credential store |
| `PgVectorMemoryStore` | `src/Sovrant.Runtime/Memory/Backends/` | Npgsql + `pgvector`; one table per workspace |
| `RedisMemoryStore` | `src/Sovrant.Runtime/Memory/Backends/` | StackExchange.Redis + Redis Search index |
| `MemoryStoreFactory` | `src/Sovrant.Runtime/Memory/` | Reads selector, builds the right store; wires DI |
| `MemoryMigrateCommand` | `src/Sovrant.Cli/Commands/` | Drains source → destination; idempotent; resumable |
| `SovrantConfig.Memory.Backend` | `src/Sovrant.Runtime/Config/` | Persisted preference (DB settings table); env override per Bucket-D |
| Settings UI (Web + Desktop) | various | Backend dropdown; "Test connection" button; migrate CTA |

### Acceptance Criteria

- [ ] Default SQLite backend remains untouched; existing behaviour and tests
      pass with no changes
- [ ] `SOVRANT_MEMORY_BACKEND=mem0` boots end-to-end with credentials sourced
      from the credential store; semantic recall returns higher-relevance
      results than FTS5 on a sample workspace
- [ ] `pgvector` and `redis` backends pass the same `IMemoryStore` contract
      tests as SQLite (parity suite shared across backends)
- [ ] `sovrant memory migrate` round-trips a workspace's memories without
      data loss; reports counts, skips already-migrated rows
- [ ] Settings UI shows the active backend, allows switching with a
      migration prompt, and surfaces connection errors clearly
- [ ] Phase 81's `MemoryInjector` works identically across all backends
      (semantic backends rank by similarity, SQLite by recency)

### Deferred

- **Hybrid (local + remote) mode** — kept as a stretch; ship the single-backend
  path first.
- **Multi-tenant managed memory service** — a hosted Sovrant memory layer is
  a separate product question, not a runtime feature.

---

## Phase 84 — Prompt Library: Reusable, Parameterised Prompt Templates Across Surfaces

> **Status:** Pending. Adds a first-class prompt library so users can author,
> share, version, and invoke reusable prompt templates from CLI, Web, and
> Desktop. Templates support variables, are scoped to user / workspace /
> project, and are wired into the slash-command surface so they feel like
> native commands.

### Goal

Users repeatedly type the same multi-paragraph prompts ("write a unit test
for X", "audit this PR for security issues", "scaffold a Node app with the
following structure…") across sessions. Today there's no shared place to
keep them; they end up in scratch files, browser bookmarks, or muscle
memory. A prompt library treats prompts as durable, named, parameterised
artifacts — the way skills and agents are.

### Why now

- The agentic loop is mature enough that the bottleneck has shifted from
  "can the model do this?" to "can the user describe what they want
  consistently?" — prompts are the user-side analogue of skills.
- Skills (Phase 67) and Agents (Phase 79) already model named, scoped,
  parameterised behaviours. Prompts share most of the metadata shape and
  storage primitives, so this is incremental.
- Dogfooding shows users hand-rolling the same scaffolding prompts every
  session. A library would compress that to a one-liner.

### Scope

A `PromptTemplate` is a record with:

- **Name** (slug, unique within scope)
- **Description** (short — shows up in pickers)
- **Body** (markdown with `{{variable}}` substitutions)
- **Variables** (typed: `string`, `enum`, `multiline`, `file-ref`,
  `agent-ref`)
- **Scope** (user / workspace / project / global-shared)
- **Tags** (for filtering)
- **Version** (so edits don't silently change behaviour for callers)
- **Source** (built-in / user-authored / imported / shared)

Surfaces:

- **CLI** — `/prompt list`, `/prompt run <name>`, `/prompt new`,
  `/prompt edit`. Slash-command alias auto-registered: `/<prompt-name>`
  routes to the template after variable prompts.
- **Web** — Prompts page (parallel to Skills/Agents), card list with run
  button, inline editor, "import from file" and "share to workspace".
- **Desktop** — Prompts panel under the Knowledge group; same affordances.
  Inline picker in the chat composer (`/` triggers prompt + slash-command
  picker).
- **Server** — `GET/POST/PUT/DELETE /v1/prompts`, `POST /v1/prompts/{name}/run`
  (returns the rendered prompt; client decides whether to send it as a
  user turn).

Storage: SQLite migration `prompts` + `prompt_variables` tables, scoped
by `user_id` / `workspace_id` / `project_id` (mirrors the artifact /
memory scoping pattern). Sharing a prompt = copying it to another scope
or marking it `global-shared`.

Built-ins: ship a starter set covering common dogfood paths — "scaffold
a Node app", "write a Markdown PRD from these notes", "review this PR
for security issues", "summarise this conversation as memory".

### Implementation sketch

| Component | File | Notes |
|---|---|---|
| `PromptTemplate` record | `src/Sovrant.Runtime/Prompts/` | Body + typed variables + scope |
| `IPromptStore` + `SqlitePromptStore` | `src/Sovrant.Runtime/Prompts/` + Storage | CRUD, scoped lookups |
| Migration `V0XX__prompts.sql` | `src/Sovrant.Runtime/Storage/Migrations/` | Two tables, indexed by scope |
| `PromptRenderer` | `src/Sovrant.Runtime/Prompts/` | `{{var}}` substitution, missing-var validation |
| `PromptSlashCommand` | `src/Sovrant.Commands/` | Auto-registers `/<name>` for each prompt in scope |
| `PromptRoutes` | `src/Sovrant.Server/Routes/` | REST surface |
| Web `Prompts.razor` | `src/Sovrant.Web/Components/Pages/` | List + editor + run |
| Desktop `PromptsView.axaml` | `src/Sovrant.Desktop/Views/` | Knowledge-group panel |
| CLI `PromptCommand` | `src/Sovrant.Cli/Commands/` | list/run/new/edit/import |
| Built-in prompts | `prompts/builtin/*.md` | Embedded resources, seeded on first boot |

### Acceptance Criteria

- [ ] User authors a prompt in any surface; it appears in the others within
      the same scope (workspace / project) without restart
- [ ] `/<prompt-name>` works as a slash command in CLI, Web, and Desktop;
      missing variables prompt the user inline
- [ ] Prompt scoping respects the existing user / workspace / project
      hierarchy — a project prompt only shows when that project is active
- [ ] Built-in starter prompts ship with the install and are visible
      under "global-shared"; users can fork them into their own scope
- [ ] Version bump on edit is automatic; running an older version is
      opt-in via `/prompt run <name>@<version>`
- [ ] Tests cover render variable substitution, scope resolution, and
      slash-command auto-registration

### Deferred

- **Prompt marketplace / community sharing** — out of scope; private
  share-to-workspace is enough for v1.
- **A/B prompt evaluation** — instrumentation to compare prompt variants
  by outcome belongs in the eval framework, not the prompt library.
- **Prompt chains / pipelines** — building one prompt from the output of
  another. Use the agentic loop or a custom skill for this until demand
  surfaces.

---

## Phase 91 — Knowledge Authoring Revisit (Web + Desktop)

**Status:** Deferred. Edit / New / Delete / Duplicate / View-source buttons hidden on **both** Web (`/skills`, `/documents/templates`, `/tools/templates`) and Desktop (`SkillsView`) until the issues below are resolved. Master-detail viewers stay live so users can still browse the Knowledge section.

### Why now (later)

Phase 90 shipped the rich-editor pattern for Skills/Documents/Tools markdown templates on both Web (BlazorMonaco + Markdig) and Desktop (AvaloniaEdit + SafeMarkdownPresenter). The infrastructure works, but the authoring UX has issues on both surfaces, and a deeper UX rethink is needed before re-enabling.

**Web — UX feedback (2026-05-04):**
- The "Duplicate to user" button is confusing wording, and it doesn't actually duplicate — it just opens the editor pointed at the user tier and allows edit. The two-step "duplicate then edit" model leaks the underlying tier system to users for no reason.
- **Decision:** users/admins control the whole system; they should be able to **edit anything directly**, including built-ins. No "duplicate to user" intermediate step. Tier badges can stay (informational), but every item should have a single `Edit` button that drops straight into the editor. Saving a built-in writes a copy-on-write file silently — the user should not need to think about tiers.
- Same UX rule applies to `/documents/templates` and `/tools/templates`.

**Desktop — three open defects:**
1. **Edit existing skill renders blank body** — title binds correctly but the AvaloniaEdit `TextEditor.Text` is not displayed despite `SyncEditorFromVm()` setting it. Suspected initial-load race between `DataContextChanged` and `AttachedToVisualTree`; mitigation in place (lazy `EnsureEditor()` lookup) did not fully resolve.
2. **New entry → editor accepts no input** — caret/focus/key-input dead. Suspected missing or partial AvaloniaEdit theme registration even after `<StyleInclude Source="avares://AvaloniaEdit/Themes/Fluent/AvaloniaEdit.xaml" />` was added to `App.axaml`, OR a hit-test layering issue with the stacked Borders in the detail Grid.
3. **Save round-trip stale viewer** — after save+`LoadSkills()`, the viewer shows the old `SkillItemViewModel` because `SelectedSkill` references the dropped instance. Mitigation in place (re-select by `name`) — keep, but verify after #1 and #2 are fixed.

### Scope

**Web side:**
- Collapse `Edit` / `Duplicate to user` / `View source` into a **single `Edit` action per item**, regardless of tier. Saving a built-in does a silent copy-on-write to `~/.sovrant/{kind}/{slug}.md`.
- Keep the `+ New` button.
- `Delete` only enabled for non-built-in items (built-ins can be reset by deleting their user-tier override).
- Re-evaluate whether tier badges (`user`, `project`, `built-in`) help or distract — keep informational, but they should not gate any action.

**Desktop side:**
- Reproduce each defect in a minimal Avalonia harness (TextEditor in a Border in a Grid) to isolate framework vs. integration.
- Verify AvaloniaEdit 11.x is fully themed under the dark `FluentTheme` — may require additional resource includes (`AvaloniaEdit.TextMate` grammar styles, caret brushes).
- Confirm `TextEditor` receives keyboard focus when the parent Border becomes `IsVisible=true`; if not, force focus on visibility change.
- After fix, re-enable the `+ New` / `Edit` / `Delete` buttons on `SkillsView` and apply the same pattern to a Desktop Documents knowledge view and Desktop Tools knowledge view (parity with Web `/documents/templates` and `/tools/templates`).
- Decision recorded (2026-05-03 feedback memory `feedback_inline_knowledge_editor.md`): editor is **inline only** (no popup), **no preview pane**, **always editable** with copy-on-write to `~/.sovrant/{kind}/{slug}.md` for built-ins.

### Critical files (existing, reuse on resume)

**Web:**
- `src/Sovrant.Web/Components/Pages/Skills.razor` — buttons hidden, viewer-only layout (revert when fixed)
- `src/Sovrant.Web/Components/Pages/UserDocumentTemplates.razor` — same
- `src/Sovrant.Web/Components/Pages/UserToolTemplates.razor` — same
- `src/Sovrant.Web/Components/Shared/MarkdownEditor.razor` — BlazorMonaco editor (works)

**Desktop:**
- `src/Sovrant.Desktop/Views/Shared/MarkdownEditorView.axaml(.cs)` — single-column TextEditor, hardened lookup
- `src/Sovrant.Desktop/ViewModels/MarkdownEditorViewModel.cs` — `Source`/`Saved`/`Cancelled`, frontmatter validation
- `src/Sovrant.Desktop/ViewModels/SkillsViewModel.cs` — `BeginEdit`/`OnEditorSaved`/`EndEdit` flow with re-select-by-name after save
- `src/Sovrant.Desktop/App.axaml` — AvaloniaEdit Fluent theme include
- `src/Sovrant.Desktop/Views/SkillsView.axaml` — buttons hidden, viewer-only Border layout (revert when fixed)

### Out of scope (do not expand here)

- Replacing AvaloniaEdit with another editor (Monaco-via-WebView, custom TextBox-based) — only if the framework-side fix proves intractable.
- Versioning, history, multi-user authoring (still Phase 90 deferral).
- Visual frontmatter form.
- Multi-user permission model — Sovrant runs single-user / admin-trusted today.

### Verification

1. **Web — single Edit action:** browse `/skills`, click `Edit` on a built-in → editor opens with the source → save → viewer reloads with edits → second visit confirms the `~/.sovrant/skills/{slug}.md` shadow exists.
2. **Web — no tier-leaking labels:** there is no "Duplicate to user" anywhere. Every item has at most `Edit` and (if non-built-in) `Delete`.
3. **Desktop — Edit existing skill:** editor opens with full body visible → modify → save → viewer shows updated content.
4. **Desktop — `+ New`:** editor opens with template → type freely → save → entry appears with the chosen `name`.
5. **Desktop — Delete:** user-tier skill deletion → entry disappears → viewer shows empty state.
6. **Built-in protection:** deleting a built-in (no override file) is impossible from UI; deleting a user-tier file that *shadows* a built-in is allowed and reveals the built-in again.
7. **Round-trip parity:** same markdown authored on Desktop renders identically on Web `/skills`.

## Phase 94 (legacy planning section) — Provider & Model Switch Context Continuity

**Status:** Planned
**Goal:** Ensure that when a user switches provider or model mid-session, the active conversation context is correctly handed off to the new model — without redundant re-sends, token waste, or silent context loss.

### Problem

Today when a user runs `/model <new-model>` or switches provider in the UI mid-session, `ConversationRuntime` uses a new provider/model config but continues appending to `_history` as-is. This is fine for the happy path, but creates two failure modes:

1. **Over-sending:** The new model receives the full prior message history even when the prior model had already compacted or summarised it internally. If compaction ran on model A and produced a summary, and the user then switches to model B, the summary message is re-sent alongside all original history — paying twice.
2. **Under-sending / context mismatch:** Some providers (native messages API vs. OpenAI-compat) use different role schemas. A history built under one schema may be silently malformed or truncated by the adapter for the new provider, losing tool results or assistant reasoning without error.

In either case the user pays more than necessary or gets a degraded continuation — and there is no observability to know which happened.

### Goals

- **No extra cost for a clean switch.** If the history is already compacted, the new model receives only the compacted form — not the original + compacted.
- **Schema compatibility check on switch.** Before accepting the switch, validate that the current history can be faithfully represented in the target provider's message schema. If not, offer to compact first.
- **Emit a switch event to cost tracking.** Log provider/model, token count at switch time, and the result of the compatibility check so cost anomalies after a switch are traceable.
- **Preserve session continuity for the user.** The conversation continues naturally; the user does not need to re-send their last message or lose in-progress tool state.

### Scope

1. **History snapshot on switch** — when provider/model changes, snapshot the current `_history` token count and compaction state. If compaction ran and produced a summary, mark the history as `compacted-at=<turn>` so the new model receives only the compacted view.
2. **Provider schema compatibility check** — a lightweight `IHistoryCompatibilityChecker` that inspects the current history for role patterns unsupported by the target provider's adapter (e.g., `tool` role messages under a provider that only understands `user`/`assistant`). Returns `compatible | needs-compaction | incompatible`.
   - `compatible` → switch proceeds immediately.
   - `needs-compaction` → auto-compact (using the `fast` tier) before switching; notify user.
   - `incompatible` → surface a clear error: "This model's provider doesn't support tool-call history. Start a new session or compact first."
3. **Cost-tracking event** — extend the existing metrics log with a `model_switch` event: `{from_provider, from_model, to_provider, to_model, token_count_at_switch, history_status}`.
4. **CLI feedback** — `/model <name>` prints a one-line confirmation: `Switched to gpt-4o (history: 3,200 tokens, compatible).` If compaction ran: `Switched to gpt-4o (compacted 12,400 → 2,100 tokens before switch).`
5. **Web/Desktop feedback** — model picker shows token count and compatibility status in the switch confirmation tooltip or bottom-bar indicator.

### Non-goals

- Cross-provider conversation migration (exporting and re-importing history in a different format) — that's a separate archive/export feature.
- Automatic provider failover mid-turn (SmartRouter territory, Phase 48).
- Changing the message schema stored in `_history` — the internal representation stays stable; only the outbound adapter layer is responsible for schema translation.

### Verification

1. Switch from Anthropic to OpenAI mid-session: history is sent once, not duplicated. Token count in the cost log matches `_history` length at switch time.
2. Switch after compaction: new model receives the compacted summary only. Cost log shows pre-compaction vs post-compaction counts.
3. Switch to a provider whose adapter doesn't support `tool` role messages with active tool results in history: user sees an actionable error, not a silent API failure.
4. `/model <name>` prints token count and compatibility status.
5. Existing compaction tests (`MaybeCompactHistoryAsync`) still pass; new switch-event entries appear in the JSONL metrics log.

### Cross-references

- **Phase 48 — SmartRouter:** health/latency/cost routing; Phase 94 is about context handoff correctness, not routing policy.
- **Phase 51 — Mission engine `IContextCompactor`:** the reversible compaction path Phase 94 relies on for `needs-compaction` switches.
- **Phase 55 — Cost tracking:** JSONL metrics log extended with `model_switch` events.
- **Phase 80 — Mid-conversation context compaction:** the fixed-threshold → percentage-of-window improvement that Phase 94 builds on for pre-switch compaction.
- **Future admin console (placeholder):** will own the org-settings table that Phase 93's matrix already accounts for.

---

## Phase 95 (legacy planning section) — Memory System Audit & Hardening

**Status:** Planned
**Goal:** Verify that both the backend (`SqliteMemoryStore` / `MemoryInjector`) and the session-end extraction pipeline (`SessionEndMemoryHandler`) are working correctly end-to-end, then close the known gaps that make memory injection expensive, noisy, or unreliable.

### Background

Sovrant has two memory subsystems that were built in separate phases and have never been audited together:

- **Backend structured memory** (`V003__memory.sql`): three DB tables — `session_summaries`, `learned_patterns`, `instincts` — injected by `MemoryInjector.BuildMemorySectionAsync()` into the system prompt on every turn.
- **Session-end extraction** (`SessionEndMemoryHandler`): a hook that fires when a session closes, reads conversation history, and writes new `learned_patterns` and `instincts` rows.

Neither subsystem has integration tests that verify the full round-trip (session → extraction → injection into the next session's prompt). The known gaps below were identified by reading the code; some may already cause silent failures or unnecessary token spend in production dogfood sessions.

### Known gaps

| # | Gap | Where | Impact |
|---|-----|--------|--------|
| 1 | **Count-based injection, no token budget** | `MemoryInjector` injects up to 3 + 15 + 10 = 28 items with no per-item or aggregate token cap. A workspace with 15 verbose patterns can blow hundreds of tokens per turn silently. | Token waste / cost |
| 2 | **No query-aware ranking on backend** | Frontend uses a Sonnet side-query to select up to 5 relevant memories. Backend loads all items for the project, sorted only by confidence — no relevance to the current user message. | Noise in context / cost |
| 3 | **No confidence decay on learned patterns** | `confidence` is set at creation and updated by `SessionEndMemoryHandler` but never decays over time. A pattern learned six months ago with confidence 0.9 stays at 0.9 even if it contradicts newer patterns. | Stale injection |
| 4 | **Duplicate patterns across sessions** | Nothing prevents the same pattern text (or near-duplicates) from being written multiple times by `SessionEndMemoryHandler` across different sessions. All copies get injected. | Noise / cost |
| 5 | **Extraction is fire-and-forget with a 60 s drain** | If the process is killed before the drain completes, the extraction for that session is lost silently. No retry, no dead-letter. | Data loss |
| 6 | **`workspace_id` nullable in `session_summaries`** | Workspace-scoped memory lookups fall back to a project-only index. Multi-workspace setups get cross-contaminated session context. | Correctness |
| 7 | **No end-to-end integration test** | The round-trip (conversation → extraction → DB rows → next-session injection) has no test coverage. `MemoryInjector` and `SessionEndMemoryHandler` are only unit-tested in isolation. | Unknown breakage |
| 8 | **Injection happens even when context window is tight** | `MemoryInjector` is called unconditionally. After compaction (Phase 80/94), the remaining context budget may be small; injecting 28 items could push the model back over threshold. | Cost / compaction churn |

### Scope

**1. Audit pass (read-only, no new features)**

- Run a dogfood session that exercises extraction end-to-end. Verify that `learned_patterns` and `instincts` rows are written to SQLite after session close.
- Run a second session and confirm those rows appear in the injected system prompt via a debug log or test assertion.
- Confirm `workspace_id` is populated correctly for workspace-scoped sessions; fix the nullable default if not.
- Confirm duplicate suppression: if the same pattern text already exists at confidence ≥ threshold, `SessionEndMemoryHandler` updates confidence rather than inserting a new row.

**2. Token-budget cap on injection**

- Add a `MaxMemoryTokens` config (default: 1,500 tokens, ~6 KB) to `MemoryInjector`.
- Resolve the active model's context window via the Phase 54 capability registry; scale the cap proportionally (e.g. 0.75% of window, min 500, max 3,000).
- Items are selected in priority order: workspace memory → instincts (by confidence) → learned patterns (by confidence) → session summaries. Stop when the budget is reached.
- Emit a `memory_injected` entry in the JSONL cost log: `{item_count, estimated_tokens, budget, truncated: bool}`.

**3. Confidence decay**

- Add a `last_used` timestamp to `learned_patterns` (already present in schema).
- Apply exponential decay in `MemoryInjector` at read time: `effective_confidence = confidence * decay_factor ^ days_since_last_used`. Default half-life: 90 days. Patterns with `effective_confidence < 0.3` are excluded from injection (not deleted; decay is reversible if the pattern is reinforced).
- Instincts already have an `evidence` trail; apply the same decay.

**4. Duplicate suppression in extraction**

- Before inserting a new `learned_patterns` row, `SessionEndMemoryHandler` checks for an existing row with ≥ 80% string similarity (simple normalized edit distance is sufficient — no LLM call).
- On match: update `confidence` and `last_used`; do not insert.
- On no match: insert as new.

**5. Context-budget awareness**

- `MemoryInjector` receives the current session's remaining token budget (already tracked by `ConversationRuntime`). If remaining budget < `MaxMemoryTokens * 1.5`, skip injection and log `memory_skipped_low_budget`.
- This prevents memory injection from triggering another compaction cycle immediately after a compaction run.

**6. End-to-end integration test**

- One test that:
  1. Creates a session, sends messages that should produce a learnable pattern, closes the session.
  2. Asserts a `learned_patterns` row was written to the test DB.
  3. Opens a new session for the same project, calls `BuildMemorySectionAsync()`.
  4. Asserts the pattern text appears in the injected section.
- One test that verifies the token-budget cap truncates injection when the budget is tight.
- One test that verifies duplicate suppression: same extraction run twice → one DB row, not two.

### Non-goals

- Replacing the structured memory schema with a vector store / embedding-based retrieval — that is a future phase if the confidence-ranked approach proves insufficient at scale.
- Cross-surface memory sync between CLI/Desktop/Web file-based memories and the DB-backed store — those are separate systems targeting different use cases.
- Automatic memory pruning or garbage collection — decay handles staleness; hard deletes are a future admin-console feature.

### Verification

1. Dogfood session → close → reopen: patterns from session 1 appear in session 2's system prompt. Verified via debug log or test assertion.
2. `memory_injected` entries appear in the JSONL cost log with accurate token estimates.
3. Injecting with a tight budget (< threshold) emits `memory_skipped_low_budget` and does not add items to the prompt.
4. Running the same extraction twice produces one `learned_patterns` row, not two.
5. A pattern with `effective_confidence < 0.3` after decay does not appear in the injected section.
6. All three integration tests pass in CI.

### Cross-references

- **Phase 27 — Multi-Layered Memory System:** original DB schema (`V003__memory.sql`), `IMemoryStore`, `SqliteMemoryStore`.
- **Phase 32 — SQLite Persistence:** `MemoryInjector`, `SessionEndMemoryHandler` implementation.
- **Phase 54 — Model capability registry:** used to resolve context window size for proportional budget calculation.
- **Phase 55 — Cost tracking:** JSONL log extended with `memory_injected` / `memory_skipped_low_budget` events.
- **Phase 80/94 — Context compaction / model switch:** Phase 95 injection must be context-budget-aware to avoid triggering a compaction immediately after one completes.

---

## Phase 98 (legacy planning section) — CLI Workspace Commands in Remote Mode

**Status:** ⬜ Outstanding — last remaining pre-beta item.

`sovrant workspace list` and `sovrant workspace members` exist and work correctly in embedded (local) mode. In remote mode both commands currently bail out with a yellow warning: `workspace commands are only available in embedded (local) mode.`

### What needs to change

| Location | Change |
|---|---|
| `src/Sovrant.Api.Client/` | Add `RemoteWorkspaceService.cs` — thin HTTP wrapper implementing `IWorkspaceService` (or a minimal subset) over `GET /v1/workspaces` and `GET /v1/workspaces/{id}/members` |
| `src/Sovrant.Cli/Program.cs` — `wsListCmd` | Replace embedded-only guard with a mode branch: call `IWorkspaceService` (embedded) or `RemoteWorkspaceService` (remote) |
| `src/Sovrant.Cli/Program.cs` — `wsMembersCmd` | Same pattern |
| `src/Sovrant.Cli/Program.cs` DI registration | Register `RemoteWorkspaceService` in the remote-mode service branch (alongside `RemoteIdentityService` etc.) |

### Existing server endpoints (no changes needed)

- `GET /v1/workspaces` — returns all workspaces the caller belongs to (scoped to authenticated user via `WorkspaceContextMiddleware`)
- `GET /v1/workspaces/{id}/members` — returns member list for a workspace the caller has access to

### Scope

Read-only. `workspace create`, `workspace add-member`, etc. are out of scope for this item — the CLI is an inspection surface, not an admin console.

### Done when

`sovrant workspace list` and `sovrant workspace members <id>` produce correct tabular output in remote mode, using the stored `svt_` token for auth. Embedded-mode behaviour is unchanged.

---

## Phase 99 (legacy planning section) — Auth Hardening: Recovery, MFA, OAuth & Audit

**Status:** Planned. Post-beta evolution of the Phase 85 foundation.

Phase 85 shipped the baseline: per-user `svt_*` tokens, Argon2id passwords, admin-generated one-time reset tokens, sliding 30-day TTL. This phase closes the gaps that became obvious once we started dogfooding it and reviewing the code:

### Gaps to close

| # | Gap | Why it matters |
|---|---|---|
| 1 | **No recovery path when the sole admin loses their password** | Today there is no in-product way back in — only raw `sqlite3` surgery on `users.password_hash` or restoring from `db backup`. The previous `tools/ReadDb` shortcut (hardcoded `Admin123!`) was deleted as unsafe; we need a deliberate replacement. |
| 2 | **Password reset still requires an admin in the loop** | Phase 85 left this as "admin generates a token and shares it out-of-band" — fine for tiny teams, breaks down once there is more than one user who forgets passwords. |
| 3 | **No second factor** | Phase 85 explicitly deferred TOTP. With registration open by default on first install, a brute-force or credential-stuffing attack against a known admin email/username has no second hurdle. |
| 4 | **No OAuth / SSO providers** | Phase 85 sketched Google/Microsoft/GitHub as pluggable but did not implement any. Common ask from teams that already have an identity provider. |
| 5 | **Tokens are not audience-scoped** | A `svt_*` issued for the CLI is accepted by the Web cookie path and vice versa. Phase 85's acceptance criteria listed audience scoping but it did not ship. |
| 6 | **No lockout / brute-force protection beyond generic rate-limit** | The existing per-session rate limiter throttles HTTP but does not lock accounts. Phase 85 listed this as acceptance criteria too — needs verification or implementation. |
| 7 | **No dedicated auth audit log** | Login attempts (success + failure), password changes, token issuance / revocation, reset-token use, lockout events are not first-class rows. The general audit log captures some of this incidentally; auth events deserve their own indexed view. |

### Scope (in priority order)

1. **Lockout & auth audit** — `auth_events` table (or extension of `audit_governance`) with `event_type`, `user_id`, `ip`, `user_agent`, `outcome`, `ts`. Lock the account after N consecutive failed logins within a window; auto-unlock after a cooldown or admin override. Surface the audit view on the existing admin page.
2. **Self-service password reset via OS-local recovery code** — at registration, generate a one-time **recovery code** that the user must capture (printed once, never stored plaintext). `POST /v1/auth/recover` accepts `{username, recovery_code, new_password}`. Replaces the admin-in-the-loop flow for users who still have their recovery code; admin reset stays as the fallback.
3. **Admin lockout recovery** — documented (not in-product) procedure: shutdown the server, run `sovrant db admin-unlock` (a *gated* CLI command that requires a sentinel file `~/.sovrant/data/.allow-admin-recovery` chmod 0600 + same UID as the DB file — proves filesystem ownership), which clears lockout flags and prints a one-time recovery code for the oldest active admin. No password reset, no shortcut.
4. **TOTP 2FA** — opt-in per user, enrollment from Settings → Account on Web/Desktop. RFC 6238, 30-second window, 6 digits. Backup codes generated at enrollment (single-use, hashed at rest). Login flow extended: `POST /v1/auth/login` returns `{ requires_totp: true, challenge_id }` when the user has TOTP enabled.
5. **Audience-scoped tokens** — `api_tokens.audience` column (`cli` / `web` / `desktop` / `sdk`). `BearerTokenMiddleware` rejects a token whose audience doesn't match the caller — surface determined by request path / `User-Agent` / explicit header. Existing tokens migrated to `audience='any'` and continue to work; new tokens default to the issuing surface.
6. **OAuth providers — Google + GitHub first** — `IExternalIdentityProvider` abstraction. Users link a Google / GitHub identity to their Sovrant user on first OAuth login; subsequent logins skip password entry. No new account is created from OAuth alone — admin must approve the user first (same as password registration today).

### Explicitly deferred

- **SMTP-based password reset email** — runs into deliverability + SMTP-config complexity. The recovery-code flow above gets us self-service without an SMTP dependency. Email reset can layer on top later for installs that want it.
- **WebAuthn / passkeys** — desirable, but TOTP-first per Phase 85.
- **SAML / enterprise SSO** — same deferral as Phase 85; revisit when a customer asks.
- **OIDC discovery / generic OAuth providers beyond the named two** — pick Google + GitHub for the first pass; generalize once the abstraction is battle-tested.

### Acceptance Criteria

- [ ] Brute-forcing a known admin username from a single IP is rate-limited AND results in account lockout after N failures; lockout state and the unlock procedure are visible in the admin audit view
- [ ] A user who captures their recovery code at registration can reset their own password without admin involvement
- [ ] The sole-admin lockout scenario has a documented recovery procedure that requires filesystem-level proof and produces an auditable event
- [ ] A user can enable TOTP from Settings and subsequent logins require the second factor on all four surfaces (CLI, Web, Desktop, SDK)
- [ ] A CLI-audience token is rejected when presented to the Web cookie middleware (and vice versa) — integration tests cover the four-by-four matrix
- [ ] Linking a Google or GitHub account to an existing Sovrant user lets them sign in via OAuth on Web and Desktop; CLI continues using password + token

### Why now

- The Phase 85 baseline is shipped and dogfooded; the rough edges are now concrete (recovery path, audience scoping, no MFA) rather than hypothetical.
- The pending Beta and BSL → Apache transition both raise the cost of staying at the current bar — outside contributors will probe this surface.
- Trust Boundary (Phase 58) and the upcoming Command Center cockpit assume a strong principal model; weak login undermines the layers built on top.

---

## Phase 100 — Knowledge Pages: User-Authored Markdown in System Context

**Status:** Planned. A CRUD shell exists in the working tree from an earlier exploratory session (V028 migration, `IKnowledgePageStore` + `SqliteKnowledgePageStore`, basic Web page) — the *useful* half (prompt injection, Desktop parity, server API, tests) is not done.

### Goal

A per-user "personal wiki" of named markdown pages that the agent can reference during a turn. Pages sit alongside Artifacts, Skills, Tools, Agents, and Memory in the Knowledge section. The user explicitly authors and curates them; the agent reads selected pages into the system prompt so it has stable, durable context (coding standards, project conventions, domain knowledge, reference material) without relying on transient memory or filesystem artifacts.

### Why it earns a phase

Today knowledge enters the agent only through (a) conversation memory (transient, derived) or (b) artifacts (file-shaped, run-scoped). Neither is the right shape for "this is a markdown page I want the agent to know about across every session". Without a deliberate slot for hand-curated knowledge, users either lean on memory hacks (forces the agent to learn things it should just *be told*) or stuff context into every prompt manually.

### What already exists in the tree

| Layer | File | State |
|---|---|---|
| DB migration | `Storage/Migrations/V028__knowledge_pages.sql` | Table: `id`, `user_id`, `title`, `content`, `tags` (JSON), timestamps |
| Runtime | `Storage/IKnowledgePageStore.cs`, `SqliteKnowledgePageStore.cs` | Full owner-scoped CRUD |
| DI | `Runtime/ServiceCollectionExtensions.cs` | `IKnowledgePageStore` registered |
| Web UI | `Web/Components/Pages/KnowledgePages.razor` (195 lines) + nav surface edits | Single-surface CRUD UI |

These uncommitted edits are a useful starting point; the phase keeps or discards them based on whether they fit the final design.

### What's missing

| Gap | Why it matters |
|---|---|
| **System-prompt injection** | The CRUD is dead weight without it — the whole point is for the agent to *see* the pages |
| **Page selection model** | Inject *which* pages? All of them blows past context windows. Options: explicit per-session "active pages", tag-driven auto-selection, or admin-marked "always-on" pages |
| **Server API endpoints** | `GET/POST/PUT/DELETE /v1/knowledge-pages` so remote-mode Web/Desktop and the SDK can drive the feature |
| **Desktop parity** | Avalonia `KnowledgePagesView` + nav entry — matches every other Knowledge-section item |
| **CLI surface** | `sovrant pages list/show/edit/delete` for headless workflows |
| **Tests** | Store, server, prompt-injection — nothing covered today |
| **Token-budget guardrails** | Selected pages must fit a configurable cap (default ~3,000 tokens or ~10% of context window) with deterministic truncation/ordering |

### Scope (in priority order)

1. **Decide the injection model.** Pick one of: (a) explicit per-session active-page list managed via session config, (b) tag-driven auto-selection ("inject any page tagged `always`"), (c) hybrid (auto for `always`, explicit for everything else). Recommend hybrid — covers the "team conventions" use case without making the user fiddle every session.
2. **Wire prompt injection.** Add a `KnowledgePageContext` builder invoked by `ConversationRuntime` at turn start. Emit each included page as a `# Knowledge: <title>` markdown block in the system prompt. Cap total tokens per the guardrail above; drop oldest-updated pages first when over budget.
3. **Server endpoints + ownership scoping.** Match the workspace pattern from existing routes — caller's `user_id` derived from the `svt_*` token; admin can see all pages.
4. **Desktop UI.** Avalonia view with markdown editor (existing `MarkdownScrollViewer` per `feedback_markdown_avalonia.md` — beware code-fence crashes).
5. **CLI surface.** Read-only first (`list`, `show`); editing later.
6. **Tests.** `SqliteKnowledgePageStoreTests`, server route tests, an integration test that confirms a page tagged `always` appears verbatim in the system prompt of the next turn.

### Deferred

- **External knowledge sources** (Confluence, Notion, GitHub wikis) — keep v1 hand-authored only; integrations are their own phase.
- **Vector / semantic search** — string search by title and tag is enough at the page counts users will realistically maintain. Revisit if anyone hits >200 pages.
- **Multi-user / workspace-shared pages** — v1 is per-user (`user_id`-scoped). Workspace-shared pages slot into the same table once the shared-workspace model from `project_workspace_provider_roadmap` lands.
- **Versioning / history** — same deferral as the Phase 91 knowledge authoring story; revisit together.

### Acceptance Criteria

- [ ] User creates a page tagged `always` and on the next turn the page content appears verbatim in the system prompt sent to the LLM
- [ ] Token budget for injected pages is configurable per user and enforced — over-budget pages are deterministically dropped with a visible diagnostic
- [ ] Server endpoints scope every read/write to the caller's `user_id` (admin sees all) — non-owner access returns 404
- [ ] Desktop and Web surfaces have feature parity for CRUD
- [ ] All existing tests still pass; new store + injection tests cover the happy path and the token-budget edge case

---

## Phase 101 — AI Cost Reduction

**Status:** Planned.

### Goal

Reduce the real-money and energy cost of running Sovrant — both for self-hosters and for Anant-operated deployments — through a combination of prompt engineering best practices, open-source tooling integrations, and first-class surfacing of free-tier models across every Sovrant feature.

### Motivation

LLM API spend is the dominant variable cost in any agentic system. As Sovrant scales (more tools, longer workflows, swarm orchestration), unchecked token usage compounds fast. Two levers exist: (a) use fewer tokens per call, and (b) use cheaper or free models for calls that don't need full capability.

### Sub-area 1 — Context Efficiency (fewer tokens, same quality)

Adopt proven patterns and open-source libraries that shrink effective context without degrading output quality.

| Technique | Approach |
|---|---|
| **Prompt compression** | Evaluate `LLMLingua` / `LLMLingua-2` (Microsoft, MIT license) for compressing long system prompts and retrieved context before injection. Target: 3–5× compression on repetitive or boilerplate content. |
| **Conversation summarisation** | Instead of replaying the full message history on every turn, summarise older turns beyond a configurable token window. The runtime already has a `ConversationRuntime` abstraction — wire a `ISummarisationStrategy` that swaps in compressed history. |
| **Knowledge page budgeting** | Phase 100 already plans a per-user token cap for injected knowledge pages. Phase 101 makes the cap visible in the UI (Settings → Usage) and adds a global admin cap. |
| **Tool-call pruning** | Only emit tool schemas for tools relevant to the current session context (MCP filtering already exists per V024 migration — extend to agent-template-aware pruning). Each removed tool schema saves ~200–600 tokens per turn. |
| **Caching hot prompts** | Where the provider supports it (e.g. Anthropic prompt caching, OpenAI context caching), cache the system prompt and injected knowledge blocks. Surface cache-hit rate in the cost dashboard. |
| **Streaming trim** | Skip re-sending unchanged prefix context when the provider supports delta-only context (evaluate per-provider). |

**Reference implementations to evaluate:**

- [`LLMLingua`](https://github.com/microsoft/LLMLingua) — prompt compression (MIT)
- [`aisuite`](https://github.com/andrewyng/aisuite) — unified multi-provider interface with cost tracking
- [`guidance`](https://github.com/guidance-ai/guidance) — structured generation to avoid re-prompting loops
- [`tiktoken`](https://github.com/openai/tiktoken) or provider-native tokenizers — accurate token counting before send (today Sovrant estimates; exact counts prevent over-budget surprises)

### Sub-area 2 — Free Model Promotion

Make free-tier models a first-class citizen rather than a power-user workaround.

| Feature | Detail |
|---|---|
| **"Free" badge in model picker** | Tag OpenRouter `:free` suffix models and Google AI Studio free-tier models in the model picker dropdown on Web, Desktop, and CLI. Badge shows cost: `$0.00 / 1M tokens`. |
| **Default model guidance** | First-run wizard (or onboarding tooltip) recommends a capable free model (e.g. `gemini-2.5-flash` via Google AI Studio) and explains when to step up to a paid model. |
| **Per-feature model routing** | Allow users to assign a "cheap model" for low-stakes tasks: title generation, session summarisation, skill selection scoring, eval scoring. Today these use the session default model — routing them to a free model cuts spend without user-visible quality loss. |
| **Cost dashboard** | Extend the existing cost tracking (Phase 88 `TurnCost` events, `session_costs` table) into a full Settings → Usage page: spend by model, spend by day, projected monthly spend, and a "savings from free-model routing" line. |
| **Provider presets** | Ship pre-filled provider presets for zero-cost setups: Google AI Studio (free quota), Groq free tier, Together AI free models. One-click setup in Settings → Providers. |
| **Sovrant skill: /frugal** | A built-in skill that temporarily switches the session to the best available free model for the next N turns, then restores the prior model. Useful for exploratory work where full capability isn't needed. |

### Acceptance Criteria

- [ ] At least one prompt-compression strategy (summarisation or LLMLingua integration) is measurably reducing token usage in multi-turn sessions — confirmed by comparing `session_costs` totals before/after on the same conversation replay
- [ ] Free-tier models are badged in the model picker on all three surfaces (Web, Desktop, CLI)
- [ ] Per-feature model routing is configurable: user can assign a separate model for title generation and session summarisation in Settings → Models
- [ ] A Settings → Usage page shows spend by model and by day, sourced from the existing `session_costs` DB table
- [ ] `/frugal` skill is available and tested across Web, Desktop, and CLI

### Deferred

- **Semantic deduplication of tool results** — deduplicate near-identical tool outputs before they re-enter context (useful for multi-step web search / file reads). Requires embedding; defer until embeddings land.
- **Speculative decoding / local model offload** — running a small local model for cheap tasks requires local inference infrastructure; out of scope for v1.
- **Automatic model downgrade on quota exhaustion** — detect 429s from paid providers and auto-reroute to free fallback. Useful but needs careful UX (user must consent to model switch mid-session).

---

## Phase 102 — MCP Ecosystem Integration

**Status:** Planned.

### Goal

Make Sovrant a first-class citizen in the MCP ecosystem — both as a consumer of the thousands of MCP servers that already exist, and as a host that can surface the new **MCP Apps** (SEP-1865) interactive UI spec. Today Sovrant supports stdio and HTTP/SSE MCP connections configured manually. Phase 102 replaces that friction with dynamic discovery, one-click install from public registries, and support for the richer MCP Apps protocol.

### Background

"MCP apps" covers two related but distinct things:

1. **MCP Apps / SEP-1865** — A 2026 extension to the core Model Context Protocol that allows MCP servers to deliver rich, interactive UI (React components, forms, dashboards) into the host application alongside tool results. Claude Desktop, Cursor, and others are adding support. This is the UI layer on top of MCP.

2. **The MCP server creation ecosystem** — A fast-growing set of platforms that generate, host, or aggregate MCP servers:
   - **Official MCP Registry** (`registry.modelcontextprotocol.io`) — machine-readable, API-accessible, vendor-neutral; maintained by Anthropic and GitHub
   - **Smithery** (`smithery.ai`) — 5,000–7,000+ community servers; app-store UX with local and remote hosting
   - **Composio** — single Tool Router endpoint that exposes 500+ app integrations (GitHub, Slack, Notion, Linear, etc.) as MCP tools; 20,000+ individual tools
   - **Mintlify** — auto-generates MCP servers from API documentation via OpenAPI specs; zero-config
   - **Glama.ai**, **PulseMCP** — large curated directories

Sovrant already ships an MCP client (`McpClientRegistry`, `McpToolRegistrar`, V024 per-session gating). Phase 102 extends that infrastructure rather than replacing it.

### Sub-area 1 — Registry Discovery & One-Click Install

Allow users to browse, search, and install MCP servers from public registries without editing config files.

| Feature | Detail |
|---|---|
| **Registry browser** | Settings → MCP → Browse. Queries the official MCP Registry API and Smithery API. Shows name, description, tool count, transport type, and install status. Searchable. |
| **One-click install** | "Add to Sovrant" button fetches server manifest, stores connection config in the DB (`mcp_servers` table or equivalent), and makes the server available to sessions immediately. |
| **`.well-known/mcp.json` discovery** | For any URL the user pastes, attempt discovery via the well-known endpoint before falling back to manual config. |
| **Transport auto-detect** | Detect stdio vs HTTP/SSE vs WebSocket from the manifest and configure the correct transport automatically. |
| **Composio preset** | Ship a built-in Composio provider preset: user supplies their Composio API key, Sovrant points at the Tool Router endpoint, and all 20,000+ Composio tools become available to any session. |
| **Mintlify preset** | For any Mintlify-hosted docs site, derive the MCP server URL automatically from the docs URL and connect without manual config. |

### Sub-area 2 — MCP Apps (SEP-1865) Host Support

Surface interactive MCP App UIs inside Sovrant's Web and Desktop chat interfaces.

| Feature | Detail |
|---|---|
| **MCP App renderer (Web)** | When a tool result includes an MCP App payload (React component or structured UI descriptor per SEP-1865), render it inline in the chat response. Blazor web view component wraps the MCP App sandbox. |
| **MCP App renderer (Desktop)** | Avalonia `WebView` (or equivalent embedded browser) renders the MCP App payload in a chat message panel. Same sandbox isolation as Web. |
| **Security sandbox** | MCP App UIs run in an isolated context — no access to Sovrant session tokens, DB, or file system. User interaction events are sent back to the MCP server, not directly to the LLM. |
| **Capability negotiation** | During MCP handshake, advertise `sovrant/mcp-apps-v1` capability so compliant servers know they can send UI payloads. Servers that don't support MCP Apps continue to work unchanged. |

### Sub-area 3 — MCP Server Generation (Sovrant-as-Creator)

Enable users to generate their own MCP servers from within Sovrant.

| Feature | Detail |
|---|---|
| **OpenAPI → MCP server** | Given an OpenAPI spec URL or file, generate a working MCP server (TypeScript via FastMCP or Python via `mcp` SDK) that wraps the API. Output: downloadable server bundle or GitHub Gist. |
| **Sovrant skill: /mcp-server** | A built-in skill that walks the user through generating an MCP server for a URL or OpenAPI spec. Outputs a `server.ts` / `server.py` ready to deploy. |
| **Publish to Smithery** | Optional: after generating a server, offer to publish it to Smithery via their submission API. |

### Integration Points with Existing Sovrant Systems

- **`McpClientRegistry`** — extend to support registry-sourced connections alongside the existing manual config
- **`McpToolRegistrar`** — no changes needed; tools discovered from registry servers register the same way as manual ones
- **V024 per-session MCP gating** — registry-installed servers participate in the same per-session enable/disable flow
- **Tool-call pruning (Phase 101)** — Composio's 20,000 tools make pruning mandatory; Phase 101's tool-schema pruning must be in place before Composio is enabled by default
- **Cost dashboard (Phase 101)** — track token cost of MCP tool call results separately from LLM completions

### Acceptance Criteria

- [ ] User can search the official MCP Registry from Settings → MCP and install a server in under 3 clicks with no manual config editing
- [ ] Composio preset connects via a single API key and makes Composio tools available in sessions
- [ ] A Mintlify-hosted docs site can be connected by pasting its URL — no manual server URL required
- [ ] MCP App (SEP-1865) UI payloads render inline in Web and Desktop chat; interactions are sandboxed
- [ ] `/mcp-server` skill generates a runnable MCP server from an OpenAPI spec URL
- [ ] All existing manually-configured MCP connections continue to work unchanged

### Deferred

- **Local stdio server management UI** — install and manage locally-running stdio servers from the UI (requires process management, OS-level concerns). Phase 102 v1 focuses on remote HTTP servers.
- **MCP server marketplace within Sovrant** — hosting and monetising community-built servers inside Sovrant. Requires workspace membership model from `project_workspace_provider_roadmap`.
- **MCP App authoring** — let users build MCP App UIs inside Sovrant. Rendering first, authoring later.
- **Smithery publish flow** — deferred until the MCP server generation feature is validated.

---

## Phase 103 — Optional Project Layer in Artifact Storage

**Status:** Planned.

### Problem

Every artifact run is currently stored under a three-level path:

```
{workspace}/{project}/{run}/files
```

The `project` level is mandatory — if no project is selected, Sovrant silently uses the sentinel `default-project`. Users who don't organise their work into projects still see a `default-project` folder on disk and in the Artifacts UI, which is confusing and adds an unwanted layer of indirection.

### Goal

Make the project layer optional. Users with no active project should have artifacts stored directly under the workspace:

```
{workspace}/{run}/files          ← no project selected
{workspace}/{project}/{run}/files ← project selected
```

The `default-project` sentinel is retired. The listing, download, ZIP, and delete routes all become project-layer-aware: they accept either a 3-segment or 4-segment path.

### What changes

| Layer | Change |
|---|---|
| `ArtifactScope` | `ProjectId` becomes nullable; null means no project (workspace-level run) |
| `LocalArtifactStore.BuildScopePath` | Omit the project segment when `ProjectId` is null |
| `LocalArtifactStore.ValidateSegment` | Only called for project segment when non-null |
| `Artifacts.razor` listing parser | Handle 3-segment paths (`{ws}/{run}/{file}`) as well as 4-segment (`{ws}/{proj}/{run}/{file}`) |
| `ArtifactRoutes` | Download and ZIP endpoints support both path depths; `project_id` query param becomes optional |
| `ConversationRuntime` | Pass null `ProjectId` when no project is active instead of falling back to `DefaultProjectId` |
| All tool call sites | Same — null project when session has no active project |
| Desktop / Web UI | Artifacts page groups by workspace first, then project if present |

### Migration

Existing `default-project` directories are treated as workspace-level runs — the listing parser recognises `default-project` as the legacy sentinel and promotes those entries to workspace scope in the UI. No files are moved.

### Acceptance Criteria

- [ ] A session with no active project stores artifacts at `{workspace}/{run}/` with no project subdirectory
- [ ] A session with an active project stores artifacts at `{workspace}/{project}/{run}/` as today
- [ ] The Artifacts page groups and displays both layouts correctly in the same list
- [ ] Existing `default-project` directories are shown as workspace-level artifacts (no "default-project" label visible to users)
- [ ] Download, ZIP, and delete endpoints handle both path depths
- [ ] No existing artifacts are moved or broken by the change

---

## Phase 104 — DuckDB Database Provider

**Status:** Planned / Deferred.

**Depends on:** Phase 32 (`IStorageProvider` abstraction)

**Goal:** Add DuckDB as a third `IStorageProvider` implementation alongside SQLite (embedded/desktop) and Supabase (hosted/multi-tenant). DuckDB is an in-process columnar analytical database — embedded like SQLite but built for fast aggregations over large result sets. It is the right backend for self-hosted Sovrant deployments that need rich cross-session analytics (cost dashboards, agent performance reports, audit queries) without the infrastructure overhead of running a PostgreSQL server.

### Why DuckDB

| Property | SQLite | Supabase (PostgreSQL) | DuckDB |
|---|---|---|---|
| Deployment | Embedded, zero-infra | Managed cloud service | Embedded, zero-infra |
| Write pattern | OLTP — frequent small writes | OLTP — frequent small writes | OLAP — optimised for bulk reads and aggregations |
| Analytics queries | Slow table scans | Fast with indexes | Native columnar — very fast |
| Infrastructure | None | Supabase account required | None |
| Best for | Desktop / single-user | Hosted multi-tenant | Self-hosted with analytics needs |
| Parquet / Arrow export | No | No | Native |

DuckDB is ideal when an operator wants to self-host Sovrant and query session history, token usage, agent run performance, and audit events without standing up a Postgres server or paying for Supabase.

### What it adds

| Item | Detail |
|---|---|
| `DuckDbStorageProvider` | Implements `IStorageProvider` against DuckDB via `DuckDB.NET`. Registered when `SOVRANT_DB_PROVIDER=duckdb` is set. |
| Schema | Port the SQLite DDL to DuckDB-compatible SQL. Primary key and constraint handling adapted for DuckDB's dialect. |
| Analytics views | Pre-built DuckDB views for common queries: session cost by model/provider, tool call frequency, agent run durations, token usage over time, governance violations. |
| Parquet export | `GET /v1/admin/analytics/export?format=parquet` — exports the analytics views as Parquet files for use in BI tools (DuckDB's native export). |
| `IStorageProvider` registration | `SOVRANT_DB_PROVIDER=duckdb` + `SOVRANT_DB_PATH=sovrant.duckdb` selects the DuckDB backend at startup. Falls back to SQLite if unset. |
| Desktop option | Future: desktop settings UI lets the user switch from SQLite to DuckDB for the local store without data loss (migrator runs at startup). |

### Implementation plan

1. Add `Sovrant.Storage.DuckDb` project — `DuckDbStorageProvider` wrapping `DuckDB.NET`
2. Port SQLite schema to DuckDB DDL; handle type differences (e.g. `TEXT` vs `VARCHAR`, `BLOB` vs `BYTEA`)
3. Register `DuckDbStorageProvider` in `ServiceCollectionExtensions` when `SOVRANT_DB_PROVIDER=duckdb`
4. Add analytics views (`session_costs`, `tool_call_stats`, `agent_run_durations`, `audit_summary`)
5. Add Parquet export endpoint
6. `IStorageProvider` contract tests run against DuckDB backend
7. Tests: schema correctness, analytics view output, Parquet export, provider selection via env var

---

## Phase 105 — MCP Server Permissions (Workspace & Project Scoping)

**Status:** Planned / Deferred.

**Depends on:** Phase 16 (dynamic MCP tool proxy), Phase 40A (workspace roles), Phase 40D (granular feature permissions)

**Goal:** Scope which MCP servers are available at the workspace and project level. Today MCP servers are configured globally — any connected server is visible to every session regardless of workspace or project. Phase 105 introduces an allowlist/blocklist model so workspace admins can control which external integrations their members can call, and project owners can further restrict or expand that list for a specific project.

### Problem

An admin connects a Stripe MCP server for the billing team's workspace and a GitHub MCP server for the engineering workspace. Today both servers are visible to all sessions across all workspaces. There is no way to say "only the engineering workspace can use GitHub tools" or "only the payments project can use Stripe tools."

### Permission model

Three scopes in resolution order:

```
Project-level allowlist/blocklist   (highest — project owner override)
    ↓
Workspace-level allowlist/blocklist (set by workspace admin)
    ↓
Server-level default                (global admin sets whether new servers are allow-by-default or deny-by-default)
```

A server must be allowed at both the workspace level and the project level to appear in a session's tool list. Denial at either level removes the server from that scope's sessions.

### What it adds

| Item | Detail |
|---|---|
| `mcp_server_permissions` table | `(scope_type [workspace/project], scope_id, mcp_server_id, effect [allow/deny])` |
| Server-level default | Global admin sets `default_effect` per server: `allow` (visible everywhere unless explicitly blocked) or `deny` (hidden everywhere unless explicitly allowed). New servers default to `deny` for safety. |
| `IMcpPermissionService` | `GetAllowedServersAsync(workspaceId, projectId?)` — returns the intersected set of permitted servers for a session. Called by `McpClientRegistry` before building the tool list for a turn. |
| `McpClientRegistry` integration | Before exposing MCP tools to the LLM, `GetAllowedServersAsync` filters the registered server list to the session's permitted set. Filtered servers are invisible to the model — no tool definitions, no error. |
| Workspace admin UI — Web | Settings → MCP Servers → per-server allow/deny toggle for this workspace. Shows inherited default, allows override. |
| Workspace admin UI — Desktop | Same toggle list in Settings → Connections. |
| Project settings — Web | Project Settings → MCP Servers → further restrict or re-allow servers within the workspace's permitted set. |
| Project settings — Desktop | Same in project context panel. |
| Tool-level allowlist (future sub-phase) | Within a permitted server, allowlist specific tools (e.g. allow `github_read_file` but deny `github_push`). Deferred — server-level scoping ships first. |
| Audit | Server permission changes logged to `audit_events` with `scope_type`, `scope_id`, and `effect`. |

### Implementation plan

1. Add `mcp_server_permissions` DB migration; add `default_effect` column to `mcp_servers`
2. Implement `IMcpPermissionService` + `McpPermissionStore`; register in DI
3. Update `McpClientRegistry.GetToolsForSessionAsync` (or equivalent) to call `GetAllowedServersAsync` and filter before building tool definitions
4. Web: MCP Servers permission toggle in workspace Settings and project Settings pages
5. Desktop: same toggles in Settings → Connections and project context panel
6. Global admin UI: set `default_effect` per server (`allow` / `deny`)
7. API routes: `GET/PUT /v1/workspaces/{id}/mcp-permissions`, `GET/PUT /v1/projects/{id}/mcp-permissions`
8. Tests: workspace-level filtering, project-level override, default_effect fallback, filtered tools invisible to model, audit trail

---

## Phase 115 — Conversation Compaction and Clear (Surface Parity)

### Goal

Make conversation compaction and clearing consistent, visible, and user-controlled
across all three surfaces (Desktop, Web, CLI). Today auto-compaction fires silently
(no UI feedback), `/compact` does a dumb reset instead of an LLM-backed summarize-then-
reinject, and neither surface exposes a manual compact or clear button in the chat UI.

### Current state

| Feature | CLI (`/compact`) | Desktop | Web |
|---|---|---|---|
| Auto-compaction (threshold-triggered) | ✅ `ConversationRuntime.MaybeCompactHistoryAsync` — LLM summary re-injected | ✅ same | ✅ same |
| Manual compact (slash command) | `/compact` → `_runtime.Reset()` — **no summary, just clears** | `/compact` same | `/compact` same |
| Manual compact button | ✗ | ✗ | ✗ |
| Clear conversation button | ✗ | ✗ (only Ctrl+L / slash) | Ctrl+L only |
| User-visible indicator when auto-compact fires | ✗ silent log only | ✗ | ✗ |

`ConversationRuntime.MaybeCompactHistoryAsync` (Phase 31 / Phase 51) already does the
right thing for auto-compaction: it calls `LlmContextCompactor`, re-injects a summary
message into `_history`, and writes a `compaction` session entry. `CompactCommand`
(`/compact`) bypasses all of this and just calls `_runtime.Reset()` — the comment in
that file already flags this as a known gap ("A future version will first ask the model
to produce a summary that is re-injected.").

### What Phase 115 ships

**1 — Fix `/compact` to be LLM-backed**
- `CompactCommand.ExecuteAsync` calls a new `IConversationRuntime.CompactAsync(ct)`
  method (or invokes `MaybeCompactHistoryAsync` directly with `force: true`) instead of
  `Reset()`. Same summarize-then-reinject path as auto-compaction; the compacted summary
  message is re-injected so the model retains context.
- `ShouldClearHistory: true` is still returned so the UI flushes its visible bubble list
  (matching the existing contract); the runtime's `_history` is already updated internally.
- `/compact` on an empty or short conversation (below threshold) does nothing and returns
  a "Nothing to compact" message.

**2 — Compaction indicator in chat UI (all surfaces)**
- When auto-compaction fires, `ConversationRuntime` already appends a
  `[Conversation history summary — auto-compacted at N tokens]` user message to
  `_history`. Surface this as a distinct styled event bubble (not a regular user message)
  so users know compaction happened.
- Desktop: `ChatViewModel` detects the `[Conversation history summary…]` prefix on
  incoming messages and renders them as a `CompactionEventViewModel` (grey pill, "Context
  compacted — N messages summarized"). Alternatively, expose a `Compacted` event from
  `IConversationRuntime` that the ViewModel subscribes to.
- Web: same approach — `Chat.razor` renders a distinct styled `<div class="compact-event">` bubble.
- The manual `/compact` flow uses the same indicator (the re-injected summary message IS the indicator).

**3 — "New Conversation" / "Clear" buttons in chat header**
- Desktop: add a `Clear` (or `New Conversation`) button to the `ChatView` header toolbar.
  Wires to the existing `ClearChat()` private method (make it a command). Confirm dialog
  if there are more than 5 messages (prevents accidental clear; skip confirm when the
  conversation is empty).
- Web: add the same button to `Chat.razor`'s header row (already has a `New Session`
  event path via `ActiveContext.OnNewSession` — expose a button that triggers it).
- CLI: `/clear` command (alias of `/compact` or a separate command) explicitly documented
  as "wipes history without summarising" vs. `/compact` = "summarise then compact".

**4 — Surface parity checklist**

| Feature | Desktop | Web | CLI |
|---|---|---|---|
| Auto-compact indicator | ✅ Phase 115 | ✅ Phase 115 | `/compact` returns summary text already |
| Manual compact (LLM-backed) | `/compact` | `/compact` | ✅ Phase 115 fixes this |
| Compact button in UI | ✅ Phase 115 | ✅ Phase 115 | n/a (slash only) |
| Clear (no summary) button | ✅ Phase 115 | ✅ Phase 115 | `/clear` alias |
| Threshold configurable | `SOVRANT_COMPACT_THRESHOLD` / workspace settings | same | same |

### What does NOT change

- `ConversationRuntime.MaybeCompactHistoryAsync` — the auto-compaction path is correct; no changes.
- `CompactionSettings` / `SOVRANT_COMPACT_THRESHOLD` — threshold resolution unchanged.
- `LlmContextCompactor` / `NaiveContextCompactor` — unchanged; `/compact` will just call through the
  same path that auto-compaction uses.
- Session persistence (`session_entries` rows) — compaction events already appended there; unchanged.

### Acceptance Criteria

- `/compact` on a conversation with > 10 messages produces a visible summary bubble and the runtime
  `_history` shrinks to the summary + recent tail (not empty).
- `/compact` on an empty session returns "Nothing to compact" without mutating state.
- Auto-compaction (threshold-triggered) shows the same styled indicator bubble on Desktop and Web.
- Desktop chat header has a "Clear" button; clicking it after > 5 messages shows a confirm dialog.
- Web chat header has a "Clear" / "New Chat" button wired to `OnNewSession`.
- All existing tests pass; add unit tests for `CompactCommand` covering the LLM-backed and empty-session cases.

---

## Phase 117 — API Endpoint Integration (REST & GraphQL as Platform Integrations)

**Goal:** Let admins register REST and GraphQL APIs as first-class platform integrations alongside MCP servers. The harness can auto-discover endpoints from an OpenAPI/Swagger spec or GraphQL introspection, or the admin can manually describe specific endpoints. Discovered operations are exposed as typed tools through the same `MCPTool` proxy layer — trust rules, session tool picker, and `FilteredToolRegistry` all apply identically to API tools and MCP tools.

### Why

MCP covers well-known developer tools but most enterprise and SaaS systems expose REST or GraphQL APIs with no MCP server. Phase 95 opened the Platform Integrations gallery; Phase 117 extends it to cover any HTTP API that has a spec or can be described, turning Sovrant into a zero-code integration layer for arbitrary services without requiring a custom MCP server.

### What Phase 117 ships

**Spec-driven discovery**
- Admin pastes an OpenAPI/Swagger spec URL or uploads a JSON/YAML file; Sovrant parses paths, methods, parameters, and response schemas; each operation becomes a callable tool with typed inputs
- Admin provides a GraphQL endpoint URL; Sovrant runs `__schema` introspection to discover queries, mutations, and input types; each query/mutation becomes a tool
- Rediscovery on demand — admin can re-import at any time to pick up spec changes; a diff is shown before applying so no silent tool renames

**Manual endpoint entry**
- Fallback for APIs with no spec; admin defines name, URL template, HTTP method, parameter names and types, and expected response shape
- Parameters map to tool input fields; Sovrant builds and executes the HTTP call

**Auth**
- Bearer token, API key (header or query param), Basic auth
- Credentials stored in the existing encrypted keystore (same path as MCP server secrets)
- OAuth support deferred to a follow-on phase

**Tool proxy integration**
- API operations register in `FilteredToolRegistry` under a namespace matching the integration name
- Trust rules (allow / require-confirmation / block) configurable per API integration in the Platform Integrations admin UI
- Per-session tool picker checkboxes work the same as MCP server toggles
- Attribution tracking: turns that call API tools write `kind='api', slug=<integration-name>/<operation-id>` to `knowledge_attributions`

**Web + Desktop parity**
- API integrations appear in the Platform Integrations gallery under a new **APIs** category tier
- Connected tab shows API integrations alongside MCP servers with tool count and endpoint count
- Detail panel shows base URL, spec source, operation list, auth type (masked), and trust rules

### Acceptance criteria

- An admin imports the Stripe OpenAPI spec; agents can call `stripe/create_payment_intent` without any code changes
- An admin registers a GraphQL endpoint; introspection discovers 12 queries; all 12 appear in the session tool picker
- A manually-described endpoint with two URL params generates a correctly-formed HTTP call with values the agent provides
- Trust rules applied to `stripe/*_delete` pattern require confirmation before execution; agent receives a structured refusal if confirmation is not granted
- Re-importing an updated spec that renames an operation shows a diff before applying; old tool name is removed and new one added atomically
- API tool credentials are stored encrypted at rest and masked in all UI surfaces
- All existing MCP and knowledge tests continue to pass

---

## Phase 118 — Bootstrap Configuration

**Status:** Planned

### Why

Enterprise customers and sales-assisted deployments need Sovrant to arrive pre-configured for their environment. Today an admin must manually set up providers, MCP servers, knowledge bases, agent templates, and workspace policies after install. A declarative bootstrap file removes that friction: the partner or sales engineer authors a YAML config once, ships it alongside the installer, and Sovrant applies it automatically on first run — no code changes, no bespoke scripts, no post-install click-through.

This unlocks white-label and branded installs, partner-delivered verticals (e.g. a legal firm gets Sovrant pre-loaded with compliance knowledge and approved providers), and automated CI-provisioned demo environments.

### What ships

**`sovrant.bootstrap.yaml`** — a single declarative file placed alongside `sovrant.config` (or in a path configured by `sovrant.config`). Sections:

```yaml
sovrant_bootstrap: "1.0"

workspace:
  name: "Acme Legal"
  default_permission_mode: "supervised"

providers:
  - provider: openrouter
    profile_name: "Acme OpenRouter"
    api_key_env: "SOVRANT_OPENROUTER_KEY"   # resolved from environment at apply time
    default: true

mcp_servers:
  - name: "Acme Docs"
    url: "https://mcp.acme.internal/docs"
    trust_level: "trusted"
  - name: "Filesystem"
    command: "npx"
    args: ["-y", "@modelcontextprotocol/server-filesystem", "/workspace"]

knowledge:
  - title: "Company Policy"
    kind: "document"
    tier: "global"
    source_file: "knowledge/company-policy.md"   # relative to bootstrap file
  - title: "Approved Tools"
    kind: "skills"
    tier: "global"
    source_file: "knowledge/approved-tools.md"

agents:
  - name: "Acme Assistant"
    description: "Default assistant for Acme Legal"
    system_prompt_file: "agents/acme-assistant.md"
    provider_profile: "Acme OpenRouter"
    default_model: "openai/gpt-4o"

admin_users:
  - email: "it-admin@acme.com"

branding:
  product_name: "Acme AI"
  primary_color: "#1A3C8F"
```

**Apply behavior:**
- Applied **once on first boot** if a bootstrap file is present and the instance has never been bootstrapped (flag stored in DB)
- `--bootstrap-apply` CLI flag forces a re-apply (idempotent: skips items that already exist, updates changed items, never deletes)
- `--bootstrap-check` CLI flag validates the file and reports what would change without touching the DB
- Credentials sourced from environment variables (the file never stores secrets directly)
- Source files (knowledge, agent prompts) bundled alongside the bootstrap YAML; relative paths resolved from the bootstrap file's directory

**Configurable items:**
- Providers (with profile names and credential env-var references)
- MCP servers (HTTP and stdio)
- Knowledge items (any kind, any tier the caller is authorized for)
- Agent templates
- Workspace display name and default permission mode
- Admin user list (by email; users are created or promoted as needed)
- Branding overrides (`product_name`, `primary_color`)

**Drift detection:** re-running `--bootstrap-check` after manual changes reports which items have drifted from the bootstrap spec, so ops teams can detect unexpected configuration drift.

**Web + Desktop parity:** the apply engine is in the core library (`Sovrant.Core`); both runtimes call it. The Web admin UI shows a "Bootstrap" status card (applied / not applied / drifted) in the Admin panel.

### Acceptance criteria

- A fresh Sovrant instance with a `sovrant.bootstrap.yaml` boots and auto-applies the config; admin sees all items present without any manual setup
- Running `--bootstrap-apply` a second time is idempotent: no duplicates are created, no existing manual config is deleted
- `api_key_env` resolves from the process environment; if the env var is absent, apply fails with a clear error naming the missing variable
- `--bootstrap-check` on a drifted instance reports the specific items that differ from the spec
- A bootstrap file with a structural error (wrong YAML, unknown section, invalid provider name) is rejected at startup with a human-readable message; Sovrant continues to run without applying anything
- Web admin panel shows the bootstrap status card (applied date, applied-by, item count)
- All existing provider, MCP, and knowledge tests continue to pass

---

## Phase 119 — Orchestration Improvements

**Status:** Planned

### Why

Orchestration today inherits the global permission mode, which means a supervised workspace forces step-by-step confirmation even on batch workflows that are designed to run unattended. Teams and swarms also lack a formal concept of a "workflow" — a named, scoped run with a declared run-mode, progress tracking, and a clear lifecycle. Separately, integrations already bring external agents (Claws) into the workspace, but there is no way to assign them as members of a team; they exist as tools only.

This phase closes both gaps: workflows become a first-class orchestration primitive with their own run-mode, and integration-sourced Claws become addressable team members.

### What ships

**Workflow run-mode**

A workflow is a named, bounded orchestration run assigned to a team or swarm. When launching a workflow the operator (human or automated trigger) declares one of three run-modes:

| Mode | Behaviour |
|---|---|
| `autonomous` | The team executes fully without confirmation gates; tool calls subject to trust rules but no human step-through |
| `supervised` | Agent actions are confirmed by the session owner turn-by-turn; mirrors the current global supervised behaviour |
| `step-through` | Each agent step pauses and surfaces a summary to the operator before proceeding |

The declared mode overrides the workspace permission setting for the lifetime of the workflow. Workflow metadata (name, team, run-mode, status, started-at, completed-at, output summary) is stored in the DB and visible in the Command Center.

**Integration-sourced Claws as team members**

When an admin has a platform integration connected that exposes external agents (e.g. a remote Claw endpoint via MCP or a registered agent API), those agents appear in a new "Available Members" picker when building or editing a team. The picker lists:

- Local Claws (existing behaviour)
- Integration-sourced Claws — shown only if the backing integration is connected at the time of team composition; labelled with the integration name (e.g. `via GitHub Copilot`)

Integration members participate in orchestration the same way local Claws do — routed via the existing `AgentRouter` — but their tool calls go through the integration's MCP proxy layer so trust rules and session selection still apply. If the integration is disconnected at workflow launch, the affected member is skipped and the workflow log records a `member_unavailable` event.

**Web + Desktop parity:** workflow launch UI on both surfaces; Command Center shows live workflow status; team editor picker updated on both.

### Acceptance criteria

- Launching a workflow with `autonomous` run-mode in a supervised workspace executes without confirmation prompts; trust rules still fire normally
- Launching with `step-through` pauses after each agent action and waits for operator acknowledgement before proceeding
- A connected integration that exposes agent endpoints surfaces those agents in the team member picker with the integration label
- Removing or disconnecting an integration removes its Claws from the picker; existing team definitions retain the member reference but show a "disconnected" badge
- A workflow started with an unavailable integration member logs `member_unavailable` and continues with the remaining members rather than failing the whole workflow
- Workflow history (name, run-mode, status, timing) is visible in the Command Center for completed and in-progress workflows
- All existing orchestration, team, and agent tests continue to pass

---

## Phase 124 — File System Access Controls

**Status:** Planned

### Why

Sovrant has full file system access by default — Read, Write, Edit, Glob, Grep, and Bash all operate on arbitrary paths. Users naturally assume this works, and it does, but there is currently no way for an admin to declare which directories Sovrant may or may not touch. The Governance page today only surfaces protected file globs (individual files that cannot be modified), not directory-level access boundaries.

In practice this creates two problems:

1. **Agents working in the wrong places.** An agent scaffolding a Node project can read or write anywhere on disk — including outside the intended workspace root — and there is no guard to stop it.
2. **No admin visibility or control.** An admin deploying Sovrant in a shared environment has no way to say "agents may only operate under `C:\Projects`" or "agents must never touch `C:\Users\*\AppData`". The current protected-files list is too granular to solve this; you can't enumerate every sensitive path.

### What ships

**Directory access rules (new governance primitive)**

Two complementary controls, configurable per deployment from the Governance page:

| Control | Behaviour |
|---|---|
| **Allowed directories** | Explicit allowlist — Sovrant file tools may only operate under these paths. Supports glob patterns (`C:\Projects\**`, `/home/**`). Empty = unrestricted (current behaviour preserved for existing deployments). |
| **Blocked directories** | Explicit blocklist — Sovrant file tools are always denied for these paths, even if an allowed-directory pattern would otherwise permit them. Useful for carving out sensitive subdirectories. |

Rules are evaluated before any file-accessing tool call (Read, Write, Edit, Glob, Grep, and shell commands containing file paths). A denied access returns a `GovernanceVerdict.Block` — the tool call is rejected, a `governance` audit event is logged with `reason: directory_access_denied`, and the agent sees the denial as a tool error so it can surface it to the user rather than silently failing.

**Governance page — File System Access section**

The Governance admin page (Web + Desktop) gains a new "File System Access" section alongside the existing Protected Files panel:

- **Allowed Directories** — textarea of one path pattern per line; empty means unrestricted
- **Blocked Directories** — textarea of one path pattern per line
- Save button persists both lists to DB (new `fs_access_rules` columns on the `audit_governance` settings table or a dedicated key in `server_settings`)
- Live preview: as the admin types, a read-only panel shows how example paths would resolve (Allowed / Blocked / Unrestricted)

**Path normalisation**

All paths are normalised to absolute before matching so that relative paths (`../secret`) can't escape the declared boundaries. On Windows, drive-letter casing is folded. Symlinks are resolved before the check so a symlink pointing outside an allowed directory is also blocked.

**Migration**

Next free migration version (V048 as of 2026-10-02 — this entry originally said V044, which has since shipped as the Phase 114 skill-enrichment seed) — add `fs_allowed_dirs` and `fs_blocked_dirs` columns (`TEXT`, default `''`) to `server_settings`. Existing deployments get empty strings (unrestricted), preserving current behaviour.

**Existing partial guard to fold in (noted 2026-10-02)**

`SwarmToolExecutor` (`src/Sovrant.Agents/Swarm/`) already carries an ad-hoc working-directory guard: a swarm worker's write is blocked if its resolved path falls outside the process's `Environment.CurrentDirectory`. In practice it only ever applied to `NotebookEdit` — it was meant to cover `Write`/`Edit` too, but keyed on the wrong tool names. When the swarm file-lock fix (2026-10-02) corrected those names, the guard was deliberately left off `Write`/`Edit` (`RestrictToWorkingDirectory = false`), because the process's cwd isn't a meaningful boundary on Desktop/Web/Server, and swarms routinely write to project folders elsewhere. This phase should replace that guard with the admin-configured allow/block rules above, applied uniformly across file tools and the swarm path, rather than adding a second, independent boundary.

### What stays out of scope

- Per-user or per-workspace directory rules (admin-global only in this phase)
- Network path restrictions (`\\server\share`) — covered separately by MCP trust rules
- Audit of paths accessed by MCP tools — those are proxied through the trust layer already

### Acceptance criteria

- Admin sets `fs_allowed_dirs` to `/home/projects/**`; a Read call to `/etc/passwd` is blocked and logged as `directory_access_denied`; a Read call to `/home/projects/myapp/main.go` succeeds
- Admin sets `fs_blocked_dirs` to `/home/projects/secrets/**`; a Write to `/home/projects/secrets/key.pem` is blocked even though the parent path is in the allowlist
- Empty allowed-dirs list = unrestricted (no change to current behaviour); no existing tests break
- Governance page shows the new section on both Web and Desktop; changes persist across restart
- Denied accesses appear in the governance audit log visible on the Governance page
- Path traversal attempts (`../../etc`) are normalised and evaluated correctly

---

## Phase 125 — Web Search via Integrations (Integration Gallery HTTP API Support)

**Status:** Planned

### Why

Web search in Sovrant is currently a built-in tool with hard-coded backends selected by an enum (`Auto`, `Brave`, `Firecrawl`, `Native`, `Off`). The Brave and FireCrawl logic lives as inline HTTP calls inside `WebSearchTool.cs` — completely separate from the Integration Gallery. This creates two problems:

**Admin control is missing.** There is no way for an admin to choose how their deployment searches the web. The backend is configured via an environment variable or DB setting pointing at one of a fixed list of options we hard-coded. If an organisation uses a different search API (Exa, Tavily, a self-hosted SearXNG, an internal enterprise search endpoint), there is no path to wire it in without modifying the source.

**Integrations are MCP-only.** The Integration Gallery catalog (`IntegrationKind`) only models `McpHttp`, `McpStdio`, and `LlmProvider`. There is no concept of a direct HTTP API integration — a simple adapter that calls a REST endpoint with an API key, no MCP process involved. Brave and FireCrawl are exactly this shape, but they live outside the integration system entirely because the system can't represent them.

The right model is: **integrations are not MCP-only**. An integration is any external service Sovrant connects to. Web search providers are integrations. The admin configures which one is active for their deployment from the Integrations page, the same place they configure everything else.

### What ships

**1. `IntegrationKind.HttpApi` — direct REST adapter**

Extend the `IntegrationKind` enum with a new value: `HttpApi`. A `HttpApi` integration is a direct REST call — no MCP process spawned, no stdio, no SSE connection. The catalog entry describes the API endpoint pattern, the API key header name, and the credential key used to look up the stored secret. The `McpClientFactory` / `McpClientRegistry` is not involved; the integration calls the API directly via `IHttpClientFactory`.

This is the primitive that Brave, FireCrawl, Exa, Tavily, and any future REST-only integration can use.

**2. `IWebSearchProvider` interface**

Define a thin interface that all search integrations implement:

```csharp
public interface IWebSearchProvider
{
    string IntegrationId { get; }
    Task<IReadOnlyList<WebSearchResult>> SearchAsync(
        string query, int maxResults, CancellationToken ct);
}
```

First-party implementations:
- `DuckDuckGoSearchProvider` — `HttpApi`, no API key, always available (built-in default)
- `BraveSearchProvider` — `HttpApi`, requires `BRAVE_API_KEY`, replaces current inline Brave code
- `FireCrawlSearchProvider` — `HttpApi`, requires `FIRECRAWL_API_KEY`, replaces current inline FireCrawl code
- `ExaSearchProvider` — `HttpApi`, requires `EXA_API_KEY`
- `TavilySearchProvider` — `HttpApi`, requires `TAVILY_API_KEY`

Each is registered as a catalog entry in `IntegrationCatalog` under a new `IntegrationTier.Search` tier. Installing one stores the API key in the keystore; the active provider is a deployment-level setting.

The existing `@modelcontextprotocol/server-brave-search`, `exa-mcp-server`, and `tavily-mcp` MCP catalog entries remain available for users who prefer the MCP path — they are now siblings to the `HttpApi` variants, not the only option.

**3. Refactor `WebSearchTool` to dispatch via the active search integration**

Remove the `WebSearchBackend` enum switch from `WebSearchTool.ExecuteAsync()`. Replace with a call to `IWebSearchProvider.SearchAsync()` on whichever provider is currently active:

```
Active search integration → IWebSearchProvider.SearchAsync() → WebSearchResult[]
```

The active provider is resolved from the integration system at request time (same pattern as credential resolution). If no provider is installed and active, the tool returns a clear message pointing the admin to Integrations.

`NativeWebSearchInjector` is **unchanged** — it operates at the provider protocol level (OpenAI `web_search_preview`, Anthropic `web_search_20250305`), suppresses the function tool when active, and does not interact with the integration system. Native LLM search and integration-based search remain two parallel paths, as they are today.

**4. Integrations page — Search tier**

The Integrations page on both Web and Desktop gains a new "Search" section (alongside Automation and Platform). It lists all available search integrations with their status:

| Integration | Kind | API Key | Status |
|---|---|---|---|
| DuckDuckGo | Built-in | None required | Active (default) |
| Brave Search | HttpApi | `BRAVE_API_KEY` | Not installed / Active |
| FireCrawl | HttpApi | `FIRECRAWL_API_KEY` | Not installed / Active |
| Exa | HttpApi | `EXA_API_KEY` | Not installed / Active |
| Tavily | HttpApi | `TAVILY_API_KEY` | Not installed / Active |
| Brave Search MCP | McpStdio | `BRAVE_API_KEY` | Not installed / Active |
| Exa MCP | McpStdio | `EXA_API_KEY` | Not installed / Active |
| Tavily MCP | McpStdio | `TAVILY_API_KEY` | Not installed / Active |
| Crawl4AI | HttpApi (self-hosted) | Optional token | Not installed / Active |

Admins can mark one search integration as active. The active provider is used by `WebSearch` for all sessions. The `/websearch` slash command in chat lets individual users override the active provider for their session (existing behaviour preserved).

DuckDuckGo is the built-in default — always available, no install, no API key. If a higher-quality provider is installed and set active, it takes over. If none is active, DuckDuckGo is the fallback.

**5. Crawl4AI as a scraper/fetcher integration**

Crawl4AI (https://docs.crawl4ai.com/) is an open-source, LLM-friendly web crawler that handles JavaScript rendering, structured extraction, and markdown conversion — capabilities the built-in `WebFetch` tool intentionally excludes (static HTML only, no JS).

Add a `Crawl4AiProvider` catalog entry under a new `IntegrationTier.Search` with `IntegrationKind.HttpApi` pointing at the Crawl4AI REST API (self-hosted or cloud). When the integration is installed and active, the `WebFetch` tool gains an optional `use_crawl4ai: true` parameter that routes the fetch through Crawl4AI instead of the direct HTTP path. The direct HTTP path remains the default so existing behaviour is unchanged.

Crawl4AI also optionally enhances `WebSearch` result fetching: when following a search result URL, Sovrant can use Crawl4AI to extract clean content from JS-heavy pages (news sites, SPAs, paywalled articles with free-tier access). This is opt-in per search session.

The catalog entry includes:
- `EndpointTemplate`: `https://{host}/crawl` (user provides their Crawl4AI host)
- `ApiKeyLabel`: `API Token` (optional — Crawl4AI supports unauthenticated local deployments)
- A "Self-hosted" badge in the UI since Crawl4AI is typically run locally via Docker

**6. `WebFetchTool` and `WebSearchTool` unit test coverage**

Add test files covering:

- `WebFetchTool`: valid URL fetch (mocked HTTP), SSRF blocking (each RFC-1918 range, loopback, link-local), HTML tag stripping, bounded read and truncation, non-HTML passthrough, connection error wrapping
- `DuckDuckGoSearchProvider`: successful parse, rate-limit 429 handling, empty results
- `BraveSearchProvider`: API success, error response, missing key error
- `WebSearchTool` dispatch: correct provider called, graceful "no active provider" message, `/websearch` session override

**6. Remove the `WebSearchBackend` enum**

Once all backends are integrations, the `WebSearchBackend` enum and `WebSearchOptions.Backend` configuration are removed. The env var `SOVRANT_WEB_SEARCH` is deprecated (warn on startup if set) with a migration note pointing to Integrations. Existing deployments with `BRAVE_API_KEY` or `FIRECRAWL_API_KEY` set get those providers auto-detected and pre-configured on first boot after the upgrade so no manual re-configuration is needed.

### What stays out of scope

- SearXNG self-hosted backend — remains a catalog stub; a community contributor can add a `SearXNGSearchProvider` using the new `HttpApi` kind without any core changes
- Gemini native web search — blocked on the OpenAI shim; unrelated to this phase
- JavaScript-rendered page fetching — separate phase; `WebFetch` stays as direct HTTP

### Acceptance criteria

- A fresh Sovrant install with no API keys: `WebSearch` returns DuckDuckGo results without configuration
- Admin installs Brave Search (HttpApi) from Integrations and sets it active: `WebSearch` uses Brave; DuckDuckGo is no longer called
- Admin installs Exa (HttpApi): same pattern
- Admin installs Brave Search MCP: appears as an MCP tool alongside the `WebSearch` function tool; admin can choose which to use
- `/websearch brave` in chat overrides the active provider for the session; other users' sessions are unaffected
- `BRAVE_API_KEY` set in environment on upgrade: Brave HttpApi integration is auto-configured and active; no manual setup required
- `SOVRANT_WEB_SEARCH` env var on upgrade: warning logged; existing behaviour preserved until admin migrates
- `WebSearch` with no active provider and DuckDuckGo rate-limited: returns clear message pointing to Integrations
- All unit tests pass; existing tests unbroken

---

## Phase 126 — Chat Conversation UX: Collapsed Work Strips & Clear Hierarchy

**Status:** Implemented (v1.5) — items 1–7 shipped on Web (`WorkStrip.razor`, `ChatMessage.razor`, `sovrant.css`) and Desktop (`MessageViewModel.cs`, `ChatView.axaml`); solution builds clean, no dangling references to removed pre-strip members. One contrast fix applied before merge: `.work-strip-row-error .work-strip-row-name` was coloring tool-name text red (a colored-text violation of the item 7 rule, ~3.7:1 on the light theme, short of the 4.5:1 bar) — removed in favor of the existing status-dot fill + header ⚠ icon, matching what Desktop already did. **Pending UAT verification** — live browser/Desktop interaction through an actual agentic turn has not been exercised yet (owner verifying in UAT).

### Why

When an agent works through a multi-step task it may make 10–20 tool calls before producing an answer. Today each tool call renders as its own bordered box stacked vertically under the assistant message. Five file reads, two greps, and a write produces eight separate boxes. The user can collapse individual results, but the boxes themselves are always present — a visual list that grows with every action.

Two problems follow from this:

**Users get lost in the work.** The natural language answer — what the user actually asked for — sits at the bottom of a column of tool blocks. On a long agentic run the answer is scrolled off screen by the time it arrives. There is no clear signal that says "here is the result; all that other stuff is how we got there."

**There is no at-a-glance summary.** The action summary header exists ("Read ×2 · Grep") but it is just text inside the message card. While the agent is running mid-turn, the user sees individual tool blocks appearing one by one with no sense of overall progress — they cannot tell whether the agent is halfway done or has just started.

The fix is a two-level progressive disclosure model: the agent's work is grouped into a single collapsible strip by default, the answer is visually prominent above or beside it, and users expand as much detail as they want.

### What ships

**1. Work strip — collapsed by default**

All tool calls in a single assistant turn are grouped into one collapsible **work strip** instead of N separate boxes. The strip occupies a single line when collapsed:

```
▶  7 actions  ·  Read ×3  ·  Grep ×2  ·  Write ×1  ·  WebSearch ×1  ·  2.4 s
```

Clicking the strip expands it to show the individual tool calls. The strip does not appear at all if the turn had zero tool calls (pure conversational reply).

The strip sits *between* the agent's intent narration (if any) and its final answer text, so the visual reading order is:

1. What the agent said it would do (intent narration — already exists)
2. Collapsed strip — the work, out of the way
3. The answer — prominent, readable without scrolling past tools

**2. Two-level expand**

| Level | What is shown | Trigger |
|---|---|---|
| **Collapsed** (default) | Single strip line: icon counts + elapsed time | — |
| **Tool list** | One row per tool call: icon + name + status badge + one-line result preview | Click strip header |
| **Full detail** | Full input parameters + complete output for one tool | Click individual tool row |

This matches the mental model users already have: "I want to see what happened" → expand strip. "I want to see exactly what that file read returned" → expand the specific row.

Only one tool can be in full-detail view at a time (clicking a second tool collapses the first). This prevents the expand-everything wall-of-text failure mode.

**3. Live in-progress indicator**

While the agent is mid-turn and tools are executing, the work strip shows an animated in-progress state instead of a count:

```
⏳  Reading files...              (animates while running)
⏳  Searching the web...
⏳  Writing src/index.ts...
```

The status text is driven by the current `ToolUseRequested` event — it names the active tool in plain language. When the turn completes the strip collapses to the final summary line. The user always knows what is happening right now and approximately how much has been done.

**4. Answer-first layout**

The agent's final text response (the answer) is rendered before the work strip in the visual hierarchy, or at minimum at the same prominence level. This is a layout change, not a streaming change — text still streams in real time. Once the turn completes the card reflows so the answer is at the top and the work strip is below it.

On very long responses the work strip is pinned just below the intent narration, and the answer flows below the strip — the strip never pushes the answer off screen.

**5. Error and partial-failure states**

If any tool call in a turn returned an error, the work strip shows a warning indicator:

```
▶  7 actions  ·  1 error  ·  2.4 s     ⚠
```

Expanding the strip highlights the failed tool row in red. This replaces the current inline error banner which appears at the bottom of the message and is easy to miss.

**6. Web + Desktop parity**

Web (`Chat.razor` / `ChatMessage.razor`):
- Replace the `foreach` over `.ToolUses` that renders individual `.tool-use-block` divs with a single `<WorkStrip>` Blazor component
- `<WorkStrip>` handles its own expand/collapse state and the two-level detail view
- Replace the native `<details><summary>Result</summary>` HTML with a custom implementation so both levels have consistent styling and animation

Desktop (`ChatView.axaml` / `ToolUseViewModel`):
- Replace the `ItemsControl` of tool use boxes with a `WorkStripControl` Avalonia control
- `ToolUseViewModel.IsExpanded` is preserved but now scoped within the strip's expand context
- Strip-level `IsExpanded` and `ActiveDetailToolId` properties on `MessageViewModel`

Both surfaces share the same visual language (strip line format, icon set, status badge colours) so the experience is identical whether the user is on Web or Desktop.

**7. Color & contrast — reuse existing tokens, verify on both themes**

The strip must not invent a fourth color system. Sovrant already has a themed token set for exactly this kind of chrome, and Web/Desktop have kept it token-for-token identical so far — the strip should extend it, not bypass it:

| Purpose | Web token (`sovrant.css`) | Desktop resource (`SovrantDarkColors.axaml` / `SovrantLightColors.axaml`) | Dark value | Light value |
|---|---|---|---|---|
| Strip / tool-row background | `--tool-use-bg` | `ToolUseBackground` | `#1E1E2E` | `#F0F0FA` |
| Strip / tool-row border | `--tool-use-border` | `ToolUseBorder` | `#3A3A4A` | `#D0D0E0` |
| In-progress / active accent | `--brand-primary` | `BrandPrimary` | `#6D52C6` | `#6D52C6` (only token intentionally identical across both themes) |
| Completed / pass indicator | `--status-pass` | `StatusPass` | `#4CAF50` | `#4CAF50` |
| Partial-failure / warn indicator | `--status-warn` | `StatusWarn` | `#FF9800` | `#FF9800` |
| Error / fail indicator | `--status-fail` | `StatusFail` | `#F44336` | `#F44336` |

Two things to get right before this ships, not after:

- **The status trio isn't actually re-themed today.** `sovrant.css` only sets `--status-pass/warn/fail` in the `:root[data-theme="dark"]` block; the `:root[data-theme="light"]` block never overrides them, so light mode silently inherits the same dark-tuned hex values (same story in the two Desktop `.axaml` dictionaries — they happen to repeat identical hex rather than share one source). That's been fine for small dots/badges, but the work strip's ⚠ error state and the animated in-progress text put color closer to text-label duty, where dark-surface-tuned colors can under-perform on light backgrounds.
- **Contrast check, not eyeball check, before merge.** `#4CAF50` green as a filled dot/icon (3:1 WCAG graphical-object threshold) is fine on both `#1E1E2E` (dark tool-use bg) and `#F0F0FA` (light tool-use bg). The same `#4CAF50` used as *text* on a light card (`--surface-card: #FFFFFF`) lands around ~2.4:1 — well under the 4.5:1 text threshold. Rule for this phase: pass/warn/fail render as icon + fill only, never as colored text; if a future design wants colored status *text*, that needs its own light-theme-specific values (e.g. `--status-pass-light`) rather than reusing the dark-tuned hex.
- **No new tokens for the base strip.** Background/border/active-accent reuse existing tokens as-is. If the contrast check above does force new light-specific status values, add them to both `sovrant.css` and `SovrantLightColors.axaml` in the same PR — don't let Web and Desktop drift on hex values the way the two Desktop `.axaml` files currently duplicate rather than share.

### What stays out of scope

- Replay / history view of tool calls across sessions (separate memory/history phase)
- Tool call diffs (showing before/after for Write/Edit — useful but a separate feature)
- Grouping by sub-agent in a team run (team runs have a separate UI surface)

### Acceptance criteria

- A turn with 10 tool calls renders as a single collapsed strip line, not 10 boxes
- Clicking the strip reveals all 10 tool rows in one-line format
- Clicking one tool row reveals full input + output; clicking another collapses the first and expands the second
- While the agent is mid-turn the strip shows the current tool name in animated "doing X" format
- A turn with one or more tool errors shows the ⚠ indicator on the collapsed strip; error rows are highlighted red when expanded
- A turn with zero tool calls has no strip — only the answer text
- The answer text is readable without scrolling past tool blocks on a typical 1080p screen
- Web and Desktop render the strip with the same visual language
- No regression in tool confirmation flow (Allow once / Allow for turn / Deny buttons still work within the strip)
- Pass/warn/fail indicators are icon+fill only (no colored text labels) on both themes; if colored text ships anyway, it passes a 4.5:1 contrast check against the light theme's `--surface-card` / `--tool-use-bg` backgrounds, not just the dark theme

---

## Phase 127 — Supabase Row Level Security

**Status:** Merged into **Phase 134 — Postgres / Supabase** (2026-10-06), as its Part C. This section stays as the detailed design.

### Why

Sovrant enforces the `owner_user_id` privacy model at the application layer — query filters in `SqliteWorkspaceStore`, `SqliteMemoryStore`, and similar stores ensure users only see their own private data. In a Supabase deployment this is sufficient for all traffic that goes through the Sovrant API, but it leaves a gap:

- **Supabase dashboard queries** (developers, DBAs) run directly against the database and bypass the application layer entirely
- **Edge Functions** calling `supabase.from(...)` use the user's JWT and get no automatic scoping unless RLS is enabled
- **Service-role callers** (the Sovrant server itself, admin scripts) need unrestricted access and must not be blocked

RLS closes the first two gaps without touching the third — Supabase's service role bypasses RLS by design. This means the Sovrant API server, admin tooling, and migration scripts all continue to work with zero changes; only JWT-authenticated direct-DB callers gain a scoping boundary.

The commented-out policy skeletons already exist in `db/supabase/migrations/20260625000000_initial_schema.sql`. This phase activates them properly with a second migration file admins can apply when they are ready.

### What ships

**A new Supabase migration** (`db/supabase/migrations/20260625000001_enable_rls.sql`) that:

1. Enables RLS on the four privacy-sensitive tables:
   - `workspace_memory`
   - `session_summaries`
   - `learned_patterns`
   - `instincts`

2. Creates read policies scoped to the calling JWT's `auth.uid()`:

| Table | Policy | Rule |
|---|---|---|
| `workspace_memory` | `workspace_memory_read` | `is_private = 0 OR owner_user_id = auth.uid()::text` |
| `session_summaries` | `session_summaries_read` | `owner_user_id = '' OR owner_user_id = auth.uid()::text` |
| `learned_patterns` | `learned_patterns_read` | `owner_user_id = '' OR owner_user_id = auth.uid()::text` |
| `instincts` | `instincts_read` | `owner_user_id = '' OR owner_user_id = auth.uid()::text` |

3. Creates permissive write policies that allow authenticated callers to insert/update/delete their own rows and rows with `owner_user_id = ''` (shared/legacy).

**Service-role key is unaffected** — Supabase's service role always bypasses RLS. The Sovrant API server uses the service role key for all database operations, so no application code changes are needed.

**Docs** — `docs/persistence.md` updated to note that the RLS migration is available as an optional `supabase db push` step; the commented-out stubs in the initial migration file are removed now that a proper migration exists.

### What stays out of scope

- RLS on session or audit tables — those are queried by the application with scoped filters already; RLS on high-write tables adds overhead without meaningful security gain for service-role deployments
- Per-workspace RLS policies — the current `owner_user_id` model is user-scoped; workspace-level isolation is a separate governance layer
- Standalone PostgreSQL RLS — standalone deployments use application-layer auth exclusively; service-role bypass does not apply in the same way

### Acceptance criteria

- After applying the migration, a direct Supabase client authenticated as user A cannot read user B's private `workspace_memory` rows via the dashboard or an Edge Function
- User A can read all `workspace_memory` rows where `is_private = 0` regardless of `owner_user_id`
- The Sovrant API server (service-role key) continues to read and write all rows without restriction

---

## Phase 129 — Missions → Workflows: Rename, Positioning, and UX Review

**Status:** In progress (v1.5) — item 1 done (full-stack rename, see note below); a baseline version of items 2 and 4 shipped in a simpler shape than originally spec'd, including a first pass at plan review/editing (see 2026-09-05 note); item 3's team picker/run-mode selector, item 5, and item 6 not yet planned in detail

> **2026-09-03 update:** This entry originally scoped item 1 as presentation-layer-only (DB table, API path, and C# types left as `missions`/`Mission`, with `/v1/workflows` added as an alias proxying to a retained `/v1/missions`). That was missed during a later planning pass and a **full-stack rename shipped instead**: `missions`/`mission_events`/`mission_scratchpad` tables renamed in place (SQLite `ALTER TABLE ... RENAME`, mirrored as a guarded rename in `db/postgres/PostgresSchema.sql` and `db/supabase/migrations/`), every C# type/namespace renamed (`Sovrant.Runtime.Workflows`, `Workflow`, `IWorkflowStore`, etc.), `/v1/missions*` → `/v1/workflows*` as a **clean cutover with no alias/deprecation window**, `/mission` → `/workflow` CLI command, the `Mission` → `Workflow` agent tool (governance tier key updated in lockstep), and the `sdk/js` client. 1908 tests passing. This was a deliberate decision, made after discovering the conflict with this entry, to keep the deeper rename rather than revert to the presentation-only design — the API had no confirmed external consumers beyond the first-party SDK, which was updated in the same change. Items 2–6 below (dedicated Workflows page, launch form, detail view, positioning callout, Claude Agent SDK dual-path execution) were not part of that change and still need their own planning pass — do not assume the rest of this entry's original design is still the intended shape; a background-polling `WorkflowSchedulerService` was scoped separately for baseline autonomous execution and may or may not supersede item 6's Claude-Agent-SDK-routing idea.

> **2026-09-05 update:** Three more pieces shipped, following their own design-mock-then-code pass:
> 1. **`WorkflowSchedulerService`** (`src/Sovrant.Server/`) — the actual "long-running while the resource is up" capability. A `BackgroundService` polls `Planning`/`Running` workflows and advances them via the existing `IWorkflowExecutor.RunAsync`, bounded by a concurrency gate; poll interval and concurrency are configurable per workspace setting or env var.
> 2. **Dedicated Workflows page** (`Workflows.razor` Web, `WorkflowsView`/`WorkflowsViewModel` Desktop) — shipped as a simpler Browse-pattern list + detail pane (mirroring Orchestration's layout), not the card-row "Active/Recent" layout or run-mode badges item 2 originally described. Detail pane shows plan steps, a humanized event journal, and Run/Cancel/Export actions. Item 3's launch form (team picker, run-mode selector) was not built — creation is goal-only, matching what `IWorkflowStore.CreateAsync` already supports. Item 4 (detail view) is therefore partially done: goal, journal, and status are shown; artifacts and a step timeline are not yet surfaced there.
> 3. **Chat-session status messages** — when a workflow linked to a chat session (`Workflow.SessionId`) reaches `Completed`, `Failed`, or `AwaitingHuman`, `WorkflowSessionNotifier` (`src/Sovrant.Runtime/Workflows/WorkflowSessionNotifier.cs`) appends an assistant-role message to that session so the outcome is visible next time the user reopens the chat — the gap-closer for "interact via chat like we already have," since a workflow advanced later by the scheduler has no live chat turn to speak into otherwise. Wired into both `LlmWorkflowExecutor` and `ParallelWorkflowExecutor` (the latter unregistered/unused today, kept in lockstep for when it is). Failures to post are logged and swallowed — a session-store hiccup must never be mistaken for the workflow run itself failing.
> 4. **Plan generation + review before running** — a partial, simpler version of item 3's launch form: "Generate Plan first" (alongside the existing goal-only "Create Workflow") asks the LLM planner to decompose the goal, landing the workflow in `AwaitingHuman` for review instead of `Planning`, so the scheduler doesn't grab it mid-review. Steps are then editable (intent, expected outcome, tier; add/remove) via `WorkflowPlanningService.SavePlanAsync`, and Resume executes the saved plan as-is. This required fixing a real bug-in-waiting: `RunAsync` always re-planned from scratch on every call, which would have silently discarded any human edit the moment execution started — both executors now reuse a stored plan when resuming a workflow that has never actually run (no `RunStarted` event yet), while a resume from a post-run acceptance pause still re-plans exactly as before. `LlmWorkflowPlanner` (real LLM decomposition, previously built but never registered) is now the default `IWorkflowPlanner` everywhere, not just this new flow — it falls back to the old single-step `SimpleWorkflowPlanner` on any parse failure, confirmed live against `gemma-4-31b-it:free`, which reliably failed to produce valid JSON and fell back cleanly. `WorkflowPlanJson` centralizes the `plan_json` shape that used to be hand-rolled three different ways.
>
> Item 3's team picker / run-mode selector and item 5 (positioning callout) remain unbuilt; item 6 (Claude Agent SDK dual-path) remains unplanned.

### Why

The term "missions" is accurate for the engine internals — a bounded goal delegated to an AI team with a planner, executor, and journal — but it is opaque to users. Almost everyone arriving at Sovrant calls this concept a "workflow." Renaming closes the vocabulary gap without changing what the engine does.

More importantly, the rename is the right moment to resolve a positioning question the codebase sidesteps today: **what kind of workflows does Sovrant own, and what does it deliberately leave to external tools?**

The answer is clear from what's already shipped:
- **Sovrant owns**: AI-orchestrated, goal-driven workflows where the "steps" are LLM agents making decisions — not predetermined trigger→action chains. The planner decomposes the goal; the executor routes it; the agents adapt. This is the lane n8n and Zapier cannot fill.
- **n8n, Zapier, Make, Composio own**: trigger-based automation, scheduled jobs, branching deterministic pipelines, and hundreds of SaaS connectors. These are already available in Sovrant via the Integrations Gallery as MCP connections — Sovrant acts as the AI layer on top of them, not a replacement for them.

Without this distinction surfaced in the UI, users either expect Sovrant to be a Zapier clone (and are disappointed) or miss entirely that they can run complex AI-driven goals with a single prompt.

The UX also needs work independent of naming. Today "missions" is discoverable only through the Orchestration Studio → Run button and the Command Center grid. There is no dedicated Workflows page where a user can launch, monitor, and review their AI-driven workflows without knowing what an "orchestration" or "mission" is first.

### What ships

#### 1 — Surface label rename (Web + Desktop) — ✅ Done, full-stack (not presentation-layer as originally scoped)

~~Replace every user-visible "Mission" / "Missions" label with "Workflow" / "Workflows" across both surfaces. The underlying DB table (`missions`), API path (`/v1/missions`), and C# types (`IMissionStore`, `LlmMissionPlanner`, etc.) are **not renamed** — this is a presentation-layer change only.~~ Shipped instead as a full-stack rename — see the 2026-09-03 update above. `IMissionStore`/`LlmMissionPlanner`/etc. are now `IWorkflowStore`/`LlmWorkflowPlanner`/etc.

| Where | Old label | New label |
|---|---|---|
| Nav / rail | Missions | Workflows |
| Orchestration Studio | Run Mission | Run Workflow |
| Command Center | Missions column | Workflows column |
| User Dashboard | missions stat | workflows stat |
| Page titles | Missions | Workflows |
| Privacy toggle | Make mission private | Make workflow private |
| Completion messages | "Mission complete" | "Workflow complete" |

~~**API compatibility:** Add `/v1/workflows` as an alias that proxies to `/v1/missions` on all CRUD and status endpoints. The `/v1/missions` path is retained and marked `@deprecated` in comments (not removed — no external consumers confirmed yet, but a grace period is the right call).~~ Shipped as a clean cutover instead — `/v1/missions*` was replaced by `/v1/workflows*` with no alias/deprecation window, per the same 2026-09-03 decision.

#### 2 — Dedicated Workflows page

Replace or supplement the current Orchestration Studio with a standalone `/workflows` page (Web) and `WorkflowsView` (Desktop) that is the primary entry point for AI-driven workflows. The Orchestration Studio can remain for team composition; the Workflows page is for goal-level users who don't care about the agent structure underneath.

**Page layout:**
- **Header**: "Workflows" + "New Workflow" button (prominent)
- **Active workflows**: card row — name, goal snippet, team name, run-mode badge (Autonomous / Supervised / Step-through), live status indicator (dot + "Running step 3 of ~5"), elapsed time
- **Recent workflows**: collapsible list of completed/failed — name, team, finish time, outcome badge (✅ Complete / ❌ Failed), link to detail
- **Empty state**: "No workflows yet. A workflow gives an AI team a goal and lets it figure out the steps." + "New Workflow" CTA

**What it is not**: a node editor, a visual flow diagram, a cron scheduler.

#### 3 — New Workflow launch form

A simple form replacing (or complementing) the current Orchestration Studio run path:

```
Goal:         [textarea — describe what you want accomplished]
Team:         [dropdown of configured teams, or "Let Sovrant pick"]
Run mode:     [Autonomous | Supervised | Step-through]
Name:         [optional, auto-generated from goal if blank]
[Run Workflow]
```

The "Let Sovrant pick" team option uses `AgentOrchestrator` in decomposition mode — the engine selects agents based on the goal. This is the one-click path for users who don't want to configure a team first.

#### 4 — Workflow detail view

Each workflow gets a detail page/view showing:
- **Goal** — the original prompt
- **Team** — agents involved, with roles
- **Journal** — chronological list of events (agent step started, tool called, step complete, replanning triggered) — collapsible by default, expandable for debugging
- **Artifacts** — files produced, with open/download links
- **Output summary** — the final LLM-produced summary of what was accomplished
- **Status timeline** — duration per step if available

This replaces the current "click-through from Command Center" flow, which lands on a sparse detail page.

#### 5 — Positioning callout in the UI

A short inline note on the Workflows page (dismissible, not a modal) that surfaces the positioning:

> **Workflows vs automation tools.** Sovrant workflows are AI-driven — you describe a goal and the AI team plans and executes the steps. For trigger-based automation, scheduled jobs, and SaaS connectors, connect n8n, Zapier, or Make from the [Integrations](link) page and use them as tools inside a workflow.

This single sentence prevents the most common expectation mismatch.

#### 6 — Dual-path execution: Claude Agent SDK dynamic workflows when available

Unlike items 1–5, this is an engine-level addition, not a presentation change. When the workflow's active model is a qualifying Claude tier (exact gate TBD at design time — candidates are the Opus/Sonnet 5 family resolved via `ModelTierResolver`, not simply "any Anthropic key configured"), workflow execution can route through the Claude Agent SDK's dynamic subagent/workflow orchestration instead of Sovrant's own planner/executor. When no qualifying Claude model is configured — no key, or a non-qualifying provider/model — workflows fall back to Sovrant's existing provider-agnostic workflow engine (`LlmWorkflowPlanner` / `ParallelWorkflowExecutor`), which remains the base version and continues to work with any OpenAI-compatible provider.

Open design questions to resolve before implementation, not before this roadmap entry:
- Exact model/tier gate — which specific Claude models qualify, and where that check lives (`ModelTierResolver` vs a new capability flag)
- Whether the two backends emit a compatible event journal, or the Workflows UI needs to tolerate two event vocabularies under one `/v1/workflows` contract
- Whether a settings override lets a user force one path or the other rather than always auto-selecting by provider capability
- Whether this ships inside Phase 129 or splits into its own phase, since it changes the "no DB/engine changes" framing that otherwise applies to items 1–5

### What we explicitly do not build

| Not building | Why | Alternative |
|---|---|---|
| Visual node/flow editor | That is n8n's lane | Connect n8n via MCP Integrations |
| Cron / scheduled triggers | That is n8n/Zapier's lane | n8n workflows can call Sovrant's API |
| Webhook-triggered workflows | Same | n8n trigger → Sovrant REST call |
| 500-connector library | Already covered | Composio / n8n in the Integrations Gallery |
| Deterministic branching pipelines | LLM planner handles branching better | No alternative needed |

The constraint is intentional and permanent. Sovrant's value is the AI layer. Adding a visual editor or a scheduler would compete with tools that have years of head start and would dilute what makes Sovrant different.

### Relationship to other phases

- **Phase 51** ✅ built the engine (`IWorkflowStore`, `LlmWorkflowPlanner`, `ParallelWorkflowExecutor` — renamed 2026-09-03, formerly `IMissionStore`/`LlmMissionPlanner`/`ParallelMissionExecutor`) — remains the base-version execution path (item 6) and is otherwise not touched by items 2–6
- **Phase 119** (planned) adds per-workflow run-modes and integration-sourced Claws — Phase 129 uses those run-modes in the new launch form; Phase 119 should ship first or in parallel
- **Phase 94** ✅ (Orchestration Studio) remains as the team-composition surface; Phase 129 adds a goal-first surface on top
- **Claude Agent SDK dependency (item 6, new)** — requires an Anthropic/Claude provider integration capable of driving the Agent SDK's dynamic subagent orchestration; needs its own design pass on the model/tier gate before implementation

### Acceptance criteria

- [x] Every user-visible "Mission" / "Missions" label replaced with "Workflow" / "Workflows" on Web and Desktop — ~~no DB or runtime type names changed~~ shipped as a full-stack rename instead (2026-09-03)
- [x] ~~`/v1/workflows` alias proxies to `/v1/missions`~~ `/v1/missions*` replaced by `/v1/workflows*` (clean cutover, no alias) — `sdk/js` updated in the same change
- [x] Dedicated Workflows page reachable from nav; shows active + recent workflows — shipped as a list + detail pane (2026-09-04), not the card-row layout originally spec'd
- [x] Goal textarea with a plan-review path — "Generate Plan first" asks the LLM to decompose the goal, lands in `AwaitingHuman` for review, steps are editable, Save persists edits, Resume runs the saved plan without re-planning (2026-09-05); team picker, run-mode selector, and optional name field not built
- [ ] "Let Sovrant pick" path invokes `AgentOrchestrator` in decomposition mode and runs the workflow without requiring a pre-built team
- [x] Workflow detail view shows goal and journal (collapsible), now with real per-step output text and an artifact count badge (2026-09-09) — the journal previously only showed lifecycle labels ("Run started", "Completed"), never what the agent actually produced, which meant a workflow could show Completed with every step having failed to do anything meaningful and nothing would show that
- [ ] Positioning callout visible on Workflows page; dismissible per user; links to Integrations
- [x] All existing mission/orchestration tests pass unchanged — renamed in place, 1908+ tests passing across the affected projects
- [x] Web + Desktop parity on all new UI surfaces shipped so far (Workflows page, event journal humanization, dashboard labels)
- [x] Background execution — `WorkflowSchedulerService` polls `Planning`/`Running` workflows and advances them without a human or agent explicitly asking (2026-09-04, not part of the original item list but the actual "long-running" capability requested)
- [x] Chat-session visibility — a workflow linked to a session posts a status message there on terminal/`AwaitingHuman` transitions (2026-09-05, `WorkflowSessionNotifier`)

### Item 7 (new, 2026-09-09) — Turn an existing chat into a workflow

**Status:** Partially shipped (2026-09-09) — the display/linking half is done; the "originate a workflow from an in-progress chat" half is still planned, not designed in detail

Today the only way to get a workflow is the dedicated Workflows page — a chat conversation has no path into the workflow layer, even though `WorkflowSessionNotifier` (item 3 above) already proves the reverse direction works (a workflow can speak back into a linked chat session). Competitors that offer this pattern (escalate an in-progress chat into a longer-running background task) give users a lower-friction on-ramp than "go describe your goal again on a separate page."

**Shipped (2026-09-09):**
- Plan and Event Journal are now separate tabs on the Workflows detail page (Web + Desktop), not stacked in one scrolling pane.
- Every workflow now gets a real chat session by default (its own id, when the caller doesn't supply one) — `SqliteWorkflowStore.CreateAsync` makes explicit what was already an implicit runtime fallback (`EngineRunContext.SessionId` already resolved to `mission.SessionId ?? mission.Id`, so step turns were always being persisted under that id; nothing could previously discover or link to it since the row's `SessionId` column stayed null).
- The Journal tab dropped the bespoke chat-bubble step-output rendering added earlier the same day and is now a plain lifecycle event list plus an "Open chat session →" link straight to the workflow's real conversation (`/?session={id}`, same convention `CommandCenterAggregator`/`UserDashboardAggregator` already use) — reusing the real Chat page instead of reproducing a second chat UI, per the "top-level details on the Workflows tab, real interaction on the chat session" split. `WorkflowSessionNotifier` benefits for free: since it already no-oped on a null `SessionId`, it now actually posts terminal-state messages for every workflow instead of only ones explicitly linked to a chat.

**Shipped (2026-09-10):** Live testing found the chat link still opened empty for a workflow that hadn't executed a step yet — planning uses a separate shared planner session (`LlmWorkflowPlanner.PlannerSessionId`), and nothing else writes to a workflow's own session until the first step runs, which can be minutes-to-never away for a `Planning`/`AwaitingHuman` workflow. `WorkflowSessionNotifier.NotifyCreatedAsync` now seeds the linked session with the goal as the opening user message the moment the workflow is created (checked live in a browser: a fresh workflow's chat link immediately shows the goal instead of a blank page), wired into all six creation entry points (Web, Desktop, CLI, HTTP API, `WorkflowTool`, `WorkflowPlanningService.GenerateAsync`). Guarded against double-posting into a live conversation: the Workflow tool lets a model pass its own current chat session id when spawning a workflow mid-conversation, so seeding only fires when `ISessionStore.LoadAsync` finds the session genuinely empty.

**Still planned — originating a workflow from chat, not yet designed in detail:**
- A "Turn into workflow" action in Chat (Web + Desktop), scoped to the current session — creates a `Workflow` reusing that session's own id (now the default anyway) and a goal derived from the conversation so far (likely the last user message, or an LLM-summarized goal if the thread is long).
- What "the user can keep typing" means while the linked workflow is actively running in the background — does a new message get treated as a note visible when the workflow next checks in, does it interrupt/redirect the workflow, or does it just start an ordinary chat turn in parallel? Needs a real answer before implementation, not an assumption. The longer-term idea (not yet built) is a real chat input on the Journal tab too, blockable/disabled while the linked workflow is actively running, rather than the tab being read-only.
- Whether the workflow's status needs to surface at Running/Planning transitions too, not just terminal/`AwaitingHuman` (current `WorkflowSessionNotifier` behavior) — open question, no evidence yet either way.
- Whether "turn into workflow" is available mid-conversation at any point, or only from a fresh/near-empty session.
- Relationship to item 3's still-unbuilt launch form (team picker, run-mode) — does chat-originated creation skip those, or need its own simplified version.

### Item 8 (new, 2026-09-09) — The acceptance gate can't tell confusion from success

**Status:** Planned, not designed in detail

Live-caught via item 4's output-surfacing work the same day: a workflow finished as **Completed** where all four steps were the model saying some version of "I don't have enough context to execute this step." `AllStepsSucceededGate` only checks `StepOutcome.Status` (Succeeded/Failed/Contradicted) — a plain text response with no tool error is always `Succeeded`, so nothing distinguishes real work from the model asking a question into the void. Two compounding causes:

1. **The step prompt never tells the model it's inside an autonomous workflow.** There's no human reading the response in real time, so a clarifying question is a dead end — the model has no signal that it should either push forward with its best judgment given the ambiguity, or flag the gap through a channel the system can actually act on.
2. **There's no such channel below the whole-run level.** `AwaitingHuman` today is only reachable after a full run completes and the acceptance gate evaluates the aggregate result (`IAcceptanceGate.EvaluateAsync`) — a single step has no way to request human input mid-run.

**What might ship** (needs its own design pass):
- Prompt changes so the step runner tells the model it's executing autonomously inside a workflow, with guidance on what to do when genuinely blocked (best-effort judgment call vs. flagging for review) instead of leaving that undefined.
- A real signal path for "this step needs human input" — either a step-level analog of `RequiresHuman` that pauses the run immediately rather than waiting for the whole plan to finish, or (cheaper first pass) an acceptance-gate check that inspects step summaries for uncertainty/clarification-seeking language before trusting `StepStatus` alone.

---

## Phase 130 — OpenRouter Account Registration & In-App Key Issuance

**Status:** Planned

### Why

Today, adding OpenRouter as a provider means: open a browser, create or log into an OpenRouter account, navigate to Keys, generate one, copy it, switch back to Sovrant, and paste it into the provider form. That's a five-step context switch for what should be the single fastest path to a working model — OpenRouter is the default onramp for free-tier models (`SOVRANT_FREE_MODELS_ONLY`, `:free` model routing) and is already Sovrant's most-referenced provider outside the default OpenAI.

OpenRouter publishes exactly the flow that removes this friction: [OAuth PKCE](https://openrouter.ai/docs/use-cases/oauth-pkce). Unlike a normal OAuth login, the token exchange returns a real, permanent OpenRouter API key — not a session token — meaning the end result is identical to what a user would have pasted in by hand, just without the hand.

### What ships

#### 1 — PKCE flow against OpenRouter's own auth endpoint

Reuse the PKCE primitives already built for Phase 101 (MCP OAuth 2.1 + PKCE): code-verifier generation, S256 code-challenge derivation, and the loopback callback listener (`McpOAuthCallbackListener` pattern) — but point them at OpenRouter's dedicated flow rather than a generic MCP server's `/authorize` endpoint:

1. Sovrant generates `code_verifier` + `code_challenge` (S256) and opens `https://openrouter.ai/auth?callback_url={redirect}&code_challenge={challenge}&code_challenge_method=S256` in the user's browser.
2. The user registers a new OpenRouter account or logs into an existing one, then approves the connection — entirely on OpenRouter's own site, so Sovrant never sees a password.
3. OpenRouter redirects back to Sovrant's callback with a `code`.
4. Sovrant exchanges `code` + `code_verifier` via `POST https://openrouter.ai/api/v1/auth/keys` and receives a live OpenRouter API key.
5. The key is written directly to the encrypted keystore (same AES-256-GCM store used for manually entered keys) and a `provider_profiles` row is created/activated for OpenRouter — indistinguishable afterward from a hand-entered key.

A new `OpenRouterAuthService` in `Sovrant.Runtime` owns this exchange; it is a sibling to `McpOAuthService`, not a fork of it — the PKCE helper (verifier/challenge generation) is extracted into a shared internal utility both services call, rather than duplicated.

#### 2 — Callback handling per surface

- **Desktop:** ephemeral loopback HTTP listener on `127.0.0.1:{port}/openrouter-callback`, matching the pattern `McpOAuthCallbackListener` already uses for MCP server auth — no new listener architecture.
- **Web:** ASP.NET Core route (`/auth/openrouter/callback`) using an absolute redirect URI, matching Phase 101's web OIDC-style callback handling.

#### 3 — UI entry point (Web + Desktop, Providers settings)

- Existing "Add Provider" flow gains a second path alongside "Enter API key manually": a **"Get an OpenRouter key"** button, shown only for the OpenRouter provider entry.
- Clicking it opens the system browser to the OpenRouter auth page and shows a waiting state ("Waiting for OpenRouter authorization…") with a cancel option.
- On success, the provider profile is created and activated automatically — same end state as the manual-entry path, so downstream code (model picker, `SmartRouter`, cost tracking) needs no changes.
- On denial/timeout/error, a plain-language error is shown and the manual-entry form remains available as a fallback.

#### 4 — Multi-user / workspace scoping

Same scoping rules as any other provider profile (Phase 95/Phase 8): the issued key is stored per-user or per-workspace depending on where the flow was launched from (personal Settings vs. a workspace's admin Providers page), reusing the existing `provider_profiles` ownership model — no new scoping concept.

### Non-goals

- Managing OpenRouter account settings (billing, usage limits) from within Sovrant — out of scope; Sovrant only obtains a key.
- Building a generic "OAuth key issuance" framework for other providers — this phase is scoped to OpenRouter's specific PKCE-for-a-key flow. If another provider ships an equivalent flow later, it gets its own phase informed by this one.
- Revoking or rotating the key from Sovrant — the key is managed like any other stored credential (delete + re-run the flow to rotate), consistent with how manually entered keys are already handled.

### Relationship to other phases

- **Phase 101** ✅ (OAuth 2.1 + PKCE for MCP) supplies the PKCE primitives and loopback-listener pattern this phase reuses — Phase 130 does not reimplement PKCE from scratch.
- **Phase 95** ✅ (Integrations Gallery) established the encrypted-keystore-backed credential pattern this phase writes into.
- **Phase 8** ✅ (multi-tenant per-request credentials) and the workspace-scoped provider profile model (README §Multi-User & Workspaces) define where the issued key is scoped.

### Acceptance criteria

- [ ] "Get an OpenRouter key" button visible on the OpenRouter provider entry in Settings (Web + Desktop)
- [ ] Full PKCE round-trip verified against OpenRouter's real `/auth` and `/api/v1/auth/keys` endpoints (registration path and existing-account login path both tested manually)
- [ ] Issued key lands in the encrypted keystore and appears as an active provider profile with no additional user action
- [ ] Desktop loopback listener and Web callback route both tear down cleanly on success, cancel, and timeout
- [ ] Manual key-entry path remains fully functional and is offered as a fallback on any error
- [ ] Web + Desktop parity
- [ ] No changes required in `SmartRouter`, model discovery, or cost tracking — the issued key behaves identically to a manually entered one

---

## Phase 131 — Skill Import from Git Repository / URL

**Status:** Planned

### Why

Skills currently reach Sovrant one of two ways: the 32 built-in rows seeded by V035, or hand-authored through the in-place Skills editor. Teams that already maintain skill `.md` files elsewhere — a shared git repo, a public gist, a teammate's fork — have no way to bring that content in except copy-pasting file contents by hand, one skill at a time. The content is already in the right shape (YAML frontmatter + markdown body matching Sovrant's own skill schema); Sovrant just needs a path to ingest it instead of forcing a human to retype it.

### What ships

#### 1 — Import source: git repo URL or raw file URL

- Admin enters a git repo URL (e.g. `https://github.com/org/skills-library`) with an optional subdirectory/branch/ref, or a single raw file URL (raw.githubusercontent.com, gist raw link, etc.) on the Skills page.
- For a repo URL, Sovrant lists candidate `.md` files via the provider's contents API (e.g. GitHub `/repos/{owner}/{repo}/contents/{path}`) rather than a full local clone — no working copy persisted on disk.
- For a raw URL, the file is fetched directly through the existing SSRF-protected `WebFetchTool` HTTP path rather than a second client.
- Public repos need no credentials; private repos take an optional access token, stored in the encrypted keystore and scoped to the import action only (not a general-purpose git credential store).

#### 2 — Validation and preview

- Each candidate file is parsed against the skill schema (`name`, `description`, `trigger`, `tools`, optional `agents` in frontmatter + body).
- Files that fail to parse — missing required frontmatter fields, malformed YAML, non-skill markdown — are excluded from the batch with a per-file reason shown in the preview, never silently dropped.
- The preview lists every valid skill found (name, description, trigger) with checkboxes so the admin can import a subset, not all-or-nothing. A slug collision with an existing skill (built-in or user tier) is flagged inline with an explicit overwrite / skip / rename choice per item.

#### 3 — Import execution

- Confirmed items are written as `User`-tier `knowledge_pages` rows (`kind='skills'`), following the same copy-on-write semantics as manual editing — import never mutates a `BuiltIn` base row, even on a slug collision with one.
- The source URL (and resolved commit/ref where available) is recorded against the imported row so a later re-import can diff against origin.
- Import is server-side and audited: a `skill_imported` governance audit event records who imported what from where, matching the audit pattern used for MCP trust gate decisions (Phase 103).

#### 4 — Re-import / update path

- Rows with a recorded source show an "Imported from {source}" badge on the Skills page; a "Check for updates" action re-fetches the source and re-runs the preview/confirm flow against the stored body rather than silently overwriting it.

### Non-goals

- Two-way sync — Sovrant never pushes local skill edits back to the source repo; ingestion is one-directional only.
- Importing agents, document templates, or other `knowledge_pages` kinds — scoped to skills for this phase; if it proves out, the same fetch/preview/import pipeline can be reused for other kinds as a follow-up phase.
- A marketplace/catalog UI for browsing community skill repos — this is "bring your own URL," not a curated directory.
- Scheduled automatic re-import — update checks are user-triggered only, no background poller.

### Relationship to other phases

- **Phase 112** ✅ (knowledge_pages DB migration) is the storage model this writes into — skills are already DB-only with a copy-on-write overlay, so import populates an overlay row rather than introducing a new storage mechanism.
- **Phase 103** ✅ (MCP trust gates) established the audit-log pattern this phase's `skill_imported` event follows.
- System-wide/global-tier skill mutation is admin-gated the same way manual editing of built-in/global skills already is — import does not bypass that gate.
- Reuses the existing `WebFetchTool` SSRF-protected fetch path for raw-URL retrieval instead of a second HTTP client.

### Acceptance criteria

- [ ] Admin can enter a git repo URL (with optional subpath/ref) or a raw file URL on the Skills page and see a validated preview of importable skills
- [ ] Malformed/non-skill files are excluded from the batch with a visible per-file reason, not silently dropped
- [ ] Slug collisions are flagged with an explicit overwrite/skip/rename choice before import executes
- [ ] Import never mutates a `BuiltIn` base row — always writes a `User`-tier overlay, even on slug collision with a built-in
- [ ] Private repo import supports an optional token, stored in the encrypted keystore, scoped to the import flow
- [ ] `skill_imported` governance audit event recorded per imported skill
- [ ] Imported skills show a source badge and support a manual "check for updates" re-import flow
- [ ] Web + Desktop parity

---

## Phase 132 — Durable Streams for Agent-to-Agent Communication

**Status:** Planned

### Why

Phase 57's `coordination_events` mailbox (V013) is a flat table: one row per message, one `source_group_id`, one `target_group_id`, a `status` that moves `pending → delivered → acknowledged`. That's enough for "PM agent A tells PM agent B something happened once," but it breaks down under the failure modes long-running orchestration actually hits:

- If the target PM agent's process is mid-restart (isolated backend, Phase 18) or the agent simply hasn't taken a turn yet, there is no cursor — delivery is "is there a pending row for me," not "give me everything since the last one I processed." A crash between reading a row and marking it `delivered` can silently drop it.
- Only one target group can consume a given event. A workflow with three dependent downstream teams watching the same upstream group's progress needs three duplicate `coordination_events` rows today, not one channel with three subscribers.
- Delivery is polling-only ("child agents poll on turn start" per `docs/agent-systems.md`), so a PM agent that's mid-turn when an urgent blocker arrives doesn't see it until its next turn starts — there's no live-push option for in-process consumers that could otherwise learn about it immediately over the SignalR hub already used for chat streaming.
- Nothing distinguishes "message failed to process N times and needs human eyes" from "message is still waiting" — a poison message just sits at `pending` forever.

Workflows (Phase 51, formerly missions) and federated claw-to-claw coordination (Phase 50) both compound this: they're long-lived, span process restarts, and — for claws — cross an actual network link where drops are routine. The fix is the same primitive event-sourcing systems use for this exact problem: an append-only, sequence-numbered stream per channel with a durable per-consumer offset, instead of a single mutable status flag per message.

### What ships

#### 1 — Stream and offset model (extends V013, does not replace it)

- `coordination_events` gains a monotonic `sequence` column, scoped per channel (`source_group_id` + `target_group_id`, or a new `channel_id` for multi-subscriber channels — see below). Existing `status`/`delivered_at`/`acknowledged_at` columns are left in place for the current single-consumer call sites; new consumers use the offset model instead.
- A new `coordination_stream_offsets` table (`channel_id`, `consumer_id`, `last_sequence`, `updated_at`) records how far each consumer has read. Resuming after a crash or restart means reading `last_sequence` and replaying forward — no message is skipped or reprocessed twice.
- Additive migration only, per the existing DB backwards-compatibility rule: new columns are nullable/defaulted, new table is new, no existing row shape changes. `PMCoordinator`'s current single-target read path keeps working unmodified against the old columns.

#### 2 — Multi-subscriber fan-out

- A channel (identified by `channel_id`, defaulting to `{source_group_id}:{target_group_id}` for backward compatibility, or explicitly named for one-to-many cases) can have more than one registered consumer. Each consumer tracks its own offset independently in `coordination_stream_offsets`, so three downstream groups watching one upstream group's stream each replay at their own pace without stepping on each other.
- `group_pm_assignments` gains an optional `subscribed_channels` list so a PM agent can declare interest in channels beyond its own group's direct mailbox.

#### 3 — Live push alongside polling

- For in-process (shared backend, `AGENT_MODE=shared`) consumers, a new server-side notifier publishes newly appended stream events over the existing SignalR hub (`/hubs/chat`) as a coordination event, so a PM agent's runtime can react between turns rather than only at turn start — the poll-on-turn-start path from Phase 57 remains the fallback for isolated-backend (process-per-agent) and CLI consumers that aren't connected to the hub.
- This is additive: nothing that currently polls breaks: push is a faster notification that "there's something new," the actual read still goes through the same offset-tracked stream.

#### 4 — Bounded retry and dead-lettering

- A consumer that fails to process a delivered event (exception during `PMCoordinator` routing, or the receiving PM agent's turn erroring out) can nack it; the event is redelivered up to a configurable retry cap (`coordination.max_retries`, default matching Swarm's existing `swarm.max_retries` pattern) before being marked `dead_letter` instead of retried indefinitely.
- Dead-lettered events surface in the `CoordinationStatusTool` output and in a Governance page section, so a stuck coordination path is visible instead of silently starving a downstream group forever.

#### 5 — Retention

- Configurable retention window (`coordination.stream_retention_days`, default matching existing session/artifact retention patterns) after which fully-acknowledged-by-all-subscribers events are eligible for cleanup, so long-running installations don't grow `coordination_events` unbounded. Unacknowledged or dead-lettered events are never pruned automatically.

### Non-goals

- Replacing the PM-mediated model with direct agent-to-agent messaging — Phase 57's "no direct chat, mediated by PM agents" stance is unchanged; this phase makes the transport underneath that mediation durable and resumable, it doesn't add new participants.
- A general-purpose message bus for non-coordination use cases (e.g. a pub/sub feature for application data) — scoped strictly to `coordination_events` and the agent coordination use case.
- Exactly-once delivery guarantees — this ships at-least-once (retry + dead-letter), matching what the retry/idempotency patterns elsewhere in the codebase (provider retry, swarm task retry) already assume consumers can handle.
- Priority ordering or negotiation between channels — sequence order within a channel is preserved; cross-channel ordering is explicitly out of scope, same as Phase 57's existing non-goal on PM priority negotiation.

### Relationship to other phases

- **Phase 57** (Inter-Agent Communication) — this phase extends `coordination_events`/`GroupMailbox`/`PMCoordinator` rather than replacing them; the mediation model and `CoordinationStatusTool` are unchanged, only the delivery guarantees underneath.
- **Phase 51** (workflow engine, formerly the mission engine) — workflows are durable and span process restarts by design (`runtime_traces`); a workflow step that depends on cross-group coordination needs the same durability from the coordination layer, which today it doesn't have.
- **Phase 50** (OpenClaw federation) — claw-to-claw coordination crosses a real network link (routed bus); resumable offsets matter most here since network drops are the common case, not the exception.
- **Phase 61** (Remote server mode / SignalR) — the live-push option reuses the existing `ChatHub` infrastructure rather than introducing a second real-time transport.

### Acceptance criteria

- [ ] A consumer that crashes mid-stream and restarts resumes from its last acknowledged `sequence` with no gaps and no duplicate processing
- [ ] A single channel supports at least two independent subscribers, each with its own offset, without one subscriber's read affecting the other's
- [ ] In-process (shared backend) consumers receive a live push notification for new events; isolated-backend and CLI consumers continue to work via polling with no behavior change
- [ ] An event that fails processing is retried up to the configured cap, then marked `dead_letter` and surfaced in `CoordinationStatusTool` and the Governance page
- [ ] Existing Phase 57 single-target call sites (`PMCoordinator`'s current routing) continue to work unmodified against the pre-existing `status`/`delivered_at`/`acknowledged_at` columns
- [ ] Retention cleanup only removes events acknowledged by all subscribers of a channel; dead-lettered and unacknowledged events are never auto-pruned
- [ ] Migration is additive — verified against an existing DB with pre-Phase-132 `coordination_events` rows

---

## Phase 134 — Postgres / Supabase

**Status:** Planned — next (2.1.0). Re-scoped 2026-10-06 as **the single roadmap item for every Postgres and Supabase issue**; Phase 127 (Supabase RLS) is folded in as Part C. SQLite remains the primary, fully verified backend; this phase brings the optional Postgres/Supabase backend (Phase 40C) up to the same standard. **Rule:** any new Postgres or Supabase problem is added to the issue list below, not to a new phase.

### Why

The Postgres/Supabase backend replaces a subset of stores (sessions, credentials, knowledge, MCP trust rules, attributions, and, since Phase 133, conversation folders) while everything else stays on SQLite. Nobody runs it end to end, and every Postgres code path is verified only by compiling. It has drifted:

- `PostgresSessionStore.SearchAsync` selected three columns while its shared row reader read a fourth, so search failed on Postgres (found and fixed during Phase 133, never caught by a test).
- `PostgresSchema.sql` lagged the SQLite schema (43 vs 47) until it was brought to 48 for 2.0.
- Phase 133's `PostgresSessionFolderStore` builds but has never run against a live database.
- On 2026-10-06, checking the privacy copy found three more privacy bugs (below), two of them already shipped in 2.0.0.

### Known issues (found so far)

**Fixed on `development` (2026-10-06, ships in 2.1.0):**
- [x] **New conversations were public on Postgres:** `PostgresSessionStore.AppendAsync` didn't set `is_private`, so the column default (0) applied. It now inserts `is_private = 1`, matching SQLite.
- [x] **The SQLite → Postgres migrator dropped privacy:** every migrated conversation became public. It now copies `is_private`.
- [x] **Postgres conversation lists never read `is_private` or `workspace_id`** (was open issue 1): admins saw private titles in Command Center, and shared conversations never reached teammates' Activity. The list now selects the same columns as SQLite and reads them by name. The same check found that `GetIsPrivateAsync` threw (INTEGER cast to `bool`) and `UpdatePrivacyAsync` failed (boolean into an INTEGER column); both fixed. `PostgresPrivacyTests` (Integration tests, runs when `SOVRANT_TEST_PG` is set) covers it.

**Open, in priority order:**
1. **Conversations already public on Postgres:** anything created there before `198135b` is stored public. Owners can set them back to Private; decide whether 2.1.0 needs a one-off "make all private" admin action or release note.
2. **The migrator is incomplete:** it copies only `sessions` (8 columns: no `workspace_id`, `folder_id` or `agent_name`; labels aren't stored, they're derived when listing), `session_entries` and `credentials`. Knowledge pages, MCP trust rules, knowledge attributions and conversation folders all live on Postgres under this backend but aren't migrated, so switching an existing install to Postgres loses them.
3. **Too few Postgres tests, and none has run yet:** one exists (`PostgresPrivacyTests`, opt-in via `SOVRANT_TEST_PG`) but has **never been run against a real database**, so the privacy fix above is verified by compiling only. First step: start Docker, run a throwaway container (`docker run -d --name sovrant-pg-test -p 55432:5432 -e POSTGRES_PASSWORD=sovrant -e POSTGRES_DB=sovrant_test postgres:16`), set `SOVRANT_TEST_PG=Host=localhost;Port=55432;Username=postgres;Password=sovrant;Database=sovrant_test`, and run the Integration tests: once on the pre-fix code to confirm the test catches the bugs, once on the fix. The rest of Part A follows.
4. **Split backend:** users, workspaces, workflows, agent runs, memory and the rest stay on SQLite under the Postgres backend. So a "Postgres" install still needs a local SQLite file and can't run as several instances. Document it plainly now; decide in Part B what moves.
5. **Supabase RLS isn't enabled:** see Part C (was Phase 127).

### What ships

**Part A: Audit and tests**
1. **A real Postgres test target.** A Testcontainers (or `SOVRANT_TEST_PG` connection-string) fixture so the store tests run against Postgres in CI and locally, skipped cleanly when no Postgres is available.
2. **Store-by-store parity tests.** Run the existing SQLite store test suites (sessions, credentials, knowledge, trust rules, attributions, conversation folders) against the Postgres implementations, and fix every divergence (issue 1 first).
3. **Schema audit.** Walk V001–V048 against `db/postgres/PostgresSchema.sql` and `db/supabase/migrations/`: every table, column, index, constraint and default; idempotent re-run on an initialised database; correct `sovrant_schema_version`.
4. **SQLite → Postgres migrator:** copy every Postgres-backed table and every column (issue 3), then verify against a copy of a real database, including V043+ rows and Phase 133 folders.
5. **Supabase specifics:** connection-string handling and the `20261002000000_session_folders.sql` migration applied with the Supabase CLI.

**Part B: Split-backend audit**
6. List which stores live on Postgres vs SQLite under the Supabase backend, document it in the README / `docs/`, and check every cross-store query or join (e.g. Phase 133 labels read `workflows`/`agent_runs` from SQLite while sessions are on Postgres) for correctness.
7. Decide which remaining stores move to Postgres, and in what order, so a Postgres install can run without a local SQLite file and as more than one instance.

**Part C: Supabase Row Level Security (was Phase 127)**
8. Enable RLS on privacy-sensitive tables with `owner_user_id` policies; the service role keeps full access. Full design in the Phase 127 section.

### Acceptance criteria

- [x] Postgres conversation lists return `is_private`, `workspace_id` and every other stored field the SQLite list returns; privacy reads and writes work; covered by `PostgresPrivacyTests` (labels are derived, not stored)
- [ ] `PostgresPrivacyTests` run and passing against a real Postgres (not yet run; see open issue 3)
- [ ] Already-public Postgres conversations: decided and documented in the 2.1.0 CHANGELOG
- [ ] Postgres test fixture runs locally and in CI; skipped (not failed) when unavailable
- [ ] Every Postgres-backed store passes the same test suite as its SQLite twin
- [ ] Schema diff V001–V048 vs `PostgresSchema.sql` is empty (or every difference is documented and intentional)
- [ ] `PostgresSchema.sql` re-runs cleanly on an initialised database; `sovrant_schema_version` matches the SQLite head
- [ ] Migrator copies every Postgres-backed table and column; verified on a copy of a real database
- [ ] Conversation folders (Phase 133) verified on Postgres: nesting, depth limit, cycle refusal, sibling-name uniqueness, delete-moves-contents-up, ownership 404s
- [ ] Which stores are on Postgres vs SQLite is documented for admins
- [ ] Supabase RLS policies in place (Part C)

### Relationship to other phases

- **Phase 40C** built the backend.
- **Phase 127** (Supabase RLS) is now Part C of this phase.
- **Phase 133** left one acceptance criterion open ("same behavior on the SQLite and Postgres folder stores"), which this phase closes.
- **Phase 145 (Multi-user Web, GitHub #32)** — multi-instance hosting depends on Part B.

---

## Phase 143 — SDK & API Parity

**Status:** Part A built (2026-10-06) for the 2.0.0 release; Part B planned, unscheduled.

### Why

The 2.0.0 release review compared every server route with every JS SDK call. Features shipped in this release lived only inside the apps (workflow plan-then-run and Cancel; MCP connection status), so the HTTP API and SDK couldn't do what the apps can. The SDK has also never wrapped a number of older routes. With a major version for both the app and `@sovrant/sdk`, the API should match the apps.

### Part A — built for 2.0 (2026-10-06)
- **Workflows:**
  - `POST /v1/workflows/plan`: create + plan for review without running. Planning failures return 422, not 5xx, so retries can't create duplicates.
  - `PUT /v1/workflows/{id}/plan`: edit steps before the run; 409 once it has run.
  - `POST /v1/workflows/{id}/cancel`: 409 if already finished.
  - Web, Desktop and the API now cancel through one shared `WorkflowCancellation.CancelAsync`.
- **Create binding fix:** `POST /v1/workflows` now binds snake_case (`session_id`, `workspace_id`, `project_id`). The SDK's fields were silently ignored before (the default binding is camelCase).
- **MCP status:** `GET /v1/mcp/servers` adds `state`, `message`, `kind`, `retrying` and `next_retry_at` (Phase 139 over HTTP); `POST /v1/mcp/servers/{name}/retry` (admin).
- **SDK 2.0 additions:** `planWorkflow`, `saveWorkflowPlan`, `cancelWorkflow`, `setWorkflowPrivacy`, `setSessionPrivacy`, `setAgentRunPrivacy` and `retryMcpServer`.
- **SDK types:** `Workflow.status` gains `awaitingHuman` and `cancelled`, plus `plan_json`, `is_private` and `completed_at`; `McpServerEntry` gets the status fields.
- **Tests:** `WorkflowPlanRoutesTests` (6) and `McpServerStatusRoutesTests` (2).
- **Not verified here:** the SDK's TypeScript check and vitest suite. Node.js isn't installed on the dev machine and there is no CI, so the SDK change was reviewed by hand.

### Part B — planned (not scheduled)
1. **Wrap the SDK's older gaps:**
   - **Dashboard state:** `GET /v1/user-dashboard/state`, `GET /v1/command-center/state`.
   - **Users:** `GET /v1/users/{id}/audit|usage|sessions`.
   - **Sessions:** `GET /v1/sessions/active`.
   - **Swarm:** `POST /v1/swarm/manager`, `GET /v1/swarm/{id}/children`, `GET /v1/swarm/openclaw/routes`.
   - **MCP trust rules:** the 4 routes under `/v1/workspaces/{workspaceId}/mcp-trust-rules`.
   - **Artifacts:** delete, zip and single-file download.
2. **Safe SDK retries:** `fetchWithRetry` retries every method on 429/5xx, including non-idempotent POSTs such as `createWorkflow` and `runWorkflow`. Retry only idempotent methods (GET/PUT/DELETE/PATCH), or use an idempotency key on POSTs.
3. **Workflow left behind when planning fails:** `WorkflowPlanningService.GenerateAsync` creates the workflow before planning. If planning throws, the workflow stays in Planning and the background scheduler may pick it up and run it. That has been true in the apps since Phase 129. Mark it Failed, or delete it, when planning fails.
4. **SDK checks in CI:** add a CI workflow (none exists) that runs `tsc --noEmit` and `vitest` for `sdk/js`, alongside `dotnet test`, so SDK changes are compiled and tested automatically.
5. **Request-field consistency:** audit request records for missing `JsonPropertyName` attributes, the bug class behind the create-binding fix above. Decide whether privacy's `isPrivate` stays camelCase or moves to `is_private`, accepting both for a transition.

### Acceptance criteria
- [x] Part A routes, SDK methods and types; server tests; docs (`docs/server.md`, README)
- [ ] Part B items 1–5

---

## Phase 145 — Multi-user Web (teams of 10–1000)

**Status:** In progress (2026-10-06). GitHub #32 stays open until this ships.
- **Built — Part A, identity per browser (embedded mode):** V049 `web_sign_ins` + `IWebSignInService` (1 h idle, 12 h absolute, 30-day remember, env-settable); cookie scheme + `/auth/login`, `/auth/register`, `/auth/logout` (this browser / all), `/auth/ping`; Login is a real form post with "Keep me signed in" and Timed out / Revoked notices; `WebSessionService`, `IPrincipalAccessor` and `ActiveContextService` are per circuit; the static `Program.SovrantUserId` is gone (22 call sites now use the tab's user); chat turns run as their owner (pool keyed by owner, `AmbientPrincipal` per turn and per request). Verified live: two browsers signed in as different users at once, remember-me cookie, wrong password, CSRF rejected, sign out one / all, admin revoke → "An administrator signed you out".
- **Built — A4, approvals and permission mode per person:** `SessionConfig` carries `SessionId`/`OwnerUserId` (set by the pool); `BlazorConfirmationHandler` routes each request to the owner's tab showing that conversation, else another of their tabs, else denies — never another user (`WebApprovalRoutingTests`); `SessionAwarePermissionPolicy` judges each call by its conversation's mode, set per chat turn from the owner's saved mode (re-applied only when the preference changes, so EnterPlanMode/ExitPlanMode stick); Settings saves the mode as the user's preference instead of the global config.
- **Built — A5:** `sovrantSignIn` script pings `/auth/ping` on real activity (≤ once a minute) and polls `/auth/status` (passive: doesn't renew) every minute → Sign in with the reason; `MainLayout` also re-checks the sign-in server-side every minute (`CheckByIdAsync`) and `MarkSignedOut` stops the circuit acting as the user (Chat refuses to send); account menu from the rail footer (lifetime, browsers, Settings, Sign out, Sign out of all browsers — Settings added because the footer was its entry point); Admin → Users "signed in on N browsers" + per-browser table with Revoke + Sign out everywhere (Web: in the user card, since that page is a card list rather than the mock's split view; Desktop: a "Signed in on Web" list under the users). One `ListAllActiveAsync` query for the admin page.
- **Built — A6, multi-user tests:** new `Sovrant.Web.Tests` runs the real Web app in-process (`WebApplicationFactory`) on a throwaway database, one cookie jar per simulated browser: two users at once, sign out one browser vs all, admin revoke → "revoked", antiforgery required, Keep me signed in = persistent HttpOnly cookie, `/auth/status` doesn't renew but `/auth/ping` does, idle sign-in refused as "timedout". **Part A is complete.**
- **Built — Part B, steps 1–2 (2026-10-07):** the runtime takes the model from the conversation (`SessionContext`) instead of the global config — which also fixes Server's per-session model, which was saved but ignored; `SessionProviderRouter` sends a conversation with a `ProviderProfileId` to that shared profile's address and key (cached, rebuilt when the admin changes either), else to the default router; `ModelSelection.ResolveAsync` picks the member's saved profile+model if allowed on the workspace, else the workspace default, else the first allowed profile; Chat applies it per turn; the Web picker saves the pick as the member's preference and no longer rewrites the global config or the install's default key (remote mode unchanged until Part C); sign-in no longer applies preferences globally. **Found:** members only see their own profiles plus workspace-scoped ones (`ListUserAndWorkspaceAsync`), and per-workspace enablement only filters the member's own profiles — step 3 (the personal default set) has to add the admin's default-set profiles to personal workspaces explicitly.
- **Built — Part B, step 3 (2026-10-07):** `PersonalDefaultProfileIds` / `PersonalDefaultProfileId` (global settings); `ListUserAndWorkspaceAsync` now gives members the admin-configured profiles enabled for the workspace (or, for personal workspaces, the default set when one is saved — otherwise their own list, so upgrades don't change anything) plus workspace-scoped profiles; `ModelSelection` falls back to the default set's default in personal workspaces; Admin → Workspaces "All personal workspaces" on Web (card + panel) and Desktop (list entry, toggles, default-model dropdown); `EnvCredentialSeeder.EnsureSharedProfileAsync`: `LLM_API_KEY` → one shared `env-llm` profile owned by the first admin, made the default set only if none is chosen (runs at start-up and on the first admin's sign-in). **Part B is complete.**

### Why

Sovrant.Web is meant to host teams of 10–1000 people, either on its own ("monolithic" embedded mode) or as the front end to Sovrant.Server ("headless" remote mode). Today it holds **one signed-in user for the whole process**, so every browser acts as whoever signed in last and sees their data as if it were theirs. Verified in code (2026-10-06):

| Shared across all users today | Effect |
|---|---|
| `WebSessionService` (singleton) + static `Program.SovrantUserId` (26 call sites) | Everyone acts as the last user to sign in |
| One stored Web sign-in token, restored at startup | After a restart, any visitor is signed in as the last user with no password (**fixed as a 2.1.0 stopgap**) |
| `ActiveContextService` (singleton) | Shared workspace, project, model, MCP servers, current chat |
| `BlazorConfirmationHandler` (singleton) | A tool approval can appear, and be approved, in another user's browser |
| Permission mode (singleton policy) | One user's mode applies to everyone |
| `SovrantConfig` + `MutableAuthProvider` (singletons) | One model, provider and API key for the whole process |
| Remote mode: one `SOVRANT_API_TOKEN` | Every Web user is the same Server user |
| `ShellSessionState` (singleton) | Shared Bash working directory |
| File and shell tools run as the server's OS account with no path limits (Phase 124 not built) | On a shared server, any user's agent can read other users' files, or the database |

Sovrant.Server already authenticates every request (`HttpContextPrincipalAccessor`), but its `SovrantConfig` is also process-wide; it's audited here too. Desktop is single-user and is unaffected.

### Decisions (confirmed 2026-10-06)

| Question | Decision |
|---|---|
| Stopgap before this phase | Fix the automatic sign-in after a restart now (2.1.0), and say plainly in the README, CHANGELOG and PR/tag messages that Web is single-user until Phase 145. We're pre-release, so no other mitigation. |
| File and shell tools for members | **Short term (2.1.0):** off for non-admins on Web by default; an admin can turn them on. **Long term:** the path in Part D. |
| Sign-in lifetime | **Revised 2026-10-06:** signed out after **1 hour idle** (renewed by activity) and after **12 hours** regardless; optional **30-day "Keep me signed in"**. All env-settable: `SOVRANT_WEB_IDLE_MINUTES` (60), `SOVRANT_WEB_MAX_SESSION_HOURS` (12), `SOVRANT_WEB_REMEMBER_DAYS` (30; `0` hides the checkbox). The first draft said 8 hours sliding (too long for something that runs tools on a server), then 30 minutes; **1 hour until long-running work is reliable across a sign-out** (see Open questions). |
| SSO | Later, through Supabase Auth (Phase 40C). The cookie design leaves room for it. |
| Headless mode | Each user signs in to Server with their own account; `SOVRANT_API_TOKEN` becomes optional (service use only) |
| Models, providers and keys (2026-10-07) | **Admins configure them; members only use what's configured.** No personal providers, API keys or models. A member may pick **any model the admin has allowed on the workspace they're in**, and that pick applies to them only — today a pick in the top bar rewrites the global config, so one person switching changes everyone's model. |
| Models in personal workspaces (2026-10-07) | **A default model set for every personal workspace, plus per-workspace enablement for team workspaces** — LibreChat's "base config for everyone, overrides per group" pattern mapped onto workspaces. The default set is **one admin setting** (Admin → Workspaces or Providers), not a per-workspace list, and the admin can **change it at any time**: every personal workspace gets the current set, including new users'. Team workspaces keep today's strict per-workspace enablement. Bring-your-own keys (LibreChat's `user_provided`) are out for now. |

### What ships

**Part A — Identity per browser (security core)**
1. ASP.NET Core cookie authentication: HttpOnly, Secure (when HTTPS), SameSite=Lax; 1-hour idle expiry renewed by activity, a 12-hour absolute limit, and 30 days with "Keep me signed in" (all three from env, see Decisions). **Renewal over SignalR:** after the first page load Blazor Server talks over a WebSocket, so clicks don't refresh a cookie on their own. A light activity ping (at most once a minute, only after real keyboard/mouse activity) renews the cookie and the server-side token's last-used time, and each circuit checks expiry and sends an expired tab to Sign in ("Timed out"). Document the three env variables in `.env.example` when they're read (the guard test requires it). Blazor can't set cookies over its SignalR circuit, so sign-in and sign-out are small form posts (`/auth/login`, `/auth/logout`). The cookie carries a revocable server-side token (existing `ITokenService`); sign-out and admin "revoke" invalidate it.
2. The circuit's user comes from `AuthenticationStateProvider` / `HttpContext.User` at circuit start; pages use `[Authorize]` and a cascading auth state instead of checking a global.
3. Per-circuit (`AddScoped`) instead of singleton: `WebSessionService`, `ActiveContextService`, `BlazorConfirmationHandler`, `IUserInputProvider`, permission mode.
4. Remove the static `Program.SovrantUserId` and `SetUserId`; every call site asks the circuit's principal.
5. Admin can see and revoke a user's active sign-ins (Admin → Users).

**Part B — Shared, admin-configured models; each member picks their own (revised 2026-10-07)**
6. Providers, API keys and the model list stay admin-configured and shared (workspace-scoped provider profiles + per-workspace enablement, as today). No personal providers or keys.
7. A member's model pick (top bar) is saved as **their** preference and applied to **their** conversations only: each conversation runs on the picked profile's provider and key (a per-session router built from the shared profile — the pool already supports a per-session router override) instead of rewriting the global `SovrantConfig` / `MutableAuthProvider`. Signing in no longer copies anyone's choice into the global config; the global config is only the install default for work outside a conversation.
8. The picker offers only models allowed on the member's current workspace; switching workspace re-checks the pick (falls back to the workspace default if the old one isn't allowed there). Personal workspaces allow the admin's **default model set**: one admin setting, editable at any time, applied to every personal workspace. Adding a model makes it available in every personal workspace the next time the picker opens; removing one moves members who had picked it to the workspace default on their next message (conversations are kept). Team workspaces use their own enablement and aren't affected.
9. Phase 144 env seeding becomes one shared, admin-owned profile for `LLM_API_KEY`, placed in the default set, instead of a provider profile per user.
10. Background work (workflows, swarms, teams, scheduler) runs on its owner's pick for that workspace.

**Part C — Headless mode (Web in front of Server) → moved to Phase 146 (2026-10-07)**
9–10. Moved to **Phase 146 — Web in front of Server for enterprise**, which also tests that setup end to end and fixes what it finds. Order here is now D, then E: embedded Web is what we use internally, so it's made solid and measured first.

**Part D — Tools on a shared server (revised 2026-10-07)**
Bash and the file tools run **on the server itself**, as its OS account. On a hosted, multi-user server that's the riskiest thing Sovrant does: any agent could reach other people's files, the database, or the server's config. Hosted services don't do this — Claude Code runs these tools on your own machine or in an isolated cloud sandbox per session, and claude.ai runs code in a sandboxed container. So:
11. **Off on hosted Web and Server for everyone, admins included, by default.** A master switch, "Allow file and shell tools on this server" (Governance; `SOVRANT_GOVERNANCE_HOST_FILE_TOOLS`), turns them back on for a single trusted team that accepts the risk; members additionally need "Let members use file and shell tools" (the 2.1.0 stopgap). Blocked tools are also left out of the tool list the model sees, so it doesn't try them. Desktop and the CLI run on your own machine and are unaffected.
12. **Stopgap (2.1.0, built):** member file/shell tools off by default with an admin switch — now the second level under item 11.
13. ~~Per-conversation Bash working directory; per-workspace folders confined by Phase 124~~ — replaced by **Phase 147 (sandboxed code execution)**: if hosted users need to run code, it runs in an isolated sandbox per workspace or conversation, never on the host.

**Part E — Proof**
14. Multi-user tests: two or more simulated users at once; identity, active context, approvals, preferences and data never cross.
15. Load test: several hundred concurrent circuits on one Web server; record memory per circuit and SignalR limits; publish sizing guidance for admins.
16. Multi-instance (several Web servers behind a load balancer) needs shared Data Protection keys, sticky sessions and everything on Postgres (Phase 134 Part B). Documented as the next step, not built here.

### Long-running work and sign-in (decided 2026-10-07 → A8)
The open question on long-running work vs. sign-in expiry is decided:
- **A run time limit, 2 hours by default** — admins change it in the Sign-in section (Users → Registration & sign-in). It caps wasted compute, energy and spend for work nobody is watching; the USD budgets (`BudgetEnforcer`) stay the money cap.
- **Work outlives the sign-in** — signing out or timing out doesn't stop your work; it runs as you until it finishes or hits the limit, and the result is in the conversation when you're back.
- **A running reply doesn't keep you signed in** — sign-in ends on its normal schedule.
- **Approvals wait** for you (up to the run limit) instead of being refused when no tab of yours is open.
- **Security sign-outs stop work** — "Sign out everywhere", an admin revoke or a disabled account stop that person's running work.
- **Shorter idle sign-out (30 minutes): later**, once A8 is in use.

### Non-goals
- SSO (Supabase Auth, later).
- Multi-instance hosting (see item 16).
- Desktop changes (single-user).

### Acceptance criteria
- [x] 2.1.0 stopgaps built (2026-10-06, on `development`): no automatic sign-in after restart (`WebSignInGuardTests`); member file/shell tools off by default on Web and Server (`MemberHostToolPolicy`; Server reads `AmbientPrincipal`, set per request and per scheduled workflow; Governance toggle on Web + Desktop; `SOVRANT_GOVERNANCE_MEMBER_FILE_TOOLS`); README + CHANGELOG warning
- [x] Two browsers signed in as different users each see only their own identity, context, chats and approvals (`MultiUserWebTests`, `WebApprovalRoutingTests`) — model: Part B
- [x] No process-wide user state left in Web (`Program.SovrantUserId` gone; per-user services are scoped) — except the model/provider choice, Part B
- [x] Sign-in cookie: HttpOnly, Secure on HTTPS; 1 h idle (renewed by activity, also across the SignalR circuit), 12 h absolute, 30-day "Keep me signed in"; all three env-settable and documented; sign-out and admin revoke work
- [x] A member's model pick (from the workspace's admin-configured models) applies only to their own chats; picking never changes anyone else's model; no personal providers or keys (`PerSessionModelTests`, `ModelSelectionTests`, `SharedModelAccessTests`) — background work outside a chat runs on the install default until it carries its owner's pick
- [x] Admin default model set applies to every personal workspace (including new users'); changing it takes effect for everyone without a restart (removed models fall back to the workspace default); env `LLM_API_KEY` seeds one shared profile in it
- [ ] Headless mode: each Web user is their own Server user; no shared token needed
- [x] File and shell tools off on hosted Web and Server for everyone by default (master switch + member switch); blocked tools hidden from the model (per-conversation Bash folder dropped — Phase 147) — built 2026-10-07; audit also blocked `TaskCreate` (runs shell commands) and dropped the server's memory files and git status from hosted prompts. Follow-ups done 2026-10-07: eval runs admin-only (route and `/eval`), plus other shared-impact slash commands admin-only on Web; `WebFetch` checks every connection's address (hostnames, redirects, rebinding)
- [x] Multi-user tests and a load test of several hundred circuits; sizing guidance published — built 2026-10-07: `tools/Sovrant.LoadTest` (real sign-ins and Blazor circuits), 1,000 people on 4 cores within a 2 GB limit with no errors; `ConcurrentUsersTests`; [docs/web-sizing.md](web-sizing.md). Found and fixed: concurrent Argon2id checks used 64 MB each with no limit (sign-in rush peaked at 3 GB) — now one per core, up to 8. Not covered: chat replies under load (provider-bound) and multi-instance (item 16)
- [x] Design mock for the small UI changes on both mocks (2026-10-06): "Keep me signed in for 30 days" + Timed out / Revoked notices on Login; account menu from the rail footer (lifetime, Sign out, Sign out of all browsers); Admin → Users "Signed in on" with Revoke and Sign out everywhere. Logged in `docs/design/README.md`
- [x] **A7 — Sign-in policy for admins (built 2026-10-07):** Users → "Registration & sign-in" tab (Web; Desktop under the registration switches) gets a **Sign-in** section: Allow "Keep me signed in" (on/off — off hides the checkbox), Keep signed in for (7 / 14 / 30 / 90 days), Sign out after inactivity (15 min / 30 min / 1 h / 2 h / 8 h), Sign out after at most (8 / 12 / 24 h). Stored as global settings; the `SOVRANT_WEB_*` variables become the starting values. Default "Keep me signed in" drops from 30 to **14 days** (common business default; regulated sites can turn it off — some places won't want teams signed in that long). Changes apply to existing sign-ins at their next check (within about a minute): a remembered sign-in can't outlast the current length, turning it off makes remembered sign-ins follow the normal idle/maximum limits, and raising a limit never extends an existing sign-in. The Sign in checkbox text reflects the current settings
- [x] **A8 — Long-running work (built 2026-10-07; Server's approvals over SignalR still refuse when no client is connected — Phase 146; a revoke made from Desktop can't stop work running in a separate Web process):**
  - **A8.1 Run time limit:** one limit for any run — chat reply, workflow run, swarm, scheduled job — **2 hours by default**, set by admins in the Sign-in section of Users → Registration & sign-in (15 min / 30 min / 1 h / 2 h / 4 h / 8 h; `SOVRANT_MAX_RUN_MINUTES` starting value). At the limit the run stops cleanly, keeps what it finished, and the conversation/run says "Stopped after 2 hours — the limit set by your admin". Time spent waiting for an approval counts toward it. The per-reply turn timeout (`SOVRANT_TURN_TIMEOUT_SECONDS`, 5 min) stays inside it but no longer counts time spent waiting for an approval.
  - **A8.2 Approvals wait:** when a run needs an approval and none of the person's tabs is open, the request waits (until answered, the run limit, or the run is stopped) instead of being refused. It's shown when they next open a tab — the conversation and Command Center say "Waiting for your approval".
  - **A8.3 Security sign-outs stop work:** "Sign out everywhere", an admin revoke and disabling an account cancel that person's running work (chat replies, workflow runs, swarms) — work shouldn't continue as someone who was just locked out. Ordinary sign-out and idle timeout don't.
  - Tests: run limit stops a long run and records why; approval waits while no tab is open and is answered after one opens; revoke-all cancels running work; ordinary sign-out doesn't.
  - Later (not A8): idle sign-out default 1 h → 30 min.
- [x] Background work outside a chat (scheduled workflows, webhooks, swarms started without a conversation) uses its owner's model pick — built 2026-10-07 (`BackgroundModel`; workflows from a chat keep that conversation's model)
- [ ] UAT on `development` before 2.1.0: sign-in (timeouts, Keep me signed in, account menu, sign out everywhere), Admin "Signed in on Web" and revoke, per-person model and the personal default model set, Governance file/shell tool switches, admin-only slash commands — on Web and Desktop
- [ ] GitHub #32 closed with a reply

### Relationship to other phases
- **Phase 124** (file system access controls) — still useful for Desktop/CLI and trusted single-team servers; hosted code execution moves to **Phase 147** (sandboxes).
- **Phase 134** (Postgres / Supabase) — Part B there is needed for multi-instance hosting.
- **Phase 40C** (Supabase) — SSO comes from Supabase Auth later.
- **Phase 143 Part B** (SDK & API) — headless mode leans on Server's auth endpoints.

---

## Phase 146 — Web in front of Server for enterprise

**Status:** Planned (2026-10-07). Split out of Phase 145 (its Part C). Long term, enterprises should run **Sovrant.Web as the front end to Sovrant.Server**; embedded Web (Phase 145) is what we use internally and is made solid first.

### Why

Remote mode (`SOVRANT_RUNTIME_MODE=remote`) works for one person but is still single-user and has had little end-to-end testing:

- **One Server token for the whole Web process:** `SovrantRemoteOptions.ApiToken` is read by the shared `SovrantApiDelegatingHandler`, so every Web user acts as the same Server user.
- **One SignalR connection:** `SignalRStreamingClient` (streaming chat, tool approvals) is a singleton, as are `RemoteRuntimeSessionPool` and `RemoteToolConfirmationHandler`.
- Remote mode still uses the process-wide `WebSessionService`, the old in-page Login flow and the old global model pick (Phase 145 kept them unchanged so they wouldn't break).
- Six remote services (`RemoteSessionStore`, `RemoteSessionFolderStore`, `RemoteToolRegistry`, `RemoteArtifactStore`, `RemoteIdentityService`, link resolver) are singletons.
- Server itself: model/provider were process-wide until Phase 145 Part B fixed the runtime to use each conversation's model; Server's own per-user selection and default-set handling still need checking.

### What ships

1. **Per-browser sign-in through Server:** remote mode uses the same cookie sign-in as embedded Web; the password is checked by Server (`/v1/auth/login`) and that person's Server token is kept encrypted in Web's local store, tied to the browser's sign-in. Signing out or an admin revoke on Web also revokes the Server token.
2. **Per-tab remote client:** the remote services and the SignalR connection are per circuit, each carrying its own person's token. No shared token in the Web process; `SOVRANT_API_TOKEN` becomes service-use only.
3. **Server parity with embedded Web:** member model picks from workspace-allowed models (Phase 145 Part B) through Server's API; the personal default set; per-person approvals and permission mode over SignalR.
4. **End-to-end test target:** an automated test that runs Server and Web together (two browsers as two users, chat, approvals, sign-out/revoke), and a manual UAT checklist.
5. **Audit and fix:** walk every Web page in remote mode, list what's broken or missing compared with embedded Web, and fix or roadmap each item.

### Acceptance criteria
- [ ] Two browsers on one remote-mode Web are two different Server users (identity, conversations, approvals, model)
- [ ] No shared Server token in the Web process; sign-out / revoke also revokes the Server token
- [ ] Automated Web + Server end-to-end test in CI
- [ ] Remote-mode audit done; every gap fixed or on the roadmap
- [ ] Docs: deployment guide for Web in front of Server (ports, proxies, TLS, tokens)

### Relationship to other phases
- **Phase 145** — embedded multi-user Web; this phase brings the same guarantees to Web in front of Server.
- **Phase 143 Part B** — SDK & API parity; the headless setup relies on Server's API.
- **Phase 134 Part B** — split backend; multi-instance Server needs it.

---

## Phase 147 — Sandboxed code execution for hosted Web

**Status:** Planned (2026-10-07). Follows from Phase 145 Part D: on hosted Web and Server, Bash and the file tools are off for everyone by default because they would run on the server itself.

### Why

People using a hosted Sovrant may still need agents that run code, edit files or use a shell (data analysis, builds, scaffolding). Running those on the shared server isn't safe. Hosted AI products run them in isolation instead: Claude Code on the web uses a cloud sandbox per session; claude.ai's code execution runs in a sandboxed container, separate from the service and from other users.

### What ships (to be designed)

1. **A sandbox per workspace or per conversation** (decide which): a container with its own filesystem and no access to the host, the database, other users' sandboxes, or (by default) the network. Resource limits (CPU, memory, disk, run time).
2. **Tools redirected into the sandbox:** Bash, Read/Write/Edit, Glob/Grep, code tools — same tool names, executed inside the sandbox when the server is hosted. The host-tool switch (Phase 145) stays for trusted single-team servers that want host access.
3. **Files in and out:** upload files into the sandbox; artifacts produced there are saved through the normal artifact store.
4. **Lifecycle and cost:** start on first use, stop when idle, clean up; admin settings for limits; per-workspace usage visible to admins.
5. **Backends:** Docker on the same host first; pluggable for a remote sandbox service later.

### Acceptance criteria
- [ ] Design decided (per workspace vs per conversation; backend; network policy) and written here
- [ ] Code-running tools work for hosted users without touching the server's own filesystem
- [ ] One user's sandbox can't see another's, the host, or the database
- [ ] Limits enforced; idle sandboxes cleaned up
- [ ] Desktop and the CLI unchanged (tools run locally)

### Relationship to other phases
- **Phase 145 Part D** — turns host tools off on hosted servers; this phase brings code execution back safely.
- **Phase 124** — directory controls remain for local and trusted single-team installs.

---

## Planned — unscheduled

Agreed ideas without a phase number yet. Each gets a phase, a plan and a design mock before any code (plan → approval → roadmap → mock → code).

### Chat composer picker — skills, agents and Knowledge items

**Status:** Planned (2026-10-06), not started.

Let people choose what a chat uses from the message box: **skills, agents and every Knowledge-tab item** (pages, guides, templates, and so on), on Web and Desktop.

- **First step:** the design mocks (`docs/design/web.html`, `desktop.html`) don't show the chat's message options at all. Bring them up to date with today's options, then design the picker.
- **Questions to settle:** does a pick apply to one message or the whole conversation? How does it show in the conversation? How does it interact with automatic knowledge routing (Phase 116) and agent chats?
- Related: Knowledge pages (Phases 112–116), Agents, Skills.

### Privacy toggle in the top bar

**Status:** Deferred until privacy covers more than conversations.

Today the Private/Public toggle sits in the chat header and applies to that conversation only. The top bar holds settings that feel global (model, MCP, workspace), so a toggle there now would suggest it also covers documents, agent runs and orchestrations — which it doesn't.

- **When:** once documents, agent runs and orchestrations have privacy too.
- **Then:** move it into the top bar next to the MCP switcher as a contextual control: on a chat it sets that conversation's privacy, on an agent run that run's, and so on.

### Viewing generated documents (PDF, Word, PowerPoint)

**Status:** Planned (2026-10-07), needs a plan before it's scheduled.

Agents generate documents (DocumentGenerate, templates, packages) as PDFs, Word (.docx) and PowerPoint (.pptx) files. Today you see them as file names in the chat and on Artifacts, and to look at one you download it, or on Desktop use "Open folder". On Web that means a download for every look; on a shared server folders aren't an option at all.

- **Goal:** look at a generated document where it was made — in the chat and on Artifacts, on Web and Desktop — without downloading it first, then download, share or approve it from there.
- **Ideas to evaluate:** PDFs in the browser's or an embedded PDF viewer; Word/PowerPoint shown through a PDF or HTML rendition made when the document is generated (so the preview matches the file); first-page thumbnails on chat cards and Artifacts; the original file always one click away.
- **Approval:** where a document needs sign-off (e.g. produced by a workflow), the preview is where it's approved or sent back — tie in with plan review and workflow acceptance (Phase 129).
- **Constraints:** no host file access on hosted servers (Phase 145 Part D); renditions must not need tools installed on the server unless an admin opts in.
- **Decided 2026-10-07:** Web shows no "Open folder" (it can't open a folder on the server for you; Download .zip is the Web way). Desktop keeps "Open folder", standard for desktop apps.

---

## Phase 148 — 2.1.0 technical debt and improvements

**Status:** Planned (2026-10-07), approved. 2.1.0 is a technical-debt and improvements release on top of Phase 145; a final UAT runs after these fixes.

### What ships
1. **Flaky tests** — make reliable: Agents `OrchestrationCoordinatorTests` cancellation, MCP `McpToolRegistrarRetryTests`, `GroupMailboxTests`. Release test runs must be clean.
2. **A workflow stopped by hand can stay "Running"** — only the CLI and the swarm driver record a cancel; cancelling a run's token otherwise leaves its status Running (the A8 run limit and security sign-outs already record theirs). Every stop records Cancelled with the reason.
3. **Admin settings silently ignored when an env variable is set** — `WorkspaceSettingsResolver` reads env before the database, so changing governance switches, trust-boundary options etc. in the app does nothing if the variable is set. **Decided 2026-10-07 — extend Phase 144's key rule to settings, with one switch:**
   - **`SOVRANT_ENV_OVERRIDE`** (one switch for keys and settings; `SOVRANT_ENV_KEYS_OVERRIDE` still accepted as the older name).
   - **Off (default) — env seeds the database:** at startup, each `SOVRANT_*` setting variable whose setting isn't stored yet is written once; after that the stored value wins and admins change it in the app. (Keys already work this way.)
   - **On — env is final:** the environment value is used, and in the app the control is **disabled with a note**: "Set by the server's environment (`SOVRANT_…`). To change it here, turn off `SOVRANT_ENV_OVERRIDE`." Saving it from the app is refused. Applies to settings (Governance, Trust Boundary, Users → Registration & sign-in, and any other page that edits an env-backed setting) **and to provider keys set from the environment**.
   - Covers the 28 resolver-backed settings plus the A7 sign-in and A8 run-limit settings, so everything follows one rule.
4. **Conversation compaction (tactical fix)** — planned and approved 2026-10-08:
   - **Trigger relative to the model:** compact at **75%** of the active model's context window (model metadata `MaxContext`); `SOVRANT_COMPACT_THRESHOLD` stays as an optional fixed override and the fallback when the window is unknown. Checked **before sending** too, so an oversized history (e.g. after a reload) is compacted instead of failing. 75% is a constant for now; can become a setting later.
   - **Keep what matters:** keep recent turns by size, not "last 4"; **never split a tool call from its result** (an orphaned tool result is rejected by providers — a real failure today); always keep the **original request**, the **latest tool error** and an **approved plan**.
   - **Cheaper summaries:** the `fast` tier model when it's on the same provider and allowed for that person, else the conversation's own model — never a model they couldn't use. *Built with the conversation's own model for now:* the runtime can't yet tell which models a person is allowed to use (the tier list covers every known model, including paid ones), so a cheaper model stays a later step — needs a per-person "allowed models" check first.
   - **Durable:** the summary is saved in the conversation; reloads rebuild from summary + later messages (no re-summarising, no oversized first request). Originals stay in the stored transcript, so the chat still shows everything; the chat marks where earlier messages were summarised.
   - Later (Phase 51): the model re-reading specific original messages after compaction.
5. **Port mismatch** — Server's `launchSettings.json` says 5091; Kestrel uses 5200 (`SOVRANT_PORT`). Align them so quick restarts and parallel test runs don't collide.
6. **Dead code** — `SystemPromptBuilder` is unused (the prompt is built in `ConversationRuntime`); remove it and its tests, or fold anything still useful into the runtime.
7. **Stale debt table** — close entries already fixed after a check: per-turn timeout (turn timeout + A8 run limit), CORS (`SOVRANT_CORS_ORIGINS`), selected model not saved on reload (both apps save it).
8. **README numbers** — tools, endpoints, tests and similar counts refreshed for the release.
9. **No personal data in tests, mocks or docs** — replace the maintainer's name and email in `AvatarTextTests`, `AvatarText` comments, both design mocks and the roadmap with a neutral example person (Alex Morgan, alex@example.com). Keep the repository URL (`github.com/ramseur/sovrant`) and the company security contact. Also correct the old repository name (`ramseur/sovrant-engine`) in `sdk/js/package.json` and the model-metadata request header.

10. **Personal workspaces flood Workspaces and Providers** (reported 2026-10-07) — every member's personal workspace is listed as another "Personal" row on Admin → Workspaces and as another checkbox when adding a provider, though personal workspaces get their models from the default set. Fix (Web and Desktop):
    - **Workspaces:** list team workspaces plus one **"Personal workspaces — N people"** row (the default-set panel, as the mock already shows); inside it, a **grid by person** — email, name, created — with Manage, for the rare case of one person's workspace.
    - **Add provider:** workspace choices are the team workspaces plus one **"Personal workspaces (default set)"** option that adds the provider to the default set; **unticked by default** (an admin chooses who gets a new provider — it can cost money). Individual personal workspaces aren't listed.

11. **Default set of MCP servers for personal workspaces** (decided 2026-10-07) — Integrations listed every personal workspace because MCP servers had no default set. Like models, but **additive**: each personal workspace gets **the default set plus anything enabled just for that person** (Workspaces → Personal workspaces → Manage), so one person can still get an extra server.
    - Global setting `mcp.personal_default_server_ids`; resolved in `McpServerStoreExtensions.GetEnabledEntriesAsync`.
    - Workspaces → Personal workspaces panel gets an **Integrations (MCP servers)** section beside the models.
    - Integrations → enabling a server offers the team workspaces plus one **"Personal workspaces (default set)"** option, unticked; individual personal workspaces aren't listed.
    - Later, for the user to decide: make the **model** default set additive the same way (today it replaces each personal workspace's own list, so Manage can't add a model for one person).

### Acceptance criteria
- [x] Full test suite clean on several consecutive runs — done 2026-10-07: 5 clean full runs in a row after fixing temp-file cleanup (51 classes), MCP retry waits, coordinator timer races, the Server test host's background scheduler, and a real Web page-load bug the repeats exposed
- [x] Every way of stopping a workflow leaves it Cancelled (or Failed) with the reason — done 2026-10-07: cancel stops the run (`WorkflowRuns`), the store keeps cancelled cancelled, `/workflow cancel` uses the shared cancel
- [x] One switch (`SOVRANT_ENV_OVERRIDE`): off — env seeds settings and keys once, the app's values win; on — env wins and the app disables those controls with a note (settings and keys) — done 2026-10-07 (`EnvOverride`, `EnvBackedSettings`, `EnvLockedSettingsStore`, `EnvLock`; Web Governance/Trust Boundary/Users, Desktop the same plus the API key field)
- [x] Compaction: window-relative trigger, pinned essentials, originals kept — done 2026-10-08 (`ConversationCompaction`): 75% of the model's window (`SOVRANT_COMPACT_THRESHOLD` wins with `SOVRANT_ENV_OVERRIDE` on; the configured value is the fallback), checked before sending and after each reply; newest messages kept by size, tool calls never separated from their results; first request, request being worked on, approved plan and latest tool error pinned; summary saved as JSON in the `compaction` entry and used on reload; "Earlier messages were summarised" note in Web and Desktop chats and both mocks. Fast-tier summary deferred (see item 4)
- [x] Server launch profile and runtime port agree — done 2026-10-08
- [x] `SystemPromptBuilder` gone (or merged) — done 2026-10-08: removed; its Phase 43 shell hint (PowerShell vs bash syntax) never reached the model because the class was unused — now in `ConversationRuntime`, when shell tools are available. Its content-creation section was already covered by the runtime's Output and Artifact Rules
- [x] Debt table up to date — done 2026-10-08 (timeout, CORS and saved-model entries closed; compaction closed with item 4; AskUserQuestion on Server and team-tool smoke test remain)
- [x] README numbers current — done 2026-10-08: 60 tools, 25 agent templates, 32 skills (unchanged, verified); 138 HTTP endpoints across 30 route groups (was "146", counted differently — now counted as `.Map{Get,Post,Put,Delete,Patch}(` calls in Sovrant.Server); 2,619 tests across 12 projects
- [x] No personal name or email in tests, mocks or docs (repository URL and company contact excepted) — done 2026-10-07
- [x] Workspaces and Add provider list team workspaces plus one "Personal workspaces" entry (grid by person; default-set option unticked) — done 2026-10-07 on Web and Desktop (Integrations followed in item 11)
- [x] MCP servers have a default set for personal workspaces (additive), set from Workspaces and Integrations on Web and Desktop — done 2026-10-08
- [ ] Final UAT on `development`, then the 2.1.0 release

---

## Phase 149 — Projects, folders and navigation consolidation

**Status:** Proposed (2026-12-11). **Mock done 2026-12-11** in `docs/design/web.html` and `desktop.html` (see the design README, "Projects, folders and one switcher"); awaiting mock review before code. Prompted by a review of the Web UI. **OvertChat** (https://github.com/yoloyash/overtchat, MIT; a self-hosted chat app) was named as the inspiration; its README screenshots were reviewed on 2026-12-11 (see "Reference review" below).

### Why

Three overlapping "containers" exist today and they don't line up:

- **Workspace** and **Project** are two dropdowns in `TopContextBar.razor`.
- **Conversation folders** (Phase 133) are a separate tree in `Sidebar.razor`.
- `Projects.razor` is a flat list (name, slug, date; Archive and Delete) with no view of what's inside a project. Projects is its own nav group, and workspaces appear on three pages (`Workspaces.razor`, `WorkspacesAdmin.razor`, the top-bar dropdown).

### What exists today (checked 2026-12-11)

- `projects` (V001) belong to one workspace and already have members (`project_members`), config, memory (`workspace_memory.project_id`, V007), usage, and sessions (`sessions.project_id`, V002/V007). Artifacts carry `project_id` in their manifest; workflows carry `ProjectId`.
- `projects` has no visibility setting: "no explicit members" means every workspace member can open it. Project roles are Lead, Contributor and Viewer (`ProjectRole`); workspace roles are Owner, Admin, Member and Viewer (`WorkspaceRole`).
- `session_folders` (V048) are per user (`owner_user_id`), nested, and have **no workspace or project link**.
- Web's sidebar lists a person's conversations from `SessionSidebarService` regardless of the selected project; the selected project is only a dropdown value in `ActiveContext`.

### Reference review — OvertChat (2026-12-11, from README screenshots and text)

What the screenshots show (web, desktop and Android):
- **Sidebar:** product wordmark and a collapse button; a **Chat | Agents** toggle at the top; actions *New chat*, *Search chats*, *Library*, *Activity*; a **Projects** section (one level, collapsible; each project lists its conversations; a "+" on each project starts a chat in it; a "New project" row at the end); then **date-grouped recents** (Today, …); the signed-in person with a settings menu at the bottom. No folders, no workspace switcher, no separate "Projects" page in the navigation.
- **Projects** group chats with files, instructions and a default model (README); search covers all chats; conversations can be pinned; a read-only share link sits in the chat header.
- **Agents tab:** its own session list grouped by status (e.g. Done), "New agent" and "History"; a session shows the agent, its folder, a plan card with checked steps and a summary of changed files.
- **Chat:** composer with attach, model picker (model and backend), mic/voice and a "/ for commands" hint; model answers rendered as OpenUI cards (summary figures, a line chart, follow-up questions as "Related Queries").
- **Mobile:** the same structure in a navigation drawer.

What we take from it (ideas only — no layout or branding copied):
- Projects as the primary sidebar section with conversations under each, **no standalone Projects page in the nav** (matches decisions below).
- A **"+" on each project** to start a conversation inside it, and an inline **"New project"** row.
- **Date-grouped recents** for conversations that are in no project.
- A top-level **Chat | Agents** switch (Sovrant's Agents group could become this; decide in design).
- The signed-in person and settings at the bottom of the sidebar.

Where Sovrant deliberately differs: Team/Private projects and workspaces (OvertChat is single-household), and per-person folders inside projects. **Decided 2026-12-11: keep folders inside projects** (OvertChat gets by without them, but Sovrant already ships per-person folders from Phase 133 and people use them). Keep the folder UI light: folders are optional, collapsed by default inside a project, and a project with no folders looks like OvertChat's flat list.

### Decisions (2026-12-11, items 2–5)

- **Folders live inside a project.** Each project has its own conversation list; a person's private folders are optional grouping inside it. Conversations with no project sit in a built-in "No project" bucket. One additive migration adds `project_id` to `session_folders` (existing folders stay as top-level "No project" folders; nothing is rewritten).
- **Team and private projects.** A project is either **Team** (every member of the workspace can open it — today's behaviour) or **Private** (only its members, plus workspace admins). The choice is made on the project itself — in the create dialog and the project page's settings tab — not on folders. Needs **one additive `visibility` column on `projects`** and **no owner column**: the person who creates a project is added as its **Lead**; workspace admins manage project membership, including appointing a Lead (existing projects have none, so an admin appoints one before visibility can be changed). Existing projects migrate as Team.
- **Switching Team ↔ Private — only a project's Lead can do it, for now** (decided 2026-12-11; admins are not special-cased here, revisit later). A confirm step lists who will lose access and lets the Lead pick who stays; nobody is added silently; switching back to Team is always allowed.
- **Conversations are private per person and shared with the project the way Sovrant already does it** (confirmed in code 2026-12-11): a conversation belongs to the person who started it; `sessions.is_private` (Phase 98/99) defaults to not private, so teammates in a shared project see its public conversations, and a conversation marked **Private** is visible only to its author. The project page's Conversations tab shows the person's own plus teammates' non-private ones; folder names stay owner-only (Phase 133). Changing a project's visibility never changes any conversation's own Private flag; it changes who can open the project's shared items (artifacts, documents, memory) and who sees its public conversations.
- **Chat | Agents toggle — adopted** (2026-12-11): the top of the sidebar gets a Chat | Agents switch like the reference. Agents mode keeps Sovrant's agent library and its existing New, Edit, Clone and Delete (built-ins stay copy-on-write; Web currently shows the editor to admins only, so *member-defined personal agents* is a backlog item, not part of this phase) and adds agent sessions grouped by status. The Orchestration and Workflows pages stay reachable from Agents mode.
- **Owner role** is not part of this phase: removing "Owner" in favour of Admin is its own phase (Phase 151). Phase 149 only uses admins and project Leads.
- **No project switcher** (revised 2026-12-11 at mock review): the sidebar's project list is how a project is picked, with "All conversations" as its first row. The top-bar dropdowns go; the only top control is a **workspace picker**, shown only to people in more than one workspace. The top bar keeps the model picker.
- **No standalone Projects nav group.** Projects are the sidebar's main section; the project page opens from it. Knowledge, Agents and Admin stay as they are.
- **Web and Desktop together.** All of the above (project-scoped sidebar, Team/Private, the project page, the workspace picker, the removed nav group) ship on both frontends in the same release; the shared logic (visibility rules, project-scoped listing, folder migration) lives in `Sovrant.Runtime` so neither frontend has its own copy, and the Server API and SDK expose it for remote mode.

### What ships (to be designed)

1. **Verify the reference** — done 2026-12-11 for OvertChat from its README screenshots (see "Reference review"); re-check against a running copy if the design needs finer detail (spacing, empty states, mobile gestures).
2. **One container model** — a Project holds its conversations, artifacts, documents, memory and instructions, with optional project defaults (model, agents), and is **Team or Private**. Folders become optional per-person sub-grouping *inside* a project (migration above) instead of a parallel tree. Sidebar conversation lists filter by the selected project.
3. **A real project page** — tabs for conversations, artifacts, documents, memory and settings (members and Team/Private live under settings); counts, last activity, pin/archive filters, rename; destructive actions behind a menu. Built on the existing project service (members, config, usage, memory) rather than new storage.
4. **Workspace picker, no project switcher** — the two top-bar dropdowns (`TopContextBar.razor`) are removed; a workspace picker at the top of the sidebar appears only for people in more than one workspace, and projects are chosen from the sidebar list ("All conversations" is its first row). Desktop's sidebar and top bar change the same way.
5. **Fewer nav groups** — drop the standalone Projects group; projects become the primary sidebar section, with "all conversations" as a filter. Merge the three workspace pages into one (admin controls as a tab).
6. **Same gestures everywhere** — "Move to project" in the existing move dialog and drag-and-drop; bulk select for move/delete; pinned/favourite conversations and projects; command-palette entries for every container.
7. **Both frontends** — Web and Desktop move together; the CLI and API keep working with the existing session/folder routes.
8. **First-project onboarding** — an empty state for a person with no projects: a short explanation of Team versus Private and a one-step "Create your first project", plus a sensible default ("No project" conversations keep working without one).
9. **Keyboard shortcuts for containers** — switch project, new conversation in the current project, move conversation, focus the sidebar search; listed in the command palette and a shortcuts help sheet. Web already has `Ctrl+Shift+C` (copy last code block); new keys must not collide with it or with browser defaults.
10. **Chat | Agents sidebar toggle** — Chat mode shows projects, folders and recents; Agents mode shows the agent library (create, edit, clone, delete as today), agent sessions grouped by status (running, needs you, done), and links to Orchestration and Workflows. Web and Desktop.

### Implementation plan (2026-12-11, after mock approval)

Built bottom-up in six slices; each ends with its tests green and the CHANGELOG/docs touched, and nothing is pushed without asking. The mock in `docs/design` is the source of truth for every screen.

**Defaults taken (change before slice 1 merges if wrong):**
- **Migration keeps today's access.** A project with explicit members migrates as **Private**; one with none migrates as **Team**. (Today "any explicit member" already restricts the project, so migrating it as Team would silently widen access. This refines the "existing projects migrate as Team" line above.)
- **No Lead on existing projects.** An admin appoints one before visibility can change.
- **Delete project** removes what the warning lists: the project's folders, config, members, memory, artifacts and documents; its conversations move to "No project". Today's delete does not remove artifacts or documents, so this is new behaviour, covered by tests.
- **Postgres/Supabase parity** stays in Phase 134.

**Slice 1 — Runtime foundation (`Sovrant.Runtime`).**
- **V050** (additive; never edits V0XX): `projects.visibility TEXT NOT NULL DEFAULT 'team'` (+ the member-based backfill above), `session_folders.project_id TEXT REFERENCES projects(project_id)`, a replacement sibling-name unique index that includes `project_id` (names are unique per owner, project and parent), and an `(owner_user_id, project_id)` index.
- `ProjectVisibility` and `Project.Visibility`; `SqliteProjectStore` reads and writes it; `CreateAsync` adds the creator as **Lead**.
- `ProjectAccessRules` (pure, like `SessionFolderRules`): who can open a project (Team = every workspace member; Private = explicit members plus workspace admins), **Lead-only** visibility changes, who loses access on Team → Private, and `AssessMove` (whether a conversation move widens its audience, so the UI can ask first).
- `IProjectService.SetVisibilityAsync(projectId, actingUserId, visibility, keepUserIds)`; `HasAccessAsync` follows the new rules; `DeleteAsync` does what the warning says.
- Folders become project-scoped: `SessionFolder.ProjectId`; tree rules (depth, cycle, duplicate name) apply within one project; a folder can't move across projects. New `MoveConversationAsync(owner, sessionId, projectId, folderId)` sets `sessions.project_id` and `folder_id` together and never changes `is_private`.
- Tests: rules (pure), SQLite store (visibility, Lead, access, delete), folder store per project, move rules, V050 on a fresh DB and on an old DB, and the schema-head assertions (49 → 50).

**Slice 2 — Server API and SDK (`Sovrant.Server`, `sdk/js`).** Routes for project visibility, project-scoped folders, move-conversation (with the widening check returning a confirm token), and a sidebar listing by project; existing session-folder routes keep working (deprecated, not removed). SDK types and tests; README endpoint and tool counts re-verified. **Done 2026-12-11:** Runtime listing and delete impact; project routes (visibility, preview, Lead, delete impact, Lead can manage members, Private projects hidden from lists and artifact routes); folder and move routes (`project_id`, `PUT /v1/sessions/{id}/project`, `move-impact`); `RemoteSessionFolderStore` and `RemoteProjectConversationMover` for remote mode; SDK types, methods and tests; `docs/server.md`, README counts (144 endpoints) and CHANGELOG. Deleting a project now also removes its artifacts and generated documents (a generated document is an artifact, so "documents" is the subset with an office/PDF extension).

**Slice 3 — Web shell.** `MainLayout`, `RailNav`, `AppNav`, `Sidebar`: Chat | Agents toggle, New chat row under Home, project tree with per-person folders, "All conversations", recents, project menu, bulk select, drag onto a project or folder; top bar becomes the workspace picker (multi-workspace only) plus global search; model and MCP chips move into the chat composer and run panels; `TopContextBar.razor` retired; Projects nav group removed. New `compose` icon is already in the registries. **Done 2026-12-11:** `ProjectSidebarTree` and the project-aware `SessionSidebarService` (pins, visible projects) in Runtime with tests; `SessionListItem.ProjectId` end to end; `TopBar` (workspace picker + global search), `ChatContextChips` (model and integrations at chat/agent level), the Chat | Agents `AppNav`, project-based `Sidebar`, `AgentsSidebar`, `RailLists`, the project-and-folder `SessionMoveDialog` with the widening confirm, `ProjectCreateDialog`; `TopContextBar.razor` retired; new chats filed in the selected project. Checked in a running Web app (first-run, create project, folders, move, Agents mode). **Left for slice 4:** project page (name click opens it), bulk select, full-pane first-project explainer, `G` shortcuts, artifacts/memory in search.

**Slice 4 — Web pages.** Project page (tabs, settings, members, Team/Private with the Lead-only confirm, delete warning), merged Workspaces page (two tabs), first-project onboarding, New project and Move dialogs (with the widening confirm), command-palette entries, shortcuts sheet. **Done 2026-12-11:** `/projects/{id}` (conversations, artifacts, documents, memory, settings with the Lead-only Team ↔ Private confirm, members, archive, delete warning from `GetDeleteImpactAsync` + `ProjectArtifacts`), the `/projects` list, one Workspaces page with two tabs (`WorkspaceMembersPanel`), the first-project explainer on the empty chat, project entries in the `Ctrl K` palette, the `?` shortcuts sheet; shared `ProjectArtifacts` in Runtime (also used by the server delete route). Checked in a running Web app. **Deviations from the mock:** the Conversations/Artifacts/Documents/Memory tabs are tables, not list + detail panes; teammates' Shared conversations are listed but only their author can open them; project instructions and default model/agent are not in Settings yet (no consumer for them in the runtime); the Move dialog is the picker built in slice 3. **Left:** bulk select and the `G` sequences (slice 6).

**Slice 5 - Desktop. Done 2026-12-11.** The Desktop app now matches Web: project-based sidebar (All conversations, projects with lock for private, folders, dated Recent, ⋯ menu with Open project page / Pin), Chat | Agents toggle with the New chat / New agent row (Ctrl N), top bar = workspace picker (more than one workspace) + search that opens the palette, model and integrations chips in the chat composer and agent/team Run panels, project and folder Move picker with the widening confirm and drag onto projects, New project dialog, project page (Conversations, Artifacts, Documents, Memory, Settings with the Lead-only Team/Private confirm, members, archive, delete warning), Projects list with Archived, Workspaces as two tabs under Admin, palette "Go to" entries, shortcuts sheet, first-project explainer on the empty chat; new chats and folders go into the selected project. Covered by headless render and view-model tests in `DesktopProjectSidebarTests`. **Not checked in a running Desktop app** (no UI automation here); do that in the final UAT. Deviations: the sidebar has no bulk select yet (slice 6).

**Slice 5 — Desktop.** The same sidebar, top bar, project page and dialogs in Avalonia (`SidebarViewModel`, `AppNavViewModel`, `MainWindow.axaml`, `ProjectsViewModel`, `WorkspacesViewModel`, `CommandPaletteViewModel`), sharing the Runtime logic.

**Slice 6 — Polish and docs.** Keyboard sequences (`G P`, `G M`, `G A`, `G H`, `/`, `?`), Agents-mode sessions grouped by status, README counts, CHANGELOG, design README "shipped" note, final UAT on `development`. **Done 2026-12-11:** `G` sequences on Web (`G P` palette, `G M` move the open conversation, `G A` Chat ↔ Agents, `G H` Home; only when not typing; listed in the `?` sheet), bulk select in the Web sidebar (Select, then Move to a project / No project or Delete; a move that would widen who can read a conversation is skipped and counted, to be moved one at a time with the confirm), Agents-mode sessions by status on Desktop (Web already had them), README test count (2,745). Checked live in Web: `G A` switches the rail, `G P` opens the palette, Select shows. Desktop was checked only through headless tests, not a running window. **Phase 149 complete** apart from: project instructions and default model in Settings (no runtime consumer), artifacts and memory in global search, Postgres/remote storage for the new folder and move members (Phase 134).

**Order and risk.** Slices 1–2 carry the data risk (migration, access rules) and are the only ones that can lose data, so they get the most tests; slices 3–5 are UI over those services. Web ships before Desktop within the release, but the phase isn't done until both match the mock.

### Cautions to attend to

- **Data migration:** existing folders must map into projects without loss. Migrations are additive and backwards-compatible (never edit existing V0XX files); noted in CHANGELOG. Postgres parity is tracked under Phase 134.
- **Privacy and permissions:** per-record privacy (Phase 98/123), workspace membership and admin-only items must carry over; moving a conversation into a shared project must not widen who can read it — require an explicit confirm.
- **API and SDK:** session-folder routes and SDK types are public; keep them working (deprecate, don't remove) and update the SDK counts and docs.
- **Reference risk:** do not copy another product's layout or branding; take ideas only, after step 1.

### Acceptance criteria
- [x] Reference (OvertChat) reviewed and decisions recorded — 2026-12-11; folders stay inside projects
- [ ] One container model documented; existing folders migrate with no data loss
- [ ] Project page, workspace picker and reduced nav shipped on Web and Desktop
- [ ] Moving a conversation never changes its privacy without confirmation
- [ ] Empty-state onboarding for a first project, and keyboard shortcuts for switching and moving, on Web and Desktop
- [ ] Chat | Agents toggle on Web and Desktop with the agent library intact; only a Lead can switch Team/Private; conversations stay private per person under the existing Private flag
- [ ] Tests for migration, move rules and permissions; docs, CHANGELOG, mocks updated

### Relationship to other phases
- **Phase 133** (conversation folders), **Phase 145** (multi-user Web), **Phase 89** (Command Center), **Phase 134** (Postgres parity), **Phase 124** (file access controls).
- Chat composer picker (planned, unscheduled) belongs with this work's chat changes.

---

## Phase 150 — Generative UI on OpenUI (charts, tables, forms, conversation surfaces)

**Status:** Proposed (2026-12-11), awaiting design approval. **Approach decided 2026-12-11: hybrid** — a Web spike on OpenUI's own browser bundle now (charts, forms), with the C# component contract kept aligned with OpenUI Lang so a .NET implementation can replace the bundle later. Based on a review of the open-source OpenUI project (https://github.com/thesysdev/openui, MIT). The openui.com documentation site could not be read during the review, so the language spec and the full component catalogue still need to be read from the docs before design is fixed.

### Why

Sovrant has no charting or rich form rendering in Web or Desktop; agents can only return markdown. OpenUI is an open standard for model-generated UI: a compact, streaming-first language (OpenUI Lang) with a typed component library — Bar, Line, Area, Pie, Radar and Radial charts, tables, forms (Input, Select, checkboxes, radios, switches, slider, date picker, validation), tabs, cards, steps, tool-call/result blocks and a full chat surface — plus light/dark theming. Using it gives us a maintained standard instead of building our own. No graph (node/edge) component was found; workflow/plan diagrams stay a separate item (Mermaid or similar).

### Is there a .NET standard? (checked 2026-12-11)

Yes, but only as a community project, not from Thesys. **DeepForgeTech/openui-dotnet** (MIT, .NET 10, independent of upstream) publishes `OpenUI.Lang.Core` (parse, stream, evaluate, edit, system prompt; no dependencies), `OpenUI.Lang.AspNetCore` (chat endpoint over `IChatClient`), `OpenUI.Lang.Blazor` (renderer) and `OpenUI.Lang.Blazor.Mud` (MudBlazor components), all 1.1.0 (2026-11-16). It claims to pass all 59 program and 12 interaction conformance cases from `thesysdev/openui` (self-reported, not run by us). Thesys merged a docs listing of the Blazor packages (PR #1658) but did not say they reviewed or endorse the code. Maturity is low: ~2k downloads, 2 stars, one org maintainer, no Avalonia renderer found. Its Blazor renderer targets MudBlazor, which Sovrant Web does not use.

**Decision for the design step:** evaluate `OpenUI.Lang.Core` first (run the upstream conformance fixtures ourselves; review the code, licence and dependencies; check it is maintained). If it holds up, use it as the parser/evaluator behind our own renderers instead of writing one; if not, build our own from the upstream spec and fixtures. **Decided 2026-12-11: the renderers are ours and native** — a Blazor renderer for Web and an Avalonia renderer for Desktop, both over the shared parsed tree. Which component library Web's renderer draws with is an open question: we first try our existing Web components and styles, and only adopt MudBlazor (`OpenUI.Lang.Blazor.Mud`, MudBlazor 8.10/9.11) if a component (charts, data grid, date picker) is too costly to build ourselves; MudBlazor would be a new Web dependency, so the decision is recorded here when made. We do not take a hard dependency on a single-maintainer package without a pin and a fallback.

### What ships (to be designed)

0. **Evaluate the .NET implementation** (above) and record the decision. Also read **OvertChat's OpenUI integration** (MIT, https://github.com/yoloyash/overtchat; a Next.js and React Native app that renders OpenUI cards — figures, charts, tables, forms, follow-up buttons — in every client, switched on under Settings → Tools or with `/openui`, keeping a readable text version for copy, speech and search) as a working reference for prompts, allowed components and fallbacks. It is React, so it informs the Web spike and the component contract, not the .NET renderers.
1. **Spike (Web):** mount OpenUI's prebuilt browser bundle in a Blazor component through JS interop, vendored into the Web project (no Node build), rendering charts, tables and one form from a model-emitted OpenUI Lang response.
2. **Allowed component set:** a small, versioned allow-list generated into the system prompt; anything outside it is not rendered.
3. **Form round-trip:** form submissions return through the normal tool/approval path (one shared schema for CLI, Desktop and Web user-input prompts, replacing the per-surface dialogs).
4. **Dashboards:** charts for cost, tokens, run times and success rates on the dashboard and Command Center.
5. **C# implementation (later, replaces the bundle):** a component contract in `Sovrant.Runtime` kept aligned with OpenUI Lang from day one, parsed by `OpenUI.Lang.Core` or our own port, with native Blazor and Avalonia renderers for the supported subset, so Web, Desktop and CLI share one standard. Decide after the spike whether Desktop uses a WebView or the native port.
6. **Pin and document:** exact package versions; docs on supported components and how to add one.
7. **Form-state persistence:** a half-filled generated form survives navigating away and back (kept per conversation and form, cleared on submit or when the conversation is deleted); nothing sensitive is stored in the browser beyond the session, and password-type fields are never persisted.

### Cautions to attend to

- **Telemetry:** OpenUI's `lang-core` sends install telemetry on postinstall unless `OPENUI_TELEMETRY_DISABLED=1` or `DO_NOT_TRACK=1` is set. Vendor the bundle and verify nothing phones home; this conflicts with our privacy positioning if left on.
- **Cloud features off:** do not use OpenUI Cloud prompt assembly, the Gateway (web/image search), observability-cloud or the credit-based dashboard generation. Core, renderers and chat UI are MIT and need none of them.
- **Trust Boundary:** model-emitted UI passes through PII sanitisation, the ethical harness and intent checks; no raw HTML or script; form submissions can never bypass tool confirmation or permission mode.
- **Stack fit:** official renderers are React/Vue/Svelte/Angular/native; there is no .NET, Blazor or Avalonia package, and the React runtime needs React 19 and Zod 4. Keep the island isolated so the Web project stays buildable without a JS toolchain.
- **MudBlazor (open question):** not adopted by default; it would add a dependency and a second visual style to Web and does nothing for Desktop. Decide per component once the native renderer shows what is hard.
- **Third-party .NET package:** `OpenUI.Lang.*` is community-maintained and young; conformance claims are unverified by us. Pin exact versions, vendor or fork if needed, keep a fallback, and review it as we would any dependency that parses model output.
- **Maturity and licence:** some packages are pre-1.0 and release often; pin exact versions, review the licence and notices of every bundled dependency, and record them.
- **Streaming and failure:** half-streamed or invalid UI must degrade to plain markdown, never an error page; forms are disabled while streaming.

### Acceptance criteria
- [ ] OpenUI docs read and component catalogue recorded in the design
- [ ] Spike renders a chart, a table and a form in Web chat from a model response
- [ ] Allow-list enforced; invalid or out-of-list UI falls back to markdown
- [ ] No outbound telemetry or Cloud calls (checked in a network capture)
- [ ] Form submissions go through the tool/approval path; Trust Boundary applied
- [ ] A half-filled form survives navigation and is cleared on submit (no password fields persisted)
- [ ] Decision recorded for Desktop (WebView vs native port) and for the C# port
- [ ] Docs, CHANGELOG, third-party notices updated

### Relationship to other phases
- **Phase 149** (project and navigation consolidation) — independent; both touch chat surfaces.
- **Phase 89** (Command Center) — charts land there first.
- **Phase 58+** (Trust Boundary), **Chat composer picker** (planned) — forms and pickers should share one input model.


---

## Phase 151 — Retire the workspace Owner role (Owner → Admin)

**Status:** Proposed (2026-12-11), awaiting design approval. Raised during the Phase 149 design: "Owner" next to "Admin" is confusing, and workspace owners should simply be admins.

### Why

`WorkspaceRole` has four values — Owner, Admin, Member, Viewer — and the Owner/Admin difference is hard to explain and rarely needed. Having one top role makes permissions, invites and the Workspaces/Users screens simpler, and it removes the need to invent "project owners" in Phase 149.

### What exists today (checked 2026-12-11)

- `WorkspaceRole.Owner` (value 0, highest) is referenced in only a handful of places: `SqliteWorkspaceStore`, `WorkspaceAuthGuards` (Server), `BlazorConfirmationHandler`, `MainLayout.razor` (Web), `WorkspacesViewModel` and `MainViewModel` (Desktop), plus the string `owner` in two seeded document templates (V037). The role helpers compare by enum order.
- `workspace_members.role` stores the role as text (default `member`); the `workspaces.owner_id` column is a separate concept (the creator) and is not the role.
- Public surface: Server routes and the SDK expose role values; the Postgres/Supabase backend (Phase 134) stores the same text.

### What ships (to be designed)

1. **Decide the meaning:** Admin becomes the single top workspace role, with everything Owner can do today. Check for the few things only an Owner may do (e.g. deleting a workspace, removing the last admin) and decide who keeps them.
2. **Migration (additive, backwards-compatible):** existing `owner` rows read as `admin`; the code accepts `owner` on input and maps it to `admin` for a release; never edit existing V0XX files. Add a CHANGELOG note.
3. **Code:** remove Owner from `WorkspaceRole` and its comparison helpers; update the guards, Web and Desktop screens and any wording ("Owner" labels, role pickers).
4. **API and SDK:** accept `owner` for compatibility for one release, return `admin`; update the SDK types and docs.
5. **Safeguard:** a workspace always keeps at least one admin; the last admin can't be removed or demoted.

### Cautions to attend to

- **Permissions must not widen by accident:** audit every place the Owner check differs from Admin before merging them.
- **Postgres parity:** mirror the data change in the Postgres backend (Phase 134).
- **Existing tokens and sessions:** role is read at request time; confirm nothing caches it.

### Acceptance criteria
- [ ] Owner-only actions inventoried and each assigned to Admin or removed
- [ ] Existing owners read as admins with no loss of access; the last admin is protected
- [ ] No "Owner" role left in Web, Desktop, Server routes or SDK (compat input accepted for one release)
- [ ] Tests for migration, guards and the last-admin rule; docs and CHANGELOG updated

### Relationship to other phases
- **Phase 149** (projects) — uses admins and project Leads only; independent of this phase.
- **Phase 145** (multi-user Web), **Phase 134** (Postgres parity).


---

## Phase 152 — Chat and workflow polish (diagrams and message actions)

**Status:** Proposed (2026-12-11), awaiting design approval. Collected from the UI improvement review; two items that fit neither Phase 149 (containers) nor Phase 150 (generative UI).

### What exists today (checked 2026-12-11)

- **Message actions:** Web's `ChatMessage.razor` has "Copy reply", a per-code-block copy button and "Retry" on a failed message; `Ctrl+Shift+C` copies the last code block. I found no regenerate, edit-and-resend, branch, export or share.
- **Diagrams:** no diagram or graph rendering (Mermaid, Graphviz or similar) in Web or Desktop. Orchestration and Workflows pages show lists and status, not graphs.

### What ships (to be designed)

1. **Diagram rendering** — render diagrams from fenced `mermaid` blocks in chat and from workflow/plan data on the Orchestration and Workflows pages (steps, dependencies, who runs what, live status colours). Choose the engine in design (Mermaid is the obvious candidate; check its licence and that it can be bundled without a CDN). Fall back to the source as a code block if rendering fails.
2. **Regenerate** — re-run the last reply, keeping the earlier answer reachable.
3. **Edit and resend** — edit an earlier user message and continue from there as a **branch**, keeping the original thread; a simple way to switch between branches.
4. **Export** — a conversation as Markdown (and optionally JSON), through the existing artifact/document paths.
5. **Share** — decide in design what "share" means for a local-first product: an exported file or a read-only link within a Server/team deployment. Respect per-record privacy and the Trust Boundary; no public links by default.
6. **Both frontends** — Web and Desktop together; the CLI gets `/regenerate` and export if cheap.

### Cautions to attend to

- **Data model for branches:** the transcript is stored per session; branching needs an additive, backwards-compatible change (never edit existing V0XX files; note in CHANGELOG; Postgres parity under Phase 134) and must work with compaction (Phase 148).
- **Cost and side effects:** regenerating or branching re-runs tools; make clear what is re-run, and never repeat side-effecting tool calls without the usual confirmation.
- **Privacy on share and export:** exported content leaves Sovrant's protections; apply PII handling and warn before exporting private conversations.
- **Rendering safety:** diagram source is model-written; render it in a sandboxed, no-script mode and never inject raw HTML.
- **Bundle size and offline use:** a diagram engine adds a JS asset; vendor it, pin the version, and keep Web buildable without a Node toolchain.

### Acceptance criteria
- [ ] Mermaid (or chosen engine) diagrams render in chat and on Orchestration/Workflows, with a safe fallback
- [ ] Regenerate and edit-as-branch work without losing the original thread, on Web and Desktop
- [ ] Export to Markdown works; share behaviour decided and implemented, honouring privacy
- [ ] Tests for branching, compaction interaction and export; docs and CHANGELOG updated

### Relationship to other phases
- **Phase 150** (generative UI) — a model-emitted chart/table is OpenUI's job; diagrams of plans and workflows are this phase's.
- **Phase 148** (compaction), **Phase 133/149** (containers), **Phase 134** (Postgres parity).

## Phase 153 — Screen-by-screen UI modernization

**Status:** Approved (2026-12-12). Mocked in `docs/design/web.html` and `desktop.html` (see "Phase 153" in `docs/design/README.md`); design approved 2026-12-12; Web built 2026-12-12 except as noted under "Web status"; Desktop not started.

### Why
The user pages (Knowledge especially) use a list-and-detail split that suits developers more than everyday users, and most Admin pages centre narrow controls in a wide window. Agents looked plain next to what people expect from a modern app.

### What ships (as mocked)
1. **Shared patterns** — page header (title, count, one primary action), card gallery with filter chips and paging for large sets, a proper table with a row menu, a side drawer for details, a wide tabbed detail panel for rich items (Agents, Orchestration, Workflows, Workspaces, Users, and every Knowledge kind), a responsive settings grid with a sticky save bar, and empty states that offer the next step.
2. **Knowledge** — Skills, Tools, Code Templates, Documents, Memory and Artifacts as galleries with tabbed detail. Managed items stay admin-edited; members get *Use in chat*.
3. **Agents** — role-coloured card gallery, *Chat as* and *Run*, tabbed detail (Overview, Instructions, Tools, Runs); Orchestration and Workflows with starter templates and status chips.
4. **Admin** — Providers as status cards, Users as a table, Workspaces as cards, Governance and Trust Boundary and Diagnostics as multi-column grids, Platform and System Integrations as cards.
5. **Both frontends** — built on Web first, then Desktop, from the same mock.

### Web status (2026-12-12)
- **Built on Web:** shared `PageHeader`, `Gallery`, `Pager`, `SideDrawer` (plus the wide expandable tabbed mode), `TabStrip`, `SettingsPage` (grid and sticky save bar), table styles with a row menu. Skills, Tools, Code Templates, Tool Templates, Document Templates, Documents, Artifacts, Memory (server-side paging), Agents, Orchestration, Workflows, Providers, Users, Governance, Trust Boundary and Diagnostics.
- **Also built:** Workspaces (team workspaces as cards, per-workspace configure in the wide panel; the default-set panel and Members tab unchanged).
- **Also built:** System Integrations (the two database-backend cards side by side on a wide window; the connect, schema and migrate actions are unchanged and were not run against a real Postgres or Supabase).
- **Left as list-and-detail on purpose for now:** Platform Integrations (`Integrations.razor`, 1,271 lines) - its quick-connect and OAuth flows need a provider account to test, so the rewrite waits until it can be exercised.
- **Checked in a running Web app (2026-12-12):** the dark and light themes on History, Skills, Users and Memory, and a 720px window on History and Skills (History hides its Kind and Project columns and scrolls sideways rather than clipping). **Not checked:** the member (non-admin) view, the Documents PDF preview.
- **Paging, decided:** Documents, Tools, Skills and the other Knowledge galleries list registries that are loaded once and cached (a few dozen to a few hundred items), so the gallery pages them in memory. Server-side paging is for lists that grow without bound: Memory and History.
### Desktop status (2026-12-12)
- **Built:** the shared Avalonia pieces in `Controls/` and `Themes/SovrantPatterns.axaml`: `GalleryView` (header, search, chips with counts, responsive card grid, pager, side drawer), `SideDrawer` (Esc, close button and scrim all close it), `GalleryPager`, `AutoGridPanel`, `GalleryPaging` (page, size, total, range text, numbered buttons) and the chip, card, meta-chip and button styles. **Converted:** Skills (with the editor inside the drawer), Tools, Code Templates, Documents (industry chips; fields and Generate in the drawer), Artifacts (runs and files; preview in the drawer) and Memory (Notes, Patterns, Instincts and Summaries as chips; each tab is paged and searched in the store with `IMemoryStore.Page*`, and counts come from the store). **Knowledge is done on Desktop.** Agents (chips; Details / Run / Recent runs tabs and the editor in the drawer), Orchestration (team cards with run-mode chips; drawer for Overview / Members / Run, New team, and Swarm defaults) and Workflows (status chips; drawer for Plan / Journal, New workflow, Run / Export / Cancel) are converted too.
- **Checked in a running window:** Desktop was built and launched against a scratch database and driven with UI Automation; screenshots of Skills (grid, drawer, editor) and Tools (drawer with the parameter table) match the Web layout.
- **Admin converted so far:** Users (table with search, status chips and a row drawer; Disable/Delete hidden for your own account) Providers (cards, with Add provider in the drawer) and Workspaces (team workspace cards; the drawer has General / Members / Providers / MCP tabs and every change saves immediately, with no Save buttons). Governance and Diagnostics already read as settings screens.
- **Not yet converted:** Governance and Trust Boundary (settings grid; every change saves immediately, no save bar), Diagnostics (status summary first), Integrations, and the Phase 154 History page, rail kind icons and project Sessions tab. The wide tabbed drawer (`Rich`) and the settings grid with a save bar are not built yet.
- Users search and paging are client-side (the user list is small); Memory pages in SQL.

### Cautions
- Keep member and admin permissions exactly as today; the mock changes layout, not who can do what.
- Lists that grow without bound (Memory, History) need real server-side paging, not just a paged mock; the cached registry galleries page in memory.
- A cross-app "needs attention" surface is out of scope; it stays on Command Center until designed.

### Acceptance criteria
- [ ] Each screen in the mock is built on Web and Desktop with the same structure (Web: most done, see "Web status"; Desktop: not started)
- [ ] Paging works for lists over one page; filters and search keep working
- [ ] No screen needs horizontal scrolling at a 1280px window; no control stretches across a wide window
- [ ] Tests, docs and CHANGELOG updated

## Phase 154 — One session list (chats, agent runs, team runs, workflow runs)

**Status:** Approved (2026-12-12). Decisions agreed: keep the Chat | Agents switch as a navigation filter only; a run started with no folder is filed in "No project"; existing runs appear in History straight away. Design approved 2026-12-12.

### Why
Chats live in Recent and project folders, agent runs in a separate "Agent sessions" list, and workflow and team runs elsewhere again. A chat "as an agent" and an agent run are the same kind of thing.

### What ships
0. **Data layer (built 2026-12-12)** — V051 adds `sessions.kind` and `sessions.run_status` (stored on the session row because sessions can be on Postgres while runs and workflows stay in SQLite, so kind can't be a cross-store join). Runs already had a conversation row with a project and folder, so no run-table columns were needed: run conversations are now stamped with their kind, mirror their run's status, and are filed in the project and folder they were started from. Postgres mirrors the columns; status mirroring there is Phase 134.
1. **One list** — chats, agent runs, team runs and workflow runs, each with its own icon; runs show a status dot. Each session sits in exactly one project folder or "No project". The list is identical in Chat and Agents modes.
2. **Three sizes, one component** — the rail (project, folder and session tree plus Recent), the project page Sessions tab, and a full **History** page with search and filters (kind, status, project, person, date) and paging. Rail and Workflows "History →" links open it.
3. **Filing runs** — a run started from Agents, Orchestration or Workflows goes to the current project and folder, or "No project".
4. **Folders start collapsed** — projects are collapsed the first time (nothing saved yet) so the session history below them is visible and spacing stays tidy; after that the app remembers each person's open and closed folders. Already how the saved-state code behaves (an empty saved set means collapsed); opening a conversation expands only its own project and folders.
5. **Same menus everywhere** — move, rename, pin, archive, delete and drag-and-drop.
6. **Both frontends** — a shared session item model in the UI layer; Web first, then Desktop.

### Web status (2026-12-12)
- **Built:** the History page (`/history`): search over title and agent, kind chips with counts (Chats, Agent, Team, Swarm and Workflow runs), status, project and date filters, and a pager, all applied in the store (`ISessionStore.PageHistoryAsync`, with an in-memory default for the remote and Postgres stores; SQLite counts, filters and slices in SQL). It lists the signed-in person's own sessions only, so a private session never shows for anyone else - the "person" filter from the mock is therefore not offered. The rail is now one list in both modes (Agents mode adds the library above the same projects, folders and recents); run conversations show a kind icon and a status dot (running, needs review, failed, done) and every list ends in "History →". The project page's Conversations tab is now **Sessions**, with kind icons, status badges and kind chips. Runs are filed where they start: a single-agent run is now stamped as an agent conversation (`RunConversationService.StampAsync`) in the current project, Web team runs pass the project, and `POST /v1/workflows/plan` honours `X-Folder-Id`.
- **Not yet:** Desktop; a folder is not "current" on Web (the rail's scope is a project), so Web-started runs file at the project's top level; History has no person filter; its search is over titles and agent names, not message text.

### Cautions
- **Data model:** done as V051 (see item 0); the rest of this phase is UI and the History query. Additive, backwards-compatible migration only (never edit existing V0XX files; note in CHANGELOG; Postgres parity under Phase 134). Existing runs stay in "No project".
- Respect per-record privacy: a private session stays private in History and search.
- Large histories need server-side paging and search.

### Acceptance criteria
- [ ] One list component renders all four kinds in the rail, the project tab and History (Web: rail, project tab and History share the kind icons, labels and status vocabulary but are three views, not one component; Desktop: not started)
- [ ] A run started from a library page lands in the current folder
- [ ] Grouping, filtering and filing covered by tests; migration additive and noted in the CHANGELOG
- [ ] Docs updated; Web and Desktop behave the same

### Relationship to other phases
- **Phase 149** (containers and navigation), **Phase 153** (UI patterns), **Phase 134** (Postgres parity).
