using Microsoft.AspNetCore.Authorization;

namespace MyTrip.Application.Common.Authorization
{
    public static class TripAuthorizationPolicy
    {
        public const string MustOwnTrip = "MustOwnTrip";
    }
}
