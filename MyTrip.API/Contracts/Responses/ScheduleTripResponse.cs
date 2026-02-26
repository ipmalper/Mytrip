namespace MyTrip.API.Contracts.Responses
{
    public class ScheduleTripResponse
    {
        public Guid TripId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
