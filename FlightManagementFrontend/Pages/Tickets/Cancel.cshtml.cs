using FlightManagementFrontend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManagementFrontend.Pages.Tickets
{
    public class CancelModel : PageModel
    {
        private readonly ApiService _api;

        public CancelModel(ApiService api)
        {
            _api = api;
        }

        // To cancel a ticket
        public async Task<IActionResult> OnPost(int id)
        {
            var token = HttpContext.Session.GetString("JWT");

            if (string.IsNullOrEmpty(token))
                return RedirectToPage("/Accounts/Login");

            await _api.CancelTicket(id, token);

            return RedirectToPage("/Tickets/MyBooking");
        }
    }
}
