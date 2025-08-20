using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebBlogMVC.Filters
{
    public class AuthFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            ISession session = context.HttpContext.Session;
            int? userId = session.GetInt32("User.Id");

            if (userId != null)
                return;

            context.Result = new UnauthorizedResult();
        }
    }
}
