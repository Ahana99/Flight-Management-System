using TicketService.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace FlightService.Tests.Helpers
{
    public static class DbContextFactory
    {
        public static TicketDbContext Create()
        {
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new TicketDbContext(options);
        }
    }
}