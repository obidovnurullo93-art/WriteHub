using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Comments
{
    public class CommentDTO
    {
        public string Text { get; set; } = string.Empty;

        public Guid ArticleId { get; set; }
        public Guid UserId { get; set; }
    }

}
