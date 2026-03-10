using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace Web.Components.Layout;

/// <summary>
/// Static class to hold current user context information across the application
/// </summary>
public static class UserContext
{
    private static bool _isAuthenticated;
    private static string _userName = string.Empty;
    private static string _email = string.Empty;
    private static string _userId = string.Empty;
    private static string _initials = "?";

    public static bool IsAuthenticated
    {
        get => _isAuthenticated;
        set => _isAuthenticated = value;
    }

    public static string UserName
    {
        get => _userName;
        set => _userName = value;
    }

    public static string Email
    {
        get => _email;
        set => _email = value;
    }

    public static string UserId
    {
        get => _userId;
        set => _userId = value;
    }

    public static string Initials
    {
        get => _initials;
        set => _initials = value;
    }

    /// <summary>
    /// Updates the user context from authentication state
    /// </summary>
    public static void UpdateFromAuthenticationState(ClaimsPrincipal? user)
    {
        if (user?.Identity?.IsAuthenticated == true)
        {
            _isAuthenticated = true;
            _userName = user.FindFirst(ClaimTypes.Name)?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "User";
            _email = user.FindFirst(ClaimTypes.Email)?.Value ?? "";
            _userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            
            // Generate initials from username
            if (!string.IsNullOrEmpty(_userName))
            {
                var parts = _userName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2)
                {
                    _initials = $"{parts[0][0]}{parts[1][0]}".ToUpper();
                }
                else if (parts.Length == 1 && parts[0].Length >= 2)
                {
                    _initials = parts[0].Substring(0, 2).ToUpper();
                }
                else
                {
                    _initials = _userName.Length >= 2 ? _userName.Substring(0, 2).ToUpper() : _userName.ToUpper();
                }
            }
        }
        else
        {
            Clear();
        }
    }

    /// <summary>
    /// Clears the user context (for logout)
    /// </summary>
    public static void Clear()
    {
        _isAuthenticated = false;
        _userName = string.Empty;
        _email = string.Empty;
        _userId = string.Empty;
        _initials = "?";
    }
}

