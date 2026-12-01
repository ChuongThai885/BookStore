using System.Collections.Generic;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Product.Domain.Entity;

namespace Product.Infrastructure.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<BookEntity> Books { get; set; }
        public DbSet<AuthorEntity> Authors { get; set; }
        public DbSet<GenreEntity> Genres { get; set; }
        public DbSet<InventoryEntity> Inventories { get; set; }
        public DbSet<BookMetricsEntity> BookMetrics { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InventoryEntity>(entity =>
            {
                entity.HasOne<BookEntity>()
                    .WithOne()
                    .HasForeignKey<InventoryEntity>(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<BookMetricsEntity>(entity =>
            {
                entity.HasOne<BookEntity>()
                    .WithOne()
                    .HasForeignKey<BookMetricsEntity>(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
