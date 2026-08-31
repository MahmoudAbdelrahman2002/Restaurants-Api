using Restaurants.Mvc.Models;

namespace Restaurants.Mvc.Services;

public interface ISessionAuthService
{
    bool IsLoggedIn { get; }
    string? UserId { get; }
    string? Email { get; }
    IReadOnlyList<string> Roles { get; }
    string? AccessToken { get; }
    string? RefreshToken { get; }
    bool HasRole(string role);
    bool HasAnyRole(params string[] roles);
    bool CanManageRestaurant(string? ownerId);
    void StoreTokens(string accessToken, string refreshToken);
    void StoreIdentity(string? userId, string? email, IEnumerable<string> roles);
    void Clear();
}

public class SessionAuthService(IHttpContextAccessor httpContextAccessor) : ISessionAuthService
{
    private ISession Session => httpContextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("No HTTP session.");

    public bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);
    public string? UserId => Session.GetString(SessionKeys.UserId);
    public string? Email => Session.GetString(SessionKeys.Email);
    public string? AccessToken => Session.GetString(SessionKeys.AccessToken);
    public string? RefreshToken => Session.GetString(SessionKeys.RefreshToken);

    public IReadOnlyList<string> Roles
    {
        get
        {
            var raw = Session.GetString(SessionKeys.Roles);
            return string.IsNullOrEmpty(raw)
                ? []
                : raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }
    }

    public bool HasRole(string role) => Roles.Contains(role);
    public bool HasAnyRole(params string[] roles) => roles.Any(HasRole);

    public bool CanManageRestaurant(string? ownerId) => HasRole(AppRoles.Owner);

    public void StoreTokens(string accessToken, string refreshToken)
    {
        Session.SetString(SessionKeys.AccessToken, accessToken);
        Session.SetString(SessionKeys.RefreshToken, refreshToken);
    }

    /// <summary>
    /// Identity bearer tokens are opaque, so email and roles come from the API's /me endpoint.
    /// </summary>
    public void StoreIdentity(string? userId, string? email, IEnumerable<string> roles)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            Session.SetString(SessionKeys.UserId, userId);
        }

        if (!string.IsNullOrEmpty(email))
        {
            Session.SetString(SessionKeys.Email, email);
        }

        Session.SetString(SessionKeys.Roles, string.Join(',', roles));
    }

    public void Clear()
    {
        Session.Remove(SessionKeys.AccessToken);
        Session.Remove(SessionKeys.RefreshToken);
        Session.Remove(SessionKeys.UserId);
        Session.Remove(SessionKeys.Email);
        Session.Remove(SessionKeys.Roles);
    }
}
