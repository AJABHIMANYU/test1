using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Branch
    {
        [Key]
        public string Name { get; set; }
        public string Address { get; set; }
        public int Phone { get; set; }
    }
}