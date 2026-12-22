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

            modelBuilder.Entity<BookEntity>()
                .HasOne(book => book.Inventory)
                .WithOne()
                .HasForeignKey<InventoryEntity>(inventory => inventory.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookEntity>()
                .HasOne(book => book.Metrics)
                .WithOne()
                .HasForeignKey<BookMetricsEntity>(metrics => metrics.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
