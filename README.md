# stock-management-back

ASP.NET Core Web API (.NET 10) backend for a multi-branch Stock Management System using a modular feature-based architecture.

## Tech Stack
- **Framework:** ASP.NET Core Web API (.NET 10, C#)
- **Database:** PostgreSQL (Neon) with Entity Framework Core
- **Image Storage:** Cloudinary
- **Authentication:** JWT Access Token + Refresh Token (BCrypt password hashing)
- **Documentation:** Swagger / OpenAPI

## Modules
- `Branch` — Branch management
- `Catalog` — Categories, Brands, Units of Measure, Products (with Cloudinary image upload)
- `Customer` — Customer management
- `Iam` — Identity & Access Management (Auth, Users, Roles)
- `Inventory` — Stock balances, movements (`In`, `Out`, `Adjust`), branch transfers
- `Purchasing` — Suppliers & Purchase Orders (auto stock-in on receive)
- `Notifications` — Low stock alerts & read status
- `Dashboard` — Summary KPIs & recent stock movements
- `Reports` — Stock valuation & low stock reports
- `Common` / `Config` — Shared responses, global exception handling, DB config, seeding

## Setup
1. Copy `.env.example` or configure `src/StockManagement.Api/appsettings.Development.json` with your PostgreSQL (`DATABASE_URL`), Cloudinary (`CLOUDINARY_URL`), and JWT secret.
2. Run:
   ```powershell
   dotnet run --project src/StockManagement.Api
   ```
3. Open Swagger UI at `http://localhost:5185/swagger`
4. Default seeded admin account: `admin` / `Admin@123`
