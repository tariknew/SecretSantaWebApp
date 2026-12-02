import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SecretSantaApi } from
  '../api/secret-santa.api';
import { AdminDashboardStats, EmployeeCreatedAccountsResponse, SecretSantaPair, SecretSantaPairsQuery, SecretSantaPairsResponse } from '../../domain/models/secret-santa';
import { SecretSantaRepository } from '../../domain/repositories/secret-santa.repository';

@Injectable()
export class HttpSecretSantaRepository
  extends SecretSantaRepository {
  private readonly api = inject(SecretSantaApi);

  override async generate_pairs(file: File): Promise<EmployeeCreatedAccountsResponse> {
    const response = await firstValueFrom(this.api.generate_pairs(file));
    
    return {
      secretSantaListId: response.secretSantaListId,
      employees: response.employees,
    };
  }

  override get_generated_pairs(query: SecretSantaPairsQuery): Promise<SecretSantaPairsResponse> {
    return firstValueFrom(this.api.get_generated_pairs(query));
  }

  override get_admin_dashboard_stats(): Promise<AdminDashboardStats> {
  return firstValueFrom(this.api.get_admin_dashboard_stats());
}

override get_receiver(employeeId: number): Promise<SecretSantaPair> {
  return firstValueFrom(this.api.get_receiver(employeeId));
}
}