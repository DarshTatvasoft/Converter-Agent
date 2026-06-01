import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ApiResponse<T> {
  success: boolean;
  statusCode: number;
  message: string;
  data: T;
  errors?: any;
  timestamp: string;
}

export interface PaginatedResponse<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
}

@Injectable({
  providedIn: 'root',
})
export class BaseApiService {
  protected baseUrl: string = 'http://localhost:5198/api';
  protected http = inject(HttpClient);
  /**
   * GET request
   */
  protected get<T>(
    endpoint: string,
    params?: HttpParams | Record<string, string | number | boolean>,
  ): Observable<T> {
    const httpParams = this.parseParams(params);
    return this.http.get<T>(`${this.baseUrl}${endpoint}`, {
      params: httpParams,
    });
  }

  /**
   * POST request
   */
  protected post<T>(
    endpoint: string,
    body: unknown,
    params?: HttpParams | Record<string, string | number | boolean>,
  ): Observable<T> {
    const httpParams = this.parseParams(params);
    return this.http.post<T>(`${this.baseUrl}${endpoint}`, body, {
      params: httpParams,
    });
  }

  /**
   * PUT request
   */
  protected put<T>(
    endpoint: string,
    body: unknown,
    params?: HttpParams | Record<string, string | number | boolean>,
  ): Observable<T> {
    const httpParams = this.parseParams(params);
    return this.http.put<T>(`${this.baseUrl}${endpoint}`, body, {
      params: httpParams,
    });
  }

  /**
   * PATCH request
   */
  protected patch<T>(
    endpoint: string,
    body: unknown,
    params?: HttpParams | Record<string, string | number | boolean>,
  ): Observable<T> {
    const httpParams = this.parseParams(params);
    return this.http.patch<T>(`${this.baseUrl}${endpoint}`, body, {
      params: httpParams,
    });
  }

  /**
   * DELETE request
   */
  protected delete<T>(
    endpoint: string,
    params?: HttpParams | Record<string, string | number | boolean>,
  ): Observable<T> {
    const httpParams = this.parseParams(params);
    return this.http.delete<T>(`${this.baseUrl}${endpoint}`, {
      params: httpParams,
    });
  }

  /**
   * Parse params from object or HttpParams
   */
  private parseParams(params?: HttpParams | Record<string, string | number | boolean>): HttpParams {
    if (!params) {
      return new HttpParams();
    }

    if (params instanceof HttpParams) {
      return params;
    }

    let httpParams = new HttpParams();
    Object.entries(params).forEach(([key, value]) => {
      httpParams = httpParams.set(key, String(value));
    });

    return httpParams;
  }
}
