using FlightService.Data;
using FlightService.DTOs;
using FlightService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightController : ControllerBase
    {
        private readonly FlightDbContext _dbContext;

        public FlightController(FlightDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // To add a new flight
        [Authorize]
        [HttpPost]
        public IActionResult AddFlight(FlightDto flightDto)
        {
            Flight flight = new Flight
            {
                FlightNumber = flightDto.FlightNumber,
                Airline = flightDto.Airline,
                Source = flightDto.Source,
                Destination = flightDto.Destination,
                DepartureTime = flightDto.DepartureTime,
                ArrivalTime = flightDto.ArrivalTime,
                TicketPrice = flightDto.TicketPrice,
                Status = flightDto.Status
            };

            _dbContext.Flights.Add(flight);
            _dbContext.SaveChanges();

            return Ok("Flight added successfully");
        }

        // To get all flights
        [HttpGet]
        public IActionResult GetFlights()
        {
            return Ok(_dbContext.Flights.ToList());
        }

        // To get a flight by ID
        [HttpGet("{id}")]
        public IActionResult GetFlightById(int id)
        {
            var flight = _dbContext.Flights.FirstOrDefault(x => x.FlightId == id);
            if (flight == null) return NotFound("Flight not found");
            return Ok(flight);
        }

        // To update a flight
        [HttpPut("{id}")]
        public IActionResult UpdateFlight(int id, FlightDto flightDto)
        {
            var flight = _dbContext.Flights.FirstOrDefault(x => x.FlightId == id);

            if (flight == null) return NotFound("Flight not found");

            flight.FlightNumber = flightDto.FlightNumber;
            flight.Airline = flightDto.Airline;
            flight.Source = flightDto.Source;
            flight.Destination = flightDto.Destination;
            flight.DepartureTime = flightDto.DepartureTime;
            flight.ArrivalTime = flightDto.ArrivalTime;
            flight.TicketPrice = flightDto.TicketPrice;
            flight.Status = flightDto.Status;

            _dbContext.SaveChanges();

            return Ok("Flight updated successfully");
        }

        // To cancel a flight
        [HttpDelete("{id}")]
        public IActionResult DeleteFlight(int id)
        {
            var flight = _dbContext.Flights.FirstOrDefault(x => x.FlightId == id);

            if (flight == null) return NotFound("Flight not found");

            flight.Status = "Cancelled";

            _dbContext.SaveChanges();

            return Ok("Flight cancelled successfully");
        }
    }
}
