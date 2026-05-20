using FlightFrontend.Models;
using FlightManagementFrontend.Models;
using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Sockets;

namespace FlightManagementFrontend.Pages.Tickets
{
    public class MyBookingModel : PageModel
    {
        private readonly ApiService _api;

        public MyBookingModel(ApiService api)
        {
            _api = api;
        }

        public List<TicketDto> Tickets { get; set; }
        public List<FlightDto> Flights { get; set; } = new();

        // To display user tickets wrt flights
        public async Task OnGetAsync()
        {
            var token = HttpContext.Session.GetString("JWT");

            if (string.IsNullOrEmpty(token))
            {
                Tickets = new List<TicketDto>();
                return;
            }

            Tickets = await _api.GetMyTickets(token)
                      ?? new List<TicketDto>();

            Flights = await _api.GetFlights()
                      ?? new List<FlightDto>();
        }
    }
}
