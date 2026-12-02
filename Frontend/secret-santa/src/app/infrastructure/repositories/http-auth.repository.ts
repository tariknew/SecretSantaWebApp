import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import type { LoginCredentials, LoginResult } from '../../domain/models/auth';
import { AuthRepository } from '../../domain/repositories/auth.repository';
import { AuthApi } from '../api/auth.api';

@Injectable()
export class HttpAuthRepository extends AuthRepository {
  private readonly api = inject(AuthApi);

  override login(credentials: LoginCredentials): Promise<LoginResult> {
    return firstValueFrom(this.api.login(credentials));
  }
}