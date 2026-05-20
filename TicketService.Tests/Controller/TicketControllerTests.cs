using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using TicketService.Controllers;
using TicketService.Data;
using TicketService.DTOs;
using TicketService.Models;

namespace TicketService.Tests
{
    [TestClass]
    public class TicketControllerTests
    {
        private TicketDbContext GetContext()
        {
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new TicketDbContext(options);
        }

        // Fake HttpMessageHandler to mock external API calls
        public class FakeHttpMessageHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("[]")
                });
            }
        }

        // Fake HttpClientFactory to return our fake HttpMessageHandler
        public class FakeHttpClientFactory : IHttpClientFactory
        {
            public HttpClient CreateClient(string name = null)
            {
                return new HttpClient(new FakeHttpMessageHandler());
            }
        }

        // Helper method to create a controller with a mocked user
        private TicketController GetController(TicketDbContext context)
        {
            var controller = new TicketController(context, new FakeHttpClientFactory());

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "testuser")
            }, "mock"));

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };

            return controller;
        }

        // Test Method to ensure GetTickets only returns tickets for the logged-in user
        [TestMethod]
        public void GetTickets_ReturnsOnlyUserTickets()
        {
            var context = GetContext();

            context.Tickets.AddRange(
                new Ticket { TicketId = 1, Username = "testuser", Status = "Booked" },
                new Ticket { TicketId = 2, Username = "otheruser", Status = "Booked" }
            );

            context.SaveChanges();

            var controller = GetController(context);

            var result = controller.GetTickets() as OkObjectResult;

            var tickets = result.Value as List<Ticket>;

            Assert.IsNotNull(result);
            Assert.AreEqual(1, tickets.Count);
            Assert.AreEqual("testuser", tickets[0].Username);
        }

        //Test Method to ensure BookTicket creates a new ticket for the logged-in user
        [TestMethod]
        public void BookTicket_CreatesTicket()
        {
            var context = GetContext();
            var controller = GetController(context);

            var dto = new TicketDto
            {
                FlightId = 1
            };

            var result = controller.BookTicket(dto)
                .GetAwaiter().GetResult() as OkObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(1, context.Tickets.Count());

            var ticket = context.Tickets.First();

            Assert.AreEqual(1, ticket.FlightId);
            Assert.AreEqual("testuser", ticket.Username);
            Assert.AreEqual("Booked", ticket.Status);
        }

        //Test Method to ensure CancelTicket removes the ticket from the database
        [TestMethod]
        public void CancelTicket_RemovesTicket()
        {
            var context = GetContext();

            context.Tickets.Add(new Ticket
            {
                TicketId = 1,
                Username = "testuser",
                Status = "Booked"
            });

            context.SaveChanges();

            var controller = GetController(context);

            var result = controller.CancelTicket(1) as OkObjectResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(0, context.Tickets.Count());
        }
    }
}