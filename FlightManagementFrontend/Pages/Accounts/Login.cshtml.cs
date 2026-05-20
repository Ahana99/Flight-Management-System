using FlightManagementFrontend.Models;
using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IdentityModel.Tokens.Jwt;

namespace FlightManagementFrontend.Pages.Accounts
{
    public class LoginModel : PageModel
    {
        private readonly ApiService _apiService;

        // Dependency Injection
        public LoginModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [BindProperty]
        public LoginDto LoginDto { get; set; }

        // To handle the login form submission
        public async Task<IActionResult> OnPostAsync()
        {
            var token = await _apiService.Login(LoginDto);

            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Invalid login.");
                return Page();
            }

            var role = GetRoleFromToken(token);

            HttpContext.Session.SetString("JWT", token);
            HttpContext.Session.SetString("Username", LoginDto.Username);
            HttpContext.Session.SetString("Role", role);

            if (role == "Admin")
            {
                return RedirectToPage("/Admin/Index");
            }

            return RedirectToPage("/Flights/Index");
        }

        // To extract the role from the JWT token
        private string GetRoleFromToken(string jwtToken)
        {
            var handler = new JwtSecurityTokenHandler();

            var token = handler.ReadJwtToken(jwtToken);

            var roleClaim = token.Claims.FirstOrDefault(c =>
                c.Type == "role" ||
                c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role");

            return roleClaim?.Value ?? "";
        }
    }
}