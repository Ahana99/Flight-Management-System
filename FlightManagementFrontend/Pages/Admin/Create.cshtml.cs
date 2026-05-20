using FlightManagementFrontend.Services;
using FlightFrontend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Admin.Flights
{
    public class CreateModel : PageModel
    {
        private readonly ApiService _apiService;

        //Dependency Injection
        public CreateModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [BindProperty]
        public FlightDto Flight { get; set; }

        public void OnGet() { }

        // To handle create flight form submission
        public async Task<IActionResult> OnPostAsync()
        {
            var token = HttpContext.Session.GetString("JWT");
            await _apiService.CreateFlight(Flight, token);
            return RedirectToPage("Index");
        }
    }
}