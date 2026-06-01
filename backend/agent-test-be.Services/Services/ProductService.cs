using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using agent_test_be.Domain.Entities;
using agent_test_be.Domain.Repositories;
using agent_test_be.Services.DTOs;
using agent_test_be.Services.Interfaces;

namespace agent_test_be.Services.Services;

/// <summary>
/// Product service implementation
/// </summary>
public class ProductService : IProductService
{
    private readonly IRepository<Product> _repository;
    private readonly ILogger<ProductService> _logger;

    /// <summary>
    /// Constructor
    /// </summary>
    public ProductService(IRepository<Product> repository, ILogger<ProductService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Get all products
    /// </summary>
    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        try
        {
            var products = await _repository.GetAllAsync();
            return products.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all products");
            throw;
        }
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    public async Task<ProductDto?> GetProductByIdAsync(Guid id)
    {
        try
        {
            var product = await _repository.GetByIdAsync(id);
            return product == null ? null : MapToDto(product);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product by ID: {ProductId}", id);
            throw;
        }
    }

    /// <summary>
    /// Create new product
    /// </summary>
    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Product name is required");

            if (dto.Price < 0)
                throw new ArgumentException("Product price cannot be negative");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                Sku = dto.Sku,
                Category = dto.Category,
                ImageUrl = dto.ImageUrl,
                IsActive = true,
                CreatedBy = "API",
                UpdatedBy = "API"
            };

            var createdProduct = await _repository.AddAsync(product);
            _logger.LogInformation("Product created successfully: {ProductId}", createdProduct.Id);

            return MapToDto(createdProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            throw;
        }
    }

    /// <summary>
    /// Update existing product
    /// </summary>
    public async Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductDto dto)
    {
        try
        {
            var product = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Product with ID {id} not found");

            if (!string.IsNullOrWhiteSpace(dto.Name))
                product.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                product.Description = dto.Description;

            if (dto.Price.HasValue)
            {
                if (dto.Price.Value < 0)
                    throw new ArgumentException("Product price cannot be negative");
                product.Price = dto.Price.Value;
            }

            if (dto.Stock.HasValue)
                product.Stock = dto.Stock.Value;

            if (!string.IsNullOrWhiteSpace(dto.Sku))
                product.Sku = dto.Sku;

            if (!string.IsNullOrWhiteSpace(dto.Category))
                product.Category = dto.Category;

            if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                product.ImageUrl = dto.ImageUrl;

            if (dto.IsActive.HasValue)
                product.IsActive = dto.IsActive.Value;

            product.UpdatedBy = "API";

            var updatedProduct = await _repository.UpdateAsync(product);
            _logger.LogInformation("Product updated successfully: {ProductId}", id);

            return MapToDto(updatedProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product: {ProductId}", id);
            throw;
        }
    }

    /// <summary>
    /// Delete product
    /// </summary>
    public async Task<bool> DeleteProductAsync(Guid id)
    {
        try
        {
            var exists = await _repository.ExistsAsync(id);
            if (!exists)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            var result = await _repository.DeleteAsync(id);
            if (result)
                _logger.LogInformation("Product deleted successfully: {ProductId}", id);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product: {ProductId}", id);
            throw;
        }
    }

    /// <summary>
    /// Get products by category
    /// </summary>
    public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(string category)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required");

            var products = await _repository.GetWhereAsync(p =>
                p.Category == category && p.IsActive && !p.IsDeleted);

            return products.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products by category: {Category}", category);
            throw;
        }
    }

    /// <summary>
    /// Search products by name
    /// </summary>
    public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ArgumentException("Search term is required");

            var normalizedTerm = searchTerm.ToLower();
            var products = await _repository.GetWhereAsync(p =>
                (p.Name.ToLower().Contains(normalizedTerm) ||
                 p.Description != null && p.Description.ToLower().Contains(normalizedTerm) ||
                 p.Sku != null && p.Sku.ToLower().Contains(normalizedTerm)) &&
                p.IsActive && !p.IsDeleted);

            return products.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching products: {SearchTerm}", searchTerm);
            throw;
        }
    }

    /// <summary>
    /// Map Product entity to ProductDto
    /// </summary>
    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Sku = product.Sku,
            Category = product.Category,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
