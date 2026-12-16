
-- ITELEC2 WEEK 4
-- Student Queue Manager Database

CREATE DATABASE StudentQueueDB;
GO

USE StudentQueueDB;
GO

CREATE TABLE Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(20) NOT NULL,
    YearLevel INT NOT NULL
        CHECK (YearLevel BETWEEN 1 AND 4)
);
GO
