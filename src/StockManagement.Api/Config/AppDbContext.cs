using Microsoft.EntityFrameworkCore;
using StockManagement.Api.Catalog.Entity;
using StockManagement.Api.Closing.Entity;
using StockManagement.Api.Iam.Entity;
using StockManagement.Api.Inventory.Entity;
using StockManagement.Api.Notifications.Entity;
using StockManagement.Api.Purchasing.Entity;
using StockManagement.Api.Sales.Entity;
using StockManagement.Api.StockCount.Entity;
using BranchEntity = StockManagement.Api.Branch.Entity.Branch;
using CustomerEntity = StockManagement.Api.Customer.Entity.Customer;

namespace StockManagement.Api.Config;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Branch
    public DbSet<BranchEntity> Branches => Set<BranchEntity>();

    // Catalog
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<Product> Products => Set<Product>();

    // Customer
    public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();

    // IAM
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();

    // Inventory
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    // Purchasing
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

    // Notifications
    public DbSet<Notification> Notifications => Set<Notification>();

    // Month-End Closing
    public DbSet<InventoryPeriod> InventoryPeriods => Set<InventoryPeriod>();
    public DbSet<MonthlyStockSnapshot> MonthlyStockSnapshots => Set<MonthlyStockSnapshot>();

    // Sales / Stock Issue Out
    public DbSet<StockIssueOrder> StockIssueOrders => Set<StockIssueOrder>();
    public DbSet<StockIssueItem> StockIssueItems => Set<StockIssueItem>();

    // Physical Stock Count
    public DbSet<StockCountSession> StockCountSessions => Set<StockCountSession>();
    public DbSet<StockCountItem> StockCountItems => Set<StockCountItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Branch
        modelBuilder.Entity<BranchEntity>(e =>
        {
            e.ToTable("branches");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Catalog
        modelBuilder.Entity<Category>(e =>
        {
            e.ToTable("categories");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Brand>(e =>
        {
            e.ToTable("brands");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<UnitOfMeasure>(e =>
        {
            e.ToTable("units_of_measure");
            e.HasKey(x => x.Id);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("products");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Sku).IsUnique();
            e.HasIndex(x => x.Barcode);
            e.Property(x => x.CostPrice).HasPrecision(18, 2);
            e.Property(x => x.SellingPrice).HasPrecision(18, 2);
            e.HasOne(x => x.Category).WithMany(c => c.Products).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Brand).WithMany(b => b.Products).HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Unit).WithMany(u => u.Products).HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Customer
        modelBuilder.Entity<CustomerEntity>(e =>
        {
            e.ToTable("customers");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // IAM
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Name).IsUnique();
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Username).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasOne(x => x.Role).WithMany(r => r.Users).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.SetNull);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Token).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<UserPermission>(e =>
        {
            e.ToTable("user_permissions");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.PermissionKey }).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.UserPermissions).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Inventory
        modelBuilder.Entity<StockBalance>(e =>
        {
            e.ToTable("stock_balances");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.BranchId, x.ProductId }).IsUnique();
            e.Property(x => x.QuantityOnHand).HasPrecision(18, 4);
            e.Property(x => x.ReorderLevel).HasPrecision(18, 4);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<StockMovement>(e =>
        {
            e.ToTable("stock_movements");
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.QuantityBefore).HasPrecision(18, 4);
            e.Property(x => x.QuantityAfter).HasPrecision(18, 4);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Purchasing
        modelBuilder.Entity<Supplier>(e =>
        {
            e.ToTable("suppliers");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<PurchaseOrder>(e =>
        {
            e.ToTable("purchase_orders");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.OrderNumber).IsUnique();
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasOne(x => x.Supplier).WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<PurchaseOrderItem>(e =>
        {
            e.ToTable("purchase_order_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Property(x => x.LineTotal).HasPrecision(18, 2);
            e.HasOne(x => x.PurchaseOrder).WithMany(po => po.Items).HasForeignKey(x => x.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Notifications
        modelBuilder.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.IsRead);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Month-End Closing
        modelBuilder.Entity<InventoryPeriod>(e =>
        {
            e.ToTable("inventory_periods");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.BranchId, x.Year, x.Month }).IsUnique();
            e.Property(x => x.TotalOpeningValue).HasPrecision(18, 2);
            e.Property(x => x.TotalClosingValue).HasPrecision(18, 2);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<MonthlyStockSnapshot>(e =>
        {
            e.ToTable("monthly_stock_snapshots");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.InventoryPeriodId, x.ProductId }).IsUnique();
            e.Property(x => x.OpeningQty).HasPrecision(18, 4);
            e.Property(x => x.TotalInQty).HasPrecision(18, 4);
            e.Property(x => x.TotalOutQty).HasPrecision(18, 4);
            e.Property(x => x.TotalAdjustQty).HasPrecision(18, 4);
            e.Property(x => x.TotalTransferInQty).HasPrecision(18, 4);
            e.Property(x => x.TotalTransferOutQty).HasPrecision(18, 4);
            e.Property(x => x.ClosingQty).HasPrecision(18, 4);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Property(x => x.OpeningValue).HasPrecision(18, 2);
            e.Property(x => x.ClosingValue).HasPrecision(18, 2);
            e.HasOne(x => x.InventoryPeriod).WithMany(p => p.Snapshots).HasForeignKey(x => x.InventoryPeriodId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Sales / Stock Issue Out
        modelBuilder.Entity<StockIssueOrder>(e =>
        {
            e.ToTable("stock_issue_orders");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.IssueNumber).IsUnique();
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.TotalCost).HasPrecision(18, 2);
            e.Property(x => x.GrossProfit).HasPrecision(18, 2);
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<StockIssueItem>(e =>
        {
            e.ToTable("stock_issue_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.Quantity).HasPrecision(18, 4);
            e.Property(x => x.UnitCost).HasPrecision(18, 2);
            e.Property(x => x.UnitPrice).HasPrecision(18, 2);
            e.Property(x => x.LineTotal).HasPrecision(18, 2);
            e.Property(x => x.LineProfit).HasPrecision(18, 2);
            e.HasOne(x => x.StockIssueOrder).WithMany(o => o.Items).HasForeignKey(x => x.StockIssueOrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        // Physical Stock Count
        modelBuilder.Entity<StockCountSession>(e =>
        {
            e.ToTable("stock_count_sessions");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.CountNumber).IsUnique();
            e.HasOne(x => x.Branch).WithMany().HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<StockCountItem>(e =>
        {
            e.ToTable("stock_count_items");
            e.HasKey(x => x.Id);
            e.Property(x => x.SystemQty).HasPrecision(18, 4);
            e.Property(x => x.CountedQty).HasPrecision(18, 4);
            e.Property(x => x.VarianceQty).HasPrecision(18, 4);
            e.HasOne(x => x.StockCountSession).WithMany(s => s.Items).HasForeignKey(x => x.StockCountSessionId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(x => !x.IsDeleted);
        });
    }
}
