using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using System.Runtime.CompilerServices;
using WebBlogMVC.Data.Models;
using WebBlogMVC.Filters;
using WebBlogMVC.Models.DTO;
using WebBlogMVC.Models.Utils;
using WebBlogMVC.Models.Views;
using WebBlogMVC.Services;

namespace WebBlogMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;

        public HomeController(IPostService postService, ICommentService commentService)
        {
            _postService = postService;
            _commentService = commentService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IList<BlogPost> posts = _postService.GetPosts();

            return View(posts);
        }

        [HttpGet]
        public IActionResult GetById([FromRoute] int? id)
        {
            if (id is null)
                return RedirectToAction("Index");

            BlogPost? post = _postService.GetPostById((int)id);

            if (post is null)
                return RedirectToAction("Index");

            User? user = (User?)HttpContext.Items["CurrentUser"];
            CommentDTO? commentDto = null;

            if (user != null)
            {
                commentDto = new CommentDTO();
            }

            PostViewModel model = new PostViewModel()
            {
                BlogPost = post,
                Comment = commentDto,
                User = user
            };

            ViewBag.Breadcrumb = new List<BreadcrumbItem>()
            {
                new BreadcrumbItem(post.Title, "Home", "GetById")
            };

            return View(model);
        }

        [HttpGet]
        [AuthFilter]
        public IActionResult MyPosts()
        {

            User? user = (User?)HttpContext.Items["CurrentUser"];

            ViewBag.Breadcrumb = new List<BreadcrumbItem>()
            {
                new BreadcrumbItem("My posts", "Home", "MyPosts")
            };

            if (user != null)
                return View("MyPosts", _postService.GetPostsByUserId(user.Id));

            return View("MyPosts");
        }

        [HttpPost]
        [AuthFilter]
        public IActionResult CreateComment([FromRoute] int? id, [FromForm] CommentDTO comment)
        {
            if (id is null)
                return RedirectToAction("Index");

            BlogPost? post = _postService.GetPostById((int)id);
            User? user = (User?)HttpContext.Items["CurrentUser"];

            if (post is null || user is null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
            {
                PostViewModel model = new PostViewModel()
                {  
                    BlogPost = post,
                    Comment = comment,
                    User = user
                };
                return View("GetById", model);
            }

            if (user != null)
                _commentService.CreateComment(post.Id, user.Id, comment);

            return RedirectToAction("GetById", new { id = post.Id });
        }

        [HttpPost]
        [AuthFilter]
        public IActionResult DeletePost([FromRoute] int? id)
        {
            bool isDeleted = false;
            if (id is null)
                return RedirectToAction("Index");

            User? user = (User?)HttpContext.Items["CurrentUser"];
            BlogPost? blogPost = _postService.GetPostById((int)id);
            IList<Comment> comments = _commentService.GetCommentsByProductId((int)id);

            if (user is not null && blogPost is not null && user.Id == blogPost.UserId)
            {
                isDeleted = _postService.DeletePost((int)id);
                foreach (Comment comment in comments)
                    _commentService.DeleteComment(comment);
            }
            else
            {
                return RedirectToAction("Index"); 
            }
            if (isDeleted)
                return RedirectToAction("MyPosts"); 
            else
                return NotFound();
        }

    }
}
