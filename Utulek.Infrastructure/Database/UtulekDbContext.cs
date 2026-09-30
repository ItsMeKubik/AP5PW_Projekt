using Microsoft.EntityFrameworkCore;
using Utulek.Domain.Entities;

namespace Utulek.Infrastructure;

public class UtulekDbContext : DbContext
{

    public DbSet<Animal> Animals { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Adoption> Adoptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. TOTO JE KRITICKÉ: Musí tu zůstat volání base.OnModelCreating, 
            // jinak vám spadne Identity framework (tabulky pro uživatele se nevytvoří správně)
            base.OnModelCreating(modelBuilder);

            // 2. Tady EF Core učíme, že IUser v Adoption je ve skutečnosti třída User
            modelBuilder.Entity<Adoption>()
                .HasOne(a => (User)a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId);
                
            // Pokud jste IUser<int> použili i v dalších entitách (např. Order/Payment), 
            // musíte pro ně přidat podobný blok kódu:
            // modelBuilder.Entity<Payment>()
            //     .HasOne(p => (User)p.User)
            //     .WithMany()
            //     .HasForeignKey(p => p.UserId);
        }
    public UtulekDbContext(DbContextOptions options) : base(options)
    {
        
    }
}
