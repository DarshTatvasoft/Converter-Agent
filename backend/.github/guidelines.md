# Backend Development Guidelines

> .NET 8 / EF Core / PostgreSQL

## Table of Contents

1. [Project Structure](#project-structure)
2. [Naming Conventions](#naming-conventions)
3. [Layered Architecture](#layered-architecture)
4. [Common Patterns](#common-patterns)
5. [Database & Migrations](#database--migrations)
6. [API Endpoints](#api-endpoints)
7. [Error Handling](#error-handling)
8. [Dependency Injection](#dependency-injection)

---

## Project Structure

```
backend/
├── backend.sln                          # Solution file
├── global.json                          # .NET version pinning
├── agent-test-be.API/                   # API / Presentation Layer
│   ├── Controllers/                     # HTTP endpoints
│   ├── Middleware/                      # Cross-cutting middleware
│   ├── Program.cs                       # Startup & DI configuration
│   ├── appsettings.json                 # Configuration
│   └── agent-test-be.API.csproj
├── agent-test-be.Domain/                # Business domain layer
│   ├── Entities/                        # Database models
│   └── Repositories/                    # Repository interfaces
├── agent-test-be.Infrastructure/        # Data access layer
│   ├── Data/                            # EF Core DbContext
│   └── Repositories/                    # Repository implementations
├── agent-test-be.Services/              # Business logic layer
│   ├── Common/                          # Shared utilities (ApiResponse)
│   ├── DTOs/                            # Data transfer objects
│   ├── Interfaces/                      # Service contracts
│   └── Services/                        # Service implementations
```

### Layer Dependencies

```
API (Controllers) → Services (Business Logic) → Infrastructure (Repository) → Domain (Entities)
```

---

## Naming Conventions

### Files & Classes

| Item                       | Convention                | Example                                |
| -------------------------- | ------------------------- | -------------------------------------- |
| **Entity Class**           | `PascalCase`              | `Product.cs`, `Order.cs`               |
| **Service Interface**      | `IPascalCase`             | `IProductService.cs`                   |
| **Service Implementation** | `PascalCase + Service`    | `ProductService.cs`                    |
| **DTO Class**              | `PascalCase + Dto`        | `ProductDto.cs`, `CreateProductDto.cs` |
| **Controller Class**       | `PascalCase + Controller` | `ProductsController.cs`                |
| **DbContext**              | `PascalCase + Context`    | `AppDbContext.cs`                      |
| **Repository Interface**   | `IRepository`             | `IRepository<T>.cs`                    |
| **Middleware Class**       | `PascalCase + Middleware` | `ExceptionHandlingMiddleware.cs`       |

### Namespaces

```
AgentTestBe.Domain.Entities
AgentTestBe.Domain.Repositories
AgentTestBe.Infrastructure.Data
AgentTestBe.Infrastructure.Repositories
AgentTestBe.Services.Common
AgentTestBe.Services.DTOs
AgentTestBe.Services.Interfaces
AgentTestBe.Services.Services
AgentTestBe.API.Controllers
AgentTestBe.API.Middleware
```

### Method Names

- **Async methods**: Use `Async` suffix

  ```csharp
  public async Task<ProductDto> GetProductAsync(Guid id)
  public async Task CreateProductAsync(CreateProductDto dto)
  ```

- **Query methods**: Start with `Get` or `Fetch`

  ```csharp
  GetAllProductsAsync()
  GetProductByIdAsync(Guid id)
  GetProductsByCategoryAsync(string category)
  SearchProductsAsync(string query)
  ```

- **Command methods**: Start with `Create`, `Update`, `Delete`
  ```csharp
  CreateProductAsync(CreateProductDto dto)
  UpdateProductAsync(Guid id, UpdateProductDto dto)
  DeleteProductAsync(Guid id)
  ```

---

## Layered Architecture

### 1. Domain Layer (`agent-test-be.Domain`)

**Purpose**: Business entities and repository contracts (no external dependencies)

**BaseEntity.cs** — All entities inherit from this base class:

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
```

**Entity Example** — `Product.cs`:

```csharp
namespace AgentTestBe.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? Sku { get; set; }
    public string? Category { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
}
```

**Repository Interface** — `IRepository<T>.cs`:

```csharp
namespace AgentTestBe.Domain.Repositories;

public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(Guid id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
    Task SaveChangesAsync();
    // Additional query methods...
}
```

### 2. Infrastructure Layer (`agent-test-be.Infrastructure`)

**Purpose**: Data access implementation, EF Core configuration, repository implementations

**AppDbContext.cs** — EF Core context with configurations:

```csharp
namespace AgentTestBe.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply snake_case naming convention for PostgreSQL
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(entity.GetTableName()?.ToSnakeCase());
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(property.GetColumnName().ToSnakeCase());
            }
        }

        // Global query filter for soft-delete
        modelBuilder.Entity<Product>()
            .HasQueryFilter(p => !p.IsDeleted);
    }
}
```

**Repository Implementation** — `Repository<T>.cs`:

```csharp
namespace AgentTestBe.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(/* match Id */);
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
            _context.Set<T>().Remove(entity);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
```

### 3. Services Layer (`agent-test-be.Services`)

**Purpose**: Business logic, validation, DTOs, service contracts

**Common / ApiResponse.cs** — Standardized API response wrapper:

```csharp
namespace AgentTestBe.Services.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public T? Data { get; set; }
    public DateTime Timestamp { get; set; }

    public static ApiResponse<T> SuccessResponse(T? data, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Data = data,
            Timestamp = DateTime.UtcNow
        };
    }
}
```

**DTOs** — Request/Response models (`ProductDto.cs`):

```csharp
namespace AgentTestBe.Services.DTOs;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    // ... all read-only properties
}

public class CreateProductDto
{
    public string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    // ... only writable properties
}

public class UpdateProductDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    // ... all nullable for partial updates
}
```

**Service Interface** — `IProductService.cs`:

```csharp
namespace AgentTestBe.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(Guid id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<bool> UpdateProductAsync(Guid id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(Guid id);
    Task<IEnumerable<ProductDto>> SearchProductsAsync(string query);
}
```

**Service Implementation** — `ProductService.cs`:

```csharp
namespace AgentTestBe.Services.Services;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _repository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(IRepository<Product> repository, ILogger<ProductService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Product name is required");

        if (dto.Price < 0)
            throw new ArgumentException("Price cannot be negative");

        // Map to entity
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Product created: {ProductId}", product.Id);

        return MapToDto(product);
    }

    private ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            // ... map all properties
        };
    }
}
```

### 4. API Layer (`agent-test-be.API`)

**Purpose**: HTTP endpoints, routing, request/response transformation

**BaseController.cs** — Base controller with response helpers:

```csharp
namespace AgentTestBe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected IActionResult SuccessResponse<T>(T? data, string message = "Success", int statusCode = 200)
    {
        var response = ApiResponse<T>.SuccessResponse(data, message, statusCode);
        return StatusCode(statusCode, response);
    }

    protected IActionResult ErrorResponse(string message, int statusCode = 400)
    {
        var response = new { success = false, message, statusCode };
        return StatusCode(statusCode, response);
    }

    protected IActionResult NotFoundResponse(string message = "Resource not found")
    {
        return ErrorResponse(message, 404);
    }

    protected IActionResult BadRequestResponse(string message = "Bad request")
    {
        return ErrorResponse(message, 400);
    }
}
```

**Feature Controller** — `ProductsController.cs`:

```csharp
namespace AgentTestBe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : BaseController
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var products = await _productService.GetAllProductsAsync();
            return SuccessResponse(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving products");
            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        try
        {
            var product = await _productService.CreateProductAsync(dto);
            return SuccessResponse(product, "Product created successfully", 201);
        }
        catch (ArgumentException ex)
        {
            return BadRequestResponse(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
    {
        try
        {
            var success = await _productService.UpdateProductAsync(id, dto);
            if (!success)
                return NotFoundResponse();

            return SuccessResponse(null, "Product updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product {ProductId}", id);
            throw;
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var success = await _productService.DeleteProductAsync(id);
            if (!success)
                return NotFoundResponse();

            return SuccessResponse<object>(null, "Product deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product {ProductId}", id);
            throw;
        }
    }
}
```

---

## Common Patterns

### Creating a New Entity

1. **Create Entity** in `Domain/Entities/`:

```csharp
public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
}

public enum OrderStatus
{
    Pending,
    Processing,
    Completed,
    Cancelled
}
```

2. **Add to DbContext** in `Infrastructure/Data/AppDbContext.cs`:

```csharp
public DbSet<Order> Orders { get; set; }
```

3. **Create DTOs** in `Services/DTOs/`:

```csharp
public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
}

public class CreateOrderDto
{
    public Guid CustomerId { get; set; }
    public decimal TotalAmount { get; set; }
}
```

4. **Create Service Interface & Implementation** in `Services/Interfaces/` and `Services/Services/`:

```csharp
public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
    Task<OrderDto?> GetOrderByIdAsync(Guid id);
}

public class OrderService : IOrderService
{
    // Implementation...
}
```

5. **Register in DI** in `Program.cs`:

```csharp
services.AddScoped<IOrderService, OrderService>();
```

6. **Create Controller** in `API/Controllers/`:

```csharp
[ApiController]
[Route("api/[controller]")]
public class OrdersController : BaseController
{
    // Endpoints...
}
```

7. **Run Migration**:

```bash
dotnet ef migrations add AddOrder --project agent-test-be.Infrastructure --startup-project agent-test-be.API
dotnet ef database update --project agent-test-be.Infrastructure --startup-project agent-test-be.API
```

---

## Database & Migrations

### Initial Setup

```bash
# From repository root
dotnet ef migrations add InitialCreate --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API
dotnet ef database update --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API
```

### Adding Migrations

```bash
dotnet ef migrations add {MigrationName} --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API
```

### Database Configuration

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=AgentTest;Username=postgres;Password=Tatva@123;"
  }
}
```

### Soft-Delete Pattern

All entities inherit `IsDeleted` flag from `BaseEntity`. Global query filter automatically excludes deleted entities:

```csharp
modelBuilder.Entity<Product>()
    .HasQueryFilter(p => !p.IsDeleted);
```

To delete: Set `IsDeleted = true` instead of removing from database.

---

## API Endpoints

### Response Format

All endpoints return standardized `ApiResponse<T>`:

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Success",
  "data": {
    /* entity or list */
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

### HTTP Status Codes

| Code | Meaning               | Usage                |
| ---- | --------------------- | -------------------- |
| 200  | OK                    | Successful GET, PUT  |
| 201  | Created               | Successful POST      |
| 204  | No Content            | Successful DELETE    |
| 400  | Bad Request           | Validation errors    |
| 404  | Not Found             | Entity not found     |
| 500  | Internal Server Error | Unhandled exceptions |

### Common Endpoint Patterns

```
GET    /api/products              → GetAll()
GET    /api/products/{id}         → GetById(id)
POST   /api/products              → Create(dto)
PUT    /api/products/{id}         → Update(id, dto)
DELETE /api/products/{id}         → Delete(id)
GET    /api/products/search       → Search(query)
GET    /api/products/category/{cat} → GetByCategory(category)
```

---

## Error Handling

### Global Exception Middleware

All unhandled exceptions are caught by `ExceptionHandlingMiddleware` and converted to standardized error responses:

```csharp
namespace AgentTestBe.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        int statusCode = exception switch
        {
            KeyNotFoundException => StatusCodes.Status404NotFound,
            ArgumentException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsJsonAsync(new
        {
            success = false,
            statusCode,
            message = exception.Message,
            timestamp = DateTime.UtcNow
        });
    }
}
```

### Registering in Program.cs

```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

### Service-Level Error Handling

Services throw specific exceptions that middleware converts to appropriate HTTP responses:

```csharp
if (product == null)
    throw new KeyNotFoundException($"Product with ID {id} not found");

if (string.IsNullOrWhiteSpace(name))
    throw new ArgumentException("Product name is required");
```

---

## Dependency Injection

### Service Lifetime Scopes

| Scope         | Lifetime             | Use Case                |
| ------------- | -------------------- | ----------------------- |
| **Transient** | New per request      | Stateless utilities     |
| **Scoped**    | Per HTTP request     | DbContext, Repositories |
| **Singleton** | Application lifetime | Configuration, logging  |

### Registration in Program.cs

```csharp
// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register repositories (Scoped)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register services (Scoped)
builder.Services.AddScoped<IProductService, ProductService>();

// Add logging
builder.Services.AddLogging();

// Add controllers
builder.Services.AddControllers();
```

---

## Code Review Checklist

- [ ] New entity added to DbContext
- [ ] DTOs created for request/response
- [ ] Service interface created before implementation
- [ ] Controller inherits from BaseController
- [ ] All async methods use `async/await`
- [ ] Exceptions have meaningful messages
- [ ] Logging added for important operations
- [ ] Validation performed in service layer
- [ ] DB migration created and tested
- [ ] Endpoint follows REST conventions
- [ ] Response uses ApiResponse wrapper
- [ ] All errors are caught at middleware

---

## Useful Commands

```bash
# Build solution
dotnet build

# Run API server
dotnet run --project backend\agent-test-be.API

# Create migration
dotnet ef migrations add {Name} --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API

# Update database
dotnet ef database update --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API

# Remove last migration
dotnet ef migrations remove --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API

# List migrations
dotnet ef migrations list --project backend\agent-test-be.Infrastructure --startup-project backend\agent-test-be.API
```
