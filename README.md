# ECommerce.API

ASP.NET Core Web API for an Ecommerce system.

## Tech Stack
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Repository Pattern

## Features
- Categories CRUD
- Products CRUD
- One-to-Many relationship (Category -> Products)
- ViewModels / DTOs for clean responses

## Project Structure
- Controllers
- Data (DbContext & Entities)
- Repository
- Migrations

## How to Run
1. Update connection string in `appsettings.json`
2. Apply migrations:
   - `Update-Database`
   or
   - `dotnet ef database update`
3. Run the project
4. Open `/swagger` to test APIs

## Notes
This project is built as a portfolio project to demonstrate backend development skills using ASP.NET Core.
