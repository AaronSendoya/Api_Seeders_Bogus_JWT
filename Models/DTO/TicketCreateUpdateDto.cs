namespace myapi.Models.DTO
{
    public class TicketCreateUpdateDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }   
        public DateTime LastModifiedDate { get; set; }
    }
}
