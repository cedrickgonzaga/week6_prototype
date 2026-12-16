
IF DB_ID('StudentQueueDB') IS NULL
BEGIN
    CREATE DATABASE StudentQueueDB;
END
GO

USE StudentQueueDB;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL
    );
END
GO
