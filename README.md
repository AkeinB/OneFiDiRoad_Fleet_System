# One Fi Di Road Fleet Management System

## Project Overview

**One Fi Di Road Fleet Management System** is a Windows desktop application developed to assist with the management and monitoring of fleet operations. The system provides a centralized platform for managing vehicles, drivers, assignments, trips, fuel consumption, maintenance activities, service schedules and incident reports.

The application is developed as an **ASCT Second-Year Final Project** and demonstrates the practical application of software development, database management, user interface design and information system principles.

## Key Features

### 1. Vehicle Management
- Register and maintain vehicle information.
- Manage vehicle registration, make, model, year and other relevant details.
- Monitor vehicle status and insurance information.
- View and manage registered fleet vehicles.

### 2. Driver Management
- Register and maintain driver information.
- Store personal and contact information.
- Manage driving licence details and expiry dates.
- Monitor driver employment and operational status.

### 3. User Management
- Create and manage application user accounts.
- Assign user roles and manage account status.
- Support administrative and management functions.
- Maintain account information and login history.

### 4. Vehicle and Driver Assignments
- Assign vehicles to drivers.
- Monitor active and completed assignments.
- Prevent conflicting active vehicle and driver assignments.
- Record assignment information and assignment history.

### 5. Trip Management
- Record and manage fleet trips.
- Associate trips with vehicles and assigned drivers.
- Record destinations, trip purposes and odometer readings.
- Calculate trip distances using odometer readings.

### 6. Fuel Management
- Record vehicle fuel purchases.
- Monitor fuel quantities, costs and payment methods.
- Track fuel consumption and efficiency.
- Maintain fuel purchase records.

### 7. Maintenance Management
- Record vehicle maintenance activities.
- Track service dates, odometer readings, service providers and costs.
- Maintain vehicle maintenance history.

### 8. Service Schedule Management
- Create and maintain vehicle service schedules.
- Monitor upcoming maintenance requirements.
- Track scheduled service dates and odometer targets.

### 9. Incident Management
- Record vehicle-related incidents.
- Associate incidents with vehicles and drivers.
- Record incident descriptions, locations, dates and damage costs.
- Monitor incident status and closure.

### 10. Reporting and Data Export
- Generate reports for different fleet management categories.
- Filter report information using available search criteria.
- Export report data to Microsoft Excel.

### 11. Email Notifications
- Send automated email notifications for selected application activities.
- Support account creation and password reset notifications.
- Notify drivers about new assignments and trip assignments.

## User Roles

The application incorporates role-based access to separate administrative and operational responsibilities.

- **Administrator:** Provides administrative access to system management functions.
- **Manager:** Supports fleet management activities, including managing operational records and users.
- **Staff:** Uses the designated staff interface with restricted access to management functions.

Available operations depend on the assigned user role and the permissions implemented within the application.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| Windows Forms | Desktop user interface |
| .NET Framework 4.7.2 | Application framework |
| Microsoft SQL Server | Relational database management |
| Entity Framework 6 | Database access and object-relational mapping |
| LINQ | Database querying and data manipulation |
| MailKit / MimeKit | Email functionality |
| ClosedXML | Excel report generation |
| Visual Studio | Application development |
| Git / GitHub | Source control and project collaboration |

## System Requirements

Before installing the application, ensure that the following software is available:

- Windows operating system.
- Microsoft Visual Studio with .NET desktop development support.
- .NET Framework 4.7.2 Developer Pack or compatible targeting support.
- Microsoft SQL Server 2022 Express or a compatible SQL Server instance.
- SQL Server Management Studio (SSMS).
- Git (optional, for cloning the repository).

## Installation and Setup

### Step 1: Clone the Repository

Open a terminal or Git Bash and execute:

```bash
git clone YOUR_REPOSITORY_URL
```

Navigate into the downloaded project directory:

```bash
cd YOUR_REPOSITORY_FOLDER
```

Alternatively, download the repository as a ZIP file and extract it.

### Step 2: Set Up the Database

1. Open SQL Server Management Studio.
2. Connect to your local SQL Server instance.
3. Navigate to the `ONE-FI-DI-ROAD-DataBase/Database` directory.
4. Open `ONE_FI_DI_ROAD_Create_Portable.sql`.
5. Execute the script to create the database and its database objects.
6. Open and execute `DatabaseTests.sql` to inspect the database structure and constraints.
7. If sample data is required, execute the population script on the newly created development database.

**Important:** The database creation script is intended for a fresh database. Do not execute it against an existing database without first checking the potential impact.

### Step 3: Configure the Database Connection

Open the C# project in Visual Studio.

Locate:

```text
OneFiDiRoad_Fleet_System/App.config
```

Update the database connection string to match your SQL Server instance.

The existing development configuration uses:

```text
Server: localhost\sqlexpress
Database: ONE_FI_DI_ROAD_DB
Authentication: Windows Authentication
```

If your SQL Server instance uses a different name, update the relevant connection strings accordingly.

### Step 4: Configure Email Settings

The application includes an email notification service that reads its SMTP settings from `appsettings.json`.

The required configuration properties are:

- SMTP host
- SMTP port
- Sender email address
- Email application password

Use your own valid email configuration. Do not upload email passwords, application passwords or other private credentials to GitHub.

Keep the configuration file local and ensure it is excluded from source control.

### Step 5: Open and Build the Application

1. Open `OneFiDiRoad_Fleet_System.sln` in Visual Studio.
2. Allow NuGet dependencies to restore.
3. Verify the database connection settings.
4. Build the solution.
5. Run the application.

The application starts at the login screen.

## Project Structure

```text
One Fi Di Road Fleet Management System/
│
├── OneFiDiRoad_Fleet_System/
│   ├── Login.cs
│   ├── MainWindow.cs
│   ├── HomeScreen1.cs
│   ├── HomeScreenStaff.cs
│   │
│   ├── UC_Vehicles.cs
│   ├── UC_Drivers.cs
│   ├── UC_Assignments.cs
│   ├── UC_Trips.cs
│   ├── UC_FuelManagement.cs
│   ├── UC_Maintenance.cs
│   ├── UC_ServiceShedule.cs
│   ├── UC_IncidentManagement.cs
│   ├── UC_ManageUsers.cs
│   ├── UC_AccountInformation.cs
│   ├── UC_Reports.cs
│   │
│   ├── EmailSender.cs
│   ├── Theme.cs
│   ├── Utils.cs
│   │
│   ├── App.config
│   ├── appsettings.json
│   └── OneFiDiRoad_Fleet_System.csproj
│
├── ONE-FI-DI-ROAD-DataBase/
│   ├── Database/
│   │   ├── ONE_FI_DI_ROAD_Create_Portable.sql
│   │   ├── ONE_FI_DI_ROAD_Populate DB_Records_.sql
│   │   ├── DatabaseTests.sql
│   │   └── clean_One_Fi_Di_Road_DB_Records.sql
│   │
│   ├── Documentation/
│   │   ├── Database_Documentation.md
│   │   └── Data_Dictionary.csv
│   │
│   ├── ONE_FI_DI_ROAD_ERD.png
│   └── README.md
│
└── README.md
```

## Database Information

The application uses a relational SQL Server database named:

`ONE_FI_DI_ROAD_DB`

The database contains tables supporting the main operational areas of the system, including:

- Users
- Vehicles
- Drivers
- Assignments
- Trips
- Fuel
- Maintenance
- ServiceSchedules
- Incidents
- LoginHistory

Primary keys, foreign keys, unique constraints and other database rules are used to maintain data relationships and integrity.

Additional database information can be found in the database documentation and data dictionary included in the repository.

## Security and Data Protection

The application and database should be configured responsibly.

- Do not publish actual user credentials or email application passwords.
- Do not commit private database connection information.
- Use appropriate account permissions.
- Protect database backups and sensitive operational records.
- Use fictional sample data when demonstrating the application publicly.
- Ensure that configuration files containing sensitive information are excluded from Git tracking.

## Project Documentation

Additional project documentation is maintained alongside the source code and database scripts.

This includes:

- Database documentation.
- Database Entity Relationship Diagram (ERD).
- Database data dictionary.
- User documentation.
- Technical documentation.

These documents provide further information about the system's structure, functionality and operating procedures.

## Academic Project Information

**Project Name:** One Fi Di Road Fleet Management System

**Project Type:** Desktop-Based Fleet Management Application

**Programme Level:** ASCT Second Year

**Development Environment:** Microsoft Visual Studio

**Primary Language:** C#

**Database Platform:** Microsoft SQL Server

This project was developed for academic purposes to demonstrate the design and implementation of a fleet management information system.

## Disclaimer

This software was developed as an academic project. It is intended for demonstration and educational purposes and should be properly reviewed, tested and secured before being deployed in a live business environment.

---
