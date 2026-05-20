using FlightManagementFrontend.Services;
using FlightFrontend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Admin.Flights
{
    public class EditModel : PageModel
    {
        private readonly ApiService _apiService;

        //Dependency Injection
        public EditModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [BindProperty]
        public FlightDto Flight { get; set; }

        //To load flight for editing
        public async Task OnGet(int id)
        {
            var token = HttpContext.Session.GetString("JWT");
            Flight = await _apiService.GetFlightById(id, token);
        }

        // To save changes after editing
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var token = HttpContext.Session.GetString("JWT");
            await _apiService.UpdateFlight(id, Flight, token);
            return RedirectToPage("Index");
        }
    }
}