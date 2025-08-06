# Technical Test: Stored Procedure Migration to EF Core

This project is a .NET 8 Web API solution designed to demonstrate the migration of complex SQL stored procedures to Entity Framework Core, following the principles of Clean Architecture. The primary goal is to showcase best practices in query optimization, project structure, and maintainability.

## Project Architecture

The solution is structured using Clean Architecture to ensure separation of concerns, testability, and flexibility.

-   **TechnicalTest.Domain**: The core of the application. Contains all business entities, enums, and domain-specific logic. It has no dependencies on other layers.
-   **TechnicalTest.Application**: The application layer. It orchestrates the business logic by using domain entities. It defines interfaces for infrastructure-level concerns (like repositories or database access) but does not contain any concrete implementations of them. All use cases (features) are implemented here.
-   **TechnicalTest.Infrastructure**: Provides the implementation for the interfaces defined in the Application layer. This includes the DbContext for Entity Framework Core, concrete repository implementations, and access to external services (e.g., logging, date/time services).
-   **TechnicalTest.Api**: The presentation layer. It's a .NET Web API project that exposes the application's features through RESTful endpoints. It depends on the Application and Infrastructure layers to handle requests and configure services.

### Dependency Rule

The dependencies flow inwards: `Api -> Application <- Infrastructure`. The Domain layer sits at the center with no outgoing dependencies.

## Database Setup

### Prerequisites

-   .NET 8 SDK
-   SQL Server (LocalDB, SQL Server Express, or a full instance)
-   Visual Studio 2022 or a compatible code editor

### Connection String Configuration

The application's database connection string is configured in `appsettings.json` within the `TechnicalTest.Api` project.

```json
{
	"ConnectionStrings": {
		"DefaultConnection": "Server=YOUR_SERVER_NAME;Database=TechnicalTestDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
	}
}
```

**Note**: Use code with caution.

### Database Migration Commands

Migrations are managed by Entity Framework Core Tools. The DbContext resides in the Infrastructure project, while the startup configuration is in the Api project. Therefore, commands must specify both projects.

Run these commands from the root directory of the solution or using the Package Manager Console in Visual Studio.

-   **Create a new migration**:

    -   Replace `<MigrationName>` with a descriptive name, e.g., `InitialCreate`.
    -   **Package Manager Console**:
        ```powershell
        Add-Migration <MigrationName> -Project TechnicalTest.Infrastructure -StartupProject TechnicalTest.Api
        ```
        **Note**: Use code with caution.
    -   **.NET CLI**:
        ```bash
        dotnet ef migrations add <MigrationName> --project src/TechnicalTest.Infrastructure --startup-project src/TechnicalTest.Api
        ```
        **Note**: Use code with caution.

-   **Apply migrations to the database**:

    -   **Package Manager Console**:
        ```powershell
        Update-Database -Project TechnicalTest.Infrastructure -StartupProject TechnicalTest.Api
        ```
        **Note**: Use code with caution.
    -   **.NET CLI**:
        ```bash
        dotnet ef database update --project src/TechnicalTest.Infrastructure --startup-project src/TechnicalTest.Api
        ```
        **Note**: Use code with caution.

-   **Remove the last migration (if needed)**:
    -   **Package Manager Console**:
        ```powershell
        Remove-Migration -Project TechnicalTest.Infrastructure -StartupProject TechnicalTest.Api
        ```
        **Note**: Use code with caution.
    -   **.NET CLI**:
        ```bash
        dotnet ef migrations remove --project src/TechnicalTest.Infrastructure --startup-project src/TechnicalTest.Api
        ```
        **Note**: Use code with caution.

## API Endpoints

The API is organized by features (e.g., Bills, Reports).
For testing, default company, product service, head transaction and vendor was created with id = 1.

### Bills API

-   **GET /api/companies/{companyId}/bills/export**: Retrieves a paginated list of bills for export based on various filter criteria (status, vendor, date range, keywords). This endpoint replaces the `[dbo].[BillsGetForExport]` stored procedure.
-   **GET /api/companies/{companyId}/bills/{guid}**: Fetches the full details of a single bill, including its transactions, taxes, and vendor information. This endpoint replaces the `[dbo].[BillsGet]` stored procedure.
-   **POST /api/companies/{companyId}/bills**: Creates a new bill, its associated transactions, and potentially a new vendor within a single database transaction. This endpoint replaces the `[dbo].[BillsAdd]` stored procedure.

### Reports API (Bonus) - Underdevelopment

-   **GET /api/companies/{companyId}/reports/profit-loss**: Generates a Profit and Loss report by aggregating data from multiple sources (Invoices, Bills, Expenses, etc.). It supports different accounting methods (Accrual/Cash) and comparison between two date periods. This endpoint replaces the `[dbo].[ReportProfitLossGet]` stored procedure.

## Key Technical Decisions & Features

-   **Dependency Inversion**: The Application layer depends on abstractions (`IApplicationDbContext`, `IReportService`, etc.), not on concrete implementations from the Infrastructure layer. This makes the system flexible and testable.
-   **IQueryable Extension Methods**: Complex filtering logic is encapsulated in extension methods or dedicated services (`IBillFilterService`) to keep the primary application logic clean and readable.
-   **Efficient Queries**: Logic is written to ensure that filtering, sorting, and projections are translated into efficient SQL queries by EF Core, minimizing data transfer and processing on the client-side. `AsNoTracking()` is used for read-only queries to improve performance.
-   **Stub Services**: Dependencies on external or complex logic (e.g., plan validation, activity logging) are abstracted behind interfaces, with simple "stub" implementations in the Infrastructure layer for demonstration purposes. This allows the core logic to be developed and tested independently.
-   **DTOs (Data Transfer Objects)**: The API uses specific DTOs for requests and responses to decouple the API contract from the internal domain models.

## Running the Application

1. Update the `DefaultConnection` string in `TechnicalTest.Api/appsettings.json` to point to your SQL Server instance.
2. Run the migration commands (as described above) to create and seed the database schema.
3. Set `TechnicalTest.Api` as the startup project and run the application (e.g., by pressing F5 in Visual Studio).
4. The API will launch, and you can access the Swagger UI at `/swagger` to explore and test the endpoints.
