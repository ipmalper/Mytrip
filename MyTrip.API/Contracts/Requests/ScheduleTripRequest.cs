namespace MyTrip.API.Contracts.Requests
{
    public class ScheduleTripRequest
    {
        public Guid ChildId { get; set; }
        public DateTime ScheduledDateTime { get; set; }

        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string State { get; set; } = default!;
        public string PostalCode { get; set; } = default!;
    }
}
