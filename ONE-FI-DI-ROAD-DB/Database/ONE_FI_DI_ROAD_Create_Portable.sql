-- ONE FI DI ROAD: portable schema-only installation script
-- Target: SQL Server 2022 or later. Run on a NEW instance/database.
-- Does not include test data, server logins, or application accounts.
USE [master];
GO
CREATE DATABASE [ONE_FI_DI_ROAD_DB];
GO
USE [ONE_FI_DI_ROAD_DB]
GO
/****** Object:  Table [dbo].[Assignments]    Script Date: 11/11/2026 8:57:00 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Assignments](
	[AssignmentID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[AssignedBy] [int] NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[AssignmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Drivers]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Drivers](
	[DriverID] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [varchar](50) NOT NULL,
	[LastName] [varchar](50) NOT NULL,
	[Email] [varchar](100) NULL,
	[DateOfBirth] [date] NOT NULL,
	[DateHired] [date] NOT NULL,
	[EmergencyContact] [varchar](100) NULL,
	[EmergencyPhone] [varchar](20) NULL,
	[PhoneNumber] [varchar](20) NOT NULL,
	[LicenceClass] [varchar](20) NOT NULL,
	[LicenceNumber] [varchar](50) NOT NULL,
	[LicenceExpiryDate] [date] NOT NULL,
	[Status] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DriverID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Drivers_LicenceNumber] UNIQUE NONCLUSTERED 
(
	[LicenceNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Fuel]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Fuel](
	[FuelRecordID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[FuelDate] [datetime2](7) NOT NULL,
	[FuelStation] [varchar](100) NOT NULL,
	[Litres] [decimal](10, 2) NOT NULL,
	[TotalCostJMD] [decimal](12, 2) NOT NULL,
	[OdometerKm] [decimal](12, 2) NOT NULL,
	[FullTank] [bit] NOT NULL,
	[ReceiptNumber] [varchar](50) NULL,
	[PaymentMethod] [varchar](30) NOT NULL,
	[CostPerLitreJMD]  AS (CONVERT([decimal](10,2),[TotalCostJMD]/nullif([Litres],(0)))) PERSISTED,
	[EnteredBy] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[FuelRecordID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Incidents]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Incidents](
	[IncidentID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[IncidentDate] [datetime2](7) NOT NULL,
	[Location] [varchar](200) NOT NULL,
	[Description] [varchar](1000) NOT NULL,
	[DamageCost] [decimal](12, 2) NULL,
	[PoliceReportNumber] [varchar](50) NULL,
	[Status] [varchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IncidentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LoginHistory]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LoginHistory](
	[LoginHistoryID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[LoginDateTime] [datetime2](7) NOT NULL,
	[GainedAccess] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LoginHistoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Maintenance]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Maintenance](
	[MaintenanceID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleID] [int] NOT NULL,
	[ServiceDate] [date] NOT NULL,
	[ServiceType] [varchar](50) NOT NULL,
	[Description] [varchar](500) NULL,
	[OdometerKm] [decimal](12, 2) NOT NULL,
	[CostJMD] [decimal](12, 2) NOT NULL,
	[ServiceProvider] [varchar](150) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaintenanceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ServiceSchedules]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ServiceSchedules](
	[ScheduleID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleID] [int] NOT NULL,
	[ServiceType] [varchar](100) NOT NULL,
	[NextServiceDate] [date] NULL,
	[NextServiceOdometerKm] [decimal](12, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[ScheduleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Trips]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Trips](
	[TripID] [int] IDENTITY(1,1) NOT NULL,
	[VehicleID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[TripDate] [date] NOT NULL,
	[Destination] [varchar](150) NOT NULL,
	[Purpose] [varchar](255) NOT NULL,
	[StartOdometerKm] [decimal](12, 2) NOT NULL,
	[EndOdometerKm] [decimal](12, 2) NOT NULL,
	[DistanceKm]  AS ([EndOdometerKm]-[StartOdometerKm]) PERSISTED,
PRIMARY KEY CLUSTERED 
(
	[TripID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [varchar](50) NOT NULL,
	[Email] [varchar](100) NOT NULL,
	[PasswordHash] [varchar](255) NOT NULL,
	[FirstName] [varchar](50) NOT NULL,
	[LastName] [varchar](50) NOT NULL,
	[Role] [varchar](30) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[LastLoginAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Users_UserName] UNIQUE NONCLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Vehicles]    Script Date: 11/11/2026 8:57:01 am ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Vehicles](
	[VehicleID] [int] IDENTITY(1,1) NOT NULL,
	[VINNUMBER] [varchar](50) NOT NULL,
	[RegistrationNumber] [varchar](20) NOT NULL,
	[Make] [varchar](50) NOT NULL,
	[Model] [varchar](50) NOT NULL,
	[Year] [int] NOT NULL,
	[InsurancePolicyNumber] [varchar](50) NULL,
	[FuelType] [varchar](30) NOT NULL,
	[InsuranceExpiryDate] [date] NULL,
	[OpeningOdometerKm] [decimal](12, 2) NOT NULL,
	[VehicleCategory] [varchar](50) NOT NULL,
	[Status] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[VehicleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Vehicles_Registration] UNIQUE NONCLUSTERED 
(
	[RegistrationNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Vehicles_VIN] UNIQUE NONCLUSTERED 
(
	[VINNUMBER] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [UX_Assignments_ActiveDriver]    Script Date: 11/11/2026 8:57:01 am ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Assignments_ActiveDriver] ON [dbo].[Assignments]
(
	[DriverID] ASC
)
WHERE ([EndDate] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_Assignments_ActiveVehicle]    Script Date: 11/11/2026 8:57:01 am ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Assignments_ActiveVehicle] ON [dbo].[Assignments]
(
	[VehicleID] ASC
)
WHERE ([EndDate] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UX_Drivers_Email]    Script Date: 11/11/2026 8:57:01 am ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Drivers_Email] ON [dbo].[Drivers]
(
	[Email] ASC
)
WHERE ([Email] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UX_Users_Email]    Script Date: 11/11/2026 8:57:01 am ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Users_Email] ON [dbo].[Users]
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Drivers] ADD  CONSTRAINT [DF_Drivers_Status]  DEFAULT ('Active') FOR [Status]
GO
ALTER TABLE [dbo].[Fuel] ADD  CONSTRAINT [DF_Fuel_FuelDate]  DEFAULT (sysdatetime()) FOR [FuelDate]
GO
ALTER TABLE [dbo].[Fuel] ADD  CONSTRAINT [DF_Fuel_FullTank]  DEFAULT ((0)) FOR [FullTank]
GO
ALTER TABLE [dbo].[Incidents] ADD  CONSTRAINT [DF_Incidents_Status]  DEFAULT ('Reported') FOR [Status]
GO
ALTER TABLE [dbo].[LoginHistory] ADD  CONSTRAINT [DF_LoginHistory_LoginDateTime]  DEFAULT (sysdatetime()) FOR [LoginDateTime]
GO
ALTER TABLE [dbo].[Maintenance] ADD  CONSTRAINT [DF_Maintenance_ServiceDate]  DEFAULT (CONVERT([date],getdate())) FOR [ServiceDate]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_Role]  DEFAULT ('Staff') FOR [Role]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_CreatedAt]  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Vehicles] ADD  CONSTRAINT [DF_Vehicles_OpeningOdometer]  DEFAULT ((0)) FOR [OpeningOdometerKm]
GO
ALTER TABLE [dbo].[Vehicles] ADD  CONSTRAINT [DF_Vehicles_Status]  DEFAULT ('Active') FOR [Status]
GO
ALTER TABLE [dbo].[Assignments]  WITH CHECK ADD  CONSTRAINT [FK_Assignments_Drivers] FOREIGN KEY([DriverID])
REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[Assignments] CHECK CONSTRAINT [FK_Assignments_Drivers]
GO
ALTER TABLE [dbo].[Assignments]  WITH CHECK ADD  CONSTRAINT [FK_Assignments_Users] FOREIGN KEY([AssignedBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Assignments] CHECK CONSTRAINT [FK_Assignments_Users]
GO
ALTER TABLE [dbo].[Assignments]  WITH CHECK ADD  CONSTRAINT [FK_Assignments_Vehicles] FOREIGN KEY([VehicleID])
REFERENCES [dbo].[Vehicles] ([VehicleID])
GO
ALTER TABLE [dbo].[Assignments] CHECK CONSTRAINT [FK_Assignments_Vehicles]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [FK_Fuel_Drivers] FOREIGN KEY([DriverID])
REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [FK_Fuel_Drivers]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [FK_Fuel_Users] FOREIGN KEY([EnteredBy])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [FK_Fuel_Users]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [FK_Fuel_Vehicles] FOREIGN KEY([VehicleID])
REFERENCES [dbo].[Vehicles] ([VehicleID])
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [FK_Fuel_Vehicles]
GO
ALTER TABLE [dbo].[Incidents]  WITH CHECK ADD  CONSTRAINT [FK_Incidents_Drivers] FOREIGN KEY([DriverID])
REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[Incidents] CHECK CONSTRAINT [FK_Incidents_Drivers]
GO
ALTER TABLE [dbo].[Incidents]  WITH CHECK ADD  CONSTRAINT [FK_Incidents_Vehicles] FOREIGN KEY([VehicleID])
REFERENCES [dbo].[Vehicles] ([VehicleID])
GO
ALTER TABLE [dbo].[Incidents] CHECK CONSTRAINT [FK_Incidents_Vehicles]
GO
ALTER TABLE [dbo].[LoginHistory]  WITH CHECK ADD  CONSTRAINT [FK_LoginHistory_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[LoginHistory] CHECK CONSTRAINT [FK_LoginHistory_Users]
GO
ALTER TABLE [dbo].[Maintenance]  WITH CHECK ADD  CONSTRAINT [FK_Maintenance_Vehicles] FOREIGN KEY([VehicleID])
REFERENCES [dbo].[Vehicles] ([VehicleID])
GO
ALTER TABLE [dbo].[Maintenance] CHECK CONSTRAINT [FK_Maintenance_Vehicles]
GO
ALTER TABLE [dbo].[ServiceSchedules]  WITH CHECK ADD  CONSTRAINT [FK_ServiceSchedules_Vehicles] FOREIGN KEY([VehicleID])
REFERENCES [dbo].[Vehicles] ([VehicleID])
GO
ALTER TABLE [dbo].[ServiceSchedules] CHECK CONSTRAINT [FK_ServiceSchedules_Vehicles]
GO
ALTER TABLE [dbo].[Trips]  WITH CHECK ADD  CONSTRAINT [FK_Trips_Drivers] FOREIGN KEY([DriverID])
REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[Trips] CHECK CONSTRAINT [FK_Trips_Drivers]
GO
ALTER TABLE [dbo].[Trips]  WITH CHECK ADD  CONSTRAINT [FK_Trips_Vehicles] FOREIGN KEY([VehicleID])
REFERENCES [dbo].[Vehicles] ([VehicleID])
GO
ALTER TABLE [dbo].[Trips] CHECK CONSTRAINT [FK_Trips_Vehicles]
GO
ALTER TABLE [dbo].[Assignments]  WITH CHECK ADD  CONSTRAINT [CK_Assignments_Dates] CHECK  (([EndDate] IS NULL OR [EndDate]>=[StartDate]))
GO
ALTER TABLE [dbo].[Assignments] CHECK CONSTRAINT [CK_Assignments_Dates]
GO
ALTER TABLE [dbo].[Drivers]  WITH CHECK ADD  CONSTRAINT [CK_Drivers_HireDate] CHECK  (([DateHired]>=[DateOfBirth]))
GO
ALTER TABLE [dbo].[Drivers] CHECK CONSTRAINT [CK_Drivers_HireDate]
GO
ALTER TABLE [dbo].[Drivers]  WITH CHECK ADD  CONSTRAINT [CK_Drivers_Status] CHECK  (([Status]='Suspended' OR [Status]='Inactive' OR [Status]='Active'))
GO
ALTER TABLE [dbo].[Drivers] CHECK CONSTRAINT [CK_Drivers_Status]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [CK_Fuel_Litres] CHECK  (([Litres]>(0)))
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [CK_Fuel_Litres]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [CK_Fuel_Odometer] CHECK  (([OdometerKm]>=(0)))
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [CK_Fuel_Odometer]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [CK_Fuel_PaymentMethod] CHECK  (([PaymentMethod]='Other' OR [PaymentMethod]='Company Account' OR [PaymentMethod]='Credit Card' OR [PaymentMethod]='Debit Card' OR [PaymentMethod]='Cash'))
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [CK_Fuel_PaymentMethod]
GO
ALTER TABLE [dbo].[Fuel]  WITH CHECK ADD  CONSTRAINT [CK_Fuel_TotalCost] CHECK  (([TotalCostJMD]>(0)))
GO
ALTER TABLE [dbo].[Fuel] CHECK CONSTRAINT [CK_Fuel_TotalCost]
GO
ALTER TABLE [dbo].[Incidents]  WITH CHECK ADD  CONSTRAINT [CK_Incidents_DamageCost] CHECK  (([DamageCost] IS NULL OR [DamageCost]>=(0)))
GO
ALTER TABLE [dbo].[Incidents] CHECK CONSTRAINT [CK_Incidents_DamageCost]
GO
ALTER TABLE [dbo].[Incidents]  WITH CHECK ADD  CONSTRAINT [CK_Incidents_Status] CHECK  (([Status]='Closed' OR [Status]='Resolved' OR [Status]='Under Investigation' OR [Status]='Reported'))
GO
ALTER TABLE [dbo].[Incidents] CHECK CONSTRAINT [CK_Incidents_Status]
GO
ALTER TABLE [dbo].[Maintenance]  WITH CHECK ADD  CONSTRAINT [CK_Maintenance_Cost] CHECK  (([CostJMD]>=(0)))
GO
ALTER TABLE [dbo].[Maintenance] CHECK CONSTRAINT [CK_Maintenance_Cost]
GO
ALTER TABLE [dbo].[Maintenance]  WITH CHECK ADD  CONSTRAINT [CK_Maintenance_Odometer] CHECK  (([OdometerKm]>=(0)))
GO
ALTER TABLE [dbo].[Maintenance] CHECK CONSTRAINT [CK_Maintenance_Odometer]
GO
ALTER TABLE [dbo].[ServiceSchedules]  WITH CHECK ADD  CONSTRAINT [CK_ServiceSchedules_Due] CHECK  (([NextServiceDate] IS NOT NULL OR [NextServiceOdometerKm] IS NOT NULL))
GO
ALTER TABLE [dbo].[ServiceSchedules] CHECK CONSTRAINT [CK_ServiceSchedules_Due]
GO
ALTER TABLE [dbo].[ServiceSchedules]  WITH CHECK ADD  CONSTRAINT [CK_ServiceSchedules_Odometer] CHECK  (([NextServiceOdometerKm] IS NULL OR [NextServiceOdometerKm]>=(0)))
GO
ALTER TABLE [dbo].[ServiceSchedules] CHECK CONSTRAINT [CK_ServiceSchedules_Odometer]
GO
ALTER TABLE [dbo].[Trips]  WITH CHECK ADD  CONSTRAINT [CK_Trips_Odometer] CHECK  (([StartOdometerKm]>=(0) AND [EndOdometerKm]>=[StartOdometerKm]))
GO
ALTER TABLE [dbo].[Trips] CHECK CONSTRAINT [CK_Trips_Odometer]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [CK_Users_Role] CHECK  (([Role]='Staff' OR [Role]='Manager' OR [Role]='Administrator'))
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [CK_Users_Role]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [CK_Vehicles_Odometer] CHECK  (([OpeningOdometerKm]>=(0)))
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [CK_Vehicles_Odometer]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [CK_Vehicles_Status] CHECK  (([Status]='Retired' OR [Status]='Maintenance' OR [Status]='Inactive' OR [Status]='Active'))
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [CK_Vehicles_Status]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [CK_Vehicles_Year] CHECK  (([Year]>=(1886) AND [Year]<=(2100)))
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [CK_Vehicles_Year]
GO
