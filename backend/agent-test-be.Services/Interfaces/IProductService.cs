using agent_test_be.Services.DTOs;

namespace agent_test_be.Services.Interfaces;

/// <summary>
/// Product service interface
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Get all products
    /// </summary>
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();

    /// <summary>
    /// Get product by ID
    /// </summary>
    Task<ProductDto?> GetProductByIdAsync(Guid id);

    /// <summary>
    /// Create new product
    /// </summary>
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);

    /// <summary>
    /// Update existing product
    /// </summary>
    Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductDto dto);

    /// <summary>
    /// Delete product
    /// </summary>
    Task<bool> DeleteProductAsync(Guid id);

    /// <summary>
    /// Get products by category
    /// </summary>
    Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category);

    /// <summary>
    /// Search products by name
    /// </summary>
    Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
}
