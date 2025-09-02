namespace WebApp.Models
{
    public class CommentViewModel
    {
        public int RatingId { get; set; }
        public int? UserId { get; set; }
        private string _userName;

        public string UserName
        {
            get => string.IsNullOrEmpty(_userName) ? "Anonymous" : _userName;
            set => _userName = value;
        }
        public int Rating { get; set; }
        public string CommentText { get; set; }
        public DateTime? CommentDate { get; set; }
    }
}
