namespace TicketService.Models
{
    // Ticket model representing a flight ticket booking
    public class Ticket
    {
        public int TicketId { get; set; }
        public int FlightId { get; set; }
        public string Username { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }
    }
}
