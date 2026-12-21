using System;
using System.Collections.Generic;

namespace Domain.DbModel
{
    public class Article
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;

        // Внешний ключ пользователя
        public Guid UserId { get; set; }

        // Навигационное свойство пользователя
        public User User { get; set; } = null!;

        // Связь со статьями через ArticleTag
        public ICollection<ArticleTag> ArticleTags { get; set; }
            = new List<ArticleTag>();

        // Связь с комментариями
        public ICollection<Comment> Comments { get; set; }
            = new List<Comment>();
    }
}