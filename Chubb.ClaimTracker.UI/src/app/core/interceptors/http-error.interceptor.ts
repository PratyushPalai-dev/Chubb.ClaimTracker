import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import { catchError, throwError } from 'rxjs';

export const httpErrorInterceptor: HttpInterceptorFn =
  (req, next) => {

    return next(req).pipe(
      catchError((error: HttpErrorResponse) => {

        let errorMessage: string;

        switch (error.status) {

          case 0:
            errorMessage =
              'Unable to connect to the server. Please try again.';
            break;

          case 400:
            errorMessage =
              'Invalid request. Please check your input.';
            break;

          case 401:
            errorMessage =
              'Authentication is required.';
            break;

          case 403:
            errorMessage =
              'You do not have permission to perform this action.';
            break;

          case 404:
            errorMessage =
              'The requested claim or resource was not found.';
            break;

          case 409:
            errorMessage =
              'This claim has been modified by another adjuster. Please refresh and try again.';
            break;

          case 429:
            errorMessage =
              'Too many requests. Please try again later.';
            break;

          case 500:
            errorMessage =
              'An unexpected server error occurred.';
            break;

          default:
            errorMessage =
              'Something went wrong. Please try again.';
        }

        // Preserve backend business validation messages
        if (
          (error.status === 400 || error.status === 409) &&
          typeof error.error?.detail === 'string'
        ) {
          errorMessage = error.error.detail;
        }

        return throwError(() => ({
          status: error.status,
          message: errorMessage,
          validationErrors:
            error.status === 400
              ? error.error?.errors ?? null
              : null
        }));
      })
    );
};