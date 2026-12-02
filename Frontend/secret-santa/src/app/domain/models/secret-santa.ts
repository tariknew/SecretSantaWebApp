export interface Employee {
  userName: string;
  password: string;
  fullName: string;
}

export interface EmployeeCreatedAccountsResponse {
  secretSantaListId: number;
  employees: Employee[];
}

export interface SecretSantaPair {
  id: number;
  giverId: number;
  giver: Employee;
  secretSantaListId: number;
  receiverId?: number;
  secretSantaList: SecretSantaList;
  receiver?: Employee;
}

export interface SecretSantaPairsResponse {
  count?: number;
  resultList: SecretSantaPair[];
}

export interface SecretSantaPairsQuery extends BaseSearchObject {
  secretSantaListCreatedAt?: string;
  secretSantaListId?: number | null;
  fullName?: string;
  includeTime?: boolean;
  pairsWithoutReceiver?: boolean;
}

export interface SecretSantaList {
  id: number;
  createdAt: string;
}

export interface AdminDashboardStats {
  totalEmployees: number;
  totalGeneratedLists: number;
}

export interface BaseSearchObject {
  pageNumber?: number;
  pageSize?: number;
}
