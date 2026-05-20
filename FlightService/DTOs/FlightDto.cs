namespace FlightService.DTOs
{
    // DTO for Flight entity to transfer data
    public class FlightDto
    {
        public string FlightNumber { get; set; }
        public string Airline { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal TicketPrice { get; set; }
        public string Status { get; set; }
    }
}
