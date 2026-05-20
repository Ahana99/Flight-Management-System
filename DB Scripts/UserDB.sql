-- Create UserDB database
CREATE DATABASE UserDB;
GO

-- Use UserDB
USE UserDB;
GO

-- Create Users table
CREATE TABLE Users
(
    Id INT PRIMARY KEY IDENTITY(1,1),

    Username NVARCHAR(100) NOT NULL UNIQUE,

    PasswordHash NVARCHAR(500) NOT NULL,

    Role NVARCHAR(50) NOT NULL
);
GO