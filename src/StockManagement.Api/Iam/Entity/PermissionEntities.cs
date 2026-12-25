using StockManagement.Api.Common;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Iam.Entity;

public class UserPermission : BaseEntity
{
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public string PermissionKey { get; set; } = string.Empty;
}

public record PermissionDefinitionDto(string Key, string Group, string Label, string Description);

public static class AppPermissions
{
    public const string DashboardView = "dashboard.view";
    public const string ProductsView = "products.view";
    public const string ProductsManage = "products.manage";
    public const string InventoryView = "inventory.view";
    public const string InventoryManage = "inventory.manage";
    public const string SalesView = "sales.view";
    public const string SalesManage = "sales.manage";
    public const string PurchasingView = "purchasing.view";
    public const string PurchasingManage = "purchasing.manage";
    public const string StockCountView = "stockcount.view";
    public const string StockCountManage = "stockcount.manage";
    public const string ReportsView = "reports.view";
    public const string ClosingManage = "closing.manage";
    public const string UsersManage = "users.manage";
    public const string BranchesManage = "branches.manage";

    public static readonly IReadOnlyList<PermissionDefinitionDto> All = new[]
    {
        new PermissionDefinitionDto(DashboardView, "Overview", "View Dashboard", "Access executive overview and KPI summary"),
        new PermissionDefinitionDto(ProductsView, "Products & Catalog", "View Products", "View products, categories, brands, and units"),
        new PermissionDefinitionDto(ProductsManage, "Products & Catalog", "Manage Products", "Add, edit, delete products, images, categories, brands, and units"),
        new PermissionDefinitionDto(InventoryView, "Inventory", "View Stock & History", "View stock balances and movement history"),
        new PermissionDefinitionDto(InventoryManage, "Inventory", "Manage Stock Movements", "Record stock In/Out/Adjust and branch transfers"),
        new PermissionDefinitionDto(SalesView, "Sales & Customers", "View Sales & Customers", "View sales/stock issue orders and customers"),
        new PermissionDefinitionDto(SalesManage, "Sales & Customers", "Manage Sales & Customers", "Create/void stock issues and manage customers"),
        new PermissionDefinitionDto(PurchasingView, "Purchasing", "View POs & Suppliers", "View purchase orders and suppliers"),
        new PermissionDefinitionDto(PurchasingManage, "Purchasing", "Manage POs & Suppliers", "Create, receive, cancel POs and manage suppliers"),
        new PermissionDefinitionDto(StockCountView, "Stock Count", "View Stock Counts", "View physical stock count sessions"),
        new PermissionDefinitionDto(StockCountManage, "Stock Count", "Manage Stock Counts", "Create, edit, approve, and cancel stock counts"),
        new PermissionDefinitionDto(ReportsView, "Reports", "View & Export Reports", "View stock valuation/low-stock reports and export Excel/Word"),
        new PermissionDefinitionDto(ClosingManage, "Administration", "Month-End Closing", "Close, lock, and reopen monthly inventory periods"),
        new PermissionDefinitionDto(UsersManage, "Administration", "Users & Permissions", "Create/edit users and assign custom user permissions"),
        new PermissionDefinitionDto(BranchesManage, "Administration", "Manage Branches", "View, add, edit, and delete branches")
    };

    public static IReadOnlyList<string> GetRoleDefaults(string roleName)
    {
        if (string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase))
            return All.Select(p => p.Key).ToList();

        if (string.Equals(roleName, "Manager", StringComparison.OrdinalIgnoreCase))
            return All.Where(p => p.Key != UsersManage).Select(p => p.Key).ToList();

        // Default Staff permissions
        return new[]
        {
            DashboardView,
            ProductsView,
            InventoryView,
            InventoryManage,
            SalesView,
            SalesManage,
            PurchasingView,
            StockCountView
        };
    }
}
