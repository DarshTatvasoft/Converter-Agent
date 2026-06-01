import { Injectable } from '@angular/core';
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpErrorResponse,
} from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export interface HttpError {
  status: number;
  message: string;
  timestamp: Date;
  path?: string;
  details?: unknown;
}

@Injectable()
export class HttpErrorInterceptor implements HttpInterceptor {
  constructor() {}

  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {
    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        const httpError = this.handleError(error, request.url);
        console.error('HTTP Error:', httpError);
        return throwError(() => httpError);
      })
    );
  }

  private handleError(error: HttpErrorResponse, path: string): HttpError {
    let message = 'An error occurred';

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      message = error.error.message || 'Network error';
    } else {
      // Server-side error
      message = this.getErrorMessage(error.status);

      if (error.error?.message) {
        message = error.error.message;
      }
    }

    return {
      status: error.status,
      message,
      timestamp: new Date(),
      path,
      details: error.error,
    };
  }

  private getErrorMessage(status: number): string {
    const errorMessages: Record<number, string> = {
      400: 'Bad Request - Invalid data provided',
      401: 'Unauthorized - Please log in',
      403: 'Forbidden - Access denied',
      404: 'Not Found - Resource does not exist',
      408: 'Request Timeout - Please try again',
      409: 'Conflict - Resource already exists',
      422: 'Unprocessable Entity - Validation failed',
      429: 'Too Many Requests - Please try again later',
      500: 'Internal Server Error - Please try again',
      502: 'Bad Gateway - Service unavailable',
      503: 'Service Unavailable - Please try again later',
      504: 'Gateway Timeout - Please try again',
    };

    return errorMessages[status] || `Error ${status} - Request failed`;
  }
}
