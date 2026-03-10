using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Core.Domain.Entities;

namespace Web.Authentication;

public class IdentityRevalidatingAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<IdentityRevalidatingAuthenticationStateProvider> _logger;

    public IdentityRevalidatingAuthenticationStateProvider(
        IHttpContextAccessor httpContextAccessor,
        ILogger<IdentityRevalidatingAuthenticationStateProvider> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        
        if (httpContext?.User?.Identity?.IsAuthenticated == true)
        {
            _logger.LogInformation("User {UserName} is authenticated", httpContext.User.Identity.Name);
            return Task.FromResult(new AuthenticationState(httpContext.User));
        }

        _logger.LogInformation("User is not authenticated");
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
    }
}
