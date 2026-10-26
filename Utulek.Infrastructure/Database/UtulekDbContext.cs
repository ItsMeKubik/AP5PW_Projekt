using Microsoft.EntityFrameworkCore;
using Utulek.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Utulek.Infrastructure.Identity; // Předpokládám, že zde máte User a Role

namespace Utulek.Infrastructure.Database;

// 1. OPRAVA: Dědíme z IdentityDbContext, abychom měli uživatele a role
public class UtulekDbContext : IdentityDbContext<User, Role, int>
{
    public DbSet<Animal> Animals { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Adoption> Adoptions { get; set; }
    public DbSet<Carousel> Carousels { get; set; }
    
    // 2. OPRAVA: Překlep v názvu
    public DbSet<AnimalCategory> AnimalCategories { get; set; }

    public UtulekDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Adoption>()
            .HasOne(a => (User)a.User!)
            .WithMany()
            .HasForeignKey(a => a.UserId);

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin", NormalizedName = "ADMIN" },
            new Role { Id = 2, Name = "Manager", NormalizedName = "MANAGER" },
            new Role { Id = 3, Name = "Customer", NormalizedName = "CUSTOMER" }
        );

        var adminUser = new User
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
            ConcurrencyStamp = "a1b2c3d4-e5f6-7a8b-9c0d-1e2f3a4b5c6d"
        };

        var managerUser = new User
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
            ConcurrencyStamp = "b2c3d4e5-f6a7-8b9c-0d1e-2f3a4b5c6d7e"
        };

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "admin");
        managerUser.PasswordHash = hasher.HashPassword(managerUser, "manager");

        modelBuilder.Entity<User>().HasData(adminUser,managerUser);

        // --- 6. PROPOJENÍ ADMINA S ROLÍ ---
        // Spojíme UserId 1 s RoleId 1 (Admin) do propojovací tabulky IdentityUserRole
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<int>>().HasData(
            new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
            {
                RoleId = 1,
                UserId = 1
            },
            new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
            {
                RoleId = 2,
                UserId = 2
            }
        );

        
        AnimalCategoryInit categoryInit = new AnimalCategoryInit();
        modelBuilder.Entity<AnimalCategory>().HasData(categoryInit.GetAnimalCategories());

        AnimalInit animalInit = new AnimalInit();
        modelBuilder.Entity<Animal>().HasData(animalInit.GetAnimals());

        CarouselInit carouselInit = new CarouselInit();
        modelBuilder.Entity<Carousel>().HasData(carouselInit.GetCarouselsAnimals());
    }
}