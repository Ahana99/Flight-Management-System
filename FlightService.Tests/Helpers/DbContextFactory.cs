using FlightService.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace FlightService.Tests.Helpers
{
    public static class DbContextFactory
    {
        public static FlightDbContext Create()
        {
            var options = new DbContextOptionsBuilder<FlightDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new FlightDbContext(options);
        }
    }
}