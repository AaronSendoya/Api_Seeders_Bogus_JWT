namespace myapi.Models.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!; // UNIQUE
        public DateTime DateOfBirth { get; set; }
        public bool IsActive { get; set; }

        // Para filtros/paginación de prueba
        public string? City { get; set; }
    }
}
