IF DB_ID(N'StudentDataServiceDb') IS NULL
    CREATE DATABASE StudentDataServiceDb;
GO

USE StudentDataServiceDb;
GO

CREATE TABLE dbo.Students
(
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Course NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.StudentActivities
(
    ActivityId INT IDENTITY(1,1) PRIMARY KEY,
    StudentId INT NOT NULL,
    Activity NVARCHAR(200) NOT NULL,
    ActivityAt DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (StudentId)
        REFERENCES dbo.Students(StudentId)
        ON DELETE CASCADE
);
GO

INSERT INTO dbo.Students (FullName, Email, Course)
VALUES
(N'Aarav Sharma', N'aarav@example.com', N'B.Sc. IT'),
(N'Priya Patel', N'priya@example.com', N'BCA');
GO
