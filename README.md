# GeneaTree

GeneaTree is a web application that enables users to manage family members and family relationships digitally and visualize them through a family tree structure.

## About the Project

GeneaTree is designed to manage people and family relationships in a database and visualize these relationships through an interactive family tree structure.

The application allows users to create person records, update and delete existing records, and view relationships between family members through the family tree.

JavaScript-based libraries and custom JavaScript implementations are used for family tree visualization.

## Features

- Creating person records
- Viewing person information
- Updating person information
- Deleting person records
- Managing relationships between family members
- Family tree visualization
- Full family tree visualization
- Interactive family tree representation
- Database-based person and relationship management
- Entity Framework Core migration support
- Form validation
- Server-side data management with ASP.NET Core MVC

## Technologies Used

### Backend

- C#
- ASP.NET Core MVC
- Entity Framework Core
- Microsoft SQL Server

### Frontend

- Razor Views
- HTML
- CSS
- JavaScript
- Bootstrap
- jQuery
- jQuery Validation
- jQuery Validation Unobtrusive

### Family Tree Visualization

- ELK.js
- Family Tree JavaScript
- Custom JavaScript implementations for family tree visualization

## Database

The project uses Microsoft SQL Server.

Entity Framework Core is used to manage data access and database operations between the application and the database.

Entity Framework Core Migrations are used to create and update the database schema.

SQL Server must be running and the connection settings must be correctly configured for the application to work.

## Installation

### 1. Clone the repository

```bash
git clone https://github.com/Ecemozen/GeneaTree.git
```

### 2. Navigate to the project directory

```bash
cd GeneaTree
```

### 3. Configure the database connection

Update the connection string in the `appsettings.json` file according to your SQL Server environment.

### 4. Restore the required packages

```bash
dotnet restore
```

### 5. Create or update the database

Use Entity Framework Core Migrations to create or update the database:

```bash
dotnet ef database update
```

### 6. Run the application

```bash
dotnet run
```

Once the application is running, it can be accessed through the localhost address provided in the terminal.

## Usage

GeneaTree allows users to add new people to the system, manage existing person records, and create relationships between family members.

The created family relationships are visualized through the family tree structure, making it easier to explore and understand connections between family members.

## Developer

### Ecem Özen

Computer Engineering Student

Zonguldak Bülent Ecevit University
