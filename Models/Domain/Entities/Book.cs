namespace myapi.Models.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; } = default!;
        public string ISBN { get; set; } = default!; // UNIQUE
        public DateTime PublishedAt { get; set; }
        public decimal Price { get; set; }

        public Guid AuthorId { get; set; }
        public Author Author { get; set; } = default!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
