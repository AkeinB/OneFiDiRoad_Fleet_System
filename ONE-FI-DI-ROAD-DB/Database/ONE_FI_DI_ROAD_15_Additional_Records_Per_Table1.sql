/*
  ONE FI DI ROAD - APPEND 15 ADDITIONAL TEST RECORDS PER TABLE
  SQL Server / ONE_FI_DI_ROAD_DB

  IMPORTANT:
  - This script ADDS data. It does not delete, truncate, or update existing records.
  - It creates 15 new rows in each of the 10 project tables (150 rows total).
  - New demo values use a unique batch tag, so the script can be run again without
    colliding with the previous batch's VINs, registrations, emails, or usernames.
  - Demo user accounts are disabled and use an invalid placeholder password hash.
    They cannot be used to log in.
*/
USE [ONE_FI_DI_ROAD_DB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @BatchTag varchar(8) = LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 8);
    DECLARE @i int = 1;
    DECLARE @VehicleID int, @DriverID int, @UserID int;

    DECLARE @VehicleMap TABLE (n int PRIMARY KEY, VehicleID int NOT NULL);
    DECLARE @DriverMap  TABLE (n int PRIMARY KEY, DriverID int NOT NULL);
    DECLARE @UserMap    TABLE (n int PRIMARY KEY, UserID int NOT NULL);

    /* 1. Vehicles: 15 new rows */
    SET @i = 1;
    WHILE @i <= 15
    BEGIN
        INSERT dbo.Vehicles
            (VINNUMBER, RegistrationNumber, Make, Model, [Year], InsurancePolicyNumber,
             FuelType, InsuranceExpiryDate, OpeningOdometerKm, VehicleCategory, Status)
        VALUES
            ('DFR-' + @BatchTag + '-' + RIGHT('000' + CONVERT(varchar(3), @i), 3),
             'D' + @BatchTag + RIGHT('000' + CONVERT(varchar(3), @i), 3),
             CASE WHEN @i % 3 = 0 THEN 'Nissan' WHEN @i % 3 = 1 THEN 'Toyota' ELSE 'Mitsubishi' END,
             CASE WHEN @i % 3 = 0 THEN 'NV200' WHEN @i % 3 = 1 THEN 'Hiace' ELSE 'L200' END,
             2020 + (@i % 6), 'POL-' + @BatchTag + RIGHT('000' + CONVERT(varchar(3), @i), 3),
             CASE WHEN @i % 2 = 0 THEN 'Diesel' ELSE 'Gasoline' END,
             DATEADD(day, 300 + @i, CONVERT(date, GETDATE())),
             25000 + (@i * 1250),
             CASE WHEN @i % 3 = 0 THEN 'Van' WHEN @i % 3 = 1 THEN 'Bus' ELSE 'Truck' END,
             'Active');
        SET @VehicleID = CONVERT(int, SCOPE_IDENTITY());
        INSERT @VehicleMap(n, VehicleID) VALUES (@i, @VehicleID);
        SET @i += 1;
    END;

    /* 2. Drivers: 15 new rows */
    SET @i = 1;
    WHILE @i <= 15
    BEGIN
        INSERT dbo.Drivers
            (FirstName, LastName, Email, DateOfBirth, DateHired, EmergencyContact,
             EmergencyPhone, PhoneNumber, LicenceClass, LicenceNumber, LicenceExpiryDate, Status)
        VALUES
            ('DemoDriver' + RIGHT('00' + CONVERT(varchar(2), @i), 2),
             'Batch' + @BatchTag,
             'driver' + @BatchTag + RIGHT('00' + CONVERT(varchar(2), @i), 2) + '@example.test',
             DATEADD(year, -30 - (@i % 12), CONVERT(date, GETDATE())),
             DATEADD(year, -2, CONVERT(date, GETDATE())),
             'Emergency Contact ' + CONVERT(varchar(2), @i),
             '876-555-' + RIGHT('0000' + CONVERT(varchar(4), 1000 + @i), 4),
             '876-555-' + RIGHT('0000' + CONVERT(varchar(4), 2000 + @i), 4),
             'General', 'LIC-' + @BatchTag + RIGHT('000' + CONVERT(varchar(3), @i), 3),
             DATEADD(year, 2, CONVERT(date, GETDATE())), 'Active');
        SET @DriverID = CONVERT(int, SCOPE_IDENTITY());
        INSERT @DriverMap(n, DriverID) VALUES (@i, @DriverID);
        SET @i += 1;
    END;

    /* 3. Users: 15 new disabled demo accounts */
    SET @i = 1;
    WHILE @i <= 15
    BEGIN
        INSERT dbo.Users
            (UserName, Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
        VALUES
            ('demo_' + @BatchTag + '_' + RIGHT('00' + CONVERT(varchar(2), @i), 2),
             'user' + @BatchTag + RIGHT('00' + CONVERT(varchar(2), @i), 2) + '@example.test',
             'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE',
             'DemoUser' + RIGHT('00' + CONVERT(varchar(2), @i), 2), 'TestBatch',
             CASE WHEN @i = 1 THEN 'Administrator' WHEN @i % 3 = 0 THEN 'Manager' ELSE 'Staff' END,
             0, SYSDATETIME());
        SET @UserID = CONVERT(int, SCOPE_IDENTITY());
        INSERT @UserMap(n, UserID) VALUES (@i, @UserID);
        SET @i += 1;
    END;

    /* 4. Assignments: historical records avoid the one-active-assignment indexes */
    INSERT dbo.Assignments (VehicleID, DriverID, AssignedBy, StartDate, EndDate)
    SELECT v.VehicleID, d.DriverID, u.UserID,
           DATEADD(day, -(120 + v.n), CONVERT(date, GETDATE())),
           DATEADD(day, -(60 + v.n), CONVERT(date, GETDATE()))
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.n = v.n
    JOIN @UserMap u ON u.n = v.n;

    /* 5. Trips */
    INSERT dbo.Trips
        (VehicleID, DriverID, TripDate, Destination, Purpose, StartOdometerKm, EndOdometerKm)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(day, -(30 + v.n), CONVERT(date, GETDATE())),
           CASE v.n % 5 WHEN 0 THEN 'Spanish Town' WHEN 1 THEN 'Kingston'
                        WHEN 2 THEN 'May Pen' WHEN 3 THEN 'Portmore' ELSE 'Old Harbour' END,
           'Simulated delivery trip ' + CONVERT(varchar(2), v.n),
           25000 + (v.n * 1250), 25000 + (v.n * 1250) + 25 + (v.n * 3)
    FROM @VehicleMap v JOIN @DriverMap d ON d.n = v.n;

    /* 6. Fuel */
    INSERT dbo.Fuel
        (VehicleID, DriverID, FuelDate, FuelStation, Litres, TotalCostJMD,
         OdometerKm, FullTank, ReceiptNumber, PaymentMethod, EnteredBy)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(day, -(20 + v.n), SYSDATETIME()), 'Demo Fuel Station ' + CONVERT(varchar(2), v.n),
           CONVERT(decimal(10,2), 30 + v.n), CONVERT(decimal(12,2), (30 + v.n) * 200),
           25000 + (v.n * 1250) + 40, CASE WHEN v.n % 2 = 0 THEN 1 ELSE 0 END,
           'RCP-' + @BatchTag + RIGHT('000' + CONVERT(varchar(3), v.n), 3),
           CASE v.n % 5 WHEN 0 THEN 'Other' WHEN 1 THEN 'Cash' WHEN 2 THEN 'Debit Card'
                        WHEN 3 THEN 'Credit Card' ELSE 'Company Account' END,
           u.UserID
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.n = v.n
    JOIN @UserMap u ON u.n = v.n;

    /* 7. Maintenance */
    INSERT dbo.Maintenance
        (VehicleID, ServiceDate, ServiceType, Description, OdometerKm, CostJMD, ServiceProvider)
    SELECT v.VehicleID, DATEADD(day, -(45 + v.n), CONVERT(date, GETDATE())),
           CASE v.n % 4 WHEN 0 THEN 'Tyre Replacement' WHEN 1 THEN 'Oil Change'
                        WHEN 2 THEN 'Brake Service' ELSE 'General Service' END,
           'Simulated routine maintenance record ' + CONVERT(varchar(2), v.n),
           25000 + (v.n * 1250), 5000 + (v.n * 350), 'Demo Auto Service Centre'
    FROM @VehicleMap v;

    /* 8. Service schedules */
    INSERT dbo.ServiceSchedules (VehicleID, ServiceType, NextServiceDate, NextServiceOdometerKm)
    SELECT v.VehicleID,
           CASE v.n % 3 WHEN 0 THEN 'Oil Change' WHEN 1 THEN 'General Service' ELSE 'Brake Inspection' END,
           DATEADD(day, 60 + v.n, CONVERT(date, GETDATE())),
           25000 + (v.n * 1250) + 5000
    FROM @VehicleMap v;

    /* 9. Incidents */
    INSERT dbo.Incidents
        (VehicleID, DriverID, IncidentDate, Location, Description, DamageCost, PoliceReportNumber, Status)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(day, -(10 + v.n), SYSDATETIME()),
           CASE v.n % 4 WHEN 0 THEN 'Kingston' WHEN 1 THEN 'Portmore'
                        WHEN 2 THEN 'Spanish Town' ELSE 'May Pen' END,
           'Fictional test incident record ' + CONVERT(varchar(2), v.n),
           CONVERT(decimal(12,2), v.n * 500),
           'PR-' + @BatchTag + RIGHT('000' + CONVERT(varchar(3), v.n), 3),
           CASE v.n % 4 WHEN 0 THEN 'Reported' WHEN 1 THEN 'Under Investigation'
                        WHEN 2 THEN 'Resolved' ELSE 'Closed' END
    FROM @VehicleMap v JOIN @DriverMap d ON d.n = v.n;

    /* 10. Login history (failed/demo attempts; accounts remain disabled) */
    INSERT dbo.LoginHistory (UserID, LoginDateTime, GainedAccess)
    SELECT u.UserID, DATEADD(minute, -u.n, SYSDATETIME()), 0
    FROM @UserMap u;

    COMMIT TRANSACTION;

    PRINT 'SUCCESS: Added 15 new records to each of the 10 tables (150 total).';
    PRINT 'Existing records were not deleted or updated.';
    PRINT 'Batch tag: ' + @BatchTag;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

/* Verification: totals and newly inserted demo rows */
SELECT 'Vehicles' AS TableName, COUNT(*) AS MatchingDemoRows FROM dbo.Vehicles WHERE VINNUMBER LIKE 'DFR-%';
SELECT 'Drivers' AS TableName, COUNT(*) AS MatchingDemoRows FROM dbo.Drivers WHERE LicenceNumber LIKE 'LIC-%';
SELECT 'Users' AS TableName, COUNT(*) AS MatchingDemoRows FROM dbo.Users WHERE UserName LIKE 'demo[_]%';
GO
