using Microsoft.AspNetCore.Identity;

namespace Database.Entities
{
    public class User : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
