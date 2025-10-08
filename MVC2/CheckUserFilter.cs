using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MVC2.Filters
{
    public class CheckUserFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string? userType = context.HttpContext.Request.Query["UserType"].FirstOrDefault()
                            ?? context.HttpContext.Request.Headers["UserType"].FirstOrDefault();

            if (string.IsNullOrEmpty(userType) || userType != "Student")
            {
                context.Result = new ContentResult
                {
                    Content = "Access Denied! You must send header UserType=Student",
                    ContentType = "text/plain",
                    StatusCode = 403
                };
                return;
            }
            else
            {
                context.HttpContext.Items["UserType"] = userType;
            }
        }
    }
}
