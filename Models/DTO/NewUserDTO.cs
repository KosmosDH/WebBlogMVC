using System.ComponentModel.DataAnnotations;
using WebBlogMVC.Data.Models;

namespace WebBlogMVC.Models.DTO
{
    public class NewUserDTO
    {
        [Required(ErrorMessage = "Enter the nickname")]
        [MinLength(2, ErrorMessage = "The minimum length of the name is {1} characters.")]
        [MaxLength(64, ErrorMessage = "The maximum length of the name is {1} characters.")]
        public string? Username { get; set; }

        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Enter the email address")]
        [MaxLength(320, ErrorMessage = "The email address is too long")]
        public string? Email { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Enter the password")]
        [MinLength(8, ErrorMessage = "The minimum length of the password is {1} characters.")]
        [MaxLength(64, ErrorMessage = "The maximum length of the password is {1} characters.")]
        public string? Password { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords don't match")]
        public string? ConfirmPassword { get; set; }
    }
}
