using Microsoft.EntityFrameworkCore;
using WebBlogMVC.Data;
using WebBlogMVC.Data.Models;
using WebBlogMVC.Models.DTO;

namespace WebBlogMVC.Services.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly ApplicationDbContext _database;

        public CommentService(ApplicationDbContext database)
        {
            _database = database;
        }

        public IList<Comment> GetCommentsByProductId(int postId)
        {
            return _database.Comments.Where(c => c.BlogPostId == postId).ToList();
        }

        public void CreateComment(int postId, int userId, CommentDTO commentDTO)
        {
            if (string.IsNullOrWhiteSpace(commentDTO.Content))
                throw new ArgumentException("Comment DTO contains null values");

            Comment comment = new Comment()
            {
                UserId = userId,
                BlogPostId = postId,
                Content = commentDTO.Content
            };
            
            _database.Comments.Add(comment);
            _database.SaveChanges();
        }

        public void DeleteComment(Comment comment)
        {
            _database.Comments.Remove(comment);
            _database.SaveChanges();
        }
    }
}
