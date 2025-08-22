using WebBlogMVC.Data.Models;
using WebBlogMVC.Models.DTO;

namespace WebBlogMVC.Models.Views
{
    public class PostViewModel
    {
        public required BlogPost BlogPost { get; set; }
        public CommentDTO? Comment { get; set; }
        public User? User { get; set; }
    }
}
