using Golabgiri.Api.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Golabgiri.Api.Middlewares;

public class AuthorizeActionFilter(IAuthService authService) : IActionFilter
{
    private static readonly string[] ExcludedActions = { "Register", "Login" };
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var actionName = context.ActionDescriptor.DisplayName;
        if (ExcludedActions.Contains(actionName)) return;
        if (!context.HttpContext.Request.Headers.TryGetValue("Token", out var tokenValue))
        {
            context.Result = new UnauthorizedObjectResult("Token header is missing.");
            return;
        }

        var isValid = authService.IsValidGuid(tokenValue.ToString());
        if (isValid) return;
        context.Result = new UnauthorizedObjectResult("Invalid or expired token."); 
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("Token", out var tokenValue))
        {
            context.Result = new UnauthorizedObjectResult("Token header is missing.");
            return;
        }

        var isValid = authService.IsValidGuid(tokenValue.ToString());
        if (isValid) return;
        context.Result = new UnauthorizedObjectResult("Invalid or expired token."); 
    }
}