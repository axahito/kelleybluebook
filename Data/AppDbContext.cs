using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using kelleybluebook.Models;

namespace kelleybluebook.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<CarBrand> CarBrands { get; set; } = null!;
        public DbSet<CarModel> CarModels { get; set; } = null!;
        public DbSet<PriceContribution> PriceContributions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CarBrand>()
                .HasMany(b => b.Models)
                .WithOne(m => m.Brand)
                .HasForeignKey(m => m.BrandId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CarModel>()
                .HasMany(m => m.PriceContributions)
                .WithOne(p => p.CarModel)
                .HasForeignKey(p => p.CarModelId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ApplicationUser>()
                .HasMany<PriceContribution>()
                .WithOne(p => p.ApplicationUser)
                .HasForeignKey(p => p.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);
        }

        // Seed initial Indonesian car brands
        public void SeedInitialData()
        {
            if (!CarBrands.Any())
            {
                var brands = new[]
                {
                    new CarBrand { Name = "Toyota" },
                    new CarBrand { Name = "Honda" },
                    new CarBrand { Name = "Daihatsu" },
                    new CarBrand { Name = "Suzuki" },
                    new CarBrand { Name = "Mitsubishi" },
                    new CarBrand { Name = "Nissan" },
                    new CarBrand { Name = "Isuzu" }
                };

                CarBrands.AddRange(brands);
                SaveChanges();
            }
        }
    }
}
