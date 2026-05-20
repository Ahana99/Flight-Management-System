namespace FlightFrontend.Models
{
    //DTO for Flight Information
    public class FlightDto
    {
        public int FlightId { get; set; }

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