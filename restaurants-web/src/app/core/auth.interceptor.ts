import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';

let refreshing = false;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const toast = inject(ToastService);
  const router = inject(Router);
  const token = auth.getAccessToken();
  const isAuthCall = /\/api\/identity\/(login|register|refresh)/.test(req.url);

  const authReq =
    token && !isAuthCall
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !isAuthCall && auth.getRefreshToken() && !refreshing) {
        refreshing = true;
        return auth.refresh().pipe(
          switchMap(() => {
            refreshing = false;
            const retryToken = auth.getAccessToken();
            const retry = retryToken
              ? req.clone({ setHeaders: { Authorization: `Bearer ${retryToken}` } })
              : req;
            return next(retry);
          }),
          catchError((refreshError) => {
            refreshing = false;
            auth.logout();
            return throwError(() => refreshError);
          })
        );
      }

      if (error.status === 401) {
        auth.logout();
      } else if (error.status === 403) {
        toast.show('Not allowed. You may not own this restaurant.', 'error');
      } else if (error.status === 404) {
        toast.show('Not found.', 'error');
        void router.navigate(['/']);
      }

      return throwError(() => error);
    })
  );
};
