export type UserRole = 'Administrator' | 'Employee';

export interface LoginCredentials {
  userName: string;
  password: string;
}

export interface LoginResult {
  token: string;
  userName?: string;
  roles: readonly string[];
  employeeId?: number;
}