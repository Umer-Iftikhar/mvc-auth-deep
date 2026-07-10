sp_helptext AddUsers;

GO
CREATE PROCEDURE AddUsers
	@Name VARCHAR(100),
	@Email VARCHAR(250),
	@PasswordHash VARCHAR(300)
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
		INSERT INTO Users (Name, Email, PasswordHash)  
			VALUES (@Name, @Email, @PasswordHash);
		SELECT 200 AS ResponseCode,
			'User Added Successfully' AS ResponseMessage;
	END TRY
	BEGIN CATCH
			SELECT 500 AS ResponseCode, ERROR_Message() AS ResponseMessage;
	END CATCH
END


GO
sp_helptext CheckEmail;

GO
CREATE PROCEDURE CheckEmail
	@Email VARCHAR(300)
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
		IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
			BEGIN
				SELECT 409 AS ResponseCode, 'Email Already Exists' AS ResponseMessage;
			END
		ELSE
			BEGIN
				SELECT 200 AS ResponseCode, 'Email Is Available' AS ResponseMessage;
			END
	END TRY
	BEGIN CATCH
		SELECT 500 AS ResponseCode, ERROR_MESSAGE() AS ResponseMessage
	END CATCH
END


GO
sp_helptext GetUserByEmail;


GO
CREATE PROCEDURE SaveRefreshToken
(
    @UserId INT,
    @Token VARCHAR(255),
    @ExpiresAt DATETIME2
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM Users
            WHERE Id = @UserId AND IsActive = 1 AND IsDeleted = 0
        )
        BEGIN
            SELECT 404 AS ResponseCode,'User not found.' AS ResponseMessage;
            RETURN;
        END

        INSERT INTO RefreshTokens
        (
            UserId,
            Token,
            ExpiresAt
        )
        VALUES
        (
            @UserId,
            @Token,
            @ExpiresAt
        );

        SELECT 200 AS ResponseCode, 'Refresh token saved successfully.' AS ResponseMessage, CAST(SCOPE_IDENTITY() AS INT) AS NewTokenId;

    END TRY
    BEGIN CATCH

        SELECT 500 AS ResponseCode, ERROR_MESSAGE() AS ResponseMessage;

    END CATCH
END;
GO


CREATE PROCEDURE GetRefreshToken
(
    @Token VARCHAR(255)
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF (@Token IS NULL OR LTRIM(RTRIM(@Token)) = '')
        BEGIN
            SELECT 400 AS ResponseCode,'Refresh token is required.' AS ResponseMessage;
            RETURN;
        END

        SELECT
            Id,
            UserId,
            Token,
            ExpiresAt,
            IsUsed,
            IsRevoked,
            ReplacedByTokenId,
            CreatedAt,
            UpdatedAt
        FROM RefreshTokens
        WHERE Token = @Token;

    END TRY
    BEGIN CATCH

        SELECT 500 AS ResponseCode, ERROR_MESSAGE() AS ResponseMessage;

    END CATCH
END;
GO


CREATE PROCEDURE MarkTokenAsUsed
(
    @TokenId INT,
    @ReplacedByTokenId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS
        (
            SELECT 1
            FROM RefreshTokens
            WHERE Id = @TokenId
        )
        BEGIN
            SELECT 404 AS ResponseCode, 'Refresh token not found.' AS ResponseMessage;
            RETURN;
        END

        UPDATE RefreshTokens
        SET
            IsUsed = 1,
            ReplacedByTokenId = @ReplacedByTokenId,
            UpdatedAt = SYSDATETIME()
        WHERE Id = @TokenId;

        SELECT 200 AS ResponseCode, 'Refresh token marked as used.' AS ResponseMessage;

    END TRY
    BEGIN CATCH

        SELECT 500 AS ResponseCode, ERROR_MESSAGE() AS ResponseMessage;

    END CATCH
END;
GO


CREATE PROCEDURE RevokeAllUserTokens
(
    @UserId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        IF NOT EXISTS (SELECT 1 FROM Users WHERE Id = @UserId)
        BEGIN
            SELECT
                404 AS ResponseCode,'User not found.' AS ResponseMessage;
            RETURN;
        END

        UPDATE RefreshTokens
        SET
            IsRevoked = 1,
            UpdatedAt = SYSDATETIME()
        WHERE UserId = @UserId AND IsRevoked = 0;

        SELECT 200 AS ResponseCode, 'All refresh tokens revoked successfully.' AS ResponseMessage;

    END TRY
    BEGIN CATCH

        SELECT
            500 AS ResponseCode, ERROR_MESSAGE() AS ResponseMessage;

    END CATCH
END;
GO



CREATE PROCEDURE RotateRefreshToken
(
    @OldTokenId INT,
    @NewToken VARCHAR(255),
    @UserId INT,
    @ExpiresAt DATETIME2
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF (@NewToken IS NULL OR LTRIM(RTRIM(@NewToken)) = '')
            BEGIN
                SELECT 400 AS ResponseCode, 'Response Token Can Not Be Empty' AS ResponseMessagel
                RETURN;
            END
        IF NOT EXISTS (SELECT 1 FROM RefreshTokens WHERE Id = @OldTokenId AND UserId = @UserId)
            BEGIN
                SELECT 404 AS ResponseCode, 'Refresh Token Not Found' AS ResponseMessage;
                RETURN;
            END

        BEGIN TRANSACTION;

            INSERT INTO RefreshTokens (UserId, Token, ExpiresAt) 
                VALUES (@UserId, @NewToken, @ExpiresAt);

            DECLARE @NewTokenId INT;
            SET @NewTokenId = SCOPE_IDENTITY();

            UPDATE RefreshTokens SET IsUsed = 1, ReplacedByTokenId = @NewTokenId, UpdatedAt = SYSDATETIME() WHERE Id = @OldTokenId;

        COMMIT TRANSACTION;
        
        SELECT 200 AS ResponseCode, 'Refresh Token Rotated Successfully' AS ResponseMessage, @NewTokenId AS NewTokenId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        SELECT 500 AS ResponseCode, ERROR_MESSAGE() AS ResponseMessage;
    END CATCH
END;
GO



CREATE PROCEDURE GetUserById
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        SELECT
            Id,
            Name,
            Email,
            PasswordHash,
            IsActive,
            IsDeleted
        FROM Users
        WHERE Id = @Id;

    END TRY
    BEGIN CATCH

        SELECT
            500 AS ResponseCode,
            ERROR_MESSAGE() AS ResponseMessage;

    END CATCH
END;
GO

