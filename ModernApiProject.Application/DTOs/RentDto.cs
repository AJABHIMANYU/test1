namespace ModernApiProject.Application.DTOs
{
    public class RentDto
    {
        public int CardID { get; set; }
        public string ItemID { get; set; }
        public DateTime ApporpriationDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}