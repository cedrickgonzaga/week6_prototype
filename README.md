# Student Queue Manager

## Project Overview

The Student Queue Manager is a desktop application developed using C# and Windows Forms. It allows users to manage student records through a graphical user interface connected to a Microsoft SQL Server LocalDB database.

The application supports basic student record management operations, including adding, viewing, updating, and deleting records.

## Technologies Used

- C#
- .NET 8
- Windows Forms
- Microsoft SQL Server LocalDB
- Microsoft.Data.SqlClient
- Visual Studio Community

## Features

- Add student records.
- Display saved student records.
- Update existing student information.
- Delete student records.
- Validate student input.
- Connect to a SQL Server database.
- Use parameterized SQL queries for database operations.
- Handle database connection errors.

## Project Structure

```text
Week4_Prototype/
│
├── Program.cs
├── MainForm.cs
├── DatabaseHelper.cs
├── Week4_Prototype.csproj
├── Week4_Prototype.slnx
├── README.md
└── .gitignore
```

## Database Configuration

**Database Name:** StudentQueueDB

**Database Engine:** SQL Server LocalDB

**LocalDB Instance:** (localdb)\MSSQLLocalDB

### Students Table

| Column | Data Type |
|---|---|
| StudentId | INT |
| FullName | NVARCHAR(100) |
| Course | NVARCHAR(20) |
| YearLevel | INT |

## Prerequisites

- Windows operating system
- Visual Studio Community
- .NET 8 SDK
- .NET desktop development workload
- SQL Server LocalDB
- Microsoft.Data.SqlClient package

## Installation and Setup

1. Clone or download the project repository.
2. Open `Week4_Prototype.csproj` using Visual Studio.
3. Ensure SQL Server LocalDB is installed.
4. Execute the provided database setup SQL script if the database has not yet been created.
5. Verify the database connection string in DatabaseHelper.cs.
6. Restore the required NuGet packages.
7. Build the project.
8. Run the application.

## Running the Application

1. Open the project in Visual Studio.
2. Select the Debug configuration.
3. Press F5 to build and run the application.
4. Use the graphical interface to manage student records.

## Architecture

The application separates its responsibilities into three main classes:

- **Program:** Initializes and launches the application.
- **MainForm:** Handles the graphical interface, user input, and application events.
- **DatabaseHelper:** Handles SQL Server connections and CRUD operations.

## Testing

The application is evaluated through:

- Create, Read, Update, and Delete operations.
- Blank input validation.
- Course selection validation.
- Year-level boundary validation.
- Apostrophe-containing student names.
- Database connection failure handling.

Actual testing results are maintained separately in the Week 5 test documentation.

## Project Status

The project is being maintained as part of the ITELEC2 C# programming activities.