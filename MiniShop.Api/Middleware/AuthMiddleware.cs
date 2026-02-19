using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using MiniShop.Api.Models;

namespace MiniShop.Api.Middleware;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly List<User> _users;

    public AuthMiddleware(RequestDelegate next, List<User> users)
    {
        _next = next;
        _users = users;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("Authorization", out var authorizationHeader) ||
            string.IsNullOrWhiteSpace(authorizationHeader) ||
            !authorizationHeader.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var token = authorizationHeader.ToString().Substring("Bearer ".Length).Trim();

        var user = _users.FirstOrDefault(u => u.Token == token);
        if (user is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await _next(context);
    }
}

