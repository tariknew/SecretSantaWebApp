import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import type { LoginCredentials, LoginResult } from '../../domain/models/auth';
import { API_CONFIG } from '../../shared/utilities/api.config';

@Injectable({ providedIn: 'root' })
export class AuthApi {
  private readonly http = inject(HttpClient);

  login(credentials: LoginCredentials) {
  return this.http.post<LoginResult>(
    `${API_CONFIG.baseUrl}/Auth/Login`,
    null,
    {
      params: {
        userName: credentials.userName,
        password: credentials.password,
      },
    },
  );
}
}