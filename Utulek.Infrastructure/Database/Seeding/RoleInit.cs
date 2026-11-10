using System;

namespace Utulek.Infrastructure.Database.Seeding
{
    internal class RoleInit
    {
        public IList<Role> GetRoles()
        {
            IList<Role> roles = new List<Role>();

            roles.Add(new Role { Id = 1, Name = "Admin", NormalizedName = "ADMIN" });
            
            roles.Add(new Role { Id = 2, Name = "Manager", NormalizedName = "MANAGER" });

            roles.Add(new Role { Id = 3, Name = "Customer", NormalizedName = "CUSTOMER" });

            return roles;
        }
    } 
}


