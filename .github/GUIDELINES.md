## IMPORTANT: Read this file before generating any code

These guidelines apply every time you convert React/Lovable 
components to this project. Never deviate from these patterns. 
If you are unsure where to place a file, check the Project 
Mapping section below before generating anything.

## Source project information
- Angular app root: frontend/agent-test-fe
- .NET Solution 1: backend/backend.sln
- Lovable React source: lovable-design-repo/src

# Agent Project - Full-Stack Development Guidelines

> **Master Guidelines Document for .NET 8 Backend + Angular 20 Frontend**  
> Located in: `Converted/.github/GUIDELINES.md`  
> Last Updated: June 2026

---

## Table of Contents

1. [Quick Reference](#quick-reference)
2. [Full-Stack Architecture](#full-stack-architecture)
3. [Backend Guidelines (.NET 8)](#backend-guidelines-net-8)
4. [Frontend Guidelines (Angular 20)](#frontend-guidelines-angular-20)
5. [Integration Patterns](#integration-patterns)
6. [Common Workflows](#common-workflows)
7. [Development Commands](#development-commands)
8. [Code Review Checklists](#code-review-checklists)

---

## Quick Reference

### Project Locations

```
Agent/
├── Converted/
│   ├── backend/
│   │   ├── agent-test-be.API/              # ASP.NET Core API
│   │   ├── agent-test-be.Domain/           # Business entities
│   │   ├── agent-test-be.Infrastructure/   # Data access
│   │   ├── agent-test-be.Services/         # Business logic & DTOs
│   │   └── .github/guidelines.md           # .NET-specific patterns
│   │
│   └── frontend/agent-test-fe/
│       ├── src/app/                        # Angular application
│       ├── src/styles/                     # Global styling
│       └── .github/guidelines.md           # Angular-specific patterns
│
├── Converted/.github/GUIDELINES.md         # This file (master reference)
└── simple-notes/                           # Lovable React source project
```

### Key Naming Patterns

| Layer                  | Pattern                                | Example                                    |
| ---------------------- | -------------------------------------- | ------------------------------------------ |
| **Backend Entity**     | PascalCase                             | `Product.cs`, `Order.cs`                   |
| **Backend DTO**        | `{Entity}Dto`                          | `ProductDto.cs`, `CreateProductDto.cs`     |
| **Backend Service**    | `I{Entity}Service` → `{Entity}Service` | `IProductService.cs` → `ProductService.cs` |
| **Backend Controller** | `{Entities}Controller`                 | `ProductsController.cs`                    |
| **Frontend Component** | kebab-case                             | `product-list.component.ts`                |
| **Frontend Service**   | kebab-case                             | `product.service.ts`                       |
| **Frontend Model**     | kebab-case                             | `product.model.ts`                         |

### HTTP Endpoint Mapping

| Operation | HTTP Method | Backend URL          | Frontend Service                  |
| --------- | ----------- | -------------------- | --------------------------------- |
| List      | GET         | `/api/Products`      | `productService.getAll$()`        |
| Get One   | GET         | `/api/Products/{id}` | `productService.getById$(id)`     |
| Create    | POST        | `/api/Products`      | `productService.create$(dto)`     |
| Update    | PUT         | `/api/Products/{id}` | `productService.update$(id, dto)` |
| Delete    | DELETE      | `/api/Products/{id}` | `productService.delete$(id)`      |

---

## Full-Stack Architecture

### Layered Architecture Overview

```
┌─────────────────────────────────────┐
│        FRONTEND (Angular)           │
│  ┌─────────────────────────────┐   │
│  │   Page Components           │   │
│  │  (Dashboard, Notes, Tasks)  │   │
│  └──────────────┬──────────────┘   │
│                 │                   │
│  ┌──────────────▼──────────────┐   │
│  │   Feature Services          │   │
│  │  (BehaviorSubject + HTTP)   │   │
│  └──────────────┬──────────────┘   │
│                 │                   │
│  ┌──────────────▼──────────────┐   │
│  │   BaseApiService            │   │
│  │  (HTTP Wrapper)             │   │
│  └──────────────┬──────────────┘   │
└─────────────────┼────────────────────┘
                  │
        HttpClient + Interceptor
        (Error handling, auth)
                  │
┌─────────────────▼────────────────────┐
│      HTTP Requests (REST API)        │
│   Content-Type: application/json     │
│   Auth: Bearer Token (if needed)     │
└─────────────────┬────────────────────┘
                  │
┌─────────────────▼────────────────────┐
│        BACKEND (.NET 8)              │
│  ┌─────────────────────────────┐    │
│  │   Controllers (Routes)      │    │
│  │  Validate → Call Service    │    │
│  └──────────────┬──────────────┘    │
│                 │                    │
│  ┌──────────────▼──────────────┐    │
│  │   Services (Business Logic) │    │
│  │  DTOs → Entity Mapping      │    │
│  │  Validation & Transformation│    │
│  └──────────────┬──────────────┘    │
│                 │                    │
│  ┌──────────────▼──────────────┐    │
│  │   Repository (Data Access)  │    │
│  │  Generic CRUD operations    │    │
│  │  Soft-delete pattern        │    │
│  └──────────────┬──────────────┘    │
│                 │                    │
│  ┌──────────────▼──────────────┐    │
│  │   DbContext (EF Core)       │    │
│  │  PostgreSQL with migrations │    │
│  │  Global query filters       │    │
│  └─────────────────────────────┘    │
└─────────────────────────────────────┘
```

### Data Flow Example: Fetch Products

```
1. User clicks "Load Products" button
   └─> DashboardPageComponent.ngOnInit()

2. Component injects DashboardService
   └─> readonly dashboardService = inject(DashboardService)

3. Service calls fetchDashboardData()
   └─> this.get<ApiResponse<ProductDto[]>>('/Products')

4. BaseApiService makes HTTP GET request
   └─> HttpClient.get('http://localhost:5198/api/Products')

5. HttpErrorInterceptor intercepts response (error handling)
   └─> Catches errors, maps status codes, logs

6. Backend receives request at ProductsController
   └─> GetAllProducts() in ProductsController

7. Controller calls service method
   └─> _productService.GetAllProductsAsync()

8. Service calls repository
   └─> _repository.GetAllAsync()

9. Repository queries DbContext
   └─> _context.Set<Product>().ToListAsync()

10. Database returns entities
    └─> SELECT * FROM product WHERE is_deleted = false

11. Service returns DTOs (mapping Product → ProductDto)
    └─> List<ProductDto> with all fields

12. Controller wraps in ApiResponse
    └─> SuccessResponse(products, "Products retrieved successfully")

13. HTTP response returns to frontend (JSON)
    └─> { success: true, statusCode: 200, data: [...], ... }

14. Frontend service receives response
    └─> map((response) => response.data) → BehaviorSubject

15. Component receives observable through async pipe
    └─> {{ products$ | async | as products }}

16. Template renders data
    └─> Metric cards display product counts, revenue, etc.
```

---

## Backend Guidelines (.NET 8)

### Project Structure

```
Converted/backend/
├── backend.sln                          # Solution file
├── global.json                          # .NET 8 version pinning
├── agent-test-be.API/                   # API Layer - HTTP Endpoints
│   ├── Controllers/
│   │   ├── BaseController.cs           # Base response helpers
│   │   └── ProductsController.cs       # Feature endpoints
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs
│   ├── Program.cs                      # DI + Middleware setup
│   ├── appsettings.json                # Config (DB connection)
│   └── agent-test-be.API.csproj
│
├── agent-test-be.Domain/                # Domain Layer - Business Models
│   ├── Entities/
│   │   ├── BaseEntity.cs               # Audit + soft-delete
│   │   └── Product.cs                  # Domain model
│   ├── Repositories/
│   │   └── IRepository.cs              # Generic interface
│   └── agent-test-be.Domain.csproj
│
├── agent-test-be.Infrastructure/        # Infrastructure Layer - Data Access
│   ├── Data/
│   │   ├── AppDbContext.cs             # EF Core context
│   │   └── AppDbContextFactory.cs      # Design-time factory
│   ├── Repositories/
│   │   └── Repository.cs               # Generic implementation
│   └── agent-test-be.Infrastructure.csproj
│
└── agent-test-be.Services/              # Services Layer - Business Logic
    ├── Common/
    │   └── ApiResponse.cs              # Response wrapper
    ├── DTOs/
    │   └── ProductDto.cs               # Data transfer objects
    ├── Interfaces/
    │   └── IProductService.cs          # Service contract
    ├── Services/
    │   └── ProductService.cs           # Implementation
    └── agent-test-be.Services.csproj
```

### Namespace Organization

```csharp
AgentTestBe.Domain.Entities          // Pure business models
AgentTestBe.Domain.Repositories      // Repository interfaces

AgentTestBe.Infrastructure.Data      // EF Core DbContext
AgentTestBe.Infrastructure.Repositories // Repository implementations

AgentTestBe.Services.Common          // Shared utilities (ApiResponse)
AgentTestBe.Services.DTOs            // Data transfer objects
AgentTestBe.Services.Interfaces      // Service contracts
AgentTestBe.Services.Services        // Business logic implementations

AgentTestBe.API.Controllers          // HTTP endpoints
AgentTestBe.API.Middleware           // Cross-cutting concerns
```

### Naming Conventions - Backend

| Item                 | Convention             | Example                          |
| -------------------- | ---------------------- | -------------------------------- |
| Entity Class         | PascalCase             | `Product`, `Order`, `Note`       |
| Entity File          | `{Entity}.cs`          | `Product.cs`                     |
| DTO Class            | `{Entity}Dto`          | `ProductDto`, `CreateProductDto` |
| Service Interface    | `I{Entity}Service`     | `IProductService`                |
| Service Class        | `{Entity}Service`      | `ProductService`                 |
| Controller           | `{Entities}Controller` | `ProductsController`             |
| DbContext            | `AppDbContext`         | Not entity-specific              |
| Repository Interface | `IRepository<T>`       | Generic                          |
| Middleware           | `{Name}Middleware`     | `ExceptionHandlingMiddleware`    |

### Async Method Convention

All I/O methods must be async with `Async` suffix:

```csharp
// ✅ Correct
public async Task<ProductDto> GetProductAsync(Guid id)
public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
public async Task CreateProductAsync(CreateProductDto dto)
public async Task UpdateProductAsync(Guid id, UpdateProductDto dto)
public async Task DeleteProductAsync(Guid id)

// ❌ Avoid
public ProductDto GetProduct(Guid id)
public List<ProductDto> GetAllProducts()
```

### Creating a New Entity (Full Workflow)

#### Step 1: Create Domain Entity

```csharp
// Converted/backend/agent-test-be.Domain/Entities/Order.cs
namespace AgentTestBe.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }
}

public enum OrderStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Cancelled = 3
}
```

#### Step 2: Add to DbContext

```csharp
// Converted/backend/agent-test-be.Infrastructure/Data/AppDbContext.cs
public DbSet<Order> Orders { get; set; }
```

#### Step 3: Create DTOs

```csharp
// Converted/backend/agent-test-be.Services/DTOs/OrderDto.cs
namespace AgentTestBe.Services.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime OrderDate { get; set; }
}

public class CreateOrderDto
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
}

public class UpdateOrderDto
{
    public string? CustomerName { get; set; }
    public decimal? TotalAmount { get; set; }
    public OrderStatus? Status { get; set; }
}
```

#### Step 4: Create Service Interface

```csharp
// Converted/backend/agent-test-be.Services/Interfaces/IOrderService.cs
namespace AgentTestBe.Services.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<OrderDto?> GetOrderByIdAsync(Guid id);
    Task<OrderDto> CreateOrderAsync(CreateOrderDto dto);
    Task<bool> UpdateOrderAsync(Guid id, UpdateOrderDto dto);
    Task<bool> DeleteOrderAsync(Guid id);
}
```

#### Step 5: Implement Service

```csharp
// Converted/backend/agent-test-be.Services/Services/OrderService.cs
namespace AgentTestBe.Services.Services;

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _repository;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IRepository<Order> repository, ILogger<OrderService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(dto.CustomerName))
            throw new ArgumentException("Customer name is required");

        if (dto.TotalAmount <= 0)
            throw new ArgumentException("Total amount must be greater than zero");

        // Create entity
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            TotalAmount = dto.TotalAmount,
            Status = OrderStatus.Pending,
            OrderDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        // Save
        await _repository.AddAsync(order);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Order created: {OrderId} for customer {CustomerId}", order.Id, dto.CustomerId);

        return MapToDto(order);
    }

    private OrderDto MapToDto(Order order) => new()
    {
        Id = order.Id,
        CustomerId = order.CustomerId,
        CustomerName = order.CustomerName,
        TotalAmount = order.TotalAmount,
        Status = order.Status,
        OrderDate = order.OrderDate
    };

    // ... implement other methods
}
```

#### Step 6: Register in DI

```csharp
// Converted/backend/agent-test-be.API/Program.cs
builder.Services.AddScoped<IOrderService, OrderService>();
```

#### Step 7: Create Controller

```csharp
// Converted/backend/agent-test-be.API/Controllers/OrdersController.cs
namespace AgentTestBe.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : BaseController
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return SuccessResponse(orders, "Orders retrieved successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders");
            throw;
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(dto);
            return SuccessResponse(order, "Order created successfully", 201);
        }
        catch (ArgumentException ex)
        {
            return BadRequestResponse(ex.Message);
        }
    }

    // ... implement other endpoints
}
```

#### Step 8: Run Migration

```bash
cd backend
dotnet ef migrations add AddOrder --project agent-test-be.Infrastructure --startup-project agent-test-be.API
dotnet ef database update --project agent-test-be.Infrastructure --startup-project agent-test-be.API
```

### API Response Format

All endpoints return standardized `ApiResponse<T>`:

```json
{
  "success": true,
  "statusCode": 200,
  "message": "Orders retrieved successfully",
  "data": [
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "customerId": "660e8400-e29b-41d4-a716-446655440000",
      "customerName": "John Doe",
      "totalAmount": 1500.0,
      "status": 0,
      "orderDate": "2024-01-15T10:30:00Z"
    }
  ],
  "errors": null,
  "timestamp": "2024-01-15T10:30:45Z"
}
```

### HTTP Status Codes

| Code | Meaning               | When to Use                               |
| ---- | --------------------- | ----------------------------------------- |
| 200  | OK                    | Successful GET, PUT, PATCH                |
| 201  | Created               | Successful POST (resource created)        |
| 204  | No Content            | Successful DELETE                         |
| 400  | Bad Request           | Validation error, malformed input         |
| 401  | Unauthorized          | Missing/invalid authentication            |
| 403  | Forbidden             | Authenticated but no permission           |
| 404  | Not Found             | Resource doesn't exist                    |
| 409  | Conflict              | Duplicate entity, business rule violation |
| 500  | Internal Server Error | Unhandled exception                       |

### Error Handling

**Global Exception Middleware** catches all exceptions and returns standardized errors:

```csharp
private static Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    int statusCode = exception switch
    {
        KeyNotFoundException => StatusCodes.Status404NotFound,
        ArgumentException => StatusCodes.Status400BadRequest,
        InvalidOperationException => StatusCodes.Status409Conflict,
        UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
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
```

### Soft-Delete Pattern

All entities inherit `IsDeleted` flag. Global query filter automatically excludes deleted records:

```csharp
// In AppDbContext.OnModelCreating()
modelBuilder.Entity<Product>()
    .HasQueryFilter(p => !p.IsDeleted);

// To "delete" an entity:
product.IsDeleted = true;
product.UpdatedAt = DateTime.UtcNow;
await _repository.UpdateAsync(product);
```

### Backend Code Review Checklist

- [ ] Entity inherits from `BaseEntity`
- [ ] Entity added to `AppDbContext` DbSet
- [ ] DTOs created (Dto, CreateDto, UpdateDto)
- [ ] Service interface defined before implementation
- [ ] Service implements business logic and validation
- [ ] All async methods use `Async` suffix
- [ ] Controller inherits from `BaseController`
- [ ] Controller uses `SuccessResponse()` and error helpers
- [ ] Exception handling in controller try-catch
- [ ] Logging added for important operations
- [ ] Validation performed in service layer
- [ ] Repository injected, not DbContext directly
- [ ] Endpoints follow REST conventions
- [ ] Migration created and tested
- [ ] Response wrapped in `ApiResponse<T>`
- [ ] Timestamp included in responses

---

## Frontend Guidelines (Angular 20)

### Project Structure

```
Converted/frontend/agent-test-fe/
├── angular.json                        # Angular CLI config
├── tsconfig.json                       # TypeScript config
├── package.json                        # Dependencies
├── src/
│   ├── index.html                      # HTML entry point
│   ├── main.ts                         # Bootstrap file
│   ├── styles.scss                     # Global styles
│   │
│   ├── app/
│   │   ├── app.ts                      # Root component
│   │   ├── app.routes.ts               # Route definitions
│   │   ├── app.config.ts               # Provider setup
│   │   │
│   │   ├── core/                       # Singleton services & interceptors
│   │   │   ├── interceptors/
│   │   │   │   └── http-error.interceptor.ts
│   │   │   ├── services/
│   │   │   │   └── base-api.service.ts
│   │   │   └── guards/                 # Route guards (if needed)
│   │   │
│   │   ├── models/                     # TypeScript interfaces
│   │   │   ├── product.model.ts
│   │   │   ├── order.model.ts
│   │   │   └── dashboard.model.ts
│   │   │
│   │   ├── shared/                     # Reusable components
│   │   │   ├── components/
│   │   │   ├── directives/
│   │   │   └── pipes/
│   │   │
│   │   └── features/                   # Lazy-loaded feature modules
│   │       ├── dashboard/
│   │       │   ├── dashboard.service.ts
│   │       │   ├── pages/
│   │       │   │   ├── dashboard-page.component.ts
│   │       │   │   ├── dashboard-page.component.html
│   │       │   │   └── dashboard-page.component.scss
│   │       │   └── components/
│   │       │
│   │       ├── products/
│   │       │   ├── product.service.ts
│   │       │   ├── pages/
│   │       │   │   └── product-list.component.ts
│   │       │   └── components/
│   │       │
│   │       └── orders/
│   │           ├── order.service.ts
│   │           ├── pages/
│   │           └── components/
│   │
│   └── styles/
│       ├── _variables.scss             # Design tokens
│       ├── _mixins.scss                # SCSS mixins
│       ├── _utilities.scss             # Utility classes
│       └── styles.scss                 # Global imports
```

### Naming Conventions - Frontend

| Item                    | Convention             | Example                             |
| ----------------------- | ---------------------- | ----------------------------------- |
| Component File          | kebab-case             | `product-list.component.ts`         |
| Component Class         | PascalCase + Component | `ProductListComponent`              |
| Service File            | kebab-case             | `product.service.ts`                |
| Service Class           | PascalCase + Service   | `ProductService`                    |
| Model File              | kebab-case             | `product.model.ts`                  |
| Interface               | PascalCase             | `ProductDto`, `IProductService`     |
| Observable Property     | $ suffix               | `products$`, `isLoading$`           |
| Subject/BehaviorSubject | $ suffix (private)     | `private destroy$`, `private data$` |
| CSS Class               | kebab-case             | `.metric-card`, `.dashboard-header` |
| SCSS Variable           | $kebab-case            | `$primary-color`, `$spacing-md`     |

### Standalone Component Pattern

All new components are **standalone** (no NgModule):

```typescript
import { Component, inject, OnInit, OnDestroy } from "@angular/core";
import { CommonModule } from "@angular/common";
import { ReactiveFormsModule, FormBuilder, FormGroup } from "@angular/forms";
import { Subject } from "rxjs";
import { takeUntil } from "rxjs/operators";

import { ProductService } from "../product.service";
import { ProductDto } from "../../../models/product.model";

@Component({
  selector: "app-product-list",
  standalone: true, // Required
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: "./product-list.component.html",
  styleUrls: ["./product-list.component.scss"],
})
export class ProductListComponent implements OnInit, OnDestroy {
  // Dependency injection using inject() function
  readonly productService = inject(ProductService);
  readonly formBuilder = inject(FormBuilder);

  // Observable streams (always end with $)
  products$ = this.productService.products$;
  isLoading$ = this.productService.isLoading$;
  error$ = this.productService.error$;

  // Forms
  filterForm: FormGroup;

  // Lifecycle management (prevent memory leaks)
  private destroy$ = new Subject<void>();

  constructor() {
    this.filterForm = this.formBuilder.group({
      category: [""],
      minPrice: [0],
      maxPrice: [999999],
    });
  }

  ngOnInit(): void {
    // Load initial data
    this.productService.fetchProducts();

    // Subscribe to form changes
    this.filterForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.applyFilters());
  }

  ngOnDestroy(): void {
    // Cleanup subscriptions
    this.destroy$.next();
    this.destroy$.complete();
  }

  applyFilters(): void {
    const filters = this.filterForm.value;
    this.productService.fetchProducts(filters);
  }
}
```

### HTTP Service Pattern

**Base Service** (global, reusable):

```typescript
// src/app/core/services/base-api.service.ts
import { Injectable, inject } from "@angular/core";
import { HttpClient, HttpParams } from "@angular/common/http";
import { Observable } from "rxjs";

export interface ApiResponse<T> {
  success: boolean;
  statusCode: number;
  message: string;
  data: T;
  errors?: any;
  timestamp: string;
}

@Injectable({
  providedIn: "root",
})
export class BaseApiService {
  protected readonly http = inject(HttpClient);
  protected baseUrl = "http://localhost:5198/api";

  protected get<T>(
    endpoint: string,
    params?: Record<string, string | number>,
  ): Observable<T> {
    let httpParams = new HttpParams();
    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        httpParams = httpParams.set(key, String(value));
      });
    }
    return this.http.get<T>(`${this.baseUrl}${endpoint}`, {
      params: httpParams,
    });
  }

  protected post<T>(endpoint: string, body: any): Observable<T> {
    return this.http.post<T>(`${this.baseUrl}${endpoint}`, body);
  }

  protected put<T>(endpoint: string, body: any): Observable<T> {
    return this.http.put<T>(`${this.baseUrl}${endpoint}`, body);
  }

  protected patch<T>(endpoint: string, body: any): Observable<T> {
    return this.http.patch<T>(`${this.baseUrl}${endpoint}`, body);
  }

  protected delete<T>(endpoint: string): Observable<T> {
    return this.http.delete<T>(`${this.baseUrl}${endpoint}`);
  }
}
```

**Feature Service** (domain-specific, manages state):

```typescript
// src/app/features/products/product.service.ts
import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable } from "rxjs";
import { tap, catchError } from "rxjs/operators";
import { of } from "rxjs";

import {
  BaseApiService,
  ApiResponse,
} from "../../core/services/base-api.service";
import { ProductDto } from "../../models/product.model";

@Injectable({
  providedIn: "root",
})
export class ProductService extends BaseApiService {
  // Private state
  private readonly products$ = new BehaviorSubject<ProductDto[]>([]);
  private readonly isLoading$ = new BehaviorSubject<boolean>(false);
  private readonly error$ = new BehaviorSubject<string | null>(null);

  // Public observables (read-only from components)
  getProducts$(): Observable<ProductDto[]> {
    return this.products$.asObservable();
  }

  getIsLoading$(): Observable<boolean> {
    return this.isLoading$.asObservable();
  }

  getError$(): Observable<string | null> {
    return this.error$.asObservable();
  }

  // API calls
  fetchProducts(filters?: any): Observable<ProductDto[]> {
    this.isLoading$.next(true);
    this.error$.next(null);

    return this.get<ApiResponse<ProductDto[]>>("/Products", filters).pipe(
      tap((response) => {
        if (!response?.success || !response?.data) {
          throw new Error(response?.message || "Invalid response");
        }

        const products = Array.isArray(response.data) ? response.data : [];
        this.products$.next(products);
        this.isLoading$.next(false);
      }),
      catchError((err) => {
        const message = err?.message || "Failed to load products";
        this.error$.next(message);
        this.isLoading$.next(false);
        console.error("Error fetching products:", err);
        return of([]);
      }),
    );
  }

  createProduct(dto: CreateProductDto): Observable<ProductDto> {
    return this.post<ApiResponse<ProductDto>>("/Products", dto).pipe(
      tap((response) => {
        if (response?.data) {
          this.products$.next([...this.products$.value, response.data]);
        }
      }),
    );
  }

  updateProduct(id: string, dto: UpdateProductDto): Observable<ProductDto> {
    return this.put<ApiResponse<ProductDto>>(`/Products/${id}`, dto).pipe(
      tap((response) => {
        if (response?.data) {
          const products = this.products$.value.map((p) =>
            p.id === id ? response.data : p,
          );
          this.products$.next(products);
        }
      }),
    );
  }

  deleteProduct(id: string): Observable<void> {
    return this.delete<ApiResponse<void>>(`/Products/${id}`).pipe(
      tap(() => {
        const products = this.products$.value.filter((p) => p.id !== id);
        this.products$.next(products);
      }),
    );
  }
}
```

### Reactive Forms Pattern

```typescript
// Form definition in component
filterForm: FormGroup = this.formBuilder.group({
  name: ['', [Validators.required, Validators.minLength(3)]],
  price: [0, [Validators.required, Validators.min(0)]],
  category: [''],
  inStock: [true],
});

// Access form in template
<form [formGroup]="filterForm" (ngSubmit)="onSubmit()">
  <input formControlName="name" placeholder="Product name" />

  <div *ngIf="filterForm.get('name')?.hasError('required')">
    Name is required
  </div>

  <button [disabled]="!filterForm.valid">Save</button>
</form>

// In component method
onSubmit(): void {
  if (this.filterForm.valid) {
    const product = this.filterForm.value;
    this.productService.createProduct(product).subscribe({
      next: () => console.log('Product created'),
      error: (err) => console.error('Error:', err),
    });
  }
}
```

### Routing Configuration

```typescript
// src/app/app.routes.ts
import { Routes } from "@angular/router";

export const routes: Routes = [
  {
    path: "",
    redirectTo: "dashboard",
    pathMatch: "full",
  },
  {
    path: "dashboard",
    loadComponent: () =>
      import("./features/dashboard/pages/dashboard-page.component").then(
        (m) => m.DashboardPageComponent,
      ),
  },
  {
    path: "products",
    loadComponent: () =>
      import("./features/products/pages/product-list.component").then(
        (m) => m.ProductListComponent,
      ),
  },
  {
    path: "orders",
    loadComponent: () =>
      import("./features/orders/pages/order-list.component").then(
        (m) => m.OrderListComponent,
      ),
  },
  {
    path: "**",
    redirectTo: "dashboard",
  },
];
```

### Design Tokens (SCSS)

```scss
// src/styles/_variables.scss

// Colors
$primary-color: #007bff;
$secondary-color: #6c757d;
$success-color: #28a745;
$danger-color: #dc3545;
$warning-color: #ffc107;
$info-color: #17a2b8;
$light-color: #f8f9fa;
$dark-color: #343a40;

// Spacing (Base: 8px)
$spacing-xs: 4px;
$spacing-sm: 8px;
$spacing-md: 16px;
$spacing-lg: 24px;
$spacing-xl: 32px;
$spacing-2xl: 48px;

// Typography
$font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
$font-size-sm: 12px;
$font-size-base: 14px;
$font-size-lg: 16px;
$font-size-xl: 20px;

// Shadows
$shadow-sm: 0 1px 2px rgba(0, 0, 0, 0.05);
$shadow-md: 0 4px 6px rgba(0, 0, 0, 0.1);
$shadow-lg: 0 10px 15px rgba(0, 0, 0, 0.1);

// Breakpoints
$breakpoint-sm: 576px;
$breakpoint-md: 768px;
$breakpoint-lg: 992px;
$breakpoint-xl: 1200px;
```

### SCSS Mixins

```scss
// src/styles/_mixins.scss

@mixin flex-center {
  display: flex;
  align-items: center;
  justify-content: center;
}

@mixin flex-between {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

@mixin smooth-transition($property: all, $duration: 0.3s) {
  transition: $property $duration ease-in-out;
}

@mixin responsive-grid($cols-sm: 1, $cols-md: 2, $cols-lg: 3) {
  display: grid;
  grid-template-columns: repeat($cols-sm, 1fr);
  gap: $spacing-md;

  @media (min-width: $breakpoint-md) {
    grid-template-columns: repeat($cols-md, 1fr);
  }

  @media (min-width: $breakpoint-lg) {
    grid-template-columns: repeat($cols-lg, 1fr);
  }
}
```

### Frontend Code Review Checklist

- [ ] Component uses `standalone: true`
- [ ] Dependencies injected with `inject()` (not constructor)
- [ ] `OnDestroy` implemented with `takeUntil()`
- [ ] Observable properties end with `$`
- [ ] Template uses `async` pipe with observables
- [ ] Forms use `ReactiveFormsModule`
- [ ] Service extends `BaseApiService`
- [ ] Models placed in `src/app/models/`
- [ ] SCSS imports `_variables` and uses design tokens
- [ ] Error handling via global interceptor
- [ ] Routes use `loadComponent` for lazy loading
- [ ] Component selector uses `app-` prefix
- [ ] Files follow kebab-case naming
- [ ] No memory leaks in subscriptions

---

## Integration Patterns

### Creating a Complete Feature (Notes CRUD)

#### Backend Implementation

**1. Entity (Domain Layer)**

```csharp
// Domain/Entities/Note.cs
public class Note : BaseEntity
{
    public string Title { get; set; }
    public string Content { get; set; }
    public string? Category { get; set; }
}
```

**2. DTOs (Services Layer)**

```csharp
// Services/DTOs/NoteDto.cs
public class NoteDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string? Category { get; set; }
}

public class CreateNoteDto
{
    public string Title { get; set; }
    public string Content { get; set; }
    public string? Category { get; set; }
}
```

**3. Service Interface & Implementation**

```csharp
// Services/Interfaces/INoteService.cs
public interface INoteService
{
    Task<IEnumerable<NoteDto>> GetAllNotesAsync();
    Task<NoteDto?> GetNoteByIdAsync(Guid id);
    Task<NoteDto> CreateNoteAsync(CreateNoteDto dto);
    Task<bool> UpdateNoteAsync(Guid id, CreateNoteDto dto);
    Task<bool> DeleteNoteAsync(Guid id);
}

// Services/Services/NoteService.cs
public class NoteService : INoteService
{
    private readonly IRepository<Note> _repository;
    private readonly ILogger<NoteService> _logger;

    public NoteService(IRepository<Note> repository, ILogger<NoteService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<NoteDto>> GetAllNotesAsync()
    {
        var notes = await _repository.GetAllAsync();
        return notes.Select(MapToDto).ToList();
    }

    public async Task<NoteDto> CreateNoteAsync(CreateNoteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required");

        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            Category = dto.Category,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(note);
        await _repository.SaveChangesAsync();

        _logger.LogInformation("Note created: {NoteId}", note.Id);
        return MapToDto(note);
    }

    private NoteDto MapToDto(Note note) => new()
    {
        Id = note.Id,
        Title = note.Title,
        Content = note.Content,
        Category = note.Category
    };

    // ... implement other methods
}
```

**4. Controller**

```csharp
// API/Controllers/NotesController.cs
[ApiController]
[Route("api/[controller]")]
public class NotesController : BaseController
{
    private readonly INoteService _noteService;

    public NotesController(INoteService noteService)
    {
        _noteService = noteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notes = await _noteService.GetAllNotesAsync();
        return SuccessResponse(notes);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNoteDto dto)
    {
        var note = await _noteService.CreateNoteAsync(dto);
        return SuccessResponse(note, "Note created successfully", 201);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateNoteDto dto)
    {
        var success = await _noteService.UpdateNoteAsync(id, dto);
        if (!success)
            return NotFoundResponse();
        return SuccessResponse(null, "Note updated");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _noteService.DeleteNoteAsync(id);
        if (!success)
            return NotFoundResponse();
        return SuccessResponse<object>(null, "Note deleted");
    }
}
```

**5. DI Registration**

```csharp
// Program.cs
builder.Services.AddScoped<INoteService, NoteService>();
```

**6. Migration**

```bash
dotnet ef migrations add AddNote --project agent-test-be.Infrastructure --startup-project agent-test-be.API
dotnet ef database update --project agent-test-be.Infrastructure --startup-project agent-test-be.API
```

#### Frontend Implementation

**1. Model/Interface**

```typescript
// src/app/models/note.model.ts
export interface NoteDto {
  id: string;
  title: string;
  content: string;
  category?: string;
  createdAt: string;
  updatedAt: string;
}

export interface CreateNoteDto {
  title: string;
  content: string;
  category?: string;
}
```

**2. Service**

```typescript
// src/app/features/notes/note.service.ts
import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable } from "rxjs";
import { tap, catchError } from "rxjs/operators";
import { of } from "rxjs";

import {
  BaseApiService,
  ApiResponse,
} from "../../core/services/base-api.service";
import { NoteDto, CreateNoteDto } from "../../models/note.model";

@Injectable({
  providedIn: "root",
})
export class NoteService extends BaseApiService {
  private readonly notes$ = new BehaviorSubject<NoteDto[]>([]);
  private readonly isLoading$ = new BehaviorSubject<boolean>(false);
  private readonly error$ = new BehaviorSubject<string | null>(null);

  getNotes$(): Observable<NoteDto[]> {
    return this.notes$.asObservable();
  }

  getIsLoading$(): Observable<boolean> {
    return this.isLoading$.asObservable();
  }

  getError$(): Observable<string | null> {
    return this.error$.asObservable();
  }

  fetchNotes(): void {
    this.isLoading$.next(true);
    this.get<ApiResponse<NoteDto[]>>("/Notes")
      .pipe(
        tap((response) => {
          const notes = response?.data || [];
          this.notes$.next(notes);
          this.isLoading$.next(false);
        }),
        catchError((err) => {
          this.error$.next(err?.message || "Failed to load notes");
          this.isLoading$.next(false);
          return of([]);
        }),
      )
      .subscribe();
  }

  createNote(dto: CreateNoteDto): Observable<NoteDto> {
    return this.post<ApiResponse<NoteDto>>("/Notes", dto).pipe(
      tap((response) => {
        if (response?.data) {
          this.notes$.next([...this.notes$.value, response.data]);
        }
      }),
    );
  }

  updateNote(id: string, dto: CreateNoteDto): Observable<NoteDto> {
    return this.put<ApiResponse<NoteDto>>(`/Notes/${id}`, dto).pipe(
      tap((response) => {
        if (response?.data) {
          const notes = this.notes$.value.map((n) =>
            n.id === id ? response.data : n,
          );
          this.notes$.next(notes);
        }
      }),
    );
  }

  deleteNote(id: string): Observable<void> {
    return this.delete<ApiResponse<void>>(`/Notes/${id}`).pipe(
      tap(() => {
        const notes = this.notes$.value.filter((n) => n.id !== id);
        this.notes$.next(notes);
      }),
    );
  }
}
```

**3. Page Component**

```typescript
// src/app/features/notes/pages/note-list.component.ts
import { Component, inject, OnInit, OnDestroy } from "@angular/core";
import { CommonModule } from "@angular/common";
import { ReactiveFormsModule, FormBuilder, FormGroup } from "@angular/forms";
import { Subject } from "rxjs";
import { takeUntil } from "rxjs/operators";

import { NoteService } from "../note.service";

@Component({
  selector: "app-note-list",
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: "./note-list.component.html",
  styleUrls: ["./note-list.component.scss"],
})
export class NoteListComponent implements OnInit, OnDestroy {
  readonly noteService = inject(NoteService);
  readonly formBuilder = inject(FormBuilder);

  notes$ = this.noteService.getNotes$();
  isLoading$ = this.noteService.getIsLoading$();
  error$ = this.noteService.getError$();

  createForm: FormGroup;
  private destroy$ = new Subject<void>();

  constructor() {
    this.createForm = this.formBuilder.group({
      title: [""],
      content: [""],
      category: [""],
    });
  }

  ngOnInit(): void {
    this.noteService.fetchNotes();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onCreate(): void {
    if (this.createForm.valid) {
      this.noteService
        .createNote(this.createForm.value)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.createForm.reset();
            console.log("Note created successfully");
          },
          error: (err) => console.error("Error creating note:", err),
        });
    }
  }

  onDelete(id: string): void {
    this.noteService
      .deleteNote(id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        error: (err) => console.error("Error deleting note:", err),
      });
  }
}
```

**4. Template**

```html
<!-- src/app/features/notes/pages/note-list.component.html -->
<div class="notes-container">
  <h1>My Notes</h1>

  <!-- Create Form -->
  <form [formGroup]="createForm" (ngSubmit)="onCreate()">
    <input formControlName="title" placeholder="Note title" />
    <textarea formControlName="content" placeholder="Note content"></textarea>
    <input formControlName="category" placeholder="Category (optional)" />
    <button type="submit">Create Note</button>
  </form>

  <!-- Loading State -->
  <div *ngIf="isLoading$ | async">Loading notes...</div>

  <!-- Error State -->
  <div *ngIf="error$ | async as error" class="alert alert-error">
    {{ error }}
  </div>

  <!-- Notes List -->
  <div *ngIf="notes$ | async as notes" class="notes-grid">
    <div *ngFor="let note of notes" class="note-card">
      <h3>{{ note.title }}</h3>
      <p>{{ note.content }}</p>
      <button (click)="onDelete(note.id)">Delete</button>
    </div>
  </div>
</div>
```

**5. Styling**

```scss
// src/app/features/notes/pages/note-list.component.scss
@import "../../../../styles/variables";

.notes-container {
  padding: $spacing-lg;
}

.notes-grid {
  @include responsive-grid($cols-sm: 1, $cols-md: 2, $cols-lg: 3);
}

.note-card {
  background: white;
  padding: $spacing-md;
  border-radius: 8px;
  box-shadow: $shadow-md;
  @include smooth-transition;

  &:hover {
    box-shadow: $shadow-lg;
  }
}
```

**6. Route Registration**

```typescript
// src/app/app.routes.ts
{
  path: 'notes',
  loadComponent: () =>
    import('./features/notes/pages/note-list.component').then(
      (m) => m.NoteListComponent,
    ),
}
```

---

## Common Workflows

### Adding a New CRUD Feature

**Step 1:** Create backend entity, DTOs, service, controller  
**Step 2:** Run migration to update database  
**Step 3:** Create frontend model interfaces  
**Step 4:** Create frontend service extending BaseApiService  
**Step 5:** Create frontend page component  
**Step 6:** Add route to app.routes.ts  
**Step 7:** Test in browser (verify HTTP calls in DevTools)

### Handling API Errors

**Backend:** Global middleware converts exceptions to standardized JSON  
**Frontend:** HTTP interceptor catches errors, maps status codes, stores in error$  
**Component:** Template displays error messages using `error$ | async`

### Updating Shared State

Backend: Service mutates BehaviorSubject → Component receives via async pipe  
Frontend: Multiple components subscribe to same Observable → Automatic sync

### Form Validation

**Reactive Forms:** FormBuilder defines validators at group level  
**Template:** `*ngIf="form.get('field')?.errors"` displays validation messages  
**Submission:** `onSubmit()` checks `form.valid` before calling service

---

## Development Commands

### Backend (.NET)

```bash
# Build solution
cd backend
dotnet build

# Run API server (default: http://localhost:5198)
dotnet run --project agent-test-be.API

# Create migration
dotnet ef migrations add {MigrationName} --project agent-test-be.Infrastructure --startup-project agent-test-be.API

# Update database
dotnet ef database update --project agent-test-be.Infrastructure --startup-project agent-test-be.API

# Remove last migration
dotnet ef migrations remove --project agent-test-be.Infrastructure --startup-project agent-test-be.API

# List migrations
dotnet ef migrations list --project agent-test-be.Infrastructure --startup-project agent-test-be.API
```

### Frontend (Angular)

```bash
# Install dependencies
cd Converted/frontend/agent-test-fe
npm install

# Start dev server (default: http://localhost:4200)
ng serve

# Build for production
ng build --configuration=production

# Run tests
ng test

# Generate component
ng generate component features/my-feature/pages/my-page

# Generate service
ng generate service features/my-feature/my-feature

# Generate interface/model
ng generate interface models/my-model
```

### Full-Stack Testing

```bash
# Terminal 1: Start Backend
cd Converted/backend
dotnet run --project agent-test-be.API

# Terminal 2: Start Frontend
cd Converted/frontend/agent-test-fe
ng serve

# Terminal 3: Open browser
# Navigate to http://localhost:4200
# Open DevTools (F12) → Network tab
# Perform CRUD operations and inspect HTTP requests/responses
```

---

## Code Review Checklists

### Backend Pull Request Checklist

- [ ] New/modified entities inherit from `BaseEntity`
- [ ] Entities added to `AppDbContext`
- [ ] DTOs created (Dto, CreateDto, UpdateDto)
- [ ] Service interface defined before implementation
- [ ] Service methods use `async/await` with `Async` suffix
- [ ] Validation in service layer (not controller)
- [ ] Controller inherits from `BaseController`
- [ ] All endpoints use `SuccessResponse()` wrapper
- [ ] Error handling: try-catch in controller, middleware handles exceptions
- [ ] Logging for important operations
- [ ] Repository injected (not DbContext directly)
- [ ] Endpoints follow REST conventions
- [ ] Migration created and tested
- [ ] All responses wrapped in `ApiResponse<T>`
- [ ] Timestamp included in responses
- [ ] Documentation/XML comments added

### Frontend Pull Request Checklist

- [ ] Components use `standalone: true`
- [ ] Dependencies injected with `inject()` (not constructor)
- [ ] `OnDestroy` implemented with `takeUntil()`
- [ ] Observable properties end with `$`
- [ ] Template uses `async` pipe with observables
- [ ] Forms use `ReactiveFormsModule`
- [ ] Service extends `BaseApiService`
- [ ] Models placed in `src/app/models/`
- [ ] SCSS imports `_variables`, uses design tokens
- [ ] Error handling via global interceptor
- [ ] Routes use `loadComponent` for lazy loading
- [ ] Component selector uses `app-` prefix
- [ ] Files follow kebab-case naming
- [ ] No memory leaks in subscriptions
- [ ] TypeScript strict mode enabled
- [ ] Responsive design tested on mobile/tablet/desktop

---

## Troubleshooting

### Backend Issues

| Problem                 | Solution                                                    |
| ----------------------- | ----------------------------------------------------------- |
| DbContext not found     | Run `dotnet ef database update` to apply migrations         |
| API returns 500         | Check backend logs, examine ExceptionHandlingMiddleware     |
| CORS errors             | Ensure CORS policy in `Program.cs` includes frontend origin |
| NuGet package not found | Update `.csproj`, run `dotnet restore`                      |
| Migration fails         | Check `AllowZero`, semantic naming, unique constraints      |

### Frontend Issues

| Problem                     | Solution                                                                |
| --------------------------- | ----------------------------------------------------------------------- |
| Blank page                  | Check `app.html` has `<router-outlet>`, `app.ts` is standalone          |
| HTTP 404                    | Verify backend URL in `BaseApiService.baseUrl`                          |
| Observable not updating     | Ensure component uses `async` pipe or subscribes with `takeUntil()`     |
| Form validation not working | Check `FormBuilder.group()` validators, inspect form state in DevTools  |
| CORS errors                 | Check browser console, backend CORS policy must include frontend origin |

---

## References & Additional Resources

- [Backend Guidelines](../backend/.github/guidelines.md) - Detailed .NET 8 patterns
- [Frontend Guidelines](../frontend/.github/guidelines.md) - Detailed Angular 20 patterns
- [.NET 8 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [Angular 20 Documentation](https://angular.io)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/)
- [RxJS](https://rxjs.dev/)

---

**Last Updated:** June 1, 2026  
**Maintained By:** Development Team  
**Review Frequency:** Quarterly or after major changes
