import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_CONFIG } from '../../shared/utilities/api.config';
import { AdminDashboardStats, EmployeeCreatedAccountsResponse, SecretSantaPair, SecretSantaPairsQuery, SecretSantaPairsResponse } from '../../domain/models/secret-santa';

@Injectable({ providedIn: 'root' })
export class SecretSantaApi {
  private readonly http = inject(HttpClient);

  generate_pairs(file: File) {
    const body = new FormData();
    body.append('file', file);

    return this.http.post<EmployeeCreatedAccountsResponse>(`${API_CONFIG.baseUrl}/SecretSanta/GenerateSecretSantaPairs`, body);
  }

  get_generated_pairs({ secretSantaListCreatedAt, secretSantaListId, pageNumber, pageSize, fullName, includeTime, pairsWithoutReceiver }: SecretSantaPairsQuery) {
    let params = new HttpParams();

  if (pageNumber != null && pageSize != null) {
    params = params
      .set('PageNumber', pageNumber - 1)
      .set('PageSize', pageSize);
  }

    if (secretSantaListCreatedAt) {
  params = params
    .set('SecretSantaListCreatedAt', secretSantaListCreatedAt)
    .set('IncludeTime', includeTime ?? false);
}

    if (secretSantaListId != null) {
      params = params.set('SecretSantaListId', secretSantaListId);
    }

    if (fullName) {
  params = params.set('FullName', fullName);
}

if (pairsWithoutReceiver) {
  params = params.set('PairsWithoutReceiver', true);
}

    return this.http.get<SecretSantaPairsResponse>(`${API_CONFIG.baseUrl}/SecretSantaPair/Get`, {
      params,
    });
  }

  get_admin_dashboard_stats() {
  return this.http.get<AdminDashboardStats>(`${API_CONFIG.baseUrl}/SecretSanta/GetAdminDashboardStats`);
}

get_receiver(employeeId: number) {
  return this.http.get<SecretSantaPair>(
    `${API_CONFIG.baseUrl}/SecretSantaPair/GetReceiver`,
    { params: { employeeId } },
  );
}
}