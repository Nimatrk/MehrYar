# Source register and authority

**Snapshot:** 2026-12-05. The user explicitly designated the Word document as the main document we will work on. Earlier archives are secondary, not approved replacements. Files were reopened for inventory and selected source checks in this documentation build. Earlier analytical findings are consolidated, not newly certified line-by-line audits.

| ID | Input | Authority / contents | Review limits |
|---|---|---|---|
| SRC-001 | `مخصوص تیم توسعه- مهریار.docx` | Primary business specification; Persian, operational requirements and نو آفرید appendix; 2,087 Word paragraphs including empty | Prior detailed analysis; reopened and extracted numbered paragraphs, checked selected source anchors; no new page-by-page visual audit or exhaustive requirement normalization |
| SRC-002 | `full_project phases.rar` | Secondary UI specification and prototype archive; 17 Markdown specs and 17 HTML prototypes | Re-extracted 34 files; previous analysis covered all phase headings/common rules and selected details; no browser execution or exhaustive UI verification |
| SRC-003 | `Mehryar_docs(1).rar` | Secondary technical draft; 117 Markdown files; 73 actual phase task files | Re-extracted, counted tasks, reviewed selected discrepancies; snippets not compiled; no CI, codebase or deployments provided |
| EVD-001 | `Pasted text(1).txt` | Terminal evidence for final M0.4 checks | Actual text records console build/run, EF/Npgsql restore/build, trusted HTTPS, Rust update/run and npm metadata |
| EVD-002 | Conversation terminal outputs | Earlier system, Git, .NET, Go/Rust, Node, Docker/IDE and repo initialization evidence | User-supplied output; not remote execution by assistant; summarized without raw user email, certificate thumbprints or private logs |
| DEC-EVD | Explicit approval messages | GOV-01–08, DEC-001–015, STR-001–015 and MehrYar PROP-001 | All confirmed in conversation; implementation status separate |

## Identification (SHA-256)

| Source | SHA-256 |
|---|---|
| SRC-001 | `58819075f311617d04ff375e07676dbb33b02afbda20cadb2e311a2cfeb9e3bf` |
| SRC-002 | `e54170c7536f069ba1079e2fad84bd6de47f8ae5a51b6643eb2d68b8efeacf48` |
| SRC-003 | `9f20dad47aa039f066c947df05ba6ae3e71bc1a18e3835e19b41282eff51d168` |
| EVD-001 | `b8c2d0a7e3b56773040d617f0b527fbba03a4136775ebf5daf1d15d8348f4113` |

## Source hierarchy and change handling

Preserve originals, register versions/hashes, and link requirements to precise anchors. Do not resolve contradictions simply by selecting the newer archive. Primary document may contain mutually inconsistent clauses; the process owner must approve a clarification. Earlier draft's assertion of 100% readiness is not evidence. Derived `REQ`, `INV` and risk IDs are working references, not a fully signed requirements baseline. [Source inventory](source-inventory.md) records exact relative file names and appendix heading anchors. Paragraph references in this package use 1-based Word paragraph indexes including blank paragraphs; not page numbers or the appendix's own extracted-line references.

## Missing or not independently verified inputs

- Referenced earlier versions of the development Word document (including `مخصوص تیم توسعه- مهریار-3.docx` in the AI appendix and `مخصوص تیم توسعه- مهریار-6.docx` in secondary materials), current-system requirements/defects document, menu JSON or source UI definitions referenced by drafts.
- Instructor compensation formula PDF, actual bank export/reconciliation examples, accounting rules and precise withdrawal/transfer treatment.
- Actual contracts/API schemas and sandbox access for Jibit (جیبیت), Pishgam Rayan (پیشگام رایان), payment gateways, bank and LMS integrations.
- Authoritative role/action/scope matrix, data classification and retention policy, legacy DB/schema/migration requirements, actual certificate templates, institutional production SLOs and capacity.

Do not treat absent reference files as empty requirements. Request the specific missing evidence at its implementation gate. Do not commit raw confidential files or use real learner/financial data in development until access, retention and repository privacy are approved.
