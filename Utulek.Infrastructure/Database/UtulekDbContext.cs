using Microsoft.EntityFrameworkCore;
using Utulek.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Utulek.Infrastructure.Identity;
using Utulek.Infrastructure.Database.Seeding;

namespace Utulek.Infrastructure.Database;

public class UtulekDbContext : IdentityDbContext<User, Role, int>
{
    public DbSet<Animal> Animals { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Adoption> Adoptions { get; set; }
    public DbSet<Carousel> Carousels { get; set; }
    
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


        // Přidat role do databáze
        RoleInit roleInit = new RoleInit();
        modelBuilder.Entity<Role>().HasData(roleInit.GetRoles());


        // Přídat uživatele do databáze
        UserInit userInit = new UserInit();
        modelBuilder.Entity<User>().HasData(userInit.GetUsers());


        // Nastavit uživatelům role
        RoleSet roleSet = new RoleSet();
        modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<int>>().HasData(roleSet.SetRoles());
      

        // Přidat kategorie zvířat do databáze
        AnimalCategoryInit categoryInit = new AnimalCategoryInit();
        modelBuilder.Entity<AnimalCategory>().HasData(categoryInit.GetAnimalCategories());


        // Přidat zvířata do databáze
        AnimalInit animalInit = new AnimalInit();
        modelBuilder.Entity<Animal>().HasData(animalInit.GetAnimals());

        // Carousel
        CarouselInit carouselInit = new CarouselInit();
        modelBuilder.Entity<Carousel>().HasData(carouselInit.GetCarouselsAnimals());
    }
}