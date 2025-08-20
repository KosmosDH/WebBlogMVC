using System.ComponentModel.DataAnnotations;

namespace WebBlogMVC.Models.DTO
{
    public class UserCredentialsDto
    {
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Enter the email address")]
        [MaxLength(320, ErrorMessage = "The email address is too long")]
        public string? Email { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Enter the password")]
        [MaxLength(64, ErrorMessage = "Incorrect password")]
        public string? Password { get; set; }
    }
}
