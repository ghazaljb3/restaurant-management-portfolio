# Restaurant Management Portfolio

A C# and Windows Forms restaurant-management application originally built by **Ghazal Jabareen** as a **2022 high school Software Engineering capstone**, with Microsoft Access storage.

The original forms, domain models, repository classes, and four-role workflow remain the foundation of this project. AI-assisted maintenance using OpenAI Codex in **December 2026** fixes security and reliability problems, replaces the sample database and undocumented image assets, and makes the project build without proprietary UI libraries. These improvements are documented separately in [the maintenance notes](docs/MAINTENANCE-2026.md).

This is the **standalone portfolio export** of the capstone, prepared for eventual public sharing as `restaurant-management-portfolio`. It starts with a new Git history and does not include the original private archive's commits or historical assets. The new repository is initially private; publication is a separate owner decision.

### Authorship and timeline

- **2022 — original capstone:** designed and implemented by Ghazal Jabareen for high school Software Engineering.
- **December 2026 — AI-assisted maintenance:** security and reliability fixes, fictional demonstration data, asset cleanup, documentation, and automated regression tests, assisted by OpenAI Codex.
- **Standalone export:** reviewed current files copied into a fresh repository. A recent initial commit records the export date, not the date the original capstone was written.

**Educational desktop demonstration. Use fictional data and demonstration passwords only.** The local Access file and in-process role checks are not a security boundary for a deployed restaurant system.

## Features

- Separate login flows for managers, workers, customers, and delivery staff
- Customer registration and profile editing
- Manager administration of workers, delivery staff, and products
- Product browsing, cart totals, and order creation
- Customer-specific order history
- An Access database with foreign keys and transactional order writes

## Screenshots

These images are rendered from the maintained Windows Forms application with fictional demo records. The forms retain their original layout; the logos and product photos were replaced with original code-drawn placeholders. See [screenshot notes](docs/screenshots/README.md).

| Welcome | Customer login |
| --- | --- |
| ![Four-role welcome screen](docs/screenshots/welcome-screen.png) | ![Customer login with password masking](docs/screenshots/login-screen.png) |

![Manager product administration](docs/screenshots/product-management.png)

![Customer cart containing fictional menu products](docs/screenshots/customer-cart.png)

![Order history for the demonstration customer](docs/screenshots/order-history.png)

## Requirements

- Windows with .NET Framework 4.7.2 or a compatible later 4.x runtime
- Visual Studio with **.NET desktop development** and the **.NET Framework 4.7.2 targeting pack**, or equivalent full-framework MSBuild tools
- A locally installed Access OLE DB provider matching the application process architecture

The default configuration uses `Microsoft.ACE.OLEDB.12.0`. It was tested with the installed **64-bit ACE provider** on Windows. The `Any CPU` build has `Prefer32Bit=false`, so it runs as 64-bit on a 64-bit OS. No Access engine installer, commercial controls, or vendor binaries are bundled.

If your installed provider is `Microsoft.ACE.OLEDB.16.0`, change `DatabaseProvider` in [App.config](src/burgerKing/App.config) and rebuild. To use a 32-bit provider, build with `/p:PlatformTarget=x86`. The legacy `Microsoft.Jet.OLEDB.4.0` setting is supported for a compatible 32-bit installation but was not tested during this maintenance pass.

## Build and run

1. Open `src/burgerKing.sln` in Visual Studio.
2. Select **Release / Any CPU** and build. No NuGet package restore is required.
3. Run the `burgerKing` project, or launch `src/burgerKing/bin/Release/burgerKing.exe`.

From a Visual Studio Developer PowerShell prompt:

```powershell
msbuild src/burgerKing.sln /t:Build /p:Configuration=Release
& ./src/burgerKing/bin/Release/burgerKing.exe
```

Use full-framework `MSBuild.exe` or Visual Studio for this legacy project. The installed `dotnet msbuild` failed on WinForms resource generation during verification; it is not the tested build route.

The seed `src/burgerKing/BurgerKing.mdb` is copied next to the executable with `PreserveNewest`. Runtime writes affect that output copy. The database is located relative to the executable, so launching from another working directory works. Run from a writable checkout/output folder. A newer seed or a clean rebuild can replace the output database; do not keep important data there.

### Demo accounts

All accounts, IDs, phone placeholders, birthdays, and orders in the current seed are fictional. These passwords are intentionally public demo credentials, not secrets.

| Role | Account ID | Demo password |
| --- | --- | --- |
| Manager | `manager-demo` | `ManagerDemo!2022` |
| Worker | `worker-demo` | `WorkerDemo!2022` |
| Delivery staff | `courier-demo` | `CourierDemo!2022` |
| Customer | `customer-demo` | `CustomerDemo!2022` |
| Second customer | `guest-demo` | `GuestDemo!2022` |

The second customer is useful for checking that histories remain separate. Phone values such as `4001` are non-contact demonstration placeholders. The historical schema stores phone values as integers; leading zeroes and international phone formatting are not supported.

Profile edits require a new demonstration password of 8 to 128 characters; stored passwords are never prefilled. Account IDs stay fixed, and workers/couriers cannot change their own hourly pay.

### Reset or regenerate the database

With the application closed, replace only its output copy to reset a demonstration:

```powershell
Copy-Item src/burgerKing/BurgerKing.mdb src/burgerKing/bin/Release/BurgerKing.mdb
```

The optional generator creates a **new** MDB from the documented schema and refuses to overwrite existing files. Run in Windows PowerShell with a compatible Access DAO engine installed:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts/New-DemoDatabase.ps1 -OutputPath ./NewDemo.mdb
```

The policy override applies only to that process. Random salts make successive seed files differ even though their demo accounts are identical. No old database is copied during generation. See [the database notes](docs/DATABASE.md).

## Verification

From a Developer PowerShell prompt:

```powershell
msbuild tests/PortfolioTests.csproj /t:Build /p:Configuration=Release
& ./tests/bin/Release/PortfolioTests.exe
```

The runner makes a disposable copy in `tests/bin/Release` and never edits the tracked seed. The full suite requires a matching Access provider. `--unit-only` runs the provider-independent checks. To regenerate the application renders, add `--screenshots docs/screenshots`.

See [the audit and test report](docs/PORTFOLIO-REVIEW.md) for the reviewed snapshot's results, remaining limitations, and export provenance.

### Create another clean source snapshot

```powershell
python scripts/export_portfolio.py
```

This writes a source-only folder, ZIP, and SHA-256 file manifest under the ignored `.portfolio-work` directory. It includes the reviewed demo database and excludes `.git`, build output, binaries, local audit copies, and editor files. It does not create a repository or change GitHub visibility. This optional packaging helper does not change this repository or its visibility. The original archive history is already absent from this standalone repository.

## Repository map

```text
src/burgerKing.sln           Original Visual Studio solution
src/burgerKing/              Original forms, models, and maintained data access
src/burgerKing/BurgerKing.mdb Fresh fictional demo database
docs/                       Audit, database, and maintenance notes
docs/screenshots/           Current application renders
scripts/                    Fresh database generator and clean export tool
tests/                      Dependency-free local regression runner
```

## Original identity and assets

The original code used Burger King-inspired branding; historical source identifiers such as `burgerKing` remain to preserve the capstone's identity. The maintained version has independent demo branding and original placeholder artwork. It is not affiliated with or endorsed by Burger King.

Third-party logos, product images, icons, and screenshots with undocumented redistribution permission are excluded from this export and its new Git history. The original archive remains separate and private. The included placeholder artwork is drawn by the maintained application code. See [publication status](docs/PORTFOLIO-REVIEW.md#publication-assessment) for the scope and limitations. No new source-code license was selected during AI-assisted maintenance; the author retains that decision.
