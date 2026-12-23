# Real & Natural — .NET 8 starter

This is a runnable-intended MVP scaffold, not a completed production e-commerce system. Build and integration tests were not executed because the generation environment does not have the .NET SDK or SQL Server. Reference images were not supplied; the SVG is an original placeholder illustration, not product photography.

## Setup (Windows, PowerShell)
Install .NET 8 SDK, SQL Server / LocalDB, and Visual Studio 2022 or VS Code. From the solution directory:

```powershell
dotnet restore
dotnet build
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet dev-certs https --trust
cd RealAndNatural.Web
dotnet user-secrets set "ConnectionStrings:Store" "Server=(localdb)\MSSQLLocalDB;Database=RealAndNatural;Trusted_Connection=True;TrustServerCertificate=True"
dotnet user-secrets set "Admin:Email" "YOUR_ADMIN_EMAIL"
dotnet user-secrets set "Admin:Password" "YOUR_UNIQUE_STRONG_PASSWORD"
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet ef migrations add InitialCreate --project ../RealAndNatural.Infrastructure --startup-project .
dotnet run -- --seed
dotnet run --urls https://localhost:7240
```
Open https://localhost:7240. Use actual credentials rather than placeholders. For production use a trusted database certificate and a secret manager. The migration must be generated locally; no generated migration is shipped. Run `dotnet test` from the solution directory.

## Included
Five projects; EF Core SQL Server model; sample catalogue and inventory; filtering and pagination; responsive Razor storefront; session-keyed database cart; COD checkout with server-side prices and transactional stock updates; basic Identity registration/login; protected admin stock/price and order status screens; Serilog console logging; antiforgery and basic response headers; pricing unit tests.

## Not implemented / launch blockers
Razorpay payment and webhook verification; taxes, shipping rates, coupons, full address workflow; durable distributed session and authenticated cart merge; full account/order history, email confirmation and reset, MFA, wishlist, reviews, invoices; complete product/category CRUD and upload; admin Area/sidebar and all additional admin modules; WhatsApp, content management, policy pages, SEO beyond page titles, verified claims and actual photography; complete normalized schema and audit history; rate limiting, CSP, payment idempotency, deployment hardening, concurrency/load/security tests. Bootstrap and FluentValidation are not used in the views/validation pipeline (FluentValidation package referenced only). Do not expose this scaffold publicly or accept real orders before completing these items and independent testing. Sample stock and prices are not verified commercial data.
