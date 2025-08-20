using Microsoft.AspNetCore.Mvc;

namespace WebBlogMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
