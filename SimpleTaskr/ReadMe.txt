Database Context - Bridge between the application and the database, allowing for data retrieval and manipulation.


A controller is a class that handles incoming HTTP requests, coordinates with business logic or data models, and returns HTTP responses

Data Transfer Object (DTO) is a design pattern used to transfer data between software application subsystems or layers, particularly over a network or between different parts of a system like a client and a server.
- DTOs are specialized containers that carry data from one place to another without containing any business logic.

JWT authentication
------------------
The new AuthenticationBaseline migration creates the schema for a NEW, empty database. It cannot be applied to an existing database with Users and Tasks tables. The existing database and accounts are not migrated automatically; back up and plan a separate data migration if they must be retained.

From the project directory, set a connection string for a new database and a cryptographically random signing key of at least 32 bytes using user secrets (do not commit the key):

  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string for a new empty database>"
  dotnet user-secrets set "Jwt:SigningKey" "<cryptographically random signing key, at least 32 UTF-8 bytes>"
  dotnet ef database update

The default issuer and audience are SimpleTaskr; override Jwt:Issuer and Jwt:Audience as needed. Use a securely managed secret in production and HTTPS for all requests. Changing the signing key invalidates existing tokens.

API request logs use the configured .NET logging providers. Each completed request records method, path (without query string), status code, duration, authenticated user ID when available, and trace ID. Unhandled exceptions record the exception type and the same request metadata; exception messages, headers, request/response bodies, passwords and bearer tokens are not logged. Configure provider levels under the `Logging` section in appsettings or the deployment's logging provider settings.

POST /Auth/register accepts { "username": "alice", "password": "<password>" }. Usernames are 3-64 ASCII letters, digits, dots, underscores or hyphens, and are case-insensitive. Passwords must be 12-128 characters. Registration always creates a User. POST /Auth/login accepts the same fields and returns an accessToken, valid for 60 minutes. In Swagger, use Authorize with the token, or send Authorization: Bearer <accessToken>.

An authenticated User can manage tasks whose UserId matches their account ID; a newly created task defaults to the caller's ID. Admin can manage tasks for all users. Task IDs belonging to another user return 404. Changing an account's role invalidates its previously issued tokens.

To provision the first administrator, register an account and run the following against the intended database using a trusted SQL administrator. With sqlcmd use the -I option; replace the username with the account to promote:

  UPDATE dbo.Users SET Role = N'Admin' WHERE Username = N'alice';

Log in again after promotion. Existing accounts created outside registration need valid ASP.NET Core Identity password hashes; arbitrary plaintext or legacy hashes cannot be used to log in.