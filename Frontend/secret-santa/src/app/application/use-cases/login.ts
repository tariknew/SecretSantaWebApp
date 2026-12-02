import type { LoginCredentials, LoginResult } from '../../domain/models/auth';
import type { AuthRepository } from '../../domain/repositories/auth.repository';

export class LoginUseCase {
  constructor(private readonly repository: AuthRepository) {}

  execute(credentials: LoginCredentials): Promise<LoginResult> {
    return this.repository.login(credentials);
  }
}