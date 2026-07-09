# mvc-auth-deep

ASP.NET Core MVC authentication with Dapper, stored procedures, BCrypt, and refresh 
token rotation with tripwire replay detection.

## Tech Stack
- ASP.NET Core MVC
- MS SQL Server
- Dapper
- BCrypt.Net
- JWT (access + refresh tokens)

## How It Works

```mermaid
flowchart TD
    A([Register]) --> B[Hash Password<br/>BCrypt]
    B --> C[Save User]
    C --> D[Login]
    D --> E[Generate JWT +<br/>Refresh Token]
    E --> F[Store Refresh Token<br/>in DB]
    F --> G[JWT Expires]
    G --> H[Refresh Endpoint]
    H --> I{Validate<br/>Refresh Token}
    I -->|Already Used| J[🚨 TRIPWIRE<br/>Replay Detected]
    J --> K[Revoke ALL<br/>User Tokens]
    K --> L[Force Re-login]
    I -->|Expired| M[❌ Reject]
    I -->|Valid| N[Rotate Token]
    N --> O[New JWT +<br/>New Refresh Token]
    style J fill:#ff4444,stroke:#333,stroke-width:2px,color:#fff
    style N fill:#4caf50,stroke:#333,stroke-width:2px,color:#fff
    style M fill:#ff9800,stroke:#333,stroke-width:2px,color:#fff
`` `

## Features
- User registration with BCrypt password hashing
- Secure login using JWT
- HttpOnly authentication cookies
- Refresh token authentication
- Refresh token rotation
- Replay attack detection (Tripwire)
- Automatic revocation of all refresh tokens upon replay detection
- SQL Server stored procedures with error handling
- Dapper repository pattern
- Layered architecture (Controller → Service → Repository)

## Refresh Token Security
This project implements single-use refresh tokens.

Every refresh request:
- Validates the refresh token
- Generates a new refresh token
- Marks the previous token as used
- Links the previous token to its replacement
- Issues a new JWT

If an already-used refresh token is presented again, the application assumes 
a replay attack has occurred. The application then:
- Revokes every refresh token belonging to that user
- Clears authentication cookies
- Forces the user to log in again

This replay detection mechanism is implemented in the service layer while token 
persistence and rotation are handled through SQL Server stored procedures.

> Full architecture writeup: [docs/TripwireReplayDetection.md](docs/TripwireReplayDetection.md)

## Database Setup
1. Run `Database/Schema.sql`
2. Run `Database/StoredProcedures.sql`

## Project Structure
```
mvc-auth-deep/
├── Database/
│   ├── Schema.sql
│   └── StoredProcedures.sql
└── Signup-form/
    ├── BCrypt/
    ├── Constants/
    ├── Controllers/
    ├── Data/
    ├── DTOs/
    ├── Exceptions/
    ├── Models/
    ├── Properties/
    ├── Repositories/
    ├── Services/
    ├── Settings/
    ├── ViewModel/
    ├── Views/
    ├── wwwroot/
    ├── appsettings.json
    ├── Program.cs
    ├── Signup-form.csproj
    └── Signup-form.slnx
```

## Future Improvements
- Role-based authorization (RBAC)
- Email verification
- Password reset
- Account lockout
- Sliding refresh expiration
- Redis token blacklist
- OAuth login
- Unit & integration tests


