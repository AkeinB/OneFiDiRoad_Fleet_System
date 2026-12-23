/*
    ONE FI DI ROAD - SIMULATED DEVELOPMENT DATA
    SQL Server 2022+ | 5 records in each application table, except dbo.Users (7 records)
    Total: 52 fictional records.

    IMPORTANT:
    - Run this only after ONE_FI_DI_ROAD_Create_Portable.sql has created the schema.
    - Intended for a fresh, empty development/test database.
    - All names, contact details, registrations, VINs and transactions are fictional. 
*/
USE [ONE_FI_DI_ROAD_DB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Vehicles)
       OR EXISTS (SELECT 1 FROM dbo.Drivers)
       OR EXISTS (SELECT 1 FROM dbo.Users)
       OR EXISTS (SELECT 1 FROM dbo.Assignments)
       OR EXISTS (SELECT 1 FROM dbo.Trips)
       OR EXISTS (SELECT 1 FROM dbo.Fuel)
       OR EXISTS (SELECT 1 FROM dbo.Maintenance)
       OR EXISTS (SELECT 1 FROM dbo.ServiceSchedules)
       OR EXISTS (SELECT 1 FROM dbo.Incidents)
       OR EXISTS (SELECT 1 FROM dbo.LoginHistory)
    BEGIN
        THROW 50001, 'Seed script stopped: one or more application tables already contain data. Use a fresh test database to avoid duplicates.', 1;
    END;

    -- 1. VEHICLES (5)
    INSERT dbo.Vehicles
        (VINNUMBER, RegistrationNumber, Make, Model, [Year], InsurancePolicyNumber,
         FuelType, InsuranceExpiryDate, OpeningOdometerKm, VehicleCategory, Status)
    VALUES
        ('DEMO-VIN-100001', 'DEMO001', 'Toyota', 'Hiace', 2022, 'DEMO-INS-001', 'Diesel', '2027-12-31', 45000, 'Van', 'Active'),
        ('DEMO-VIN-100002', 'DEMO002', 'Toyota', 'Probox', 2021, 'DEMO-INS-002', 'Gasoline', '2027-10-15', 32000, 'Car', 'Active'),
        ('DEMO-VIN-100003', 'DEMO003', 'Nissan', 'NV200', 2020, 'DEMO-INS-003', 'Diesel', '2027-09-20', 58500, 'Van', 'Active'),
        ('DEMO-VIN-100004', 'DEMO004', 'Isuzu', 'NPR', 2019, 'DEMO-INS-004', 'Diesel', '2027-08-12', 92000, 'Truck', 'Active'),
        ('DEMO-VIN-100005', 'DEMO005', 'Honda', 'Fit', 2023, 'DEMO-INS-005', 'Gasoline', '2028-02-18', 18000, 'Car', 'Active');

    -- 2. DRIVERS (5); names match the five staff accounts.
    INSERT dbo.Drivers
        (FirstName, LastName, Email, DateOfBirth, DateHired, EmergencyContact,
         EmergencyPhone, PhoneNumber, LicenceClass, LicenceNumber, LicenceExpiryDate, Status)
    VALUES
        ('Andre', 'Brown', 'driver01@onefidi-demo.test', '1983-02-02', '2019-02-02', 'Emergency Contact 1', '876-555-3001', '876-555-4001', 'General', 'DEMO-LIC-001', '2028-01-20', 'Active'),
        ('Keisha', 'Campbell', 'driver02@onefidi-demo.test', '1984-03-03', '2020-03-03', 'Emergency Contact 2', '876-555-3002', '876-555-4002', 'General', 'DEMO-LIC-002', '2028-02-08', 'Active'),
        ('Dwayne', 'Williams', 'driver03@onefidi-demo.test', '1985-04-04', '2021-04-04', 'Emergency Contact 3', '876-555-3003', '876-555-4003', 'Heavy', 'DEMO-LIC-003', '2028-02-27', 'Active'),
        ('Simone', 'Johnson', 'driver04@onefidi-demo.test', '1986-05-05', '2022-05-05', 'Emergency Contact 4', '876-555-3004', '876-555-4004', 'General', 'DEMO-LIC-004', '2028-03-17', 'Active'),
        ('Marcus', 'Thompson', 'driver05@onefidi-demo.test', '1987-06-06', '2023-06-06', 'Emergency Contact 5', '876-555-3005', '876-555-4005', 'General', 'DEMO-LIC-005', '2028-04-05', 'Inactive');

    -- 3. USERS (7): one administrator, one manager and five staff accounts.
    INSERT dbo.Users
        (UserName, Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
    VALUES
        ('admin', 'admin@onefidiroad.com', '3eb3fe66b31e3b4d10fa70b5cad49c7112294af6ae4e476a1c405155d45aa121', 'Omar', 'Daily', 'Administrator', 1, '2026-01-11T09:00:00'), --Password: Admin123!
        ('manager', 'Manager@onefidiroad.com', 'ff7bd97b1a7789ddd2775122fd6817f3173672da9f802ceec57f284325bf589f', 'Maxine', 'Rose', 'Manager', 1, '2026-07-01T09:00:00'), --Password: Password@123
        ('staff01', 'andre.brown@onefidiroad.com', 'ff7bd97b1a7789ddd2775122fd6817f3173672da9f802ceec57f284325bf589f', 'Andre', 'Brown', 'Staff', 1, '2026-04-23T09:00:00'), --Password: Password@123
        ('staff02', 'keisha.campbell@onefidiroad.com', 'ff7bd97b1a7789ddd2775122fd6817f3173672da9f802ceec57f284325bf589f', 'Keisha', 'Campbell', 'Staff', 1, '2026-09-17T09:00:00'), --Password: Password@123
        ('staff03', 'dwayne.williams@onefidiroad.com', 'ff7bd97b1a7789ddd2775122fd6817f3173672da9f802ceec57f284325bf589f', 'Dwayne', 'Williams', 'Staff', 1, '2026-11-21T09:00:00'), --Password: Password@123
        ('staff04', 'simone.johnson@onefidiroad.com', 'ff7bd97b1a7789ddd2775122fd6817f3173672da9f802ceec57f284325bf589f', 'Simone', 'Johnson', 'Staff', 1, '2026-12-01T09:00:00'), --Password: Password@123
        ('staff05', 'marcus.thompson@onefidiroad.com', 'ff7bd97b1a7789ddd2775122fd6817f3173672da9f802ceec57f284325bf589f', 'Marcus', 'Thompson', 'Staff', 1, '2026-12-05T09:00:00'); --Password: Password@123

    -- Resolve generated identity keys using unique demo identifiers.
    DECLARE @VehicleMap TABLE (N int PRIMARY KEY, VehicleID int NOT NULL);
    DECLARE @DriverMap  TABLE (N int PRIMARY KEY, DriverID int NOT NULL);
    DECLARE @UserMap    TABLE (N int PRIMARY KEY, UserID int NOT NULL);

    INSERT @VehicleMap (N, VehicleID)
    SELECT ROW_NUMBER() OVER (ORDER BY RegistrationNumber), VehicleID
    FROM dbo.Vehicles WHERE RegistrationNumber LIKE 'DEMO[0-9][0-9][0-9]';

    INSERT @DriverMap (N, DriverID)
    SELECT ROW_NUMBER() OVER (ORDER BY LicenceNumber), DriverID
    FROM dbo.Drivers WHERE LicenceNumber LIKE 'DEMO-LIC-[0-9][0-9][0-9]';

    INSERT @UserMap (N, UserID)
    SELECT ROW_NUMBER() OVER (ORDER BY UserName), UserID
    FROM dbo.Users WHERE UserName IN ('admin','manager','staff01','staff02','staff03','staff04','staff05');

    -- 4. ASSIGNMENTS (5); one active driver per vehicle, satisfying filtered unique indexes.
    INSERT dbo.Assignments (VehicleID, DriverID, AssignedBy, StartDate, EndDate)
    SELECT v.VehicleID, d.DriverID, u.UserID,
           DATEADD(DAY, v.N - 1, CONVERT(date,'2026-11-01')), NULL
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.N = v.N
    CROSS JOIN (SELECT UserID FROM @UserMap WHERE N = 1) u;

    -- 5. TRIPS (5); generated DistanceKm is calculated by SQL Server.
    INSERT dbo.Trips
        (VehicleID, DriverID, TripDate, Destination, Purpose, StartOdometerKm, EndOdometerKm)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(DAY, v.N - 1, CONVERT(date,'2026-11-10')),
           dest.Destination, purp.Purpose,
           CAST(baseKm.Km AS decimal(12,2)),
           CAST(baseKm.Km + 18 + (v.N * 3) AS decimal(12,2))
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.N = v.N
    CROSS APPLY (SELECT CAST( (CASE v.N
        WHEN 1 THEN 45000 WHEN 2 THEN 32000 WHEN 3 THEN 58500 WHEN 4 THEN 92000
        WHEN 5 THEN 18000 WHEN 6 THEN 41000 WHEN 7 THEN 67000 WHEN 8 THEN 29000
        WHEN 9 THEN 105000 WHEN 10 THEN 38000 WHEN 11 THEN 54000 WHEN 12 THEN 22000
        WHEN 13 THEN 81000 WHEN 14 THEN 49000 ELSE 26000 END) + 10 AS decimal(12,2)) AS Km) baseKm
    CROSS APPLY (SELECT CASE v.N % 5
        WHEN 0 THEN 'Spanish Town' WHEN 1 THEN 'Kingston' WHEN 2 THEN 'Portmore'
        WHEN 3 THEN 'May Pen' ELSE 'Montego Bay' END AS Destination) dest
    CROSS APPLY (SELECT CASE v.N % 4
        WHEN 0 THEN 'Equipment delivery' WHEN 1 THEN 'Document collection'
        WHEN 2 THEN 'Client visit' ELSE 'Supply transport' END AS Purpose) purp;

    -- 6. FUEL (5); three records are dated in the current month and two in the previous month.
    INSERT dbo.Fuel
        (VehicleID, DriverID, FuelDate, FuelStation, Litres, TotalCostJMD,
         OdometerKm, FullTank, ReceiptNumber, PaymentMethod, EnteredBy)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(HOUR, 8 + v.N,
               CAST(CASE
                   WHEN v.N = 1 THEN DATEADD(DAY, 2,
                       DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                   WHEN v.N = 2 THEN DATEADD(DAY, 9,
                       DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                   WHEN v.N = 3 THEN DATEADD(DAY, 16,
                       DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                   WHEN v.N = 4 THEN DATEADD(DAY, 9,
                       DATEADD(MONTH, -1,
                           DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)))
                   ELSE DATEADD(DAY, 19,
                       DATEADD(MONTH, -1,
                           DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)))
               END AS datetime2)),
           CASE v.N % 4 WHEN 0 THEN 'Demo Petcom' WHEN 1 THEN 'Demo Rubis'
                WHEN 2 THEN 'Demo Texaco' ELSE 'Demo TotalEnergies' END,
           CAST(32 + v.N * 1.4 AS decimal(10,2)),
           CAST((32 + v.N * 1.4) * (200 + (v.N % 4) * 5) AS decimal(12,2)),
           CAST(baseKm.Km + 25 + v.N * 4 AS decimal(12,2)),
           CASE WHEN v.N % 2 = 0 THEN 1 ELSE 0 END,
           CONCAT('DEMO-FUEL-', RIGHT('000' + CAST(v.N AS varchar(3)),3)),
           CASE v.N % 5 WHEN 0 THEN 'Cash' WHEN 1 THEN 'Debit Card'
                WHEN 2 THEN 'Credit Card' WHEN 3 THEN 'Company Account' ELSE 'Other' END,
           u.UserID
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.N = v.N
    JOIN @UserMap u ON u.N = v.N
    CROSS APPLY (SELECT CAST((CASE v.N
        WHEN 1 THEN 45000 WHEN 2 THEN 32000 WHEN 3 THEN 58500 WHEN 4 THEN 92000
        WHEN 5 THEN 18000 WHEN 6 THEN 41000 WHEN 7 THEN 67000 WHEN 8 THEN 29000
        WHEN 9 THEN 105000 WHEN 10 THEN 38000 WHEN 11 THEN 54000 WHEN 12 THEN 22000
        WHEN 13 THEN 81000 WHEN 14 THEN 49000 ELSE 26000 END) AS decimal(12,2)) AS Km) baseKm;

    -- 7. MAINTENANCE (5)
    INSERT dbo.Maintenance
        (VehicleID, ServiceDate, ServiceType, Description, OdometerKm, CostJMD, ServiceProvider)
    SELECT v.VehicleID,
           DATEADD(DAY, v.N-1, CONVERT(date,'2026-10-01')),
           CASE v.N % 5 WHEN 0 THEN 'Tyre Replacement' WHEN 1 THEN 'Oil Change'
                WHEN 2 THEN 'Brake Inspection' WHEN 3 THEN 'Battery Service' ELSE 'General Service' END,
           CONCAT('Fictional scheduled maintenance record ', v.N),
           CAST(baseKm.Km + 100 AS decimal(12,2)),
           CAST(4500 + v.N * 725 AS decimal(12,2)),
           CASE v.N % 3 WHEN 0 THEN 'Demo Fleet Garage' WHEN 1 THEN 'Demo Auto Care'
                ELSE 'Demo Motor Services' END
    FROM @VehicleMap v
    CROSS APPLY (SELECT CAST((CASE v.N
        WHEN 1 THEN 45000 WHEN 2 THEN 32000 WHEN 3 THEN 58500 WHEN 4 THEN 92000
        WHEN 5 THEN 18000 WHEN 6 THEN 41000 WHEN 7 THEN 67000 WHEN 8 THEN 29000
        WHEN 9 THEN 105000 WHEN 10 THEN 38000 WHEN 11 THEN 54000 WHEN 12 THEN 22000
        WHEN 13 THEN 81000 WHEN 14 THEN 49000 ELSE 26000 END) AS decimal(12,2)) AS Km) baseKm;

   -- 8. SERVICE SCHEDULES (5); all dates are future dates, with two due in 14 days.
    INSERT dbo.ServiceSchedules (VehicleID, ServiceType, NextServiceDate, NextServiceOdometerKm)
    SELECT v.VehicleID,
           CASE v.N % 4 WHEN 0 THEN 'Oil Change' WHEN 1 THEN 'Tyre Rotation'
                WHEN 2 THEN 'Brake Inspection' ELSE 'General Service' END,
           CASE v.N
               WHEN 1 THEN DATEADD(DAY, -14, CONVERT(date, GETDATE()))
               WHEN 2 THEN DATEADD(DAY, 8, CONVERT(date, GETDATE()))
               WHEN 3 THEN DATEADD(DAY, 11, CONVERT(date, GETDATE()))
               WHEN 4 THEN DATEADD(DAY, 45, CONVERT(date, GETDATE()))
               ELSE DATEADD(DAY, 60, CONVERT(date, GETDATE()))
           END,
           CAST(baseKm.Km + 5000 AS decimal(12,2))
    FROM @VehicleMap v
    CROSS APPLY (SELECT CAST((CASE v.N
        WHEN 1 THEN 45000 WHEN 2 THEN 32000 WHEN 3 THEN 58500 WHEN 4 THEN 92000
        WHEN 5 THEN 18000 WHEN 6 THEN 41000 WHEN 7 THEN 67000 WHEN 8 THEN 29000
        WHEN 9 THEN 105000 WHEN 10 THEN 38000 WHEN 11 THEN 54000 WHEN 12 THEN 22000
        WHEN 13 THEN 81000 WHEN 14 THEN 49000 ELSE 26000 END) AS decimal(12,2)) AS Km) baseKm;

    -- 9. INCIDENTS (5); fictional events and valid statuses.
    INSERT dbo.Incidents
        (VehicleID, DriverID, IncidentDate, Location, Description, DamageCost, PoliceReportNumber, Status)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(HOUR, 9 + v.N, DATEADD(DAY, v.N-1, CONVERT(datetime2,'2026-09-01T00:00:00'))),
           CASE v.N % 5 WHEN 0 THEN 'Kingston' WHEN 1 THEN 'Portmore'
                WHEN 2 THEN 'Spanish Town' WHEN 3 THEN 'Old Harbour' ELSE 'May Pen' END,
           CASE v.N % 4 WHEN 0 THEN 'Fictional minor vehicle scrape'
                WHEN 1 THEN 'Fictional tyre-related roadside incident'
                WHEN 2 THEN 'Fictional loading-area damage'
                ELSE 'Fictional minor traffic incident' END,
           CAST((v.N % 4) * 3500 AS decimal(12,2)),
           CASE WHEN v.N % 3 = 0 THEN CONCAT('DEMO-POL-', RIGHT('000' + CAST(v.N AS varchar(3)),3)) ELSE NULL END,
           CASE v.N % 4 WHEN 0 THEN 'Reported' WHEN 1 THEN 'Under Investigation'
                WHEN 2 THEN 'Resolved' ELSE 'Closed' END
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.N = v.N;

    -- 10. LOGIN HISTORY (5); unsuccessful demo login events.
    INSERT dbo.LoginHistory (UserID, LoginDateTime, GainedAccess)
    SELECT u.UserID,
           DATEADD(MINUTE, u.N * 7, DATEADD(DAY, u.N-1, CONVERT(datetime2,'2026-11-20T08:00:00'))),
           0
    FROM @UserMap u
    WHERE u.N <= 5;

    -- Verify each table has the required number of newly inserted records.
    IF (SELECT COUNT(*) FROM dbo.Vehicles) <> 5
       OR (SELECT COUNT(*) FROM dbo.Drivers) <> 5
       OR (SELECT COUNT(*) FROM dbo.Users) <> 7
       OR (SELECT COUNT(*) FROM dbo.Assignments) <> 5
       OR (SELECT COUNT(*) FROM dbo.Trips) <> 5
       OR (SELECT COUNT(*) FROM dbo.Fuel) <> 5
       OR (SELECT COUNT(*) FROM dbo.Maintenance) <> 5
       OR (SELECT COUNT(*) FROM dbo.ServiceSchedules) <> 5
       OR (SELECT COUNT(*) FROM dbo.Incidents) <> 5
       OR (SELECT COUNT(*) FROM dbo.LoginHistory) <> 5
    BEGIN
        THROW 50002, 'Seed verification failed. Transaction will be rolled back.', 1;
    END;

    COMMIT TRANSACTION;
    PRINT 'Success: 5 records inserted into each application table and 7 user accounts (52 total).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Quick record-count check:
SELECT 'Vehicles' AS TableName, COUNT(*) AS RecordCount FROM dbo.Vehicles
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
