using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Users
{
    public class UserResponseDto
    {
        [Required]
        [Display(Name ="Имя")]
        public string FirstName { get; set; }
        [Required]
        [Display(Name ="Фамилия")]
        public string LastName { get; set; }
        [Required]
        [Display(Name ="Email")]
        [EmailAddress]
        public string Email { get; set; }

    }
}
