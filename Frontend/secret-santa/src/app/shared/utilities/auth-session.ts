import { Injectable, signal } from '@angular/core';
import { LoginResult, UserRole } from '../../domain/models/auth';

const storageKey = 'secret-santa-session';

@Injectable({ providedIn: 'root' })
export class AuthSession {
  private readonly session = signal<LoginResult | null>(this.restore());

  save_login_response(result: LoginResult): void {
    const session = { token: result.token, roles: result.roles, userName: result.userName, employeeId: result.employeeId};

    sessionStorage.setItem(storageKey, JSON.stringify(session));
    this.session.set(session);
  }

  get_token(): string | null {
    return this.session()?.token ?? null;
  }

  hasRole(role: UserRole): boolean {
    return this.session()?.roles.includes(role) ?? false;
  }

  get_username(): string | null {
  return this.session()?.userName ?? null;
}

get_employeeId(): number | null {
  return this.session()?.employeeId ?? null;
}

  clear(): void {
    sessionStorage.removeItem(storageKey);
    this.session.set(null);
  }

  private restore(): LoginResult | null {
    const saved = sessionStorage.getItem(storageKey);
    if (!saved) return null;

    try {
      const result = JSON.parse(saved) as LoginResult;

      if (typeof result?.token === 'string' && Array.isArray(result.roles)) {
        return result;
      }
    } catch {
    }

    sessionStorage.removeItem(storageKey);
    return null;
  }
}