using System.ComponentModel.DataAnnotations;

namespace WebBlogMVC.Models.DTO
{
    public class BlogPostDTO
    {
        [Display(Name = "Title")]
        [Required(ErrorMessage = "Enter the post title")]
        [MaxLength(150, ErrorMessage = "The post title is too long")]
        public string? Title { get; set; }

        [Display(Name = "Blog post")]
        [DataType(DataType.MultilineText)]
        [Required(ErrorMessage = "Enter the post text")]
        [MaxLength(5000, ErrorMessage = "The post text is too long")]
        public string? Content { get; set; }
    }
}
