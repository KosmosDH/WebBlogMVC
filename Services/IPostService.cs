using WebBlogMVC.Data.Models;
using WebBlogMVC.Models.DTO;

namespace WebBlogMVC.Services
{
    public interface IPostService
    {
        IList<BlogPost> GetPosts();
        BlogPost? GetPostById(int id);
        IList<BlogPost> GetPostsByUserId(int userId);
        void CreatePost(int userId, BlogPostDTO postDTO);
        bool DeletePost(int? postId);
        void DeletePost(BlogPost post);
    }
}
