# Student Data Service - ADO.NET + ASP.NET Core Web API

## Project Overview
A student management Web API built using ASP.NET Core and ADO.NET. It supports CRUD operations, disconnected DataSet access, SQL transactions, REST APIs, and in-memory caching.

## Technologies Used
- C#
- ASP.NET Core Web API
- ADO.NET
- SQL Server
- SQL DataSet and DataTable
- Memory Cache
- Swagger

## Requirements
- .NET 8 SDK
- SQL Server Express or LocalDB
- Visual Studio 2022 or VS Code

## Setup Instructions
1. Execute the SQL script in `Database/StudentDataServiceDb.sql`.
2. Check the database connection string in `appsettings.json`.
3. Open the project folder in terminal.
4. Run:

   dotnet restore

   dotnet run

5. Open the Swagger URL shown in the terminal.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/students | Get all students |
| GET | /api/students/{id} | Get student by ID |
| GET | /api/students/disconnected | Disconnected DataSet |
| POST | /api/students | Create student |
| PUT | /api/students/{id} | Update student |
| DELETE | /api/students/{id} | Delete student |

## Main Features
- Student CRUD operations
- Parameterized SQL queries
- Connected ADO.NET
- Disconnected ADO.NET using DataSet
- SQL transaction with rollback
- In-memory caching
- REST API with JSON responses

## Author
Jamal Khan
