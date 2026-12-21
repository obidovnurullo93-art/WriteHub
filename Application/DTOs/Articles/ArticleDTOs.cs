namespace Application.DTOs.Articles
{
    public class CreateArticleDto
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public Guid UserId { get; set; }
    }
}