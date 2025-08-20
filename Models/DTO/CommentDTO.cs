using System.ComponentModel.DataAnnotations;

namespace WebBlogMVC.Models.DTO
{
    public class CommentDTO
    {
        [Display(Name = "Comment")]
        [DataType(DataType.MultilineText)]
        [Required(ErrorMessage = "Enter the comment")]
        [MaxLength(512, ErrorMessage = "The comment is too long")]
        public string? Content { get; set; }
    }
}
