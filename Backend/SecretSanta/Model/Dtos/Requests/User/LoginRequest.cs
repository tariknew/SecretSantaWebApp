using System.ComponentModel.DataAnnotations;

namespace Model.Dtos.Requests.User
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "UserName is a Required field")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password is a Required field")]
        public string Password { get; set; }
    }
}
