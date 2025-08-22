using System.ComponentModel.DataAnnotations;

namespace WebBlogMVC.Data.Models
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(64)]
        public required string Username { get; set; }

        [MaxLength(320)]
        public required string Email { get; set; }

        [MaxLength(64)]
        public required string Password { get; set; }
        public IList<BlogPost>? BlogPosts { get; set; }
        public IList<Comment>? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
