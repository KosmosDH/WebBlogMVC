using WebBlogMVC.Data.Models;
using WebBlogMVC.Data;

namespace WebBlogMVC.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _database;

        public UserService(ApplicationDbContext database)
        {
            _database = database;
        }

        public User? GetUserById(int userId)
        {
            return _database.Users.Find(userId);
        }

    }
}
