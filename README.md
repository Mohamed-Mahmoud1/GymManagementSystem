# Gym Management System
A web application for managing gym plans and members, built with ASP.NET Core MVC. Work in progress.

## Features
- List membership plans
- Edit plan details with validation
- Activate / deactivate plans
- List members

## Tech Stack
- .NET 10, ASP.NET Core MVC
- Entity Framework Core (Code First, Fluent API, Migrations)
- SQL Server

## Architecture
Controllers → Services → Repositories → DbContext, wired with Dependency Injection.

## Data Model
Members, Trainers, Plans, Memberships and Sessions, with unique indexes and check constraints.

## Getting Started
1. Clone the repository
2. Update `DefaultConnection` in `appsettings.json` and `appsettings.Development.json`
3. From the project folder, run `dotnet ef database update`
4. Run `dotnet run`
