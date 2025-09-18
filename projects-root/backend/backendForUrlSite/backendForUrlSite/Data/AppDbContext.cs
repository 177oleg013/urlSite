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

            // ---------------- Конфігурація ShortUrl ----------------
            builder.Entity<ShortUrl>(entity =>
            {
                entity.HasIndex(u => u.ShortCode).IsUnique(); // Код повинен бути унікальним
                entity.HasIndex(u => u.OriginalUrl).IsUnique(false); // Оригінальні URL не обов'язково унікальні

                entity.HasOne(u => u.CreatedByUser) // Встановлюємо зв'язок із користувачем
                      .WithMany(user => user.ShortUrls)
                      .HasForeignKey(u => u.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Cascade); // Видаляємо всі URL при видаленні користувача
            });

            // ---------------- Конфігурація AppUser ----------------
            builder.Entity<AppUser>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique(); // Email повинен бути унікальним
                entity.Property(u => u.IsAdmin).HasDefaultValue(false); // За замовчуванням користувач не адмін
            });
        }
    }
}