using System.Collections.Generic;

namespace Model.Dtos.Responses.Employee
{
    public class EmployeeCreatedAccountsResponse
    {
        public int TotalEmployeesInFile { get; set; }
        public int EmployeesWithAccounts { get; set; }
        public int SecretSantaListId { get; set; }
        public List<Model.Entities.Employee> Employees { get; set; } = new List<Model.Entities.Employee>();
    }
}
