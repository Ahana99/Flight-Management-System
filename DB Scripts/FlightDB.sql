-- Create FlightDB database
CREATE DATABASE FlightDB;
GO

-- Use FlightDB
USE FlightDB;
GO

-- Create Flights table
CREATE TABLE Flights
(
    FlightId INT PRIMARY KEY IDENTITY(1,1),

    FlightNumber NVARCHAR(50) NOT NULL,

    Airline NVARCHAR(100) NOT NULL,

    Source NVARCHAR(100) NOT NULL,

    Destination NVARCHAR(100) NOT NULL,

    DepartureTime DATETIME NOT NULL,

    ArrivalTime DATETIME NOT NULL,

    TicketPrice DECIMAL(18,2) NOT NULL,

    Status NVARCHAR(50) NOT NULL
);
GO