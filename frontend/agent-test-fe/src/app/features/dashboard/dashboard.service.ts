import { Injectable, inject } from '@angular/core';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { BaseApiService, ApiResponse } from '../../core/services/base-api.service';
import { ProductDto } from '../../models/product.model';
import { DashboardData } from '../../models/dashboard.model';

@Injectable({
  providedIn: 'root',
})
export class DashboardService extends BaseApiService {
  private readonly dashboardData$ = new BehaviorSubject<DashboardData | null>(null);
  private readonly isLoading$ = new BehaviorSubject<boolean>(false);
  private readonly error$ = new BehaviorSubject<string | null>(null);

  /**
   * Observable streams
   */
  getDashboardData$(): Observable<DashboardData | null> {
    return this.dashboardData$.asObservable();
  }

  getIsLoading$(): Observable<boolean> {
    return this.isLoading$.asObservable();
  }

  getError$(): Observable<string | null> {
    return this.error$.asObservable();
  }

  /**
   * Current state getters
   */
  getDashboardDataValue(): DashboardData | null {
    return this.dashboardData$.value;
  }

  isLoadingValue(): boolean {
    return this.isLoading$.value;
  }

  getErrorValue(): string | null {
    return this.error$.value;
  }

  /**
   * Fetch dashboard data
   */
  fetchDashboardData(): Observable<DashboardData> {
    this.isLoading$.next(true);
    this.error$.next(null);

    // Call backend Products API and compute simple metrics
    return this.get<ApiResponse<ProductDto[]>>('/Products').pipe(
      map((response) => {
        // Extract products from ApiResponse wrapper
        if (!response?.success || !response?.data) {
          throw new Error(response?.message || 'Invalid response from server');
        }

        const products = Array.isArray(response.data) ? response.data : [];
        const totalProducts = products.length;
        const activeProducts = products.filter((p) => p.isActive).length;
        const totalRevenue = products.reduce((s, p) => s + (p.price || 0), 0);
        const averagePrice = totalProducts > 0 ? totalRevenue / totalProducts : 0;

        const data: DashboardData = {
          title: 'Dashboard',
          description: `${totalProducts} products loaded successfully`,
          metrics: {
            totalProducts,
            activeProducts,
            totalRevenue,
            averagePrice,
          },
          lastUpdated: new Date(response.timestamp),
          statusCode: response.statusCode,
          message: response.message,
          success: response.success,
          timestamp: response.timestamp,
        };

        return data;
      }),
      tap((d) => {
        this.dashboardData$.next(d);
        this.isLoading$.next(false);
      }),
      catchError((err) => {
        const errorMessage = err?.message || err?.error?.message || 'Failed to load dashboard data';
        this.error$.next(errorMessage);
        this.isLoading$.next(false);
        console.error('Dashboard error:', errorMessage, err);
        return of({
          title: 'Dashboard',
          description: `Error: ${errorMessage}`,
          metrics: { totalProducts: 0, activeProducts: 0, totalRevenue: 0, averagePrice: 0 },
          lastUpdated: new Date(),
        } as DashboardData);
      }),
    );
  }

  /**
   * Update dashboard data
   */
  updateDashboardData(data: Partial<DashboardData>): void {
    const current = this.dashboardData$.value;
    if (current) {
      this.dashboardData$.next({ ...current, ...data });
    }
  }

  /**
   * Clear dashboard data
   */
  clearDashboardData(): void {
    this.dashboardData$.next(null);
    this.error$.next(null);
    this.isLoading$.next(false);
  }
}
