using WebBlogMVC.Data.Models;

namespace WebBlogMVC.Services
{
    public interface IUserService
    {
        User? GetUserById(int userId);
    }
}
