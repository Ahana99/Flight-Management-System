-- Create TicketDB database
CREATE DATABASE TicketDB;
GO

-- Use TicketDB
USE TicketDB;
GO

-- Create Tickets table
CREATE TABLE Tickets
(
    TicketId INT PRIMARY KEY IDENTITY(1,1),

    FlightId INT NOT NULL,

    Username NVARCHAR(100) NOT NULL,

    BookingDate DATETIME NOT NULL,

    Status NVARCHAR(50) NOT NULL
);
GO