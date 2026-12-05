# JWT Auth API (.NET 8)

A minimal ASP.NET Core Web API implementing user registration, login, and role-based authorization using signed JWT Bearer tokens and `BCrypt` password hashing. Exposes protected endpoints to demonstrate authentication and authorization in a microservice-ready setup.

## Features
- **Secure Password Hashing:** Registers new users with salted `BCrypt` password hashes.
- **JWT Bearer Authentication:** Issues signed HMAC-SHA256 JSON Web Tokens with configurable issuer, audience, and expiration.
- **Role-Based Access Control (RBAC):** Supports `User` and `Admin` roles embedded in token claims.
- **Protected Endpoints:**
  - `GET /me` — Requires any valid JWT and extracts identity/role claims.
  - `GET /admin-only` — Restricted to tokens carrying the `Admin` role (`403 Forbidden` for standard users).

## Tech Stack
- ASP.NET Core Minimal APIs (.NET 8)
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `System.IdentityModel.Tokens.Jwt`
- `BCrypt.Net-Next`

## Project Structure
```text
JWT-Auth-API/
├── Program.cs          # Configures JWT authentication, authorization policies, and API routes
├── Models.cs           # Request/response DTOs and UserRecord entity
├── UserStore.cs        # Thread-safe in-memory user repository (IUserStore)
├── JwtTokenService.cs  # Symmetric key signing and claim generation
├── appsettings.json    # JWT issuer, audience, secret key, and token lifetime
└── AuthApi.csproj      # .NET 8 Web SDK project file
```

## Quick Start

1. **Clone the repository**
   ```bash
   git clone https://github.com/JohnnyNoClue79/JWT-Auth-API.git
   cd JWT-Auth-API
   dotnet restore
   ```

2. **Run the API**
   ```bash
   dotnet run
   ```

3. **Register a user**
   ```http
   POST /register
   Content-Type: application/json

   {
     "username": "testuser",
     "password": "TestPassword123!",
     "role": "Admin"
   }
   ```

4. **Log in to receive a JWT**
   ```http
   POST /login
   Content-Type: application/json

   {
     "username": "testuser",
     "password": "TestPassword123!"
   }
   ```

5. **Call protected endpoints**
   ```http
   GET /me
   Authorization: Bearer <your-jwt-token>

   GET /admin-only
   Authorization: Bearer <your-jwt-token>
   ```

## Configuration
JWT options are configured in `appsettings.json` under the `Jwt` section:
```json
"Jwt": {
  "Key": "ReplaceWithAStrongSecretKeyAtLeast32CharsLong!",
  "Issuer": "AuthApi",
  "Audience": "AuthApiClients",
  "ExpiresMinutes": 60
}
```
Replace `Jwt:Key` with a secret stored in User Secrets or environment variables before deploying to production.
