-- Initialize ADOTTA Database
USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ADOTTA_DB')
BEGIN
    CREATE DATABASE ADOTTA_DB;
END
GO

-- Use the database
USE ADOTTA_DB;
GO

-- Create application user
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'adotta_user')
BEGIN
    CREATE LOGIN adotta_user WITH PASSWORD = 'AdottaUser123!';
END
GO

-- Create database user
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'adotta_user')
BEGIN
    CREATE USER adotta_user FOR LOGIN adotta_user;
END
GO

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER adotta_user;
ALTER ROLE db_datawriter ADD MEMBER adotta_user;
ALTER ROLE db_ddladmin ADD MEMBER adotta_user;
GO

-- Create initial tables (these will be created by Entity Framework migrations)
-- But we can create some basic structure here

PRINT 'ADOTTA Database initialized successfully';
GO
