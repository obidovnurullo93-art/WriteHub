using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.DbModel
{
    public class Tag
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Связь с промежуточной таблицей ArticleTag
        public ICollection<ArticleTag> ArticleTags { get; set; }
      = new List<ArticleTag>();

    }
}
