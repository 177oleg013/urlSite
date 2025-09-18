using backendForUrlSite.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace backendForUrlSite.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; } = null!;
        public DbSet<ShortUrl> ShortUrls { get; set; } = null!;
        public DbSet<AboutPage> AboutPages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ShortUrl
            builder.Entity<ShortUrl>(entity =>
            {
                entity.HasIndex(u => u.ShortCode).IsUnique(); // залишаємо унікальність
                entity.HasIndex(u => u.OriginalUrl).IsUnique(false); // Дозволяємо дублікати

                entity.HasOne(u => u.CreatedByUser)
                      .WithMany(user => user.ShortUrls)
                      .HasForeignKey(u => u.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // AppUser
            builder.Entity<AppUser>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.IsAdmin).HasDefaultValue(false);
            });
        }
    }
}
