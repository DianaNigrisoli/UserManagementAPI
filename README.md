# UserManagementAPI

A RESTful user management API built with ASP.NET Core and .NET 10. The application provides CRUD operations for users and stores data in a SQLite database through Entity Framework Core.

## Technologies

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- OpenAPI

## Features

- Create, retrieve, update, and delete users
- GUID-based user identifiers
- User name and email validation
- Duplicate email detection
- SQLite persistence
- HTTPS development profile

## Prerequisites

Install the following tools:

- .NET 10 SDK
- Entity Framework Core CLI tools

Install the Entity Framework Core CLI tools globally if they are not already installed:

```powershell
dotnet tool install --global dotnet-ef
```

If the tool is already installed, update it with:

```powershell
dotnet tool update --global dotnet-ef
```

## Restore the project

From the project directory, run:

```powershell
dotnet restore
```

## Create or update the database

The SQLite connection string is configured in `appsettings.json`:

```json
"UsersDatabase": "Data Source=users.db"
```

The repository already contains Entity Framework Core migrations. Apply them with:

```powershell
dotnet ef database update
```

This creates the `users.db` SQLite database file in the project directory, if it does not already exist.

When the data model changes, create a new migration and apply it:

```powershell
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

For example:

```powershell
dotnet ef migrations add AddUserPhoneNumber
dotnet ef database update
```

## Run the API

Start the application using the HTTPS launch profile:

```powershell
dotnet run --launch-profile https
```

The API is available at:

```text
https://localhost:7243
```

The application also exposes HTTP on port `5127`, but HTTPS is the recommended development profile.

If the HTTPS development certificate is not trusted, run:

```powershell
dotnet dev-certs https --trust
```

Stop the application with `Ctrl+C` in the terminal.

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/users` | Retrieve all users |
| `GET` | `/api/users/{id}` | Retrieve a user by GUID |
| `POST` | `/api/users` | Create a user |
| `PUT` | `/api/users/{id}` | Update a user |
| `DELETE` | `/api/users/{id}` | Delete a user |

Example:

```text
GET https://localhost:7243/api/users
GET https://localhost:7243/api/users/57c7fed7-b920-4710-9d2b-be80a145655b
```

Create a user with:

```http
POST https://localhost:7243/api/users
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john.doe@example.com"
}
```

The server generates the user's GUID. The client should not send an `id` when creating a user.

## Using the `.http` file

The `UserManagementAPI.http` file contains sample requests for Visual Studio. Start the API first, then execute the requests from that file.

The configured base address is:

```text
https://localhost:7243
```

## Project structure

```text
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs
├── Data/
│   └── AppDbContext.cs
├── Migrations/
├── Models/
│   ├── CreateUserRequest.cs
│   └── User.cs
├── Program.cs
├── UserManagementAPI.http
└── users.db
```
