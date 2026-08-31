using Microsoft.AspNetCore.Mvc.Filters;
using Restaurants.Mvc.Services;

namespace Restaurants.Mvc.Filters;

/// <summary>
/// Keeps session role chips in sync after an Owner assigns roles.
/// /me reads roles from the database; if they differ from the session, refresh the token
/// so API [Authorize(Roles=...)] checks also see the new role.
/// </summary>
public class SyncRolesFilter(
    ISessionAuthService sessionAuth,
    IIdentityApiService identityApi,
    IAuthApiService authApi) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (sessionAuth.IsLoggedIn && !string.IsNullOrEmpty(sessionAuth.RefreshToken))
        {
            await SyncAsync();
        }

        await next();
    }

    private async Task SyncAsync()
    {
        try
        {
            var me = await identityApi.GetCurrentUserAsync();
            if (!me.Success || me.Data is null)
            {
                return;
            }

            var dbRoles = me.Data.Roles
                .OrderBy(r => r, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var sessionRoles = sessionAuth.Roles
                .OrderBy(r => r, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (dbRoles.SequenceEqual(sessionRoles, StringComparer.OrdinalIgnoreCase)
                && string.Equals(me.Data.Email, sessionAuth.Email, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var refreshed = await authApi.RefreshAsync(sessionAuth.RefreshToken!);
            if (refreshed.Success && refreshed.Data is not null)
            {
                sessionAuth.StoreTokens(refreshed.Data.AccessToken, refreshed.Data.RefreshToken);
            }

            sessionAuth.StoreIdentity(me.Data.Id, me.Data.Email, me.Data.Roles);
        }
        catch
        {
            // Never block the page if identity sync fails.
        }
    }
}
