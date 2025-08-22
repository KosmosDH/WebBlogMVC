using Microsoft.AspNetCore.Mvc;
using WebBlogMVC.Data.Models;
using WebBlogMVC.Filters;
using WebBlogMVC.Models.DTO;
using WebBlogMVC.Models.Utils;
using WebBlogMVC.Services;
using WebBlogMVC.Services.Implementations;

namespace WebBlogMVC.Controllers
{
    public class CreatePostController : Controller
    {
        private readonly IPostService _postService;

        public CreatePostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Breadcrumb = new List<BreadcrumbItem>()
            {
                new BreadcrumbItem("Posting", "CreatePost", "Create")
            };

            return View("Create", new BlogPostDTO());
        }

        [HttpPost]
        [AuthFilter]
        public IActionResult CreatePost([FromForm] BlogPostDTO blogPostDTO)
        {
            if (!ModelState.IsValid)
                return View("Create", blogPostDTO);

            User? user = (User?)HttpContext.Items["CurrentUser"];
            try
            {
                if (user != null)
                    _postService.CreatePost(user.Id, blogPostDTO);
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Something got wrong.";
                return View("Create", blogPostDTO);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
