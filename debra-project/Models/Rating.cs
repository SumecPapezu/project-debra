namespace debra_project.Models
{
    public class Rating
    {
        public int RatingId { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int RatingValue { get; set; }
        public string? ReviewText { get; set; }
        public DateTime? CreatedAt { get; set; }

        public Product Product { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
