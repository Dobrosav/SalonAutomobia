using System.IO;
using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Models;
using System.IO;

namespace SalanAutomobila.Data
{
    public class AutomobileDbContext : DbContext
    {
        public AutomobileDbContext(DbContextOptions<AutomobileDbContext> options) : base(options) { }

        public DbSet<Marka> Marke { get; set; }
        public DbSet<Model> Modeli { get; set; }
        public DbSet<Automobil> Automobili { get; set; }
        public DbSet<PoslovneInformacije> PoslovneInformacije { get; set; }
        public DbSet<Kupac> Kupci { get; set; }
        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<Salon> Saloni { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Marka configuration
            modelBuilder.Entity<Marka>(entity =>
            {
                entity.HasIndex(e => e.Naziv).IsUnique();
                entity.Property(e => e.Naziv).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DrzavaNastanka).IsRequired().HasMaxLength(100);
            });

            // Model configuration
            modelBuilder.Entity<Model>(entity =>
            {
                entity.HasOne(d => d.Marka)
                    .WithMany(p => p.Modeli)
                    .HasForeignKey(d => d.MarkaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Automobil configuration
            modelBuilder.Entity<Automobil>(entity =>
            {
                entity.HasIndex(e => e.IdentifikacioniBroj).IsUnique();
                entity.Property(e => e.IdentifikacioniBroj).IsRequired().HasMaxLength(50);

                entity.HasOne(d => d.Marka)
                    .WithMany(p => p.Automobili)
                    .HasForeignKey(d => d.MarkaId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Model)
                    .WithMany(p => p.Automobili)
                    .HasForeignKey(d => d.ModelId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // PoslovneInformacije configuration
            modelBuilder.Entity<PoslovneInformacije>(entity =>
            {
                entity.HasOne(d => d.Automobil)
                    .WithOne(p => p.PoslovneInformacije)
                    .HasForeignKey<PoslovneInformacije>(d => d.AutomobilId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Prodavac)
                    .WithMany(p => p.Prodaje)
                    .HasForeignKey(d => d.ProdavacId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Kupac)
                    .WithMany(p => p.Kupovine)
                    .HasForeignKey(d => d.KupacId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Korisnik configuration
            modelBuilder.Entity<Korisnik>(entity =>
            {
                entity.HasIndex(e => e.KorisnickoIme).IsUnique();
                entity.HasIndex(e => e.JMBG).IsUnique();
            });

            // Kupac configuration
            modelBuilder.Entity<Kupac>(entity =>
            {
                entity.HasIndex(e => e.BrojLicneKarte).IsUnique();
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Salon
            modelBuilder.Entity<Salon>().HasData(
                new Salon
                {
                    Id = 1,
                    Naziv = "Auto Salon Premium",
                    Adresa = "Bulevar Nemanjića 15, 11000 Beograd",
                    Telefon = "+381 11 123 4567",
                    Email = "info@autosalon.rs"
                });

            // Seed default admin user
            modelBuilder.Entity<Korisnik>().HasData(
                new Korisnik
                {
                    Id = 1,
                    Ime = "Administrator",
                    KorisnickoIme = "admin",
                    Lozinka = BCrypt.Net.BCrypt.HashPassword("admin123"), // hashed password
                    JMBG = "1234567890123",
                    Zarada = 0,
                    IsActive = true
                });

            // Seed some sample brands
            modelBuilder.Entity<Marka>().HasData(
                new Marka { Id = 1, Naziv = "BMW", DrzavaNastanka = "Nemačka", IsActive = true },
                new Marka { Id = 2, Naziv = "Mercedes-Benz", DrzavaNastanka = "Nemačka", IsActive = true },
                new Marka { Id = 3, Naziv = "Audi", DrzavaNastanka = "Nemačka", IsActive = true },
                new Marka { Id = 4, Naziv = "Volkswagen", DrzavaNastanka = "Nemačka", IsActive = true },
                new Marka { Id = 5, Naziv = "Toyota", DrzavaNastanka = "Japan", IsActive = true });

            // Seed some sample models
            modelBuilder.Entity<Model>().HasData(
                new Model { Id = 1, Naziv = "320d", MarkaId = 1, IsActive = true },
                new Model { Id = 2, Naziv = "X5", MarkaId = 1, IsActive = true },
                new Model { Id = 3, Naziv = "C-Class", MarkaId = 2, IsActive = true },
                new Model { Id = 4, Naziv = "E-Class", MarkaId = 2, IsActive = true },
                new Model { Id = 5, Naziv = "A4", MarkaId = 3, IsActive = true });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // SQLite connection string - baza će se kreirati u folder aplikacije
                var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SalanAutomobila.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        // Metoda za automatsku inicijalizaciju baze
        public async Task InitializeDatabaseAsync()
        {
            try
            {
                // Kreira bazu ako ne postoji i primenjuje sve migracije
                await Database.EnsureCreatedAsync();

                // Alternativno, možete koristiti MigrateAsync() ako imate migracije:
                // await Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Greška pri inicijalizaciji baze: {ex.Message}", ex);
            }
        }
    }
}
