namespace WebApp.Models
{
    public class ReportViewModel
    {
        public int ReportId { get; set; }
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string CommentUserName { get; set; }
        public string ProductName { get; set; }
        public DateTime ReportDate { get; set; }
        public string CommentText { get; set; }
    }
}
