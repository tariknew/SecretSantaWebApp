import type { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthSession } from './auth-session';
import { API_CONFIG } from './api.config';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const token = inject(AuthSession).get_token();

  const apiBaseUrl = API_CONFIG.baseUrl;
  const loginUrl = `${apiBaseUrl}/Auth/Login`;

  if (
  !token ||
  !request.url.startsWith(`${apiBaseUrl}/`) ||
  request.url === loginUrl
) {
  return next(request);
}

  return next(
    request.clone({
      setHeaders: { Authorization: `Bearer ${token}` },
    }),
  );
};