# Frontend Development Guidelines

> Angular 20+ / TypeScript / RxJS / Reactive Forms / SCSS

## Table of Contents

1. [Project Structure](#project-structure)
2. [Naming Conventions](#naming-conventions)
3. [Component Architecture](#component-architecture)
4. [Services & HTTP](#services--http)
5. [State Management](#state-management)
6. [Routing](#routing)
7. [Forms](#forms)
8. [Error Handling](#error-handling)
9. [Styling](#styling)

---

## Project Structure

```
frontend/agent-test-fe/
├── angular.json                        # Angular CLI configuration
├── tsconfig.json                       # TypeScript configuration
├── package.json                        # Dependencies
├── src/
│   ├── index.html                      # Entry point
│   ├── main.ts                         # Bootstrap
│   ├── server.ts                       # Server bootstrap
│   ├── styles.scss                     # Global styles
│   ├── app/
│   │   ├── app.ts                      # Root component
│   │   ├── app.routes.ts               # Root routing config
│   │   ├── app.config.ts               # App configuration (providers)
│   │   ├── core/                       # Singleton services, interceptors
│   │   │   ├── interceptors/           # HttpClient interceptors
│   │   │   │   └── http-error.interceptor.ts
│   │   │   └── services/               # Global services
│   │   │       └── base-api.service.ts
│   │   ├── models/                     # TypeScript interfaces & types
│   │   │   ├── product.model.ts
│   │   │   └── dashboard.model.ts
│   │   ├── shared/                     # Shared components, directives, pipes
│   │   │   ├── components/
│   │   │   ├── directives/
│   │   │   └── pipes/
│   │   └── features/                   # Feature modules (lazy-loaded)
│   │       └── dashboard/
│   │           ├── dashboard.service.ts
│   │           ├── pages/              # Page-level components
│   │           │   ├── dashboard-page.component.ts
│   │           │   ├── dashboard-page.component.html
│   │           │   └── dashboard-page.component.scss
│   │           └── components/         # Feature-specific components
│   └── styles/
│       ├── _variables.scss             # Design tokens
│       ├── _mixins.scss                # Reusable SCSS mixins
│       └── _utilities.scss             # Utility classes
```

### Architecture Layers

```
Feature Routes (app.routes.ts)
    ↓
Page Components (standalone)
    ↓
Feature Services (BehaviorSubject + HTTP)
    ↓
BaseApiService (HTTP wrapper)
    ↓
HttpClient + Interceptors (http-error.interceptor.ts)
    ↓
Models (TypeScript interfaces)
```

---

## Naming Conventions

### Files & Components

| Item                | Convention                     | Example                         |
| ------------------- | ------------------------------ | ------------------------------- |
| **Component File**  | kebab-case                     | `dashboard-page.component.ts`   |
| **Service File**    | kebab-case with `.service`     | `dashboard.service.ts`          |
| **Component Class** | PascalCase + 'Component'       | `class DashboardPageComponent`  |
| **Service Class**   | PascalCase + 'Service'         | `class DashboardService`        |
| **Model/Interface** | PascalCase                     | `interface DashboardData`       |
| **Model File**      | kebab-case                     | `dashboard.model.ts`            |
| **Interceptor**     | kebab-case with `.interceptor` | `http-error.interceptor.ts`     |
| **Pipe/Directive**  | kebab-case                     | `custom-highlight.directive.ts` |

### Directory Names

- Plural for collection: `components/`, `services/`, `models/`, `pages/`
- Singular for singleton: `core/`, `shared/`
- Feature names: lowercase, kebab-case: `dashboard/`, `product-list/`, `user-profile/`

### Selectors (HTML Tags)

```typescript
@Component({
  selector: 'app-dashboard-page',  // Always use 'app-' prefix
  // ...
})
```

### Variables & Properties

```typescript
// Public observables (always end with $)
data$: Observable<ProductDto[]>;
isLoading$: BehaviorSubject<boolean>;

// Private subjects
private destroy$ = new Subject<void>();

// Regular properties (no $ suffix)
readonly dashboardService = inject(DashboardService);
private formBuilder = inject(FormBuilder);

// Methods (camelCase, verb-based)
fetchDashboardData()
onFilterChange()
handleError()
```

---

## Component Architecture

### Standalone Component Template

All new components are **standalone** (no NgModule):

```typescript
import { Component, inject, OnInit, OnDestroy } from "@angular/core";
import { CommonModule } from "@angular/common";
import { ReactiveFormsModule, FormBuilder, FormGroup } from "@angular/forms";
import { takeUntil } from "rxjs/operators";
import { Subject } from "rxjs";

import { DashboardService } from "../dashboard.service";
import { DashboardData } from "../../../models/dashboard.model";

@Component({
  selector: "app-dashboard-page",
  standalone: true, // ← Required for standalone
  imports: [
    CommonModule,
    ReactiveFormsModule,
    // Additional imports...
  ],
  templateUrl: "./dashboard-page.component.html",
  styleUrls: ["./dashboard-page.component.scss"],
})
export class DashboardPageComponent implements OnInit, OnDestroy {
  // Inject dependencies using inject() function
  readonly dashboardService = inject(DashboardService);
  readonly formBuilder = inject(FormBuilder);

  // Observables
  data$ = this.dashboardService.data$;
  isLoading$ = this.dashboardService.isLoading$;
  error$ = this.dashboardService.error$;

  // Forms
  filterForm: FormGroup;

  // Lifecycle management
  private destroy$ = new Subject<void>();

  constructor() {
    this.filterForm = this.formBuilder.group({
      dateRange: [""],
      metric: [""],
    });
  }

  ngOnInit(): void {
    this.dashboardService.fetchDashboardData();

    this.filterForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.onFilterChange());
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onFilterChange(): void {
    this.dashboardService.fetchDashboardData();
  }
}
```

### Key Principles

1. **Use `inject()` over constructor injection**

   ```typescript
   readonly service = inject(MyService);  // ✅ Correct

   // ❌ Avoid constructor injection
   // constructor(private service: MyService) { }
   ```

2. **Use `readonly` for injected dependencies**

   ```typescript
   readonly service = inject(MyService);
   ```

3. **Always implement `OnDestroy`** and use `takeUntil()` to prevent memory leaks

   ```typescript
   private destroy$ = new Subject<void>();

   ngOnInit() {
     this.service.data$.pipe(takeUntil(this.destroy$)).subscribe(...);
   }

   ngOnDestroy() {
     this.destroy$.next();
     this.destroy$.complete();
   }
   ```

4. **Bind to observables using async pipe**
   ```html
   <div>{{ data$ | async }}</div>
   ```

---

## Services & HTTP

### BaseApiService (HTTP Wrapper)

Located: `src/app/core/services/base-api.service.ts`

Provides typed HTTP methods for all feature services:

```typescript
import { Injectable, inject } from "@angular/core";
import {
  HttpClient,
  HttpParams,
  HttpErrorResponse,
} from "@angular/common/http";
import { Observable } from "rxjs";

@Injectable()
export class BaseApiService {
  protected readonly http = inject(HttpClient);
  protected baseUrl = "/api";

  protected get<T>(endpoint: string, params?: any): Observable<T> {
    let httpParams = new HttpParams();
    if (params) {
      Object.keys(params).forEach((key) => {
        httpParams = httpParams.set(key, params[key]);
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

### Feature Service Pattern

Located: `src/app/features/{feature}/{feature}.service.ts`

Extends `BaseApiService` and manages feature-specific state:

```typescript
import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable } from "rxjs";
import { tap, catchError } from "rxjs/operators";

import { BaseApiService } from "../../../core/services/base-api.service";
import { ProductDto } from "../../../models/product.model";
import {
  DashboardData,
  DashboardMetrics,
} from "../../../models/dashboard.model";

@Injectable()
export class DashboardService extends BaseApiService {
  // Observable state (read-only from components)
  data$ = new BehaviorSubject<DashboardData | null>(null);
  isLoading$ = new BehaviorSubject<boolean>(false);
  error$ = new BehaviorSubject<string | null>(null);

  fetchDashboardData(): Observable<DashboardData> {
    this.isLoading$.next(true);
    this.error$.next(null);

    return this.get<ProductDto[]>("/Products").pipe(
      // Transform products into dashboard metrics
      tap((products: ProductDto[]) => {
        const metrics: DashboardMetrics = {
          totalProducts: products?.length || 0,
          activeProducts: products ? products.filter((p) => p.isActive).length : 0,
          totalRevenue: products?.reduce((s, p) => s + (p.price || 0), 0) || 0,
          averagePrice:
            products.length > 0
              ? products.reduce((sum, p) => sum + p.price, 0) / products.length
              : 0,
        };

        const dashboardData: DashboardData = {
          title: "Dashboard",
          description: "Overview of your products",
          metrics,
          lastUpdated: new Date(),
        };

        this.data$.next(dashboardData);
        this.isLoading$.next(false);
      }),
      catchError((error) => {
        this.error$.next(error.message || "Error fetching data");
        this.isLoading$.next(false);
        throw error;
      }),
    );
  }
}
```

### Using Services

```typescript
export class MyComponent implements OnInit {
  readonly myService = inject(MyService);

  data$ = this.myService.data$;

  ngOnInit() {
    this.myService.fetchData();
  }
}
```

---

## State Management

### BehaviorSubject Pattern

All state is managed with **BehaviorSubject** (similar to backend's reactive patterns):

```typescript
// Service
private data$ = new BehaviorSubject<T>(initialValue);

// Component
readonly data$ = this.service.data$;

// Template
{{ data$ | async }}
```

### Multi-Value State Container

For complex state with multiple properties:

```typescript
interface DashboardState {
  data: DashboardData | null;
  isLoading: boolean;
  error: string | null;
}

@Injectable()
export class DashboardService {
  private state$ = new BehaviorSubject<DashboardState>({
    data: null,
    isLoading: false,
    error: null,
  });

  // Selectors
  data$ = this.state$.pipe(map((s) => s.data));
  isLoading$ = this.state$.pipe(map((s) => s.isLoading));
  error$ = this.state$.pipe(map((s) => s.error));

  // Mutators
  private updateState(partial: Partial<DashboardState>) {
    this.state$.next({ ...this.state$.value, ...partial });
  }
}
```

---

## Routing

### Root Routing Configuration

Located: `src/app/app.routes.ts`

```typescript
import { Routes } from "@angular/router";

export const APP_ROUTES: Routes = [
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
      import("./features/products/pages/product-list/product-list.component").then(
        (m) => m.ProductListComponent,
      ),
  },
  {
    path: "**",
    redirectTo: "dashboard",
  },
];
```

### Feature Routes (Optional)

For feature modules with multiple routes, create feature-specific routing:

```typescript
// src/app/features/products/products.routes.ts
import { Routes } from "@angular/router";

export const PRODUCTS_ROUTES: Routes = [
  {
    path: "",
    component: ProductListComponent,
  },
  {
    path: ":id",
    component: ProductDetailComponent,
  },
];
```

Then reference in root routes:

```typescript
{
  path: 'products',
  loadChildren: () =>
    import('./features/products/products.routes').then(m => m.PRODUCTS_ROUTES),
}
```

### Lazy Loading

All feature routes use `loadComponent` (Angular 14+):

```typescript
loadComponent: () =>
  import("./features/dashboard/pages/dashboard-page.component").then(
    (m) => m.DashboardPageComponent,
  );
```

---

## Forms

### Reactive Forms Pattern

All forms use **ReactiveFormsModule** with typed `FormBuilder`:

```typescript
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  Validators,
} from "@angular/forms";

@Component({
  standalone: true,
  imports: [ReactiveFormsModule],
})
export class ProductFormComponent {
  readonly formBuilder = inject(FormBuilder);

  productForm: FormGroup;

  constructor() {
    this.productForm = this.formBuilder.group({
      name: ["", [Validators.required, Validators.minLength(3)]],
      price: [0, [Validators.required, Validators.min(0)]],
      stock: [0, Validators.required],
      category: [""],
    });
  }

  onSubmit() {
    if (this.productForm.valid) {
      const product: CreateProductDto = this.productForm.value;
      // Submit to service...
    }
  }
}
```

### Form Validation

```html
<form [formGroup]="productForm" (ngSubmit)="onSubmit()">
  <input formControlName="name" />

  <p *ngIf="productForm.get('name')?.hasError('required')">Name is required</p>

  <button [disabled]="!productForm.valid">Submit</button>
</form>
```

---

## Error Handling

### Global HTTP Error Interceptor

Located: `src/app/core/interceptors/http-error.interceptor.ts`

Handles all HTTP errors globally:

```typescript
import { Injectable } from "@angular/core";
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpErrorResponse,
} from "@angular/common/http";
import { Observable, throwError } from "rxjs";
import { catchError } from "rxjs/operators";

export interface HttpError {
  status: number;
  message: string;
  timestamp: string;
  path?: string;
  details?: string;
}

@Injectable()
export class HttpErrorInterceptor implements HttpInterceptor {
  intercept(
    request: HttpRequest<any>,
    next: HttpHandler,
  ): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        const httpError: HttpError = {
          status: error.status,
          message: this.getErrorMessage(error),
          timestamp: new Date().toISOString(),
          path: error.url || "",
        };

        console.error("HTTP Error:", httpError);
        return throwError(() => httpError);
      }),
    );
  }

  private getErrorMessage(error: HttpErrorResponse): string {
    switch (error.status) {
      case 400:
        return "Bad request. Please check your input.";
      case 401:
        return "Unauthorized. Please log in.";
      case 404:
        return "Resource not found.";
      case 500:
        return "Server error. Please try again later.";
      default:
        return error.message || "An unknown error occurred.";
    }
  }
}
```

### Registering Interceptor

Located: `src/app/app.config.ts`

```typescript
import { ApplicationConfig, provideZoneChangeDetection } from "@angular/core";
import { provideRouter } from "@angular/router";
import {
  provideHttpClient,
  withInterceptors,
  HTTP_INTERCEPTORS,
} from "@angular/common/http";

import { APP_ROUTES } from "./app.routes";
import { HttpErrorInterceptor } from "./core/interceptors/http-error.interceptor";

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(APP_ROUTES),
    provideHttpClient(),
    {
      provide: HTTP_INTERCEPTORS,
      useClass: HttpErrorInterceptor,
      multi: true,
    },
  ],
};
```

---

## Styling

### Design Tokens (\_variables.scss)

Located: `src/styles/_variables.scss`

```scss
// Colors
$primary-color: #007bff;
$secondary-color: #6c757d;
$success-color: #28a745;
$danger-color: #dc3545;
$warning-color: #ffc107;
$info-color: #17a2b8;
$light-color: #f8f9fa;
$dark-color: #343a40;

// Spacing (8px base)
$spacing-xs: 4px;
$spacing-sm: 8px;
$spacing-md: 16px;
$spacing-lg: 24px;
$spacing-xl: 32px;
$spacing-2xl: 48px;

// Typography
$font-family-sans:
  -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue",
  Arial, sans-serif;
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

### Mixins (\_mixins.scss)

```scss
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

@mixin responsive-text($sm, $md, $lg) {
  font-size: $sm;

  @media (min-width: $breakpoint-md) {
    font-size: $md;
  }

  @media (min-width: $breakpoint-lg) {
    font-size: $lg;
  }
}
```

### Component Styling

Every component imports global variables:

```scss
// dashboard-page.component.scss
@import "../../../styles/variables";

.dashboard {
  padding: $spacing-lg;
  background-color: $light-color;
}

.metrics-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: $spacing-md;
}

.metric-card {
  background: white;
  padding: $spacing-md;
  border-radius: 8px;
  box-shadow: $shadow-md;
  @include smooth-transition;

  &:hover {
    box-shadow: $shadow-lg;
  }
}

@media (max-width: $breakpoint-md) {
  .metrics-grid {
    grid-template-columns: 1fr;
  }
}
```

### Global Styles (styles.scss)

```scss
@import 'variables';
@import 'mixins';

* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: $font-family-sans;
  font-size: $font-size-base;
  color: $dark-color;
  background-color: $light-color;
}

h1 {
  font-size: $font-size-xl;
  font-weight: 600;
  margin-bottom: $spacing-md;
}

// Utility classes
.text-center {
  text-align: center;
}

.mt-{1,2,3,4} {
  margin-top: $spacing-sm * {1,2,3,4};
}

.flex {
  display: flex;
}

.gap-{1,2,3} {
  gap: $spacing-sm * {1,2,3};
}
```

---

## Code Review Checklist

- [ ] Component uses standalone: true
- [ ] Dependencies injected with `inject()`
- [ ] OnDestroy implemented with `takeUntil()`
- [ ] No memory leaks in subscriptions
- [ ] Observables use $ suffix convention
- [ ] Template binds with async pipe
- [ ] Forms use ReactiveFormsModule
- [ ] Service extends BaseApiService
- [ ] Models defined in centralized models folder
- [ ] SCSS imports \_variables
- [ ] Error handling via interceptor
- [ ] Lazy loading with loadComponent
- [ ] Component selector uses app- prefix
- [ ] Files follow kebab-case naming

---

## Useful Commands

```bash
# Start development server
ng serve

# Build for production
ng build --configuration=production

# Run tests
ng test

# Generate new component
ng generate component features/my-feature/pages/my-page

# Generate new service
ng generate service features/my-feature/my-feature

# Generate new interface
ng generate interface models/my-model
```

---

## Creating a New Feature

1. **Create directories**:

   ```
   src/app/features/my-feature/
     ├── pages/my-feature-page/
     │   ├── my-feature-page.component.ts
     │   ├── my-feature-page.component.html
     │   └── my-feature-page.component.scss
     ├── components/          (optional sub-components)
     └── my-feature.service.ts
   ```

2. **Create models** in `src/app/models/`:

   ```typescript
   export interface MyFeatureDto {
     /* ... */
   }
   export interface MyFeatureData {
     /* ... */
   }
   ```

3. **Create service** extending `BaseApiService`:

   ```typescript
   @Injectable()
   export class MyFeatureService extends BaseApiService {
     data$ = new BehaviorSubject<MyFeatureData | null>(null);

     fetchData() {
       return this.get<MyFeatureDto[]>("/MyFeature").pipe(
         tap((data) => this.data$.next(transformData(data))),
       );
     }
   }
   ```

4. **Create component**:

   ```typescript
   @Component({
     selector: "app-my-feature-page",
     standalone: true,
     imports: [CommonModule, ReactiveFormsModule],
     templateUrl: "./my-feature-page.component.html",
     styleUrls: ["./my-feature-page.component.scss"],
   })
   export class MyFeaturePageComponent implements OnInit, OnDestroy {
     /* ... */
   }
   ```

5. **Add route** in `src/app/app.routes.ts`:

   ```typescript
   {
     path: 'my-feature',
     loadComponent: () =>
       import('./features/my-feature/pages/my-feature-page/my-feature-page.component')
         .then(m => m.MyFeaturePageComponent),
   }
   ```

6. **Create backend endpoint** following backend guidelines

7. **Test end-to-end** in browser

---

## Best Practices

### Performance

- Use OnPush change detection where possible
- Unsubscribe from observables in ngOnDestroy
- Lazy load routes
- Use trackBy in \*ngFor loops

### Readability

- Keep components small and focused
- Use typed services
- Prefer composition over inheritance
- Add JSDoc comments for public methods

### Testing

- Generate components/services with Angular CLI
- Write unit tests for services
- Test component inputs/outputs
- Mock HTTP calls in tests

### Security

- Always sanitize user input (DomSanitizer)
- Use HttpClient for API calls
- Enable strict mode in tsconfig.json
- Update dependencies regularly
