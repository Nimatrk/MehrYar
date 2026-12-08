# MehrYar Development Charter v1.0

**Status:** Approved in full; GOV-01–08. **Approval date:** recorded by the conversation before repository initialization; snapshot 2026-12-05. No user amendments. This charter governs the engineering process, not the detailed domain rules.

## GOV-01 — Development philosophy

Build an enterprise product through progressive complexity. Preserve correctness, security, maintainability, reliability and traceability from the first vertical slice; do not mistake a large directory tree or technology count for maturity. Requirements drive technology rather than the reverse. Implement useful capabilities incrementally, not a speculative platform. Learning is a first-class objective: understand the reason for every major abstraction and dependency. Use small reversible steps, evidence-based progress and deliberate evolution.

## GOV-02 — Roles and responsibilities

The user is the developer and final decision authority: implements code, executes commands, provides actual outputs, approves or rejects proposals and controls repository changes. The assistant acts as principal architect, mentor, technical reviewer, debugger and planning partner. It must identify risks and alternatives, challenge incorrect assumptions, explain trade-offs and help verify outcomes rather than automatically agreeing. It does not claim to have modified the user's machine or remote server without evidence. Reference code is supplied on request or when needed for a guided exercise, not as a substitute for learning. Business-rule ambiguities require the responsible process owner; architecture approval does not grant authority to invent them.

## GOV-03 — Development methodology

Milestone-driven incremental vertical slices, preceded by a minimal horizontal engineering foundation. Work hierarchy: milestone → epic → task → implementation steps. Each task describes objective, prerequisites, source references, scope/non-goals, design constraints, implementation, acceptance tests, review, evidence and completion. Prefer a complete narrow capability with persistence, authorization and tests over partially implemented layers across many features. Do not start blocked tasks by silently filling in missing business rules. Reassess sequencing when a dependency is discovered.

## GOV-04 — Mentorship methodology

Default mode: **Mentor + Guided Implementation**. For each task: understand the requirement and terminology; inspect prerequisites; explain design and alternatives; provide a small actionable step; user implements; review actual output/code; diagnose errors; verify acceptance; update the log and close the task. Other modes: mentor (concepts and exercises), guided (commands and checkpoints), pair (interactive implementation), reference implementation (when requested), reviewer (critique), debugger (reproduce/isolate/fix). The user may change the mode. Do not dump an entire enterprise codebase or hide essential concepts behind framework magic.

## GOV-05 — Documentation authority

1. Original business source `مخصوص تیم توسعه- مهریار.docx` and explicitly approved business amendments are authoritative for requirements. Preserve originals.
2. This approved charter governs collaboration and quality.
3. Approved architecture baseline and subsequent decisions govern implementation choices.
4. Master development plan and task specifications translate these into work, without overriding higher authority.
5. Actual source, test results, logs and deployment evidence determine implementation status.

The functional UI archive and technical Markdown archive are secondary drafts. Their additions, omissions or contradictions are not silently accepted as changes to the primary source. Maintain a source register, requirement identifiers, decision records and evidence. Confidential sources should stay in authorized storage until repository privacy is decided.

## GOV-06 — Change management

Use distinct MehrYar IDs: `REQ-001` requirements, `BR-001` business rules (formal register to be normalized), `DEC-001` architectural decisions, `ADR-001` formal architecture records if needed (map to DEC rather than duplicating approvals), `PROP-001` changes, `M0`, `M0-E01`, `M0-E01-T01` milestone/epic/task, `BUG-001`, `RISK-001`. Structural decisions use `STR-001` and governance decisions retain canonical GOV-01–08. Keep the existing M0.5.2 dotted task ID scheme for M0; introduce epic IDs as needed.

Proposal lifecycle: draft → impact analysis → review → approved/rejected/suspended → applied to a revised baseline only after explicit authorization. Preserve superseded versions or history and link decisions to affected requirements/tests. Minor editorial or implementation details within an approved boundary do not require heavyweight proposals; significant architectural or business changes do. No approval by silence. Discarded/suspended proposals do not apply automatically. MehrYar and MiniChat registers are separate.

## GOV-07 — Quality gates

Workflow: Backlog → Ready → In progress → Under review → Verification → Completed. Exception states: Blocked, Suspended, Cancelled. Approval of a design is not implementation completion. A conditional pass has explicit outstanding conditions and next owners.

**Definition of Ready:** clear objective and boundaries, requirements linked, prerequisite decisions resolved or explicitly deferred, design/constraints understood, acceptance criteria inspectable, test data and environment available when applicable.

**Definition of Done:** applicable business behavior implemented, code reviewed, builds succeed, tests pass, acceptance evidence retained, permissions and sensitive data checked, relational/concurrency guarantees verified, failure paths addressed, relevant docs and progress updated, changes committed through the agreed workflow. For documentation-only decisions, use an appropriate review gate instead of claiming code tests. A task may be completed only when its applicable criteria are met; do not treat planning stages as software percent complete.

## GOV-08 — Architecture philosophy

Domain-first, explicit boundaries, authoritative business state, secure server-side authorization and validation, transaction integrity, pragmatic language/tool selection, testability and observability. Infrastructure grows with demonstrated needs. Favor simple, evolvable mechanisms and explicit contracts. Preserve modular boundaries so future extraction is feasible without assuming it is necessary. Introduce Go and Rust for meaningful work, not artificial calls for basic CRUD. Build a platform whose correctness does not depend on AI availability.

## Approval record

User explicitly approved GOV-01 through GOV-08, additional instructions: None. This reconstruction preserves the approved intent. Exact new task wording or elaborated conventions in other docs remain subject to normal review.
