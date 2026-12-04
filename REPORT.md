# Assignment Report

## Develop a Custom ADO.NET Data Service with Caching and Web API Endpoints

**Subject:** Advance Web Programming  
**Project:** Student Data Service  
**Student:** Jamal Khan  
**Roll No.:** 105  
**College:** Viva College  

## 1. Objective
To develop a reusable data access layer using ADO.NET connected and disconnected models, expose data through ASP.NET Core Web API endpoints, and use memory caching.

## 2. Technologies Used
- C# and .NET 8
- ASP.NET Core Web API
- ADO.NET
- SQL Server
- DataSet and DataTable
- IMemoryCache
- Swagger

## 3. System Description
The Student Data Service stores student ID, name, email, course, and creation date.

## 4. Implementation

### Connected Data Access
SqlConnection, SqlCommand and SqlDataReader are used to access database records.

### Disconnected Data Access
SqlDataAdapter and DataSet are used to retrieve data without keeping a database reader open.

### CRUD Operations
The repository implements Create, Read, Update and Delete operations using parameterized SQL queries.

### Transaction Management
Student creation and activity logging are performed inside a SQL transaction.

### REST API and Caching
The Students controller exposes GET, POST, PUT and DELETE endpoints. IMemoryCache reduces repeated database reads.

## 5. API Endpoints
- GET /api/students
- GET /api/students/{id}
- GET /api/students/disconnected
- POST /api/students
- PUT /api/students/{id}
- DELETE /api/students/{id}

## 6. Conclusion
This project demonstrates ADO.NET connected and disconnected data access, CRUD operations, SQL transactions, REST API endpoints and memory caching.

## 7. Execution Evidence
Add genuine screenshots after running the project:
1. Project running in Visual Studio or terminal.
2. Swagger API endpoints.
3. Successful GET request.
4. Successful POST request.
5. SQL Server tables with sample data.
