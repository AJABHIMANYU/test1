using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Book
    {
        [Key]
        public string ISBN { get; set; }
        [Key]
        public string BookID { get; set; }
        public string State { get; set; }
        public string Avalability { get; set; }
        public decimal DebyCost { get; set; }
        public decimal LostCost { get; set; }
        public string Address { get; set; }
    }
}