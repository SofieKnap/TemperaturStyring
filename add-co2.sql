IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Thermometers] (
    [ThermometerId] int NOT NULL IDENTITY,
    [CurrentTemp] float NOT NULL,
    [MinTemp] float NOT NULL,
    [MaxTemp] float NOT NULL,
    CONSTRAINT [PK_Thermometers] PRIMARY KEY ([ThermometerId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261124125815_InitialCreate', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261125122422_IdentityTables', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Heaters] (
    [HeaterId] int NOT NULL IDENTITY,
    [CurrentTemp] float NOT NULL,
    [HeaterStatus] bit NOT NULL,
    CONSTRAINT [PK_Heaters] PRIMARY KEY ([HeaterId])
);

CREATE TABLE [Windows] (
    [WindowId] int NOT NULL IDENTITY,
    [WindowStatus] bit NOT NULL,
    [IsItRaining] bit NOT NULL,
    [OutsideTemp] float NOT NULL,
    CONSTRAINT [PK_Windows] PRIMARY KEY ([WindowId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130084733_AddHeaterAndWindow', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Thermometers] ADD [ReportedWindowOpen] bit NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130092638_AddReportedWindowStatus', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130115305_AddTemperatureReadings', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [TemperatureReadings] (
    [TemperatureReadingId] int NOT NULL IDENTITY,
    [ThermometerId] int NOT NULL,
    [CurrentTemp] float NOT NULL,
    [Timestamp] datetime2 NOT NULL,
    CONSTRAINT [PK_TemperatureReadings] PRIMARY KEY ([TemperatureReadingId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130121451_CreateTemperatureReadingsTable', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Windows] ADD [RoomId] int NULL;

ALTER TABLE [Thermometers] ADD [RoomId] int NULL;

ALTER TABLE [Heaters] ADD [RoomId] int NULL;

CREATE TABLE [Rooms] (
    [RoomId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Rooms] PRIMARY KEY ([RoomId])
);

CREATE INDEX [IX_Windows_RoomId] ON [Windows] ([RoomId]);

CREATE UNIQUE INDEX [IX_Thermometers_RoomId] ON [Thermometers] ([RoomId]) WHERE [RoomId] IS NOT NULL;

CREATE INDEX [IX_Heaters_RoomId] ON [Heaters] ([RoomId]);

ALTER TABLE [Heaters] ADD CONSTRAINT [FK_Heaters_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([RoomId]);

ALTER TABLE [Thermometers] ADD CONSTRAINT [FK_Thermometers_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([RoomId]);

ALTER TABLE [Windows] ADD CONSTRAINT [FK_Windows_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([RoomId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130160313_AddRoomRelations', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
DROP INDEX [IX_Windows_RoomId] ON [Windows];

DROP INDEX [IX_Heaters_RoomId] ON [Heaters];

CREATE UNIQUE INDEX [IX_Windows_RoomId] ON [Windows] ([RoomId]) WHERE [RoomId] IS NOT NULL;

CREATE UNIQUE INDEX [IX_Heaters_RoomId] ON [Heaters] ([RoomId]) WHERE [RoomId] IS NOT NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261130170807_UpdateRoomRelations', N'10.0.12');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [TemperatureReadings] (
    [TemperatureReadingId] int NOT NULL IDENTITY,
    [ThermometerId] int NOT NULL,
    [CurrentTemp] float NOT NULL,
    [Co2Ppm] float NULL,
    [Timestamp] datetime2 NOT NULL,
    CONSTRAINT [PK_TemperatureReadings] PRIMARY KEY ([TemperatureReadingId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261203091020_AddCo2PpmToTemperatureReading', N'10.0.12');

COMMIT;
GO

