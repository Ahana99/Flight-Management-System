using FlightFrontend.Models;
using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Flights
{
    public class IndexModel : PageModel
    {
        private readonly ApiService _apiService;

        public IndexModel(
            ApiService apiService)
        {
            _apiService = apiService;
        }

        public List<FlightDto> Flights = new();

        public async Task OnGetAsync()
        {
            Flights = await _apiService.GetFlights();
        }
    }
}
