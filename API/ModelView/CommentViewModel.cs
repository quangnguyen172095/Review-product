namespace API.ModelView
{
    public class CommentViewModel
    {
        public int RatingId { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public int Rating { get; set; }
        public string CommentText { get; set; }
        public DateTime? CommentDate { get; set; }
    }
}
