using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Restaurants.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Restaurants.Infrastructure.Authorization;

public class RestaurantUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, IdentityRole>
{
    public RestaurantUserClaimsPrincipalFactory(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IOptions<IdentityOptions> options) : base(userManager, roleManager, options)
    {
        
    }
    // Override the CreateAsync method to add custom claims
    public override async Task<ClaimsPrincipal> CreateAsync(User user)
    {
        // Generate the base identity
        var id = await GenerateClaimsAsync(user);
       if (user.Nationality is not null)
        {
            id.AddClaim(new Claim("Nationality", user.Nationality));
        }
        if (user.DateOfBirth is not null)
        {
            id.AddClaim(new Claim("DateOfBirth", user.DateOfBirth.Value.ToString("yyyy-MM-dd")));
        }
        return new ClaimsPrincipal(id);

    }
}
