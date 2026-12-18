-- Fictional development data only. Run ONCE on a FRESH, EMPTY test database.
-- Users are disabled and password hashes are INVALID PLACEHOLDERS; not usable for login.
USE [ONE_FI_DI_ROAD_DB];
GO
SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 IF EXISTS (SELECT 1 FROM dbo.Vehicles) OR EXISTS (SELECT 1 FROM dbo.Drivers) OR EXISTS (SELECT 1 FROM dbo.Users)
    THROW 50001, 'SampleData requires an empty development database. No data inserted.', 1;
 INSERT dbo.Vehicles (VINNUMBER,RegistrationNumber,Make,Model,[Year],InsurancePolicyNumber,FuelType,InsuranceExpiryDate,OpeningOdometerKm,VehicleCategory,Status)
 VALUES ('DEMO-VIN-000000001','DEMO001','Toyota','Hiace',2022,'DEMO-INS-01','Diesel','2027-12-31',45000,'Van','Active'),
        ('DEMO-VIN-000000002','DEMO002','Toyota','Probox',2021,'DEMO-INS-02','Gasoline','2027-10-15',32000,'Car','Active');
 INSERT dbo.Drivers (FirstName,LastName,Email,DateOfBirth,DateHired,EmergencyContact,EmergencyPhone,PhoneNumber,LicenceClass,LicenceNumber,LicenceExpiryDate,Status)
 VALUES ('Demo','DriverOne','driver.one@example.com','1990-05-15','2023-01-10','Demo Contact','876-555-0101','876-555-0201','General','DEMO-LIC-001','2028-05-15','Active'),
        ('Demo','DriverTwo','driver.two@example.com','1988-09-22','2022-06-01','Demo Contact','876-555-0102','876-555-0202','General','DEMO-LIC-002','2028-09-22','Active');
 INSERT dbo.Users (UserName,Email,PasswordHash,FirstName,LastName,Role,IsActive,CreatedAt)
 VALUES ('demo_admin','demo.admin@example.com','INVALID_TEST_HASH_DO_NOT_AUTHENTICATE','Demo','Admin','Administrator',0,SYSDATETIME()),
        ('demo_staff','demo.staff@example.com','INVALID_TEST_HASH_DO_NOT_AUTHENTICATE','Demo','Staff','Staff',0,SYSDATETIME());
 DECLARE @v1 int=(SELECT VehicleID FROM dbo.Vehicles WHERE RegistrationNumber='DEMO001');
 DECLARE @v2 int=(SELECT VehicleID FROM dbo.Vehicles WHERE RegistrationNumber='DEMO002');
 DECLARE @d1 int=(SELECT DriverID FROM dbo.Drivers WHERE LicenceNumber='DEMO-LIC-001');
 DECLARE @d2 int=(SELECT DriverID FROM dbo.Drivers WHERE LicenceNumber='DEMO-LIC-002');
 DECLARE @admin int=(SELECT UserID FROM dbo.Users WHERE UserName='demo_admin');
 INSERT dbo.Assignments (VehicleID,DriverID,AssignedBy,StartDate,EndDate)
 VALUES (@v1,@d1,@admin,'2026-11-01',NULL),(@v2,@d2,@admin,'2026-11-01',NULL);
 INSERT dbo.Trips (VehicleID,DriverID,TripDate,Destination,Purpose,StartOdometerKm,EndOdometerKm)
 VALUES (@v1,@d1,'2026-11-05','Kingston','Delivery test',45000,45030);
 INSERT dbo.Fuel (VehicleID,DriverID,FuelDate,FuelStation,Litres,TotalCostJMD,OdometerKm,FullTank,ReceiptNumber,PaymentMethod,EnteredBy)
 VALUES (@v1,@d1,'2026-11-05T15:00:00','Demo Station',40,8000,45030,1,'DEMO-REC-001','Cash',@admin);
 INSERT dbo.Maintenance (VehicleID,ServiceDate,ServiceType,Description,OdometerKm,CostJMD,ServiceProvider)
 VALUES (@v2,'2026-11-04','Oil Change','Fictional routine service',32000,6500,'Demo Garage');
 INSERT dbo.ServiceSchedules (VehicleID,ServiceType,NextServiceDate,NextServiceOdometerKm)
 VALUES (@v1,'Oil Change','2027-02-01',50000);
 INSERT dbo.Incidents (VehicleID,DriverID,IncidentDate,Location,Description,DamageCost,PoliceReportNumber,Status)
 VALUES (@v2,@d2,'2026-11-06T09:30:00','Demo location','Fictional minor incident',0,NULL,'Resolved');
 INSERT dbo.LoginHistory (UserID,LoginDateTime,GainedAccess)
 VALUES (@admin,'2026-11-06T10:00:00',0);
 COMMIT TRANSACTION;
 PRINT 'Fictional development records inserted. No usable login accounts created.';
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
GO
SELECT RegistrationNumber,Make,Model FROM dbo.Vehicles WHERE RegistrationNumber LIKE 'DEMO%';
SELECT TripID,DistanceKm FROM dbo.Trips;
SELECT FuelRecordID,CostPerLitreJMD FROM dbo.Fuel;
GO
