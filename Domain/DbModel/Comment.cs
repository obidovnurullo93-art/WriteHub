namespace Domain.DbModel
{
    public class Comment
    {
        public Guid Id { get; set; }

        public string Text { get; set; } = string.Empty;

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        // Связь с пользователем
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        // Связь со статьёй
        public Guid ArticleId { get; set; }
        public Article Article { get; set; } = null!;
    }
}