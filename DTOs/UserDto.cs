using System.ComponentModel.DataAnnotations;

namespace SimpleUserApi.DTOs
{
    public class UserDto
    {
        [Required]
        [MinLength(3)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
