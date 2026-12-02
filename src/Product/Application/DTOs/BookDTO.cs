namespace Product.Application.DTOs
{
    public class BookCreateDTO
    {
        public required string Title { get; set; }
        public Guid AuthorId { get; set; }
        public string? Description { get; set; }
        public IEnumerable<Guid> GenreIds { get; set; } = [];
        public int Quantity { get; set; } = 0;
        public float Price { get; set; } = 0;
        public int Inventory { get; set; } = 0;
    }

    public class BookAuthorDTO
    {
        public Guid Id { get; set; } = new Guid();
        public required string Name { get; set; }
    }
    public class BookGenreDTO
    {
        public Guid Id { get; set; } = new Guid();
        public required string Name { get; set; }
    }
    public class BookDTO
    {
        public Guid Id { get; set; } = new Guid();
        public required string Title { get; set; }
        public string? Description { get; set; }
        public string AuthorName { get; set; } = "";
        public float Price { get; set; } = 0;
        public int Inventory { get; set; } = 0;
    }
    public class BookDetailDTO
    {
        public Guid Id { get; set; } = new Guid();
        public required string Title { get; set; }
        public string? Description { get; set; }
        public BookAuthorDTO Author { get; set; }
        public ICollection<BookGenreDTO> Genres { get; set; } = [];
        public float Price { get; set; } = 0;
        public int Inventory { get; set; } = 0;
        public long ViewCount { get; set; } = 0;
    }
    public class BookInventoryDTO
    {
        public Guid BookId { get; set; }
        public int Amount { get; set; }
    }
}
