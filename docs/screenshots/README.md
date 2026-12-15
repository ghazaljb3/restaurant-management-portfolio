# Application renders

Generated during AI-assisted December 2026 maintenance by the regression runner from the actual maintained Windows Forms classes, using `Form.DrawToBitmap` after creating and laying out the forms. These are programmatic application renders, not claims of manual end-to-end testing or screenshots of the untouched 2022 application.

- `welcome-screen.png`: original four-role entry layout with independent demo branding
- `login-screen.png`: empty customer login with password masking enabled
- `product-management.png`: manager catalog using the fictional seed
- `customer-cart.png`: two instances of the classic demo burger
- `order-history.png`: the demonstration customer's own seeded order

No personal profile information or passwords are displayed. Old screenshots containing third-party branding were replaced; the outdated order-confirmation image was removed. Historical images and the original archive history are not included in this standalone repository.

Regenerate from the repository root after building the test project:

```powershell
& ./tests/bin/Release/PortfolioTests.exe --screenshots docs/screenshots
```

The full regression suite runs first, using a disposable database in the test output folder. The tracked database is not changed.
