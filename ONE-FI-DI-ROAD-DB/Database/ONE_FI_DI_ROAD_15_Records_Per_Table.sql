/*
    ONE FI DI ROAD - SIMULATED DEVELOPMENT DATA
    SQL Server 2022+ | 15 records in EACH of the 10 application tables
    Total: 150 fictional records.

    IMPORTANT:
    - Run this only after ONE_FI_DI_ROAD_Create_Portable.sql has created the schema.
    - Intended for a fresh, empty development/test database.
    - All names, contact details, registrations, VINs and transactions are fictional.
    - Demo user accounts are DISABLED and contain invalid placeholder hashes.
      They cannot be used to sign in. Create real accounts through the application.
    - This script does not insert into identity or computed columns.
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

    -- 1. VEHICLES (15)
    INSERT dbo.Vehicles
        (VINNUMBER, RegistrationNumber, Make, Model, [Year], InsurancePolicyNumber,
         FuelType, InsuranceExpiryDate, OpeningOdometerKm, VehicleCategory, Status)
    VALUES
        ('DEMO-VIN-100001', 'DEMO001', 'Toyota', 'Hiace', 2022, 'DEMO-INS-001', 'Diesel', '2027-12-31', 45000, 'Van', 'Active'),
        ('DEMO-VIN-100002', 'DEMO002', 'Toyota', 'Probox', 2021, 'DEMO-INS-002', 'Gasoline', '2027-10-15', 32000, 'Car', 'Active'),
        ('DEMO-VIN-100003', 'DEMO003', 'Nissan', 'NV200', 2020, 'DEMO-INS-003', 'Diesel', '2027-09-20', 58500, 'Van', 'Active'),
        ('DEMO-VIN-100004', 'DEMO004', 'Isuzu', 'NPR', 2019, 'DEMO-INS-004', 'Diesel', '2027-08-12', 92000, 'Truck', 'Active'),
        ('DEMO-VIN-100005', 'DEMO005', 'Honda', 'Fit', 2023, 'DEMO-INS-005', 'Gasoline', '2028-02-18', 18000, 'Car', 'Active'),
        ('DEMO-VIN-100006', 'DEMO006', 'Mitsubishi', 'L200', 2022, 'DEMO-INS-006', 'Diesel', '2027-11-30', 41000, 'Pickup', 'Active'),
        ('DEMO-VIN-100007', 'DEMO007', 'Toyota', 'TownAce', 2020, 'DEMO-INS-007', 'Diesel', '2027-07-14', 67000, 'Van', 'Active'),
        ('DEMO-VIN-100008', 'DEMO008', 'Suzuki', 'Swift', 2021, 'DEMO-INS-008', 'Gasoline', '2027-06-25', 29000, 'Car', 'Active'),
        ('DEMO-VIN-100009', 'DEMO009', 'Nissan', 'Frontier', 2018, 'DEMO-INS-009', 'Diesel', '2027-05-19', 105000, 'Pickup', 'Active'),
        ('DEMO-VIN-100010', 'DEMO010', 'Hyundai', 'H100', 2022, 'DEMO-INS-010', 'Diesel', '2027-12-05', 38000, 'Truck', 'Active'),
        ('DEMO-VIN-100011', 'DEMO011', 'Toyota', 'Axio', 2020, 'DEMO-INS-011', 'Gasoline', '2027-04-22', 54000, 'Car', 'Active'),
        ('DEMO-VIN-100012', 'DEMO012', 'Ford', 'Ranger', 2023, 'DEMO-INS-012', 'Diesel', '2028-03-10', 22000, 'Pickup', 'Active'),
        ('DEMO-VIN-100013', 'DEMO013', 'Nissan', 'Caravan', 2019, 'DEMO-INS-013', 'Diesel', '2027-09-01', 81000, 'Van', 'Active'),
        ('DEMO-VIN-100014', 'DEMO014', 'Kia', 'K2700', 2021, 'DEMO-INS-014', 'Diesel', '2027-10-28', 49000, 'Truck', 'Active'),
        ('DEMO-VIN-100015', 'DEMO015', 'Toyota', 'Yaris', 2022, 'DEMO-INS-015', 'Gasoline', '2027-12-19', 26000, 'Car', 'Active');

    -- 2. DRIVERS (15)
    INSERT dbo.Drivers
        (FirstName, LastName, Email, DateOfBirth, DateHired, EmergencyContact,
         EmergencyPhone, PhoneNumber, LicenceClass, LicenceNumber, LicenceExpiryDate, Status)
    VALUES
        ('Andre', 'Brown', 'driver01@onefidi-demo.test', '1983-02-02', '2019-02-02', 'Emergency Contact 1', '876-555-3001', '876-555-4001', 'General', 'DEMO-LIC-001', '2028-01-20', 'Active'),
        ('Keisha', 'Campbell', 'driver02@onefidi-demo.test', '1984-03-03', '2020-03-03', 'Emergency Contact 2', '876-555-3002', '876-555-4002', 'General', 'DEMO-LIC-002', '2028-02-08', 'Active'),
        ('Dwayne', 'Williams', 'driver03@onefidi-demo.test', '1985-04-04', '2021-04-04', 'Emergency Contact 3', '876-555-3003', '876-555-4003', 'Heavy', 'DEMO-LIC-003', '2028-02-27', 'Active'),
        ('Simone', 'Johnson', 'driver04@onefidi-demo.test', '1986-05-05', '2022-05-05', 'Emergency Contact 4', '876-555-3004', '876-555-4004', 'General', 'DEMO-LIC-004', '2028-03-17', 'Active'),
        ('Marcus', 'Thompson', 'driver05@onefidi-demo.test', '1987-06-06', '2023-06-06', 'Emergency Contact 5', '876-555-3005', '876-555-4005', 'General', 'DEMO-LIC-005', '2028-04-05', 'Active'),
        ('Tanya', 'Reid', 'driver06@onefidi-demo.test', '1988-07-07', '2024-07-07', 'Emergency Contact 6', '876-555-3006', '876-555-4006', 'Heavy', 'DEMO-LIC-006', '2028-04-24', 'Active'),
        ('Jamal', 'Clarke', 'driver07@onefidi-demo.test', '1989-08-08', '2018-08-08', 'Emergency Contact 7', '876-555-3007', '876-555-4007', 'General', 'DEMO-LIC-007', '2028-05-13', 'Active'),
        ('Alicia', 'Morgan', 'driver08@onefidi-demo.test', '1990-09-09', '2019-09-09', 'Emergency Contact 8', '876-555-3008', '876-555-4008', 'General', 'DEMO-LIC-008', '2028-06-01', 'Active'),
        ('Andre', 'Miller', 'driver09@onefidi-demo.test', '1991-10-10', '2020-10-10', 'Emergency Contact 9', '876-555-3009', '876-555-4009', 'Heavy', 'DEMO-LIC-009', '2028-06-20', 'Active'),
        ('Rochelle', 'Grant', 'driver10@onefidi-demo.test', '1992-11-11', '2021-11-11', 'Emergency Contact 10', '876-555-3010', '876-555-4010', 'General', 'DEMO-LIC-010', '2028-07-09', 'Active'),
        ('Kemar', 'Davis', 'driver11@onefidi-demo.test', '1993-12-12', '2022-12-12', 'Emergency Contact 11', '876-555-3011', '876-555-4011', 'General', 'DEMO-LIC-011', '2028-07-28', 'Active'),
        ('Shanice', 'Bennett', 'driver12@onefidi-demo.test', '1982-01-13', '2023-01-13', 'Emergency Contact 12', '876-555-3012', '876-555-4012', 'Heavy', 'DEMO-LIC-012', '2028-08-16', 'Active'),
        ('Omar', 'Thomas', 'driver13@onefidi-demo.test', '1983-02-14', '2024-02-14', 'Emergency Contact 13', '876-555-3013', '876-555-4013', 'General', 'DEMO-LIC-013', '2028-09-04', 'Active'),
        ('Latoya', 'Robinson', 'driver14@onefidi-demo.test', '1984-03-15', '2018-03-15', 'Emergency Contact 14', '876-555-3014', '876-555-4014', 'General', 'DEMO-LIC-014', '2028-09-23', 'Active'),
        ('Nicholas', 'Lewis', 'driver15@onefidi-demo.test', '1985-04-16', '2019-04-16', 'Emergency Contact 15', '876-555-3015', '876-555-4015', 'Heavy', 'DEMO-LIC-015', '2028-10-12', 'Active');

    -- 3. USERS (15) - disabled placeholders; no usable passwords
    INSERT dbo.Users
        (UserName, Email, PasswordHash, FirstName, LastName, Role, IsActive, CreatedAt)
    VALUES
        ('demo_user01', 'user01@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Andre', 'Brown', 'Administrator', 0, '2026-11-01T09:00:00'),
        ('demo_user02', 'user02@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Keisha', 'Campbell', 'Manager', 0, '2026-11-01T09:00:00'),
        ('demo_user03', 'user03@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Dwayne', 'Williams', 'Staff', 0, '2026-11-01T09:00:00'),
        ('demo_user04', 'user04@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Simone', 'Johnson', 'Administrator', 0, '2026-11-01T09:00:00'),
        ('demo_user05', 'user05@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Marcus', 'Thompson', 'Manager', 0, '2026-11-01T09:00:00'),
        ('demo_user06', 'user06@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Tanya', 'Reid', 'Staff', 0, '2026-11-01T09:00:00'),
        ('demo_user07', 'user07@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Jamal', 'Clarke', 'Administrator', 0, '2026-11-01T09:00:00'),
        ('demo_user08', 'user08@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Alicia', 'Morgan', 'Manager', 0, '2026-11-01T09:00:00'),
        ('demo_user09', 'user09@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Andre', 'Miller', 'Staff', 0, '2026-11-01T09:00:00'),
        ('demo_user10', 'user10@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Rochelle', 'Grant', 'Administrator', 0, '2026-11-01T09:00:00'),
        ('demo_user11', 'user11@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Kemar', 'Davis', 'Manager', 0, '2026-11-01T09:00:00'),
        ('demo_user12', 'user12@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Shanice', 'Bennett', 'Staff', 0, '2026-11-01T09:00:00'),
        ('demo_user13', 'user13@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Omar', 'Thomas', 'Administrator', 0, '2026-11-01T09:00:00'),
        ('demo_user14', 'user14@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Latoya', 'Robinson', 'Manager', 0, '2026-11-01T09:00:00'),
        ('demo_user15', 'user15@onefidi-demo.test', 'INVALID_TEST_HASH_DO_NOT_AUTHENTICATE', 'Nicholas', 'Lewis', 'Staff', 0, '2026-11-01T09:00:00');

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
    FROM dbo.Users WHERE UserName LIKE 'demo_user[0-9][0-9]';

    -- 4. ASSIGNMENTS (15); one active driver per vehicle, satisfying filtered unique indexes.
    INSERT dbo.Assignments (VehicleID, DriverID, AssignedBy, StartDate, EndDate)
    SELECT v.VehicleID, d.DriverID, u.UserID, DATEADD(DAY, n-1, CONVERT(date,'2026-11-01')), NULL
    FROM @VehicleMap v
    JOIN @DriverMap d ON d.N = v.N
    JOIN @UserMap u ON u.N = 1
    CROSS JOIN (SELECT N FROM @VehicleMap) x
    WHERE v.N = x.N;

    -- 5. TRIPS (15); generated DistanceKm is calculated by SQL Server.
    INSERT dbo.Trips
        (VehicleID, DriverID, TripDate, Destination, Purpose, StartOdometerKm, EndOdometerKm)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(DAY, n-1, CONVERT(date,'2026-11-10')),
           dest.Destination, purp.Purpose,
           CAST(baseKm.Km AS decimal(12,2)),
           CAST(baseKm.Km + 18 + (n * 3) AS decimal(12,2))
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

    -- 6. FUEL (15); computed CostPerLitreJMD is intentionally omitted.
    INSERT dbo.Fuel
        (VehicleID, DriverID, FuelDate, FuelStation, Litres, TotalCostJMD,
         OdometerKm, FullTank, ReceiptNumber, PaymentMethod, EnteredBy)
    SELECT v.VehicleID, d.DriverID,
           DATEADD(HOUR, 8 + v.N, DATEADD(DAY, v.N-1, CONVERT(datetime2,'2026-11-12T00:00:00'))),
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

    -- 7. MAINTENANCE (15)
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

    -- 8. SERVICE SCHEDULES (15); at least one due field is supplied for every row.
    INSERT dbo.ServiceSchedules (VehicleID, ServiceType, NextServiceDate, NextServiceOdometerKm)
    SELECT v.VehicleID,
           CASE v.N % 4 WHEN 0 THEN 'Oil Change' WHEN 1 THEN 'Tyre Rotation'
                WHEN 2 THEN 'Brake Inspection' ELSE 'General Service' END,
           DATEADD(DAY, 60 + v.N * 7, CONVERT(date,'2026-12-01')),
           CAST(baseKm.Km + 5000 AS decimal(12,2))
    FROM @VehicleMap v
    CROSS APPLY (SELECT CAST((CASE v.N
        WHEN 1 THEN 45000 WHEN 2 THEN 32000 WHEN 3 THEN 58500 WHEN 4 THEN 92000
        WHEN 5 THEN 18000 WHEN 6 THEN 41000 WHEN 7 THEN 67000 WHEN 8 THEN 29000
        WHEN 9 THEN 105000 WHEN 10 THEN 38000 WHEN 11 THEN 54000 WHEN 12 THEN 22000
        WHEN 13 THEN 81000 WHEN 14 THEN 49000 ELSE 26000 END) AS decimal(12,2)) AS Km) baseKm;

    -- 9. INCIDENTS (15); fictional events and valid statuses.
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

    -- 10. LOGIN HISTORY (15); unsuccessful demo events; no working accounts.
    INSERT dbo.LoginHistory (UserID, LoginDateTime, GainedAccess)
    SELECT u.UserID,
           DATEADD(MINUTE, u.N * 7, DATEADD(DAY, u.N-1, CONVERT(datetime2,'2026-11-20T08:00:00'))),
           0
    FROM @UserMap u;

    -- Verify each table has exactly 15 newly inserted records.
    IF (SELECT COUNT(*) FROM dbo.Vehicles) <> 15
       OR (SELECT COUNT(*) FROM dbo.Drivers) <> 15
       OR (SELECT COUNT(*) FROM dbo.Users) <> 15
       OR (SELECT COUNT(*) FROM dbo.Assignments) <> 15
       OR (SELECT COUNT(*) FROM dbo.Trips) <> 15
       OR (SELECT COUNT(*) FROM dbo.Fuel) <> 15
       OR (SELECT COUNT(*) FROM dbo.Maintenance) <> 15
       OR (SELECT COUNT(*) FROM dbo.ServiceSchedules) <> 15
       OR (SELECT COUNT(*) FROM dbo.Incidents) <> 15
       OR (SELECT COUNT(*) FROM dbo.LoginHistory) <> 15
    BEGIN
        THROW 50002, 'Seed verification failed. Transaction will be rolled back.', 1;
    END;

    COMMIT TRANSACTION;
    PRINT 'Success: 15 fictional records inserted into each of the 10 tables (150 total).';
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
