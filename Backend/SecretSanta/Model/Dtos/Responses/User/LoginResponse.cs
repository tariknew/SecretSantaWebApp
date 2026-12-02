using System.Collections.Generic;

namespace Model.Dtos.Responses.User
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public bool IsSuccess { get; set; }
        public int UserId { get; set; }
        public int EmployeeId { get; set; }
        public string UserName { get; set; }
        public IList<string> Roles { get; set; }
    }
}
