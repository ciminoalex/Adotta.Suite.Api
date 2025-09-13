-- Initialize ADOTTA Development Database
USE master;
GO

-- Create development database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ADOTTA_DB_DEV')
BEGIN
    CREATE DATABASE ADOTTA_DB_DEV;
END
GO

-- Use the development database
USE ADOTTA_DB_DEV;
GO

-- Create development user
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'adotta_dev_user')
BEGIN
    CREATE LOGIN adotta_dev_user WITH PASSWORD = 'AdottaDev123!';
END
GO

-- Create database user
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'adotta_dev_user')
BEGIN
    CREATE USER adotta_dev_user FOR LOGIN adotta_dev_user;
END
GO

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER adotta_dev_user;
ALTER ROLE db_datawriter ADD MEMBER adotta_dev_user;
ALTER ROLE db_ddladmin ADD MEMBER adotta_dev_user;
GO

PRINT 'ADOTTA Development Database initialized successfully';
GO
