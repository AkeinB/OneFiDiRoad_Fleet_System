# Database documentation — ONE FI DI ROAD

Source: exported schema audit and portable SQL creation script, 11 November 2026.

## Overview
- SQL Server 2022 database: `ONE_FI_DI_ROAD_DB` in the installer.
- 10 tables, 10 identity primary keys, 13 foreign keys, 8 non-PK unique indexes/constraints, 18 CHECK constraints (based on prior SSMS verification).
- Currency fields ending `JMD` are Jamaican dollars. Distances and odometers use kilometers.

## Tables and columns

### Assignments
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `AssignmentID` | `int` | No | identity PK |
| `VehicleID` | `int` | No |  |
| `DriverID` | `int` | No |  |
| `AssignedBy` | `int` | Yes |  |
| `StartDate` | `date` | No |  |
| `EndDate` | `date` | Yes |  |

**Foreign keys:** Vehicles.VehicleID, Drivers.DriverID, Users.UserID (AssignedBy, nullable).

### Drivers
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `DriverID` | `int` | No | identity PK |
| `FirstName` | `varchar(50)` | No |  |
| `LastName` | `varchar(50)` | No |  |
| `Email` | `varchar(100)` | Yes |  |
| `DateOfBirth` | `date` | No |  |
| `DateHired` | `date` | No |  |
| `EmergencyContact` | `varchar(100)` | Yes |  |
| `EmergencyPhone` | `varchar(20)` | Yes |  |
| `PhoneNumber` | `varchar(20)` | No |  |
| `LicenceClass` | `varchar(20)` | No |  |
| `LicenceNumber` | `varchar(50)` | No |  |
| `LicenceExpiryDate` | `date` | No |  |
| `Status` | `varchar(20)` | No | default: ('Active') |

### Fuel
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `FuelRecordID` | `int` | No | identity PK |
| `VehicleID` | `int` | No |  |
| `DriverID` | `int` | No |  |
| `FuelDate` | `datetime2` | No | default: (sysdatetime()) |
| `FuelStation` | `varchar(100)` | No |  |
| `Litres` | `decimal(10,2)` | No |  |
| `TotalCostJMD` | `decimal(12,2)` | No |  |
| `OdometerKm` | `decimal(12,2)` | No |  |
| `FullTank` | `bit` | No | default: ((0)) |
| `ReceiptNumber` | `varchar(50)` | Yes |  |
| `PaymentMethod` | `varchar(30)` | No |  |
| `CostPerLitreJMD` | `decimal(10,2)` | Yes | computed |
| `EnteredBy` | `int` | Yes |  |

**Foreign keys:** Vehicles.VehicleID, Drivers.DriverID, Users.UserID (EnteredBy, nullable).

### Incidents
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `IncidentID` | `int` | No | identity PK |
| `VehicleID` | `int` | No |  |
| `DriverID` | `int` | No |  |
| `IncidentDate` | `datetime2` | No |  |
| `Location` | `varchar(200)` | No |  |
| `Description` | `varchar(1000)` | No |  |
| `DamageCost` | `decimal(12,2)` | Yes |  |
| `PoliceReportNumber` | `varchar(50)` | Yes |  |
| `Status` | `varchar(30)` | No | default: ('Reported') |

**Foreign keys:** Vehicles.VehicleID, Drivers.DriverID.

### LoginHistory
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `LoginHistoryID` | `int` | No | identity PK |
| `UserID` | `int` | No |  |
| `LoginDateTime` | `datetime2` | No | default: (sysdatetime()) |
| `GainedAccess` | `bit` | No |  |

**Foreign keys:** Users.UserID.

### Maintenance
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `MaintenanceID` | `int` | No | identity PK |
| `VehicleID` | `int` | No |  |
| `ServiceDate` | `date` | No | default: (CONVERT([date],getdate())) |
| `ServiceType` | `varchar(50)` | No |  |
| `Description` | `varchar(500)` | Yes |  |
| `OdometerKm` | `decimal(12,2)` | No |  |
| `CostJMD` | `decimal(12,2)` | No |  |
| `ServiceProvider` | `varchar(150)` | No |  |

**Foreign keys:** Vehicles.VehicleID.

### ServiceSchedules
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `ScheduleID` | `int` | No | identity PK |
| `VehicleID` | `int` | No |  |
| `ServiceType` | `varchar(100)` | No |  |
| `NextServiceDate` | `date` | Yes |  |
| `NextServiceOdometerKm` | `decimal(12,2)` | Yes |  |

**Foreign keys:** Vehicles.VehicleID.

### Trips
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `TripID` | `int` | No | identity PK |
| `VehicleID` | `int` | No |  |
| `DriverID` | `int` | No |  |
| `TripDate` | `date` | No |  |
| `Destination` | `varchar(150)` | No |  |
| `Purpose` | `varchar(255)` | No |  |
| `StartOdometerKm` | `decimal(12,2)` | No |  |
| `EndOdometerKm` | `decimal(12,2)` | No |  |
| `DistanceKm` | `decimal(13,2)` | Yes | computed |

**Foreign keys:** Vehicles.VehicleID, Drivers.DriverID.

### Users
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `UserID` | `int` | No | identity PK |
| `UserName` | `varchar(50)` | No |  |
| `Email` | `varchar(100)` | No |  |
| `PasswordHash` | `varchar(255)` | No |  |
| `FirstName` | `varchar(50)` | No |  |
| `LastName` | `varchar(50)` | No |  |
| `Role` | `varchar(30)` | No | default: ('Staff') |
| `IsActive` | `bit` | No | default: ((1)) |
| `CreatedAt` | `datetime2` | No | default: (sysdatetime()) |
| `LastLoginAt` | `datetime2` | Yes |  |

### Vehicles
| Column | SQL type | Nullable | Notes |
|---|---|---|---|
| `VehicleID` | `int` | No | identity PK |
| `VINNUMBER` | `varchar(50)` | No |  |
| `RegistrationNumber` | `varchar(20)` | No |  |
| `Make` | `varchar(50)` | No |  |
| `Model` | `varchar(50)` | No |  |
| `Year` | `int` | No |  |
| `InsurancePolicyNumber` | `varchar(50)` | Yes |  |
| `FuelType` | `varchar(30)` | No |  |
| `InsuranceExpiryDate` | `date` | Yes |  |
| `OpeningOdometerKm` | `decimal(12,2)` | No | default: ((0)) |
| `VehicleCategory` | `varchar(50)` | No |  |
| `Status` | `varchar(20)` | No | default: ('Active') |

## Key rules and behaviors
- Unique: Vehicles VIN and registration; Drivers licence and non-null email; Users username and email; filtered Assignments indexes allow at most one row with `EndDate IS NULL` per vehicle and per driver.
- Computed: `Trips.DistanceKm = EndOdometerKm - StartOdometerKm`; `Fuel.CostPerLitreJMD` is derived from total cost / litres. Do not INSERT or UPDATE computed columns.
- CHECK rules include valid statuses/roles, nonnegative odometers and costs, positive fuel litres/cost, valid assignment dates, and a due date and/or due odometer for service schedules.
- `LoginHistory.UserID` is mandatory; attempts with unknown usernames cannot be recorded using the current structure.
- Assignment indexes do **not** prevent overlaps between two date-bounded assignments.
- Trips do **not** enforce assignment validity on trip date, vehicle operational status, or chronological odometer progression.
- `Vehicles.Year` is SQL `int`; `Vehicles.VINNUMBER` capitalization follows the actual exported schema.
- `Users.PasswordHash` is a storage field only; hashing, access controls, login throttling and authorization must be implemented securely by the application.

## Desktop integration guidance
- Use parameterized SQL commands or an ORM; never concatenate input into SQL.
- Retrieve auto-generated primary keys using `OUTPUT INSERTED.<KeyColumn>` or equivalent. Never assume identity IDs start at 1.
- Use `decimal` in C# for JMD amounts and kilometre measurements; `DateTime` for SQL `date` / `datetime2` with deliberate timezone handling.
- Respect nullable columns and FK insertion order: parent Vehicles/Drivers/Users before dependent records.
- Enforce or explicitly document business rules not represented by SQL constraints.
- For an actual desktop deployment, do not use a shared high-privilege SQL account embedded in the application.

## Handoff acceptance checklist
- [ ] Run installer on a **new** SQL Server 2022 instance.
- [ ] Run DatabaseTests.sql and verify expected totals.
- [ ] Run SampleData.sql in a fresh dev database; verify sample joins and computed values.
- [ ] Confirm database name, SQL instance name, authentication method, and connection string with desktop developers.
- [ ] Confirm authentication design and business-rule ownership.
- [ ] Create a separate tested `.bak` backup; keep it out of GitHub.
- [ ] Document changes through reviewed migrations.
