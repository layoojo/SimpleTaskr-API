-- Run against the legacy AppDb database after taking a backup.
-- This upgrades the InitialCreate schema without dropping users or tasks.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
	BEGIN TRANSACTION;

	IF OBJECT_ID(N'dbo.Users', N'U') IS NULL OR OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
		THROW 51000, 'Expected legacy Users and Tasks tables were not found.', 1;
	IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
		THROW 51001, 'Expected EF migration history was not found.', 1;
	IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId = N'20261214081039_InitialCreate')
		THROW 51002, 'The InitialCreate migration is not recorded.', 1;
	IF EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory WHERE MigrationId <> N'20261214081039_InitialCreate')
		THROW 51003, 'Unexpected migration history. Inspect the database before upgrading.', 1;
	IF COL_LENGTH(N'dbo.Users', N'Username') IS NOT NULL
	   OR COL_LENGTH(N'dbo.Users', N'NormalizedUsername') IS NOT NULL
	   OR COL_LENGTH(N'dbo.Users', N'Role') IS NOT NULL
		THROW 51004, 'Authentication columns already exist. Inspect the database before upgrading.', 1;
	IF EXISTS (SELECT 1 FROM dbo.Users WHERE DATALENGTH(Email) > 640)
		THROW 51005, 'A legacy email exceeds the new 320-character limit. Correct it before upgrading.', 1;

	ALTER TABLE dbo.Users ALTER COLUMN Email nvarchar(320) NULL;
	ALTER TABLE dbo.Users ALTER COLUMN PasswordHash nvarchar(max) NULL;
	ALTER TABLE dbo.Users ADD Username nvarchar(64) NULL;
	EXEC(N'UPDATE dbo.Users SET Username = N''legacy-'' + CONVERT(nvarchar(20), Id)');
	EXEC(N'ALTER TABLE dbo.Users ALTER COLUMN Username nvarchar(64) NOT NULL');
	EXEC(N'ALTER TABLE dbo.Users ADD NormalizedUsername AS UPPER([Username]) PERSISTED');
	ALTER TABLE dbo.Users ADD Role nvarchar(16) NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'User';
	EXEC(N'CREATE UNIQUE INDEX IX_Users_NormalizedUsername ON dbo.Users (NormalizedUsername)');

	INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
		VALUES (N'20261216102203_AuthenticationBaseline', N'10.0.16');

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
	THROW;
END CATCH;
