import type { LoginCredentials, LoginResult } from '../models/auth';

export abstract class AuthRepository {
  abstract login(credentials: LoginCredentials): Promise<LoginResult>;
}