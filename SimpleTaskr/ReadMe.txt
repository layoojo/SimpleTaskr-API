SimpleTaskr is an ASP.NET Core Web API (.NET 10, EF Core, SQL Server) for creating and assigning tasks.

## Features
- Create and manage tasks with minimal setup
- Assign tasks to users
- Track task completion status
- JWT authentication with Admin and User roles
- Users only see and manage their own tasks; Admins can manage all tasks
- Request logging (no bodies, headers or tokens)

## Installation

1. Clone the repository:
git clone https://github.com/layoojo/SimpleTaskr-API.git
cd SimpleTaskr-API/SimpleTaskr

2. Install the .NET 10 SDK if not already installed.

3. Set the connection string and a random JWT signing key (at least 32 bytes) with user secrets; never commit them:
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>"
dotnet user-secrets set "Jwt:SigningKey" "<random key>"

4. Create the database:
dotnet ef database update

5. Run the API:
dotnet run --launch-profile http

## Authentication

SimpleTaskr uses JWT authentication. Register with POST /Auth/register, log in with POST /Auth/login, then send the returned accessToken (valid 60 minutes) on every other request:

Register body: { "name": "<1-64 characters>", "username": "<3-64 characters>", "password": "<12-128 characters>" }
Login body: { "username": "alice", "password": "<password>" }
Usernames are 3-64 letters, digits, dots, underscores or hyphens (case-insensitive). Registration always creates a User.
To create the first Admin, register, then run: UPDATE dbo.Users SET Role = N'Admin' WHERE Username = N'"Insert-Name"'; (sqlcmd needs -I), and log in again.

Header format:

```
Authorization: Bearer <your-jwt-token>
```

## Endpoints

POST /Auth/register - Register a new user
POST /Auth/login - Log in and receive a JWT access token

Tasks (User: own tasks only; Admin: all tasks)
GET /Tasks - List tasks
GET /Tasks/completed - List completed tasks
GET /Tasks/{id} - Get a task by ID
POST /Tasks - Create a new task
PUT /Tasks/{taskId}/assign/{userId} - Assign a task to a user
PATCH /Tasks/{id} - Partially update task fields
DELETE /Tasks/{id} - Delete a task

Users (Admin only)
GET /Users - Get all users
GET /Users/{id} - Get a user by ID
GET /Users/Tasks?id={userId} - List a user's tasks
DELETE /Users/{id} - Delete a user