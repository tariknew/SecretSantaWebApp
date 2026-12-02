import { AdminDashboardStats, EmployeeCreatedAccountsResponse, SecretSantaPair, SecretSantaPairsQuery, SecretSantaPairsResponse } from '../../domain/models/secret-santa';
import type { SecretSantaRepository } from
  '../../domain/repositories/secret-santa.repository';

export class SecretSantaUseCase {
  constructor(
    private readonly repository: SecretSantaRepository,
  ) {}

  generate_pairs(file: File): Promise<EmployeeCreatedAccountsResponse> {
    return this.repository.generate_pairs(file);
  }

  get_generated_pairs(query: SecretSantaPairsQuery): Promise<SecretSantaPairsResponse> {
    return this.repository.get_generated_pairs(query);
  }

  get_admin_dashboard_stats(): Promise<AdminDashboardStats> {
  return this.repository.get_admin_dashboard_stats();
}

get_receiver(employeeId: number): Promise<SecretSantaPair> {
  return this.repository.get_receiver(employeeId);
}
}