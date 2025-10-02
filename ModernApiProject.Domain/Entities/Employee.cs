using System.ComponentModel.DataAnnotations;

namespace ModernApiProject.Domain.Entities
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string EmployeeAddress { get; set; }
        public int Phone { get; set; }
        public string Password { get; set; }
        public string UserName { get; set; }
        public decimal Paycheck { get; set; }
        public string BranchName { get; set; }
        public int CardNumber { get; set; }
    }
}