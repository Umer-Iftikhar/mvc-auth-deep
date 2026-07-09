# Tripwire Replay Detection

## Overview

This project implements **refresh token rotation with replay detection** to secure long-lived user sessions.

Unlike a basic JWT implementation where the same refresh token can be reused until it expires, this implementation enforces **single-use refresh tokens**. Every successful refresh request rotates the refresh token, invalidating the previous one.

If a previously used refresh token is ever presented again, the system assumes the token has been compromised and revokes every refresh token belonging to that user.

---

## Why Replay Detection?

If an attacker steals a refresh token, they can continue generating new access tokens until the refresh token expires.

Token rotation reduces this risk by ensuring that each refresh token is valid only once.

Replay detection goes one step further.

If an already-used refresh token appears again, it indicates that someone other than the legitimate client is attempting to reuse it. Since the application cannot determine which tokens may have been compromised, it revokes the entire refresh token chain for that user.

---

# Refresh Token Lifecycle

```
Login
    ↓
Generate Refresh Token A
    ↓
Store Token A
    ↓
Refresh Request
    ↓
Validate Token A
    ↓
Generate Token B
    ↓
Mark Token A as Used
    ↓
Return Token B
```

Database state:

| Token | IsUsed | IsRevoked | ReplacedBy |
|------|--------|-----------|-------------|
| A | 1 | 0 | B |
| B | 0 | 0 | NULL |

---

# Database Design

The `RefreshTokens` table stores the state of every refresh token.

| Column | Purpose |
|---------|---------|
| Id | Primary key |
| UserId | Token owner |
| Token | Cryptographically secure refresh token |
| ExpiresAt | Expiration timestamp |
| IsUsed | Indicates whether the token has already been rotated |
| IsRevoked | Indicates whether the token has been revoked |
| ReplacedByTokenId | Points to the next refresh token |
| CreatedAt | Audit column |
| UpdatedAt | Audit column |

The self-referencing foreign key creates a complete history of token rotation.

---

# Rotation Process

The application rotates refresh tokens through the `RotateRefreshToken` stored procedure.

The procedure performs two database operations:

1. Insert the new refresh token.
2. Mark the previous refresh token as used and store the ID of the replacement token.

These operations are wrapped inside a SQL transaction.

```
BEGIN TRANSACTION

INSERT new refresh token

SET @NewTokenId = SCOPE_IDENTITY()

UPDATE old refresh token
    SET IsUsed = 1,
        ReplacedByTokenId = @NewTokenId

COMMIT TRANSACTION
```

If any operation fails, the transaction is rolled back.

This guarantees that the database never reaches a state where two refresh tokens are simultaneously valid.

---

# Tripwire Logic

Replay detection is implemented inside `RefreshTokenService`.

Before rotating a token, the service validates it in the following order:

1. Token exists.
2. Token is not revoked.
3. Token has not already been used.
4. Token has not expired.

If the following condition is encountered:

```csharp
if (existingToken.IsUsed)
```

the service treats the request as a replay attempt.

Instead of rejecting only that token, it calls:

```csharp
await _refreshTokenRepository.RevokeAllUserTokensAsync(existingToken.UserId);
```

which executes:

```sql
UPDATE RefreshTokens
SET IsRevoked = 1
WHERE UserId = @UserId;
```

Every refresh token belonging to that user immediately becomes invalid.

The user must authenticate again to obtain a new session.

---

# Why Use a Service Instead of SQL?

The repository layer is responsible only for database operations.

- Save refresh token
- Retrieve refresh token
- Rotate refresh token
- Revoke refresh tokens

The service layer contains the application's security policy.

It decides:

- Whether a token has expired.
- Whether a replay attack has occurred.
- Whether all refresh tokens should be revoked.

Keeping this logic in the service layer maintains a clear separation of concerns.

---

# Security Benefits

This implementation provides:

- BCrypt password hashing
- HttpOnly authentication cookies
- Cryptographically secure refresh tokens
- Single-use refresh tokens
- Refresh token rotation
- Replay attack detection
- Automatic session invalidation after replay detection
- Atomic database updates using SQL transactions

---

# Limitations

JWT access tokens remain stateless.

If an access token is stolen before logout, it remains valid until its expiration time.

Only refresh tokens are tracked and can be revoked immediately.

This is a common trade-off in JWT-based authentication systems and is typically mitigated by using short-lived access tokens.