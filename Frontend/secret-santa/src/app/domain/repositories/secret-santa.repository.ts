import { AdminDashboardStats, EmployeeCreatedAccountsResponse, SecretSantaPair, SecretSantaPairsQuery, SecretSantaPairsResponse } from "../models/secret-santa";

export abstract class SecretSantaRepository {
  abstract generate_pairs(file: File): Promise<EmployeeCreatedAccountsResponse>;
  abstract get_generated_pairs(query: SecretSantaPairsQuery): Promise<SecretSantaPairsResponse>;
  abstract get_admin_dashboard_stats(): Promise<AdminDashboardStats>;
  abstract get_receiver(employeeId: number): Promise<SecretSantaPair>;
}

