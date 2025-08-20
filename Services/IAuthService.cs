using WebBlogMVC.Data.Models;
using WebBlogMVC.Models.DTO;

namespace WebBlogMVC.Services
{
    public interface IAuthService
    {
        User? GetUserByCredentials(UserCredentialsDto userCredentialsDto);
        void CreateUser(NewUserDTO newUserDto);
    }
}
