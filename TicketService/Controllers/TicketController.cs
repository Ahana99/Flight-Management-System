using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TicketService.Data;
using TicketService.DTOs;
using TicketService.Models;

namespace TicketService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly TicketDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public TicketController(TicketDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // To get all tickets for the logged-in user
        [Authorize]
        [HttpGet]
        public IActionResult GetTickets()
        {
            string username = User.FindFirst(ClaimTypes.Name)?.Value;
            var tickets = _context.Tickets.Where(x => x.Username == username).ToList();

            return Ok(tickets);
        }

        // To book a ticket for a flight
        [Authorize]
        [HttpPost("book")]
        public async Task<IActionResult> BookTicket(TicketDto ticketDto)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7227/api/Flight/");
            if (!response.IsSuccessStatusCode)
            {
                return BadRequest("Unable to connect to FlightService");
            }
            Ticket ticket = new Ticket();
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            ticket.FlightId = ticketDto.FlightId;
            ticket.Username = username;
            ticket.BookingDate = DateTime.Now;
            ticket.Status = "Booked";
            _context.Tickets.Add(ticket);
            _context.SaveChanges();
            return Ok(ticket);
        }

        // To cancel a booked ticket
        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult CancelTicket(int id)
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            var ticket = _context.Tickets.FirstOrDefault(x => x.TicketId == id && x.Username == username);

            if (ticket == null)
                return NotFound();

            _context.Tickets.Remove(ticket);
            _context.SaveChanges();

            return Ok("Cancelled");
        }
    }
}
