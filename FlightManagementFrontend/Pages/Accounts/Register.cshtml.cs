using FlightManagementFrontend.Models;
using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Accounts
{
    public class RegisterModel : PageModel
    {
        private readonly ApiService _apiService;

        //Dependency Injection
        public RegisterModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [BindProperty]
        public RegisterDto RegisterDto { get; set; }

        public string Message { get; set; }

        //To handle the form submission for user registration
        public async Task<IActionResult> OnPostAsync()
        {
            var result =
                await _apiService.Register(RegisterDto);

            if (result.Contains("Successfully"))
            {
                return RedirectToPage("/Accounts/Login");
            }

            Message = result;

            return Page();
        }
    }
}