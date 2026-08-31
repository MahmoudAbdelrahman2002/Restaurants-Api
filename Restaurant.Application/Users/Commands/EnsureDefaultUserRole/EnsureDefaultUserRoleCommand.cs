using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Users.Commands.EnsureDefaultUserRole;

public class EnsureDefaultUserRoleCommand : IRequest<bool>;

/// <summary>
/// Kept for API compatibility. Guests browse without accounts; only the seeded Owner signs in.
/// </summary>
public class EnsureDefaultUserRoleCommandHandler(
    ILogger<EnsureDefaultUserRoleCommandHandler> logger) : IRequestHandler<EnsureDefaultUserRoleCommand, bool>
{
    public Task<bool> Handle(EnsureDefaultUserRoleCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("EnsureDefaultUserRole skipped — registration and User role are disabled.");
        return Task.FromResult(false);
    }
}
