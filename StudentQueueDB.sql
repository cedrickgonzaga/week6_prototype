USE StudentQueueDB;
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Username NVARCHAR(50) NOT NULL PRIMARY KEY,
        Salt VARBINARY(16) NOT NULL,
        Hash VARBINARY(32) NOT NULL
    );
END;
GO