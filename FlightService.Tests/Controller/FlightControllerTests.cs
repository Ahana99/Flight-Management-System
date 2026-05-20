using FlightService.Controllers;
using FlightService.DTOs;
using FlightService.Models;
using FlightService.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace FlightService.Tests.Controllers
{
    [TestClass]
    public class FlightControllerTests
    {
        [TestMethod]
        public void GetFlights_ShouldReturnEmptyInitially()
        {
            var context = DbContextFactory.Create();
            var controller = new FlightController(context);

            var result = controller.GetFlights();

            Assert.IsNotNull(result);
        }

        //Test Method to test AddFlight
        [TestMethod]
        public void AddFlight_ShouldAddFlightSuccessfully()
        {
            var context = DbContextFactory.Create();
            var controller = new FlightController(context);

            var dto = new FlightDto
            {
                FlightNumber = "F001",
                Airline = "TestAir",
                Source = "Kolkata",
                Destination = "Delhi",
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now.AddHours(2),
                TicketPrice = 5000,
                Status = "Active"
            };

            var result = controller.AddFlight(dto);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, context.Flights.Count());
        }

        //Test Method to test GetFlightById
        [TestMethod]
        public void GetFlightById_ShouldReturnFlightById()
        {
            var context = DbContextFactory.Create();
            var controller = new FlightController(context);

            var flight = new Flight
            {
                FlightNumber = "F002",
                Airline = "TestAir",
                Source = "Kolkata",
                Destination = "Mumbai",
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now.AddHours(2),
                TicketPrice = 4000,
                Status = "Active"
            };

            context.Flights.Add(flight);
            context.SaveChanges();

            var id = flight.FlightId;

            var result = controller.GetFlightById(id);

            Assert.IsNotNull(result);
        }

        //Test Method to test UpdateFlight
        [TestMethod]
        public void UpdateFlight_ReturnsOk_WhenFlightExists()
        {
            var context = DbContextFactory.Create();
            var controller = new FlightController(context);

            var flight = new Flight
            {
                FlightId = 1,
                FlightNumber = "OLD",
                Airline = "OldAir",
                Source = "X",
                Destination = "Y",
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now.AddHours(2),
                TicketPrice = 100,
                Status = "Active"
            };

            context.Flights.Add(flight);
            context.SaveChanges();

            var dto = new FlightDto
            {
                FlightNumber = "NEW",
                Airline = "NewAir",
                Source = "Kolkata",
                Destination = "Delhi",
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now.AddHours(3),
                TicketPrice = 200,
                Status = "Active"
            };

            var result = controller.UpdateFlight(1, dto);

            Assert.IsInstanceOfType(result, typeof(Microsoft.AspNetCore.Mvc.OkObjectResult));

            var updatedFlight = context.Flights.FirstOrDefaultAsync(x => x.FlightId == 1).Result;
            Assert.AreEqual("NEW", updatedFlight.FlightNumber);
        }

        //Test Method to test DeleteFlight
        [TestMethod]
        public void DeleteFlight_ShouldMarkCancelled()
        {
            var context = DbContextFactory.Create();

            var flight = new Flight
            {
                FlightNumber = "F002",
                Airline = "TestAir",
                Source = "Kolkata",
                Destination = "Mumbai",
                DepartureTime = DateTime.Now,
                ArrivalTime = DateTime.Now.AddHours(2),
                TicketPrice = 4000,
                Status = "Active"
            };

            context.Flights.Add(flight);
            context.SaveChanges();

            var controller = new FlightController(context);

            controller.DeleteFlight(flight.FlightId);

            var updated = context.Flights.First();

            Assert.AreEqual("Cancelled", updated.Status);
        }
    }
}