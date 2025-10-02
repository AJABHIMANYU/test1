using System;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Rent
    {
        [Key]
        public int CardID { get; set; }
        [Key]
        public string ItemID { get; set; }
        public DateTime ApporpriationDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}