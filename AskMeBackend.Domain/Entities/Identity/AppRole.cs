using Microsoft.AspNetCore.Identity;

namespace AskMeBackend.Domain.Entities
{
    public class AppRole : IdentityRole
    {
        public AppRole()  : base()
        {
            
        }
        public AppRole(string roleName) : base(roleName) { }
    }
}
