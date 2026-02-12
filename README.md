# Smart Chef & Shopper

A zero-waste kitchen assistant that tracks food inventory and uses AI to suggest recipes based on items about to expire. It analyzes the gap between chosen recipes and current inventory to generate smart shopping lists.

## Tech Stack

- **Framework**: .NET 8 Web Application
- **Frontend**: Static assets (HTML, CSS, JavaScript) served from wwwroot
- **Backend**: API Controllers (not minimal APIs)
- **Database**: MSSQL (SQL Server)
- **ORM**: Dapper (NO Entity Framework Core)
- **API Documentation**: Swagger/OpenAPI

## Project Structure

```
Smart chef_shopper_agent/
├── src/
│   └── SmartChefShopper.Api/          # Main Web API project
│       ├── Controllers/                # API Controllers
│       ├── Data/                       # Database access layer
│       │   ├── Repositories/          # Dapper repositories
│       │   └── Models/                # Data models
│       ├── Services/                   # Business logic services
│       ├── DTOs/                       # Data Transfer Objects
│       ├── wwwroot/                    # Static frontend files
│       └── Program.cs                 # Application entry point
├── database/                           # SQL scripts and migrations
├── docs/                               # Documentation
└── tests/                              # Unit and integration tests (future)
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Setup

1. Clone the repository
2. Update `appsettings.json` with your SQL Server connection string
3. Run database scripts in `database/` folder
4. Run the application: `dotnet run --project src/SmartChefShopper.Api`
5. Navigate to `https://localhost:5001/swagger` for API documentation
6. Navigate to `https://localhost:5001` for the Digital Fridge dashboard

## Development Phases

- **Phase 1**: Pantry Logic - Digital Fridge Dashboard
- **Phase 2**: Gap Analysis - AI-powered shopping list generation
- **Phase 3**: Security - SQL injection protection and API security

