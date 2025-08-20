namespace WebBlogMVC.Data.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public IList<BlogPost>? BlogPosts { get; set; }
        public IList<Comment>? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
