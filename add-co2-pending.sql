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

