using System.Security.Claims;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Identity
{

    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? ClaimsPrincipal => _httpContextAccessor.HttpContext?.User;

        /// <inheritdoc />
        public int? Id
        {
            get
            {
                var userIdClaim = ClaimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }
                return null;
            }
        }

        /// <inheritdoc />
        public bool IsAuthenticated => ClaimsPrincipal?.Identity?.IsAuthenticated ?? false;

        public string Email => ClaimsPrincipal?.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;

        public string FullName => ClaimsPrincipal?.FindFirst("FullName")?.Value ?? ClaimsPrincipal?.FindFirst(ClaimTypes.Name)?.Value?? string.Empty;

        public string Initials
        {
            get
            {
                var first = !string.IsNullOrEmpty(FullName) ? FullName[0].ToString().ToUpper() : "";
                // var last = !string.IsNullOrEmpty(LastName) ? LastName[0].ToString().ToUpper() : "";
                return $"{first}";
            }
        }
    }
}