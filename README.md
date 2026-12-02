# Student API — Authentication & Security (ASP.NET Core Web API)

A REST API built with **ASP.NET Core (.NET 8)** that focuses on **API security**: login with JWT, refresh tokens with rotation, password hashing, role-based and ownership-based authorization, rate limiting and security logging.
The repository also contains a **console client** that logs in and calls the protected endpoints.

> Training project: data is kept in memory (a static list), so the focus stays on the security flow rather than the database.

## Security features

| Feature | How it is done |
|---|---|
| **Login with JWT** | `POST /api/Auth/login` returns a signed access token (HMAC-SHA256, 30 minutes) with the user's Id, Email and Role as claims |
| **Password hashing** | Passwords are stored as **BCrypt** hashes and checked with `BCrypt.Verify` |
| **Same error for any login failure** | Wrong email and wrong password both return `"Invalid credentials"`, so attackers cannot tell which emails exist |
| **Refresh tokens** | A random 64-byte refresh token, stored only as a hash with an expiry date (7 days) |
| **Refresh token rotation** | `POST /api/Auth/refresh` issues a new access token **and** a new refresh token; the old one stops working |
| **Logout / revocation** | `POST /api/Auth/logout` revokes the refresh token |
| **Role-based authorization** | Admin-only endpoints with `[Authorize(Roles = "Admin")]` |
| **Ownership authorization** | Custom policy `StudentOwnerOrAdmin` (`IAuthorizationHandler`): a student can only view their own record, an admin can view any |
| **Rate limiting** | Login and refresh are limited to 5 requests per minute per IP (HTTP 429) |
| **Security logging / audit** | Failed logins, invalid or expired refresh tokens, 403 responses and admin delete actions are logged with user Id and IP |
| **Safe responses** | Endpoints return a `StudentResponse` DTO, so password hashes and refresh token data are never sent to the client |
| **Swagger with JWT** | Swagger UI has an *Authorize* button for the Bearer token |

## Endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/Auth/login` | Public (rate limited) |
| POST | `/api/Auth/refresh` | Public (rate limited) |
| POST | `/api/Auth/logout` | Public |
| GET | `/api/Students/AllStudents` | Admin |
| GET | `/api/Students/PassedStudents` | Public |
| GET | `/api/Students/AvgStudentsGrade` | Public |
| GET | `/api/Students/StudentByID/{id}` | The student himself or Admin |
| PUT | `/api/Students/UpdateStudent/{id}` | Admin |
| DELETE | `/api/Students/{id}` | Admin |

## Project structure

```
FirstProjApi1/                  ASP.NET Core Web API
├── Controllers/
│   ├── AuthController.cs       login, refresh, logout
│   └── MyFirstApiController.cs students endpoints
├── Authorization/              StudentOwnerOrAdmin requirement + handler
├── DTOs/                       LoginRequest, RefreshRequest, LogoutRequest, TokenResponse, StudentResponse
├── Model/ClsStudents.cs
├── DataSimulation/             in-memory data with BCrypt-hashed passwords
└── Program.cs                  JWT, authorization policy, rate limiter, Swagger, logging middleware

ClientApiWithAuth/              console client: logs in, then calls a protected endpoint with and without the token
```

## How to run

1. Open `FirstProjApi1/FirstProjApi1.sln` in Visual Studio 2022 (.NET 8) and run it. Swagger opens at `https://localhost:7244/swagger`.
2. Log in with one of the demo users:

   | Email | Password | Role |
   |---|---|---|
   | `alia.maher@admin.com` | `admin123` | Admin |
   | `ali.ahmed@student.com` | `password1` | Student |

3. Copy the `accessToken`, click **Authorize** in Swagger and enter `Bearer {token}`.
4. To try the client, keep the API running and run `ClientApiWithAuth/ClientApiWithAuth.sln`. It calls the admin endpoint once without a token (401) and once with a token (200).

## Configuration

JWT settings are read from `appsettings.json`:

```json
"Jwt": {
  "Key": "THIS_IS_A_VERY_SECRET_KEY_123456",
  "Issuer": "StudentApi",
  "Audience": "StudentApiUsers"
}
```

The key in this file is a demo value. In a real deployment the key should come from **User Secrets** or environment variables, not from source control.

## Technologies

C# · ASP.NET Core Web API (.NET 8) · JWT Bearer authentication · BCrypt.Net · Rate Limiting · Swagger / OpenAPI · HttpClient
