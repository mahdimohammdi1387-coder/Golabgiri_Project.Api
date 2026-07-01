using Golabgiri.Api.IServices;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Golabgiri.Api.Middlewares;

// Middlewares/AuthorizeMiddleware.cs
public class AuthorizeMiddleware
{
    private readonly RequestDelegate _next;
    
    private static readonly string[] ExcludedActions = { "Register", "Login" };

    public AuthorizeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuthService authService)
    {
        var endpoint = context.GetEndpoint();
        var actionDescriptor = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();

     
        if (actionDescriptor != null && ExcludedActions.Contains(actionDescriptor.ActionName))
        {
            await _next(context);
            return;
        }

       
        if (!context.Request.Headers.TryGetValue("Token", out var tokenValue))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Token header is missing.");
            return;
        }

        var isValid = authService.IsValidGuid(tokenValue.ToString());
        if (!isValid)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid or expired token.");
            return;
        }

        await _next(context);
    }
}