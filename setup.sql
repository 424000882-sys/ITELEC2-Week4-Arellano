IF DB_ID('ITELEC2_Week4_Test') IS NULL
BEGIN
    CREATE DATABASE ITELEC2_Week4_Test;
END
GO

USE ITELEC2_Week4_Test;
GO

IF OBJECT_ID('dbo.Students', 'U') IS NOT NULL
    DROP TABLE dbo.Students;
GO

CREATE TABLE dbo.Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Course NVARCHAR(20) NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 4)
);
GO

INSERT INTO dbo.Students (FullName, Course, YearLevel) VALUES
('Luke Nathaniel Arellano', 'BSIT', 3),
('Maria Santos', 'BSCS', 2),
('Juan Dela Cruz', 'BSIT', 1);
GO