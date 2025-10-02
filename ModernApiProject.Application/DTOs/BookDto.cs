namespace ModernApiProject.Application.DTOs
{
    public class BookDto
    {
        public string ISBN { get; set; }
        public string BookID { get; set; }
        public string State { get; set; }
        public string Avalability { get; set; }
        public decimal DebyCost { get; set; }
        public decimal LostCost { get; set; }
        public string Address { get; set; }
    }
}