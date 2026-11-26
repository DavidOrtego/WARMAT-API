IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'WarmatDB')
BEGIN
    CREATE DATABASE WarmatDB;
END
GO

SELECT name, database_id, create_date
FROM sys.databases
WHERE name = 'WarmatDB';