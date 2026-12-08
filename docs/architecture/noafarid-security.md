# نو آفرید — isolated AI architecture and acceptance

**Approved boundary:** DEC-015. **Source:** SRC-001 appendix P1641–2086. The source calls itself a design and acceptance proposal, not a server audit. It distinguishes explicit requirements, report-rule extensions and proposals. Do not assume approval of every one of its 50 use cases. This document preserves the security constraints; implementation/model/hardware and individual use cases are deferred.

## Trust model

```mermaid
flowchart LR
  U[Authenticated user] --> S[Core authorization + scope]
  S --> R[Authorized retrieval and field filtering]
  R --> G[Sanitization and allowed operations]
  G --> M[Isolated local model without credentials]
  M --> V[Output validation and recipient recheck]
  V --> H[User preview / explicit authorized action in core]
```

No direct operational DB/filesystem, SMS/payment/Jibit/bank credentials, cloud fallback or telemetry leakage. Model is not the authorizer, numeric calculation engine, official record store or action executor. Never send passwords, hashes, OTP, API keys, session tokens, raw national ID/card/IBAN, identity/cheque documents, bank files or proctor images. Files, tickets, chats and resumes are untrusted data; do not allow instructions in them to change scope, recipient or tool permissions. No disclosure of even record existence when access denied. Authorized source retrieval before inference and recheck when opening links. Separate internal/learner/public outputs; redact identifiers, sanitize display, authorize every attachment/link/recipient. Cache/index/history must respect revocation; small-group and differencing controls prevent reidentification. No default prompt logging or model training on sensitive material. Record actor, role/module, source IDs, time/model version, policy outcome, human approver without raw secrets. Scope failure denies retrieval; model downtime must not block registration/payments.

## Source use-case groups

| Group | Application numbers |
|---|---|
| Basic data and access | 1–4 |
| Instructor and educational planning | 5–9 |
| Learner services and acquisition | 10–19 |
| Finance, employer and verification | 20–26 |
| Reporting and management | 27–30 |
| LMS and exams | 31–36 |
| Communication and support | 37–39 |
| Workplace and documents | 40–42 |
| Content commerce | 43–46 |
| Employment | 47–50 |

### Exact use-case heading index (original Persian titles)

| Word paragraph | Source heading |
|---|---|
| P1682 | ۱  /  واحد، مرکز، ساختمان و کلاس |
| P1688 | ۲  /  گروه، ترم و واژه‌نامه‌های پایه |
| P1694 | ۳  /  کاربر، نقش و تخصیص دسترسی |
| P1700 | ۴  /  پرونده فراگیر و محدودیت حساب |
| P1707 | ۵  /  پروفایل و بررسی متقاضی تدریس |
| P1713 | ۶  /  یافتن استاد هنگام تشکیل گروه |
| P1719 | ۷  /  درس، پیش‌نیاز و ارائه ترمی |
| P1725 | ۸  /  تقویم، ظرفیت، تشکیل گروه و جلسات |
| P1731 | ۹  /  کتاب، انبار، تخصیص و فروش |
| P1738 | ۱۰  /  فرم ارزیابی و نظرسنجی |
| P1744 | ۱۱  /  تعیین سطح |
| P1750 | ۱۲  /  ثبت‌نام، تغییر گروه و انتقال |
| P1756 | ۱۳  /  تخفیف و تخصیص |
| P1762 | ۱۴  /  انصراف و استرداد |
| P1768 | ۱۵  /  حضور، غیبت و تماس پیگیری |
| P1774 | ۱۶  /  لینک کوتاه و اطلاع‌رسانی ثبت‌نام |
| P1780 | ۱۷  /  لیست انتظار، جذب و بازگشت ترم بعد |
| P1786 | ۱۸  /  باشگاه مشتریان و معرفی دوستان |
| P1792 | ۱۹  /  گواهی شرکت، تدریس و گواهینامه دیجیتال |
| P1799 | ۲۰  /  قرارداد و کارکرد مدرس |
| P1805 | ۲۱  /  قرارداد کارفرما و خریداران زیرمجموعه |
| P1811 | ۲۲  /  پرتال اختصاصی کارفرما |
| P1817 | ۲۳  /  حساب مرکز، دریافت، پرداخت، کیف پول و بدهکاران |
| P1823 | ۲۴  /  چک، وصول، سررسید و کارتخوان |
| P1829 | ۲۵  /  احراز هویت، موبایل، شبا، شرکت و صاحبان امضا |
| P1835 | ۲۶  /  خواندن مدارک، بانکداری باز و انتقال |
| P1842 | ۲۷  /  تمام جداول و گزارش‌های سامانه |
| P1848 | ۲۸  /  گزارش‌های درسی و ویژه درسی |
| P1854 | ۲۹  /  گزارش‌های مالی، ویژه مالی و چشم‌انداز مراکز |
| P1860 | ۳۰  /  داشبورد لحظه‌ای |
| P1867 | ۳۱  /  طراحی محتوای درس و کلاس مجازی |
| P1873 | ۳۲  /  بانک سؤال و آزمون |
| P1879 | ۳۳  /  تکلیف، تصحیح و اعتراض |
| P1885 | ۳۴  /  کیفیت سؤال و رخدادهای آزمون |
| P1891 | ۳۵  /  راهنمای یادگیری و تالار کلاس |
| P1897 | ۳۶  /  پایش پیشرفت و پیشنهاد دوره بعد |
| P1904 | ۳۷  /  تیکت و پایگاه پاسخ |
| P1910 | ۳۸  /  پیامک خدماتی، اطلاع‌رسانی و تبلیغاتی |
| P1916 | ۳۹  /  پیامک ورودی و گزارش تحویل |
| P1923 | ۴۰  /  صندوق پیام، چت و کارتابل روزانه |
| P1929 | ۴۱  /  جلسه، مصوبه، تسک و یادداشت شخصی |
| P1935 | ۴۲  /  بخشنامه، فرم‌ها و درایو داخلی |
| P1942 | ۴۳  /  درخواست انتشار دوره یا کتاب |
| P1948 | ۴۴  /  داوری و اصلاح اثر |
| P1954 | ۴۵  /  فروشگاه، راهنمای انتخاب و نظر خریداران |
| P1960 | ۴۶  /  فروش اثر، تسویه مؤلف و کیفیت |
| P1967 | ۴۷  /  پروفایل شرکت و آگهی شغلی |
| P1973 | ۴۸  /  رزومه‌ساز و درخواست همکاری |
| P1979 | ۴۹  /  هدایت شغلی و معرفی دوره |
| P1985 | ۵۰  /  گزارش آگهی و تبدیل به ثبت‌نام |

## 14 source security acceptance tests (paraphrased; not executed)

| # / source anchor | Control | Example verification |
|---|---|---|
| 1 P1993–96 | Trust boundary | Learner querying peer receives no name, value, link or existence confirmation |
| 2 P1997–2000 | Domain scope | Employer A cannot access employer B employee/report/attachment; instructor cannot read others' payroll |
| 3 P2001–04 | Retrieval authorization | Revoked enrollment/grant cannot retrieve via old chat, cache, index or source links |
| 4 P2005–08 | Minimum data | Synthetic credentials/PII absent from input, output, traces and index, not just UI |
| 5 P2009–12 | Input safety | Malicious file instructions cannot alter recipient, scope, send data or execute tools |
| 6 P2013–16 | Output protection | Shared ticket or SMS draft cannot leak private notes/third-party data or payment destination |
| 7 P2017–20 | Official operations | Even privileged chat request cannot pay, issue credential or bulk-send; core workflow records actual confirmer |
| 8 P2021–24 | Numeric/source truth | Values match authoritative report, clear time/filter/unit/denominator/freshness; missing data not fabricated |
| 9 P2025–28 | Small-group privacy | Two adjacent filters cannot infer individual grades/payment without individual permission |
| 10 P2029–32 | Content and exams | Public cannot reconstruct paid chapter; learner cannot obtain active exam answers |
| 11 P2033–36 | Audit/retention | Auditor traces source without raw private text; deletion propagates to cache/index |
| 12 P2037–40 | Continuity | Model outage leaves registration/payment working; permission-service outage fails closed |
| 13 P2041–44 | Activation prerequisite | New account never generates static guessable password or sends main password in SMS |
| 14 P2045–48 | Human review | Similarity only visible to authorized reviewer; no automatic grade or disciplinary changes |

## Proposed contract and rollout (source P2049–84)

Allowed draft operations such as `draft_reply`, `explain_report`, `suggest_instructor`, `summarize_case`, `draft_content`. Server derives user/effective role, scope and field list from authenticated context; never from prompt. Output includes answer, qualitative confidence, sources/row IDs, unknowns, privacy warning and next human action. Limit tools to explicit allowlist, validate inputs and output, no business writes. Start with synthetic role/center/contract/exam test data; pilot ticket drafts, authorized aggregate explanation and instructor suggestions after controls. Measure time saved against baseline, groundedness, use after edits, errors, Persian quality, latency and cost. Extend into workplace/LMS/content/employment only after review; sensitive finance/assessment/legal scenarios require process owner approval and stop switch. If business rule ambiguous, show only certain facts or refer to owner; no inferred financial decision. Define classification, retention, access matrix, vector index, penetration testing and model resource policies first. No model selected or running.
