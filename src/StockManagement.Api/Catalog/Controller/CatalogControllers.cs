using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Api.Catalog.Dto;
using StockManagement.Api.Catalog.Service;
using StockManagement.Api.Common;
using StockManagement.Api.Common.Security;
using StockManagement.Api.Iam.Entity;

namespace StockManagement.Api.Catalog.Controller;

[ApiController]
[Route("api/v1/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICatalogService _service;

    public CategoriesController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetAll(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<CategoryDto>>.Ok(await _service.GetCategoriesAsync(ct)));

    [HttpPost]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Create([FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        var result = await _service.CreateCategoryAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<CategoryDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Update(Guid id, [FromBody] UpdateCategoryRequest request, CancellationToken ct)
        => Ok(ApiResponse<CategoryDto>.Ok(await _service.UpdateCategoryAsync(id, request, ct), "Category updated successfully"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteCategoryAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Category deleted successfully"));
    }
}

[ApiController]
[Route("api/v1/brands")]
[Authorize]
public class BrandsController : ControllerBase
{
    private readonly ICatalogService _service;

    public BrandsController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<BrandDto>>>> GetAll(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<BrandDto>>.Ok(await _service.GetBrandsAsync(ct)));

    [HttpPost]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<BrandDto>>> Create([FromBody] CreateBrandRequest request, CancellationToken ct)
    {
        var result = await _service.CreateBrandAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<BrandDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<BrandDto>>> Update(Guid id, [FromBody] UpdateBrandRequest request, CancellationToken ct)
        => Ok(ApiResponse<BrandDto>.Ok(await _service.UpdateBrandAsync(id, request, ct), "Brand updated successfully"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteBrandAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Brand deleted successfully"));
    }
}

[ApiController]
[Route("api/v1/units")]
[Authorize]
public class UnitsController : ControllerBase
{
    private readonly ICatalogService _service;

    public UnitsController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UnitDto>>>> GetAll(CancellationToken ct)
        => Ok(ApiResponse<IReadOnlyList<UnitDto>>.Ok(await _service.GetUnitsAsync(ct)));

    [HttpPost]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<UnitDto>>> Create([FromBody] CreateUnitRequest request, CancellationToken ct)
    {
        var result = await _service.CreateUnitAsync(request, ct);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<UnitDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<UnitDto>>> Update(Guid id, [FromBody] CreateUnitRequest request, CancellationToken ct)
        => Ok(ApiResponse<UnitDto>.Ok(await _service.UpdateUnitAsync(id, request, ct), "Unit updated successfully"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteUnitAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Unit deleted successfully"));
    }
}

[ApiController]
[Route("api/v1/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly ICatalogService _service;

    public ProductsController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetAll([FromQuery] ProductQuery query, CancellationToken ct)
        => Ok(ApiResponse<PagedResult<ProductDto>>.Ok(await _service.GetProductsPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.GetProductByIdAsync(id, ct)));

    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> GetByBarcode(string barcode, CancellationToken ct)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.GetProductByBarcodeAsync(barcode, ct)));

    [HttpPost]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var result = await _service.CreateProductAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ProductDto>.Created(result));
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.UpdateProductAsync(id, request, ct), "Product updated successfully"));

    [HttpPost("{id:guid}/image")]
    [RequirePermission(AppPermissions.ProductsManage)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<ProductDto>>> UploadImage(Guid id, IFormFile file, CancellationToken ct)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.UploadProductImageAsync(id, file, ct), "Product image uploaded successfully"));

    [HttpDelete("{id:guid}/image")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse<ProductDto>>> DeleteImage(Guid id, CancellationToken ct)
        => Ok(ApiResponse<ProductDto>.Ok(await _service.DeleteProductImageAsync(id, ct), "Product image removed successfully"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(AppPermissions.ProductsManage)]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteProductAsync(id, ct);
        return Ok(ApiResponse.OkMessage("Product deleted successfully"));
    }
}
