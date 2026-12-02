using Microsoft.AspNetCore.Identity;

namespace Model.Entities
{
    public class User : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
