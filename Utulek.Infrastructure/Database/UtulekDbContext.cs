using Microsoft.EntityFrameworkCore;
// using Utulek.Domain.Entities

namespace Utulek.Infrastructure;

public class UtulekDbContext : DbContext
{

    // public DbSet<Animal> Animals {get;set;}
    // public DbSet<User> Users {get;set;}

    public UtulekDbContext(DbContextOptions options) : base(options)
    {
        
    }
}
