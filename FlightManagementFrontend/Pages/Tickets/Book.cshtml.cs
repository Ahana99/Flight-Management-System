using FlightFrontend.Models;
using FlightManagementFrontend.Models;
using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Tickets
{
    public class BookModel : PageModel
    {

        private readonly ApiService _apiService;

        public BookModel(ApiService api)
        {
            _apiService = api;
        }

        [BindProperty]
        public TicketDto Ticket { get; set; }

        public FlightDto Flight { get; set; }

        // To get flight details
        public async Task OnGet(int id)
        {
            var flights = await _apiService.GetFlights();

            Flight = flights.FirstOrDefault(x => x.FlightId == id);

            Ticket = new TicketDto
            {
                FlightId = id
            };
        }

        // To book the ticket
        public async Task<IActionResult> OnPost()
        {
            var token = HttpContext.Session.GetString("JWT");

            var result = await _apiService.BookTicket(Ticket, token);

            if (result.StartsWith("ERROR"))
            {
                ModelState.AddModelError(string.Empty, "Booking failed. Try again.");
                return Page();
            }

            return RedirectToPage("/Tickets/MyBooking");
        }
    }
}
