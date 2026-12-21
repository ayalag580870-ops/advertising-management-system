# Advertising Management System

A full-stack web application for managing print newspaper advertisements: handling ad charges, collecting payments and managing customers. It was developed as an academic project.

The system consists of an Angular client, an ASP.NET Core Web API and a Microsoft SQL Server database.

## Main Features

- **Charges** – view ads ordered by publication date, create a charge for an ad (optionally with an edited price), mark an ad as awaiting payment, cancel a transaction, and view the ad's content.
- **Collection** – view customers with outstanding balances, expand per-customer charge details, and record a payment (credit card, check, cash or customer credit). The backend allocates the payment across the customer's open charges.
- **Customers** – customer list with Details, Charges and Payments tabs, and a dialog for adding a new customer with multiple contact methods. City and street names are looked up from the public data.gov.il API.
- **Customer credit import** – load customer credit amounts from an Excel file and send them to the database as a table-valued parameter.

## Technologies

| Layer | Technology |
|---|---|
| Frontend | Angular 15, TypeScript 4.9, Angular Material 15, Bootstrap 5, SheetJS (xlsx) |
| Backend | C#, ASP.NET Core Web API (.NET 6), Swagger (Swashbuckle) |
| Data access | Entity Framework Core 6 (database-first), ADO.NET (`Microsoft.Data.SqlClient`) |
| Database | Microsoft SQL Server – tables, views, stored procedures, user-defined table types |

## Architecture

- **Frontend** – an Angular single-page application organized into components and services. The services call the REST API over HTTP.
- **REST API** – a single controller (`MyController`) exposes the endpoints under `/api/My`.
- **Business logic layer** – `BL.cs` delegates to the data access layer and contains the payment allocation logic.
- **Data access layer** – `DAL.cs` reads data through EF Core (mostly from SQL views) and calls stored procedures through EF Core and ADO.NET.
- **Entity Framework** – `ad_MAN2Context` and the entity classes in `Models/` were scaffolded from the existing database.
- **SQL Server** – most write operations are implemented as stored procedures, and read operations are served by SQL views.

## Project Structure

```
├── ad-managment/                 # Angular frontend
│   ├── src/app/                  # Components and services
│   ├── angular.json
│   └── package.json
├── פרויקט סופי/                  # ASP.NET Core Web API ("Final Project")
│   ├── פרויקט סופי.sln
│   └── פרויקט סופי/
│       ├── Controllers/
│       ├── Models/               # EF Core DbContext and entities
│       ├── BL.cs
│       ├── DAL.cs
│       └── Program.cs
├── database_schema.sql           # Database schema (no data)
└── README.md
```

## Database

`database_schema.sql` contains the database structure: tables, primary and foreign keys, constraints, views, stored procedures and user-defined table types.

The original database records are intentionally excluded from this repository. Running the script creates an empty database. To run the application, you need to populate the lookup tables (statuses, payment methods, customer types, sizes, locations, sections, etc.) and add demonstration records separately. The application expects specific lookup values, such as status IDs.

## Local Setup

### Prerequisites

- .NET 6 SDK
- Node.js 16 or 18 (supported by Angular 15) and npm
- Microsoft SQL Server 2019 or later, with Windows Authentication
- SQL Server Management Studio (recommended)

### 1. Database

1. Open `database_schema.sql` in SSMS and execute it. This creates the `ad_MAN2` database.
2. Populate the lookup tables and demonstration data.

The backend connects to `localhost` with Windows Authentication. If your SQL Server instance has a different name (for example `.\SQLEXPRESS`), update the connection strings in `Models/ad_MAN2Context.cs` and `DAL.cs`.

### 2. Backend

```bash
cd "פרויקט סופי/פרויקט סופי"
dotnet run
```

The API runs at `http://localhost:5140`. Swagger UI is available at `http://localhost:5140/swagger`.

### 3. Frontend

```bash
cd ad-managment
npm install
npm start
```

Open `http://localhost:4200`. The frontend expects the API at `http://localhost:5140`.

## Project Status

This project was developed as part of my academic studies and is presented as an example of my full-stack development skills at that time.

The project is no longer actively maintained and is intended for educational and portfolio purposes only.

The original educational implementation contains legacy security and payment-handling limitations. It is not suitable for production use or for real personal or financial data.
