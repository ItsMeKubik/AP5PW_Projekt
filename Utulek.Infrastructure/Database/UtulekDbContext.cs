using Microsoft.EntityFrameworkCore;
using Utulek.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Utulek.Infrastructure.Identity;

namespace Utulek.Infrastructure;

public class UtulekDbContext : DbContext
{

    public DbSet<Animal> Animals { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Adoption> Adoptions { get; set; }
    public DbSet<Carousel> Carousels { get; set; }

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

        AnimalInit animalInit = new AnimalInit();
        modelBuilder.Entity<Animal>().HasData(animalInit.GetAnimals());

        CarouselInit carouselInit = new CarouselInit();
        modelBuilder.Entity<Carousel>().HasData(carouselInit.GetCarouselsAnimals());
    }
}
