namespace OperationsPortal.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string ClientName { get; set; }
        public int Rating { get; set; } // 1-5 stars
        public string Complaint { get; set; }
        public string Claim { get; set; }
    }
}