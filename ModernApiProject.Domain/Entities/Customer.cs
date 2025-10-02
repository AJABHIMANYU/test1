using System;
using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string CustomerAddress { get; set; }
        public int Phone { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public DateTime DateSignUp { get; set; }
        public int CardNumber { get; set; }
    }
}