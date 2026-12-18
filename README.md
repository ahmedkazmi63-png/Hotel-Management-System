# Hotel Management Studio

> **Academic project:** Developed as a coursework project to practice C#, Windows Forms, PostgreSQL, and desktop database workflows. It is a learning demonstration, not software intended to run a real hotel's operations.

Hotel Management Studio is a Windows desktop application for managing a small
hotel's room availability, guest check-ins, check-outs, and booking history. It
provides a graphical interface built with Windows Forms and stores its data in
PostgreSQL.

The application is intended as a straightforward hotel front-desk management
project. It is not a web application and does not use SQL Server, local XML
files, or an external payment service as its database or billing system.

## What the application does

- Shows available rooms, active bookings, and completed booking history.
- Checks guests into an available room and records their name, phone number,
  CNIC, room, and check-in date.
- Checks out a currently active booking, calculates the stay duration and bill,
  marks the booking complete, and makes the room available again.
- Saves room and booking changes in PostgreSQL so they remain available after
  the application closes.
- Creates the required database tables on startup and inserts the default
  rooms if they do not already exist.

### Typical workflow

1. Choose an available room and enter the guest details and check-in date.
2. Select **Check-In Guest**. The room becomes unavailable and the booking
   appears in the active bookings list.
3. Select the active booking and a check-out date.
4. Select **Process Check Out and Bill**. The application calculates the
   number of billable days and total, stores the completed booking, and makes
   the room available again.

The bill is calculated as:

```text
billable days * room price per night
```

The number of days is the calendar-date difference between check-in and
check-out. A stay of zero or fewer days is billed as one day. The displayed
currency label is Rs.

## Technology

- **C#** - application language.
- **.NET Framework 4.7.2** - runtime target.
- **Windows Forms** - desktop user interface.
- **PostgreSQL** - persistent relational database.
- **Npgsql 8.0.6** - .NET PostgreSQL driver, restored from NuGet.
- **ADO.NET** - database connections, commands, and data readers.

## Database

The application connects using the `HOTEL_DATABASE_CONNECTION_STRING`
environment variable. On startup it creates these tables if they do not exist:

### `hotel_rooms`

| Column | Purpose |
| --- | --- |
| `room_number` | Room identifier and primary key |
| `room_type` | Room category |
| `price_per_night` | Nightly price |
| `is_available` | Whether the room can be booked |

### `hotel_bookings`

| Column | Purpose |
| --- | --- |
| `booking_id` | Generated booking identifier and primary key |
| `guest_name` | Guest name |
| `phone` | Guest phone number |
| `cnic` | Guest CNIC |
| `room_number` | Booked room; references `hotel_rooms` |
| `check_in_date` | Check-in date |
| `check_out_date` | Check-out date; empty until checkout |
| `total_days` | Billable stay duration; empty until checkout |
| `total_bill` | Calculated bill; empty until checkout |
| `is_active` | Whether the guest is currently checked in |

Five starter rooms are inserted only when their room numbers are not already
present:

| Room | Type | Price per night |
| --- | --- | ---: |
| 101 | Standard | Rs. 5,000 |
| 102 | Standard | Rs. 5,000 |
| 201 | Deluxe | Rs. 8,000 |
| 202 | Deluxe | Rs. 8,000 |
| 301 | Suite | Rs. 12,000 |

Check-in and check-out database changes are performed in transactions. SQL
values are passed as parameters rather than concatenated into query strings.
The PostgreSQL role must be able to connect to the selected database and create
the tables and read and modify their data.

The application does not import historical bookings from `HotelDatabase.xml`.
That file is ignored by Git and is not the PostgreSQL data store.

## Requirements

- A Windows computer
- Visual Studio with the **.NET desktop development** workload, or compatible
  MSBuild tools, plus NuGet package restore access for Npgsql
- .NET Framework 4.7.2 runtime and Developer Pack / targeting pack
- A running PostgreSQL server reachable from the application
- A PostgreSQL database and role allowed to create the application's tables
  and read and update their records
- `HOTEL_DATABASE_CONNECTION_STRING` configured in the environment used to
  launch the application

## Setup and run

1. Install and start PostgreSQL.
2. Create a database, for example:

   ```sql
   CREATE DATABASE hotel_management;
   ```

3. Set `HOTEL_DATABASE_CONNECTION_STRING` in the environment used to launch
   the application. For a local PostgreSQL installation, the value has this
   form:

   ```text
   Host=localhost;Port=5432;Database=hotel_management;Username=postgres;Password=YOUR_PASSWORD
   ```

   For a temporary PowerShell session, set it and start the built executable
   like this:

   ```powershell
   $env:HOTEL_DATABASE_CONNECTION_STRING = "Host=localhost;Port=5432;Database=hotel_management;Username=postgres;Password=YOUR_PASSWORD"
   .\bin\Debug\HotelManagementStudio.exe
   ```

   Replace the placeholder with your PostgreSQL credentials. Do not commit
   real connection strings or passwords to source control. When starting from
   Visual Studio, configure the variable in the environment from which Visual
   Studio is launched.

4. Open `HotelManagementStudio.csproj` in Visual Studio, restore NuGet
   packages, and build the project. The executable is produced at
   `bin\Debug\HotelManagementStudio.exe` for a Debug build.
5. Start the application after the database and connection string are ready.
   The tables and starter rooms are initialized on its first successful
   connection.

## Project files

- `Program.cs` - Windows Forms application entry point.
- `Form1.cs` - room and booking data models, PostgreSQL setup and queries,
  check-in/check-out operations, billing, and data loading.
- `Form1.Designer.cs` - Windows Forms controls and layout.
- `Form1.resx` - form resources.
- `HotelManagementStudio.csproj` - .NET Framework project and NuGet dependency
  declarations.
- `App.config` - .NET Framework runtime configuration.

## Security, data handling, and limitations

- Guest names, phone numbers, and CNIC values are stored in the configured
  PostgreSQL database. For this academic project, use fictional test data
  rather than real guest personal information, and protect database backups.
- Keep `HOTEL_DATABASE_CONNECTION_STRING` and its password out of source files
  and version control. The example connection string in this README is a
  template only; replace it with local credentials.
- Use a dedicated PostgreSQL role with only the permissions the application
  needs, and restrict network access to the database. Avoid using a
  superuser account outside a local demonstration.
- Database values are parameterized and check-in/check-out updates use
  transactions, but these measures do not replace user authentication or
  access control.
- The application has no user sign-in, role management, or access-control
  interface.
- Billing is a basic room-rate calculation; there is no payment processing,
  tax, discount, or additional-service accounting.
- The starter room inventory is defined in the application code. Existing
  room records are not overwritten when the application starts.
- This is **coursework only**: it is a desktop demonstration, not a
  production-ready, multi-property, web, or cloud-hosted hotel platform.

## Troubleshooting

- **Connection-string error:** Set `HOTEL_DATABASE_CONNECTION_STRING` in the
  same environment that launches the program.
- **Connection refused or authentication failure:** Confirm PostgreSQL is
  running, the host and port are reachable, the database exists, and the
  username and password are correct.
- **Permission error during startup:** Grant the PostgreSQL role the required
  database/schema and table permissions so it can create and update the
  application's tables.
- **Missing Npgsql or build errors:** Restore NuGet packages and confirm the
  .NET Framework 4.7.2 targeting pack and Windows desktop build tools are
  installed.
