using WebBlogMVC.Data.Models;
using WebBlogMVC.Models.DTO;

namespace WebBlogMVC.Services
{
    public interface ICommentService
    {
        IList<Comment> GetCommentsByProductId(int postId);
        void CreateComment(int postId, int userId, CommentDTO commentDTO);
        void DeleteComment(Comment comment);
    }
}
