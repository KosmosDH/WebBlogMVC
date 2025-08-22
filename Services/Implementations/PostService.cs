using Microsoft.EntityFrameworkCore;
using WebBlogMVC.Data;
using WebBlogMVC.Data.Models;
using WebBlogMVC.Models.DTO;

namespace WebBlogMVC.Services.Implementations
{
    public class PostService : IPostService
    {
        private readonly ApplicationDbContext _database;

        public PostService(ApplicationDbContext database)
        {
            _database = database;
        }

        public IList<BlogPost> GetPosts()
        {
            return _database.BlogPosts.ToList();
        }

        public BlogPost? GetPostById(int id)
        {
            return _database.BlogPosts.Find(id);
        }

        public IList<BlogPost> GetPostsByUserId(int userId)
        {
            return _database.BlogPosts.Where(p => p.UserId == userId).ToList();
        }

        public void CreatePost(int userId, BlogPostDTO postDTO)
        {
            if (string.IsNullOrWhiteSpace(postDTO.Content) || string.IsNullOrWhiteSpace(postDTO.Title))
                throw new ArgumentException("BlogPost DTO contains null values");

            BlogPost post = new BlogPost()
            {
                UserId = userId,
                Title = postDTO.Title,
                Content = postDTO.Content
            };

            _database.BlogPosts.Add(post);
            _database.SaveChanges();
        }

        public bool DeletePost(int? postId)
        {
            int affectedRows = _database.BlogPosts.Where(p => p.Id == postId)
                                                    .ExecuteDelete();
            return affectedRows > 0;
        }
        public void DeletePost(BlogPost post)
        {
            _database.BlogPosts.Remove(post);
            _database.SaveChanges();
        }
    }
}
