namespace agent_test_be.Services.DTOs;

/// <summary>
/// Product DTO for API responses
/// </summary>
public class ProductDto
{
    /// <summary>
    /// Product ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Product name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Stock quantity
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// SKU
    /// </summary>
    public string? Sku { get; set; }

    /// <summary>
    /// Category
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Image URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Is product active
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Created date
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Updated date
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// Create product DTO
/// </summary>
public class CreateProductDto
{
    /// <summary>
    /// Product name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Stock quantity
    /// </summary>
    public int Stock { get; set; } = 0;

    /// <summary>
    /// SKU
    /// </summary>
    public string? Sku { get; set; }

    /// <summary>
    /// Category
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Image URL
    /// </summary>
    public string? ImageUrl { get; set; }
}

/// <summary>
/// Update product DTO
/// </summary>
public class UpdateProductDto
{
    /// <summary>
    /// Product name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Product description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product price
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// Stock quantity
    /// </summary>
    public int? Stock { get; set; }

    /// <summary>
    /// SKU
    /// </summary>
    public string? Sku { get; set; }

    /// <summary>
    /// Category
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Image URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Is product active
    /// </summary>
    public bool? IsActive { get; set; }
}
