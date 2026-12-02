using Microsoft.AspNetCore.Http;
using Model.Dtos.Responses.Employee;

namespace Services.Interfaces
{
    public interface ISecretSantaService
    {
        Task<EmployeeCreatedAccountsResponse> GenerateSecretSantaPairsAsync(IFormFile file);
        Task<(int TotalEmployees, int TotalGeneratedLists)> GetAdminDashboardStatsAsync();
    }
}
