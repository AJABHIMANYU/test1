using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Location
    {
        [Key]
        public string Address { get; set; }
    }
}