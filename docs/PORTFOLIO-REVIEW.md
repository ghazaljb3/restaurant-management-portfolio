# Standalone portfolio review — December 2026

## What this repository contains

`restaurant-management-portfolio` is a standalone export of Ghazal Jabareen's original **2022 high school Software Engineering capstone**, prepared for public portfolio sharing. The original C#/Windows Forms/.NET Framework 4.7.2/Microsoft Access application remains its foundation.

Security, reliability, demonstration-data, asset, documentation, and test improvements were made with **AI assistance from OpenAI Codex in December 2026**. The [maintenance notes](MAINTENANCE-2026.md) distinguish these later changes from the author's school work.

This repository is initially private. It has a new initial commit containing only the reviewed current snapshot. **The original archive's Git history is not imported.** The original repository remains separate, private, and unchanged by the standalone-export preparation.

## Included and excluded content

Included:

- The original solution, forms, domain models, and maintained repository classes
- A freshly generated fictional Access database and its schema/generator
- Independent demo branding, code-drawn artwork, and current application renders
- Build/setup instructions, documented demo accounts, and regression tests

Excluded from both this snapshot and its new Git history:

- Original archive commits, branches, tags, pull requests, and `.git` objects
- Historical databases, audit copies, school submission reports, and local metadata
- Historical third-party logos, photos, icons, and branded screenshots with undocumented provenance
- Build output, executables, libraries, debug symbols, packages, and editor state

`EXPORT-MANIFEST.json` records SHA-256 hashes of the source snapshot before the fresh Git repository is initialized. It excludes itself and generated/local files. New Git metadata is created locally only for this standalone repository; it is not copied from the original.

## Security and reliability maintenance

| Area | Maintained behavior |
| --- | --- |
| SQL | Ordered, typed OleDb parameters replace concatenated user values |
| Connections | Short-lived disposed connections, commands, and adapters; failures reach the UI error boundary |
| Authentication | Salted PBKDF2-HMAC-SHA256 hashes; masked input; no profile/list password disclosure |
| Login and sessions | Correct role-specific lookup, generic failure feedback, and cleared sessions on login/logout/shutdown |
| Authorization | Manager administration; own-account profile edits; customer-scoped order lookup/history/deletion |
| Validation | Required fields, lengths, integer ranges, typed dates, stable account IDs, and read-only employee pay |
| Ordering | One transaction for one header and all lines; database-derived pricing; repeated products preserved; rollback on failure |
| Cart/catalog | Correct empty-cart totals, protected grid values, selected-ID deletion, and refreshed catalog data |
| Navigation/lifetime | Clamped record indices, correct profile controls, disposed controls/images, one active navigation form, and shutdown after the last form closes |
| Build | Unused proprietary control references and machine-specific assembly paths removed |

## Data and credentials

The author confirmed that all original school database records were fictional test data. No confirmed personal records or live secrets were identified in the prior review. This export nevertheless uses a completely fresh database created from the documented schema, with `Demo` names, `*-demo` IDs, short non-contact phone placeholders, published demo passwords stored as salted hashes, and a documented fictional birth date.

The included MDB has eight user tables: five accounts across four roles, four menu products, two orders, three order lines, and one branch. No historical records, saved queries, Access forms/reports/modules/macros, or user-defined summary metadata were copied. The database generator never reads the original MDB. See [database notes](DATABASE.md).

The deliberately published demo passwords are not secrets and must not be reused for real accounts. Password hashing does not make a writable local MDB or an editable desktop process a production security boundary.

## Verification and evidence

The reviewed code snapshot passed the following checks during AI-assisted December 2026 maintenance:

- Full-framework Visual Studio MSBuild **Debug and Release builds**, with no warnings/errors in the final output
- **99 regression checks** against a disposable database copy
- Salted hashes, malformed/plaintext hash rejection, input validation, SQL-injection-like lookups, apostrophe round trips, duplicate IDs, all account CRUD paths, and locale-safe dates
- Customer order isolation, foreign-key constraints, repeated cart products, empty/stale carts, one-header checkout, and child/header deletion
- A forced second-line insert failure verifying rollback of the previously inserted header and first line
- Masked login fields, hidden profile passwords, immutable IDs, read-only employee pay, protected cart values, totals, and history bindings
- A real WinForms message-loop test covering all four successful login handlers, logout/back navigation, one open form per stage, final-form shutdown, and cleared role state
- Fresh database generation through the installed 64-bit DAO/ACE engine
- Five programmatic application renders, visually checked for layout and fictional content

For standalone preparation, the application/test sources, seed MDB, and images are checked against the reviewed export. Documentation is updated for this repository's independent identity and AI-assisted maintenance. The source snapshot is also built independently, and its manifest, local documentation links, XML resources/configuration, and excluded-file inventory are validated.

The installed `dotnet msbuild` route failed on legacy WinForms resource generation; use the documented full-framework MSBuild route. Direct OS pointer/keyboard testing could not be verified through the desktop automation helper; the message-loop/event-handler tests and actual form renders provide the verified UI coverage. Initial setup and test-harness errors were resolved before the passing maintenance checks.

## Remaining limitations

- This is a local educational demonstration, not a production restaurant deployment. It has no production identity service, account lockout, encrypted database, deployment hardening, or payment processing.
- Integer phone/price models and fixed-size legacy forms remain. International phone formatting, fractional money, broad assistive-technology support, resizing/high-DPI behavior, and multi-user concurrency have not been comprehensively tested.
- Verified with the installed 64-bit Access provider on Windows. Clean-machine installation, 32-bit providers, Jet 4, other provider versions, and other Windows versions remain unverified.
- Rebuild/reset can replace the output database copy. Use fictional, disposable data. Referenced accounts/products cannot be deleted while orders use them.
- No new source-code license was selected during maintenance. License choice remains with the author.
- The source review and regression suite do not constitute an independent penetration test or legal clearance of historical material in the separate archive.

## Publication assessment

This standalone snapshot is prepared for public educational portfolio use with the limitations above. The historical-asset issue in the separate archive does not carry into this new repository: those files and the original Git history are excluded.

**Keep this repository private initially.** Creating and uploading the standalone repository is authorized; making it public is a separate owner decision and is outside this preparation step. The separate original repository remains private and is not modified.
