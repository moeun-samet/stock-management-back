using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StockManagement.Api.Branch.Repository;
using StockManagement.Api.Branch.Service;
using StockManagement.Api.Catalog.Repository;
using StockManagement.Api.Catalog.Service;
using StockManagement.Api.Closing.Repository;
using StockManagement.Api.Closing.Service;
using StockManagement.Api.Common.Middleware;
using StockManagement.Api.Common.Storage;
using StockManagement.Api.Config;
using StockManagement.Api.Customer.Repository;
using StockManagement.Api.Customer.Service;
using StockManagement.Api.Dashboard.Service;
using StockManagement.Api.Iam.Repository;
using StockManagement.Api.Iam.Service;
using StockManagement.Api.Inventory.Repository;
using StockManagement.Api.Inventory.Service;
using StockManagement.Api.Notifications.Repository;
using StockManagement.Api.Notifications.Service;
using StockManagement.Api.Purchasing.Repository;
using StockManagement.Api.Purchasing.Service;
using StockManagement.Api.Reports.Service;
using StockManagement.Api.Sales.Repository;
using StockManagement.Api.Sales.Service;
using StockManagement.Api.StockCount.Service;

var builder = WebApplication.CreateBuilder(args);

// Settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection(CloudinarySettings.SectionName));
builder.Services.Configure<CorsSettings>(builder.Configuration.GetSection(CorsSettings.SectionName));

// Database (PostgreSQL / Neon)
var connectionString = DatabaseConfig.ResolveConnectionString(builder.Configuration);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
var secretKey = jwtSettings.ResolveSecretKey();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// CORS
var corsSettings = builder.Configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>() ?? new CorsSettings();
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsSettings.PolicyName, policy =>
    {
        if (corsSettings.AllowedOrigins.Length > 0)
        {
            policy.WithOrigins(corsSettings.AllowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
        else
        {
            policy.AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

// Common services
builder.Services.AddSingleton<IImageStorageService, CloudinaryImageStorageService>();

// Feature modules (Repository + Service)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<IBranchService, BranchService>();

builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<ICatalogService, CatalogService>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddScoped<IClosingRepository, ClosingRepository>();
builder.Services.AddScoped<IClosingService, ClosingService>();

builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddScoped<IPurchasingRepository, PurchasingRepository>();
builder.Services.AddScoped<IPurchasingService, PurchasingService>();

builder.Services.AddScoped<ISalesRepository, SalesRepository>();
builder.Services.AddScoped<ISalesService, SalesService>();

builder.Services.AddScoped<IStockCountService, StockCountService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Controllers & JSON
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Auto-create database schema & seed initial data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var autoMigrate = builder.Configuration.GetValue("Database:AutoMigrate", true);
    var seedData = builder.Configuration.GetValue("Database:SeedData", true);

    try
    {
        if (autoMigrate)
        {
            await db.Database.EnsureCreatedAsync();
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TABLE IF NOT EXISTS inventory_periods (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "Year" integer NOT NULL,
                    "Month" integer NOT NULL,
                    "BranchId" uuid NOT NULL REFERENCES branches("Id") ON DELETE RESTRICT,
                    "StartDateUtc" timestamp with time zone NOT NULL,
                    "EndDateUtc" timestamp with time zone NOT NULL,
                    "Status" integer NOT NULL,
                    "TotalSkuCount" integer NOT NULL DEFAULT 0,
                    "TotalOpeningValue" numeric(18,2) NOT NULL DEFAULT 0,
                    "TotalClosingValue" numeric(18,2) NOT NULL DEFAULT 0,
                    "ClosedByUserId" uuid NULL,
                    "ClosedByName" text NULL,
                    "ClosedAt" timestamp with time zone NULL,
                    "ReopenedByUserId" uuid NULL,
                    "ReopenedByName" text NULL,
                    "ReopenedAt" timestamp with time zone NULL,
                    "ReopenReason" text NULL,
                    "Notes" text NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_inventory_periods_BranchId_Year_Month"
                    ON inventory_periods ("BranchId", "Year", "Month");

                CREATE TABLE IF NOT EXISTS monthly_stock_snapshots (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "InventoryPeriodId" uuid NOT NULL REFERENCES inventory_periods("Id") ON DELETE CASCADE,
                    "BranchId" uuid NOT NULL REFERENCES branches("Id") ON DELETE RESTRICT,
                    "ProductId" uuid NOT NULL REFERENCES products("Id") ON DELETE RESTRICT,
                    "OpeningQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "TotalInQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "TotalOutQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "TotalAdjustQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "TotalTransferInQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "TotalTransferOutQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "ClosingQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "UnitCost" numeric(18,2) NOT NULL DEFAULT 0,
                    "OpeningValue" numeric(18,2) NOT NULL DEFAULT 0,
                    "ClosingValue" numeric(18,2) NOT NULL DEFAULT 0,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_monthly_stock_snapshots_InventoryPeriodId_ProductId"
                    ON monthly_stock_snapshots ("InventoryPeriodId", "ProductId");

                CREATE TABLE IF NOT EXISTS stock_issue_orders (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "IssueNumber" text NOT NULL,
                    "CustomerId" uuid NULL REFERENCES customers("Id") ON DELETE SET NULL,
                    "BranchId" uuid NOT NULL REFERENCES branches("Id") ON DELETE RESTRICT,
                    "Status" integer NOT NULL,
                    "IssueDate" timestamp with time zone NOT NULL,
                    "CompletedAt" timestamp with time zone NULL,
                    "VoidedAt" timestamp with time zone NULL,
                    "TotalAmount" numeric(18,2) NOT NULL DEFAULT 0,
                    "TotalCost" numeric(18,2) NOT NULL DEFAULT 0,
                    "GrossProfit" numeric(18,2) NOT NULL DEFAULT 0,
                    "Notes" text NULL,
                    "CreatedByUserId" uuid NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_stock_issue_orders_IssueNumber"
                    ON stock_issue_orders ("IssueNumber");

                CREATE TABLE IF NOT EXISTS stock_issue_items (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "StockIssueOrderId" uuid NOT NULL REFERENCES stock_issue_orders("Id") ON DELETE CASCADE,
                    "ProductId" uuid NOT NULL REFERENCES products("Id") ON DELETE RESTRICT,
                    "Quantity" numeric(18,4) NOT NULL DEFAULT 0,
                    "UnitCost" numeric(18,2) NOT NULL DEFAULT 0,
                    "UnitPrice" numeric(18,2) NOT NULL DEFAULT 0,
                    "LineTotal" numeric(18,2) NOT NULL DEFAULT 0,
                    "LineProfit" numeric(18,2) NOT NULL DEFAULT 0,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );

                CREATE TABLE IF NOT EXISTS stock_count_sessions (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "CountNumber" text NOT NULL,
                    "BranchId" uuid NOT NULL REFERENCES branches("Id") ON DELETE RESTRICT,
                    "Status" integer NOT NULL,
                    "CountDate" timestamp with time zone NOT NULL,
                    "ApprovedAt" timestamp with time zone NULL,
                    "CreatedByUserId" uuid NULL,
                    "ApprovedByUserId" uuid NULL,
                    "Notes" text NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_stock_count_sessions_CountNumber"
                    ON stock_count_sessions ("CountNumber");

                CREATE TABLE IF NOT EXISTS stock_count_items (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "StockCountSessionId" uuid NOT NULL REFERENCES stock_count_sessions("Id") ON DELETE CASCADE,
                    "ProductId" uuid NOT NULL REFERENCES products("Id") ON DELETE RESTRICT,
                    "SystemQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "CountedQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "VarianceQty" numeric(18,4) NOT NULL DEFAULT 0,
                    "Notes" text NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );

                ALTER TABLE users ADD COLUMN IF NOT EXISTS "HasCustomPermissions" boolean NOT NULL DEFAULT false;

                CREATE TABLE IF NOT EXISTS user_permissions (
                    "Id" uuid NOT NULL PRIMARY KEY,
                    "UserId" uuid NOT NULL REFERENCES users("Id") ON DELETE CASCADE,
                    "PermissionKey" text NOT NULL,
                    "CreatedAt" timestamp with time zone NOT NULL,
                    "UpdatedAt" timestamp with time zone NOT NULL,
                    "IsDeleted" boolean NOT NULL DEFAULT false
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_user_permissions_UserId_PermissionKey"
                    ON user_permissions ("UserId", "PermissionKey");
                """);
        }
        if (seedData)
        {
            await DbSeeder.SeedAsync(db, logger);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Stock Management API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors(CorsSettings.PolicyName);
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));
app.MapControllers();

app.Run();
