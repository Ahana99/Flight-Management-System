using FlightFrontend.Models;
using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Admin.Flights
{
    public class IndexModel : PageModel
    {
        private readonly ApiService _apiService;

        public IndexModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public List<FlightDto> Flights { get; set; } = new();

        // To fetch flights on page load
        public async Task OnGet()
        {
            Flights = await _apiService.GetFlights() ?? new List<FlightDto>();
        }

        // To handle delete action
        public async Task<IActionResult> OnPostDelete(int id)
        {
            var token = HttpContext.Session.GetString("JWT");
            await _apiService.DeleteFlight(id, token);
            return RedirectToPage();
        }
    }
}