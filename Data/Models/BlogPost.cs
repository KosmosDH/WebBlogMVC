using System.ComponentModel.DataAnnotations;

namespace WebBlogMVC.Data.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [MaxLength(150)]
        public required string Title { get; set; }

        [MaxLength(5000)]
        public required string Content { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public IList<Comment>? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
