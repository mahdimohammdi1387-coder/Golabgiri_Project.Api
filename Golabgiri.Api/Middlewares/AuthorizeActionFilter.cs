using Golabgiri.Api.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Golabgiri.Api.Middlewares;

public class AuthorizeActionFilter : IAsyncActionFilter
{
    private readonly IAuthService _authService;
    private static readonly string[] ExcludedActions = { "Register", "Login" };

    public AuthorizeActionFilter(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var actionName = context.ActionDescriptor.RouteValues["action"];

        if (ExcludedActions.Contains(actionName))
        {
            await next();
            return;
        }

        if (!context.HttpContext.Request.Headers.TryGetValue("Token", out var tokenValue))
        {
            context.Result = new UnauthorizedObjectResult("Token header is missing.");
            return;
        }

        var isValid = _authService.IsValidGuid(tokenValue.ToString());
        if (!isValid)
        {
            context.Result = new UnauthorizedObjectResult("Invalid or expired token.");
            return;
        }

        await next();
    }
}