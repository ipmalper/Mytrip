using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;

namespace MyTrip.Application.Common.Authorization
{
    public class MustOwnTripRequirement : IAuthorizationRequirement
    {
    }

    public class MustOwnTripHandler : AuthorizationHandler<MustOwnTripRequirement, Trip>
    {
        
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MustOwnTripRequirement requirement, Trip trip)
        {
            var userIdStr = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            {
                context.Fail();
                return;
            }

            if (trip == null || trip.DriverId != userId)
            {
                context.Fail();
                return;
            }
            context.Succeed(requirement);
        }
    }
}
