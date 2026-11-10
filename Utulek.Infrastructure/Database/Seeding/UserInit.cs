using System;
using Utulek.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Utulek.Infrastructure.Database.Seeding
{
    internal class UserInit
    {
        public IList<User> GetUsers()
        {
            IList<User> users = new List<User>();
            var hasher = new PasswordHasher<User>();

            // Admin

            users.Add(new User
            {
                Id = 1,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@utulek.cz",
                NormalizedEmail = "ADMIN@UTULEK.CZ",
                EmailConfirmed = true,
                FirstName = "Hlavní",
                LastName = "Admin",
                SecurityStamp = "341490b8-450f-4b06-a887-1d8f89ea343a",
                ConcurrencyStamp = "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
                PasswordHash = hasher.HashPassword(null!,"Adminheslo123")
            });



            // Manager

            users.Add(new User
            {
                Id = 2,
                UserName = "manager",
                NormalizedUserName = "MANAGER",
                Email = "manager@utulek.cz",
                NormalizedEmail = "MANAGER@UTULEK.CZ",
                EmailConfirmed = true,
                FirstName = "Manager",
                LastName = "Manager",
                SecurityStamp = "f84d96c2-12a4-4c83-8a8b-fa3942bc1290",
                ConcurrencyStamp = "b2c3d4e5-f6a7-8b9c-0d1e-2f3a4b5c6d7e",
                PasswordHash = hasher.HashPassword(null!,"Managerheslo123")
            });



            // Běžný Franta uživatel

            users.Add(new User
            {
                Id = 3,
                UserName = "franta",
                NormalizedUserName = "FRANTA",
                Email = "franta@utulek.cz",
                NormalizedEmail = "FRANTA@UTULEK.CZ",
                EmailConfirmed = true,
                FirstName = "Běžný",
                LastName = "Franta uživatel",
                SecurityStamp = "e57c8b21-4f93-4a1d-9c8b-d73a62f59041",
                ConcurrencyStamp = "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d",
                PasswordHash = hasher.HashPassword(null!,"Frantaheslo123")
            });

            return users;
        }
    }
}


