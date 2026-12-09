# UserManagementAPI

A RESTful user management API built with ASP.NET Core and .NET 10. The application provides CRUD operations for users and stores data in a SQLite database through Entity Framework Core.

## Index
- [Technologies](#technologies)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Restore the project](#restore-the-project)
- [Create or update the database](#create-or-update-the-database)
- [Run the API](#run-the-api)
- [Authentication and authorization](#authentication-and-authorization)
- [API endpoints](#api-endpoints)
- [Using the `.http` file](#using-the-http-file)
- [Project structure](#project-structure)


## Technologies

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite

## Features

- Create, retrieve, update, and delete users
- Paginated user listing with configurable page and page size
- JWT bearer authentication and authorization for user endpoints
- JWT access token generation with a 30-minute expiration
- GUID-based user identifiers
- User name and email validation
- Duplicate email detection, backed by a unique database index
- SQLite persistence with Entity Framework Core migrations
- Centralized exception handling with consistent JSON error responses
- HTTP request logging to the console and rolling log files with Serilog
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

## Authentication and authorization

The `/api/users` endpoints require a valid JWT bearer token. The `POST /api/auth/token` endpoint is available without a token and issues a token when the submitted username and password match the demo credentials configured for the application. Tokens expire after 30 minutes.

Configure the demo credentials with .NET User Secrets from the project directory (the directory containing `UserManagementAPI.csproj`):

```powershell
dotnet user-secrets set "DemoAuth:Username" "demo"
dotnet user-secrets set "DemoAuth:Password" "your-demo-password"
dotnet user-secrets set "Jwt:Key" "your-new-random-signing-key-at-least-32-characters-long"
```

Replace the example password and signing key with values of your choice. Use a new, random signing key of at least 32 characters, and use the same demo username and password in the login request. User Secrets are loaded for the Development environment; the provided launch profiles set this environment. Do not put credentials or signing keys in `appsettings.json` or commit them to source control. The API requires `Jwt:Key` at startup and will fail to start if it is missing.

Request a token by sending:

```http
POST https://localhost:7243/api/auth/token
Content-Type: application/json

{
  "username": "demo",
  "password": "your-demo-password"
}
```

The response contains an `accessToken`. Include it in requests to `/api/users` using the bearer authorization header:

```http
Authorization: Bearer <accessToken>
```

Requests to protected user endpoints without a valid token return `401 Unauthorized`. The JWT issuer and audience are configured under `Jwt` in `appsettings.json`; the signing key is provided through User Secrets for local development.

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/users?page={page}&pageSize={pageSize}` | Retrieve a page of users |
| `GET` | `/api/users/{id}` | Retrieve a user by GUID |
| `POST` | `/api/users` | Create a user |
| `PUT` | `/api/users/{id}` | Update a user |
| `DELETE` | `/api/users/{id}` | Delete a user |

The users list is paginated. `page` is the 1-based page number and defaults to `1`; `pageSize` is the number of users per page and defaults to `10`. The page size must be between `1` and `100`. Invalid values return `400 Bad Request`.

For example, retrieve the first and second pages with ten users per page:

```text
GET https://localhost:7243/api/users?page=1&pageSize=10
GET https://localhost:7243/api/users?page=2&pageSize=10
GET https://localhost:7243/api/users/57c7fed7-b920-4710-9d2b-be80a145655b
```

The list endpoint returns pagination metadata and the users for the requested page in `items`:

```json
{
  "page": 1,
  "pageSize": 10,
  "totalCount": 37,
  "totalPages": 4,
  "items": []
}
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

The `UserManagementAPI.ManualTests.http` file contains requests for authentication, validation, pagination, and CRUD operations. Configure the demo credentials, start the API, and follow the instructions in the file; after requesting a token, paste it into its `@token` variable.

The configured base address is:

```text
https://localhost:7243
```

## Project structure

```text
UserManagementAPI/
|-- Controllers/
|   |-- AuthController.cs
|   `-- UsersController.cs
|-- Data/
|   `-- AppDbContext.cs
|-- Middleware/
|   |-- ExceptionHandlingMiddleware.cs
|   `-- RequestLoggingMiddleware.cs
|-- Migrations/
|-- Models/
|   |-- CreateUserRequest.cs
|   |-- LoginRequest.cs
|   `-- User.cs
|-- Properties/
|   `-- launchSettings.json
|-- .gitattributes
|-- .gitignore
|-- appsettings.Development.json
|-- appsettings.json
|-- Help_given_by_copilot.md
|-- Program.cs
|-- README.md
|-- UserManagementAPI.ManualTests.http
|-- UserManagementAPI.csproj
|-- UserManagementAPI.slnx
`-- users.db
```

Build output, local IDE files, and generated log files are omitted from this overview.
