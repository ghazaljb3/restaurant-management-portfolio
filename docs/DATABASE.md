# Demonstration database

The checked-in `src/burgerKing/BurgerKing.mdb` is a new Jet 4-format file created during the AI-assisted December 2026 maintenance pass. It was generated from `scripts/demo-schema.sql`, without copying the historical MDB. This avoids carrying old unused pages, saved queries, or Access metadata into the clean version.

The author confirmed that **all original school database records were fictional test data**. The new seed makes that intent explicit with `*-demo` IDs, `Demo` names, non-contact integer phone placeholders, and published demo passwords stored as salted hashes. No claim is made that the original fictional passwords were live credentials.

## Tables

| Table | Seed rows | Purpose |
| --- | ---: | --- |
| `Admins` | 1 | Manager demonstration account |
| `Workers` | 1 | Worker assigned to demo orders |
| `DeliveryMen` | 1 | Courier assigned to demo orders |
| `Customers` | 2 | Separate customers for history isolation |
| `Products` | 4 | Generic fictional menu |
| `orders` | 2 | One order per customer |
| `median (orders - products)` | 3 | Order lines, preserving original table name |
| `branches` | 1 | Branch linked to the demo manager |

All account birthdays are the fictional date 2000-01-01. Account IDs are stable identifiers, not government or student IDs. Values `1001`, `2001`, `3001`, `4001`, and `4002` are phone placeholders, not contact numbers. Menu prices and calories are illustrative.

## Schema compatibility

Original model, field, and table names remain wherever the application used them. Password fields are text of length 255 to accommodate the hash format. The new `branches` table supports the existing `branchesDB` class; the historical database did not contain this table. Order lines have an added auto-number primary key so repeated instances of one product can be represented as separate rows.

Foreign keys connect orders to customers, workers, and couriers; order lines to orders and products; and branches to managers. Deleting a referenced account or product fails and is reported to the user. Account IDs cannot be changed through profile editing. Deleting an order removes its lines and header in one transaction.

The eleven historical Access saved queries were not called by the application. Several referenced removed `Age` or `Protein` columns. They remain only in the separate private archive and are not part of this repository or its history. The clean seed has no saved queries, forms, reports, macros, modules, or user-defined summary metadata.

## Passwords and access

New accounts and profile updates use PBKDF2-HMAC-SHA256 with 210,000 iterations, a random 16-byte salt, and a 32-byte derived key. The stored format is `PBKDF2-SHA256$iterations$salt$key`. The verifier rejects plaintext legacy passwords and malformed hashes. No legacy password migration is attempted; use the new seed.

Managers administer staff and products. Customers access their own profiles and orders. Workers and couriers edit their own profiles while their hourly pay remains read-only. These are application-level checks in a local desktop demo; a person who can edit the Access file or modify the process can bypass them. The MDB is not encrypted, and demo passwords are deliberately documented.

## Operational limitations

- Run from a writable folder; the database lives next to the executable.
- Do not share an output MDB between multiple running instances during demonstrations.
- Phone values and money retain the original integer model. Leading phone zeroes, international formatting, fractional prices, tax, and payment processing are outside scope.
- Checkout reprices from the catalog and rejects a stale cart total. A worker and courier must exist.
- Rebuilding or copying a newer seed can reset the output copy. Keep all data disposable.
- `New-DemoDatabase.ps1` needs the installed Access DAO engine and a matching ACE provider. It refuses to overwrite any existing output path and may leave a partial file if creation fails; choose a new path after resolving the error.
