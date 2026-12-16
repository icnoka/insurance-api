# insurance-api

The API uses ASP.NET Core Identity with EF Core SQL Server and JWT bearer authentication.

## Configuration

Override these settings with user secrets, environment variables, or deployment configuration:

- `ConnectionStrings__DefaultConnection`: SQL Server connection string.
- `Jwt__Key`: a secret of at least 32 bytes.
- `Jwt__Issuer` and `Jwt__Audience`: token issuer and audience.
- `AdminUser__Email` and `AdminUser__Password`: optional initial administrator account.

The development connection string and JWT key in `appsettings.json` are placeholders. Do not use them in production.

On startup, the API creates the Identity schema when it does not exist and seeds the `Admin` and `User` roles. For production, replace `EnsureCreatedAsync` with reviewed EF Core migrations.

## Endpoints

- `POST /api/auth/register` - create a user account; new users receive the `User` role.
- `POST /api/auth/login` - obtain a JWT.
- `GET /api/admin/users` - list users; requires the `Admin` role.
- `POST /api/admin/users` - create a user; requires the `Admin` role.
- `POST /api/admin/roles` - create a role; requires the `Admin` role.
- `POST /api/admin/users/{userId}/roles` - assign a role; requires the `Admin` role.
- `GET /WeatherForecast` - requires any valid JWT.

Send the token using `Authorization: Bearer <token>`.

Identity creates the standard `AspNetUsers`, `AspNetRoles`, and `AspNetUserRoles` tables, along with the other Identity tables.
