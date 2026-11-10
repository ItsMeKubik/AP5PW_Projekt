using System;

namespace Utulek.Infrastructure.Database.Seeding
{
    internal class RoleSet
    {
        public IList<Microsoft.AspNetCore.Identity.IdentityUserRole<int>> SetRoles()
        {
           IList<Microsoft.AspNetCore.Identity.IdentityUserRole<int>> roles = new List<Microsoft.AspNetCore.Identity.IdentityUserRole<int>>();

            roles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
            {
                RoleId = 1,
                UserId = 1
            });

            roles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
            {
                RoleId = 2,
                UserId = 2
            });
            
            roles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
            {
                RoleId = 3,
                UserId = 3
            });

            return roles;
        }

    }  
}


