/*
    If clearing the database is needed, run this script to clear all records
    and reset identiy counters to 0.
*/
USE [ONE_FI_DI_ROAD_DB];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    PRINT 'Starting database cleanup...';

    -- 1. Temporarily disable constraints
    ALTER TABLE dbo.LoginHistory NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Fuel NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Incidents NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Trips NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Assignments NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.ServiceSchedules NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Maintenance NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Drivers NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Vehicles NOCHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Users NOCHECK CONSTRAINT ALL;

    -- 2. Delete existing records
    DELETE FROM dbo.LoginHistory;
    DELETE FROM dbo.Fuel;
    DELETE FROM dbo.Incidents;
    DELETE FROM dbo.Trips;
    DELETE FROM dbo.Assignments;
    DELETE FROM dbo.ServiceSchedules;
    DELETE FROM dbo.Maintenance;
    DELETE FROM dbo.Drivers;
    DELETE FROM dbo.Vehicles;
    DELETE FROM dbo.Users;

    -- 3. Reset identity counters
    DBCC CHECKIDENT ('dbo.LoginHistory', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Fuel', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Incidents', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Trips', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Assignments', RESEED, 0);
    DBCC CHECKIDENT ('dbo.ServiceSchedules', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Maintenance', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Drivers', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Vehicles', RESEED, 0);
    DBCC CHECKIDENT ('dbo.Users', RESEED, 0);

    -- 4. Restore and validate constraints
    ALTER TABLE dbo.LoginHistory WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Fuel WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Incidents WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Trips WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Assignments WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.ServiceSchedules WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Maintenance WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Drivers WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Vehicles WITH CHECK
        CHECK CONSTRAINT ALL;
    ALTER TABLE dbo.Users WITH CHECK
        CHECK CONSTRAINT ALL;

    COMMIT TRANSACTION;

    PRINT 'SUCCESS: Database cleanup completed.';
    PRINT 'All ten application tables are empty.';
    PRINT 'Identity counters have been reset.';
    PRINT 'Constraints have been restored.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT 'Database cleanup failed.';
    PRINT ERROR_MESSAGE();

    THROW;

END CATCH;
GO

-- 5. Verify the results
SELECT 'Vehicles' AS TableName, COUNT(*) AS Records FROM dbo.Vehicles
UNION ALL SELECT 'Drivers', COUNT(*) FROM dbo.Drivers
UNION ALL SELECT 'Users', COUNT(*) FROM dbo.Users
UNION ALL SELECT 'Assignments', COUNT(*) FROM dbo.Assignments
UNION ALL SELECT 'Trips', COUNT(*) FROM dbo.Trips
UNION ALL SELECT 'Fuel', COUNT(*) FROM dbo.Fuel
UNION ALL SELECT 'Maintenance', COUNT(*) FROM dbo.Maintenance
UNION ALL SELECT 'ServiceSchedules', COUNT(*) FROM dbo.ServiceSchedules
UNION ALL SELECT 'Incidents', COUNT(*) FROM dbo.Incidents
UNION ALL SELECT 'LoginHistory', COUNT(*) FROM dbo.LoginHistory;
GO
