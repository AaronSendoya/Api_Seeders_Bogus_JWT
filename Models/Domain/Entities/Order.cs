namespace myapi.Models.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime OrderDate { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = default!;

        public decimal Total { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
