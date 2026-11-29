using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Product.Domain.Entity
{
    [Table("Book")]
    public class BookEntity
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Title { get; set; }
        public virtual AuthorEntity Author { get; set; }
        public string? Description { get; set; }
        public virtual ICollection<GenreEntity> Genres { get; set; } = [];
        public float Price { get; set; } = 0;
        public InventoryEntity Inventory { get; set; }
        public BookMetricsEntity Metrics { get; set; }
    }
    [Table("Inventory")]
    public class InventoryEntity
    {
        [Key]
        public Guid BookId { get; set; }
        public int AvailableQuantity { get; set; } = 0;
        public int ReservedQuantity { get; set; } = 0;
        [Timestamp]
        public byte[] RowVersion { get; set; }

    }
    [Table("BookMetrics")]
    public class BookMetricsEntity
    {
        [Key]
        public Guid BookId { get; set; }
        public long ViewCount { get; set; }
    }
}
