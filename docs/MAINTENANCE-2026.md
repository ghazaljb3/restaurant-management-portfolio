# December 2026 AI-assisted portfolio maintenance

## Original work

This remains Ghazal Jabareen's 2022 high school Software Engineering capstone: C#, Windows Forms, .NET Framework 4.7.2, Microsoft Access, four login roles, restaurant account administration, a cart, and order history. The original solution, form layouts, class identities, and domain models were retained. The maintenance pass did not replace the application with a new project or framework.

Maintenance and export preparation in December 2026 were AI-assisted using OpenAI Codex. The original 2022 capstone is the author's work; these later changes are recorded separately so readers can distinguish the school project from maintenance.

This standalone `restaurant-management-portfolio` repository starts with a fresh initial commit. The original private archive and its history were left unchanged and were not imported. Commit dates in this repository describe maintenance/export activity, not when the original capstone was written. It was prepared for public portfolio use while remaining private initially.

## Changes made now

- Replaced concatenated values in every active database query with ordered OleDb parameters. Dates and numeric values are passed with their database types.
- Replaced the shared, leaky connection/reader helper with short-lived, disposed connections, commands, and adapters. Removed swallowed database errors and duplicate read queries.
- Replaced plaintext password persistence with salted PBKDF2 hashes; masked password input and removed password/hash display from profiles and staff lists.
- Fixed silent bad-password failures and delivery login querying the worker role first. Successful login clears stale session roles; logout clears session state.
- Added required-field, length, range, date, and account-ID validation, including pasted numeric input and overflow. Stable IDs preserve relationships.
- Added manager checks for administration, own-account checks for profile edits, customer-scoped history and deletion, and read-only hourly pay for workers and couriers.
- Fixed checkout inserting the same order twice. A single transaction now inserts one order header and all product lines, obtains the order ID from the same connection, and rolls back on failure. Catalog prices determine the total; repeated products represent quantities.
- Fixed totals after clearing/removing the last cart item, read-only grid state, and missing worker/courier handling.
- Fixed catalog deletion using a column index instead of the selected product ID, and refreshed the catalog after additions.
- Clamped record navigation after deletions and disposed removed controls/images. Corrected the worker profile opening a courier profile.
- Fixed add dialogs closing a new unused form rather than themselves. Corrected manager insert columns and the order/line lookup field names.
- Fixed the form lifetime so navigation closes the previous form and the process exits when the last form closes.
- Added descriptive window captions, which were missing from the original role and welcome forms.
- Removed unused Bunifu and NavigationMenu references, obsolete package declarations, and machine-specific assembly paths. The forms already used standard Windows controls. No vendor code was recreated or redistributed.
- Replaced the database with a fresh fictional seed, widened password fields, added consistent keys, and documented the schema and generator.
- Removed standalone product photos, logos, icons, and embedded bitmap resources with undocumented provenance. Added simple original code-drawn demo placeholders and regenerated screenshots.
- Rewrote setup and demo instructions; added an audit report, database notes, regression runner, and an export tool that excludes history and generated artifacts.

## Deliberate limits

The original naming and fixed-size form layout remain. No ORM, network service, new UI framework, production identity system, or new licensing terms were introduced. Source fixes are intended to support a local educational demonstration, not a production restaurant deployment. Historical third-party artifacts and the original Git history are excluded from this standalone repository. They remain only in the separate private archive.
