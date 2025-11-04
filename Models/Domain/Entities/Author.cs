namespace myapi.Models.Domain.Entities
{
    public class Author
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = default!;
        public string Country { get; set; } = default!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
