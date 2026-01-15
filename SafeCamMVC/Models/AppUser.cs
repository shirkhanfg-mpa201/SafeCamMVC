using Microsoft.AspNetCore.Identity;

namespace SafeCamMVC.Models
{
    public class AppUser: IdentityUser
    {
        public string FullName { get; set; } = null!;
    }
}
