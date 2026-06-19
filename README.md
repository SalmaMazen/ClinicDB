# Clinic Management System

An ASP.NET Core Razor Pages web app for managing a clinic — Admin, Doctor, Patient, and Staff portals covering appointments, prescriptions, medical records, billing, and schedules.

## Tech Stack

- ASP.NET Core 8.0 (Razor Pages)
- SQL Server
- System.Data.SqlClient

## Setup

### 1. Database

Run the following SQL scripts against your SQL Server instance, in order:

1. `1 Database Tables.sql` — creates the schema
2. `2 Data.sql` — seeds sample data

### 2. Connection String

Open `appsettings.json` and update the `Data Source` to your local SQL Server instance name:

```json
"ConnectionStrings": {
  "ClinicDB": "Data Source=YOUR_SERVER_NAME;Initial Catalog=ClinicDB;Integrated Security=True;"
}
```

You can find your instance name in SQL Server Management Studio (SSMS) under the "Server name" field on the connection dialog.

### 3. Run

Open `databaseProject.sln` in Visual Studio and press **Run** (F5). The app will launch in your browser.

### 4. Login

Use any of the seeded accounts from `2 Data.sql` (see the `INSERT INTO` statements for `ClinicStaff`, `Doctors`, and `Patients` for sample credentials).

## Project Structure

```
Pages/
  Admin/      Admin portal (manage users, schedules, dashboard)
  Doctor/     Doctor portal (appointments, prescriptions, medical records, reports)
  Patients/   Patient portal (appointments, prescriptions, bills, medical records)
  Staff/      Staff portal (appointments, bills, reports, schedules)
  Shared/     Shared layout
Helpers/
  PasswordHasher.cs   Centralized SHA-256 password hashing
```
