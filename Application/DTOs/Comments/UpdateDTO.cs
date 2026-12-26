using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Comments
{
    public class UpdateDTO
    {
        public string Text { get; set; } = string.Empty;

    }
}
