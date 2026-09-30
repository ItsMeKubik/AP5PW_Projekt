﻿using Microsoft.AspNetCore.Identity;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Infrastructure.Identity
{
    /// <summary>
    /// Our User class which can be modified
    /// </summary>
    public class User : IdentityUser<int>, IUser<int>
    {
        public virtual string? FirstName { get; set; }
        public virtual string? LastName { get; set; }
        public virtual DateTime? BirthDate {get;set;}
    }
}