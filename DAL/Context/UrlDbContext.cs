using Microsoft.EntityFrameworkCore;
using UrlShortener.DAL.Models;

namespace UrlShortener.DAL.Context
{
    public class UrlDbContext : DbContext
    {
        public UrlDbContext(DbContextOptions<UrlDbContext> options)
            : base(options)
        {
        }

        public DbSet<UrlEntity> Urls => Set<UrlEntity>();
        public DbSet<UrlDetailsEntity> UrlDetails => Set<UrlDetailsEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UrlDetailsEntity>()
                .HasOne(u => u.Url)
                .WithMany(d => d.Details)
                .HasForeignKey(d => d.UrlId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
