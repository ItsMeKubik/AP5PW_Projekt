using Microsoft.EntityFrameworkCore;
using Utulek.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Utulek.Infrastructure.Identity; // Předpokládám, že zde máte User a Role

namespace Utulek.Infrastructure;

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
            NormalizedUserName = "ADMIN@",
            Email = "admin@utulek.cz",
            NormalizedEmail = "ADMIN@UTULEK.CZ",
            EmailConfirmed = true,
            FirstName = "Hlavní",
            LastName = "Admin",
            SecurityStamp = "341490b8-450f-4b06-a887-1d8f89ea343a" 
        };

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "admin");

        modelBuilder.Entity<User>().HasData(adminUser);

        // --- 6. PROPOJENÍ ADMINA S ROLÍ ---
        // Spojíme UserId 1 s RoleId 1 (Admin) do propojovací tabulky IdentityUserRole
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<int>>().HasData(
            new Microsoft.AspNetCore.Identity.IdentityUserRole<int>
            {
                RoleId = 1,
                UserId = 1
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