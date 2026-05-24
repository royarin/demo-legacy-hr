IF DB_ID('LegacyHRDb') IS NULL
BEGIN
    CREATE DATABASE LegacyHRDb;
END
GO
USE LegacyHRDb;
GO

IF OBJECT_ID('dbo.AuditLog', 'U') IS NOT NULL DROP TABLE dbo.AuditLog;
IF OBJECT_ID('dbo.Documents', 'U') IS NOT NULL DROP TABLE dbo.Documents;
IF OBJECT_ID('dbo.LeaveRequests', 'U') IS NOT NULL DROP TABLE dbo.LeaveRequests;
IF OBJECT_ID('dbo.LeaveTypes', 'U') IS NOT NULL DROP TABLE dbo.LeaveTypes;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID('dbo.Employees', 'U') IS NOT NULL DROP TABLE dbo.Employees;
IF OBJECT_ID('dbo.Departments', 'U') IS NOT NULL DROP TABLE dbo.Departments;
GO

CREATE TABLE Departments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Code NVARCHAR(20) NOT NULL,
    Description NVARCHAR(500),
    ManagerId INT NULL,
    ParentDepartmentId INT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(20),
    HireDate DATETIME NOT NULL,
    DepartmentId INT NOT NULL REFERENCES Departments(Id),
    Position NVARCHAR(100),
    Salary DECIMAL(18,2),
    IsActive BIT NOT NULL DEFAULT 1,
    ManagerId INT NULL REFERENCES Employees(Id),
    PhotoPath NVARCHAR(500),
    CreatedBy NVARCHAR(100),
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    ModifiedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

ALTER TABLE Departments ADD CONSTRAINT FK_Departments_Manager FOREIGN KEY (ManagerId) REFERENCES Employees(Id);
ALTER TABLE Departments ADD CONSTRAINT FK_Departments_Parent FOREIGN KEY (ParentDepartmentId) REFERENCES Departments(Id);
GO

CREATE TABLE LeaveTypes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    MaxDaysPerYear INT NOT NULL,
    RequiresApproval BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE LeaveRequests (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId INT NOT NULL REFERENCES Employees(Id),
    LeaveTypeId INT NOT NULL REFERENCES LeaveTypes(Id),
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    Days INT NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    Reason NVARCHAR(1000),
    ApprovedById INT NULL REFERENCES Employees(Id),
    ApprovedAt DATETIME NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    AttachmentData VARBINARY(MAX) NULL
);
GO

CREATE TABLE Documents (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId INT NOT NULL REFERENCES Employees(Id),
    FileName NVARCHAR(255) NOT NULL,
    ContentType NVARCHAR(100) NOT NULL,
    FileSize INT NOT NULL,
    Data VARBINARY(MAX) NOT NULL,
    UploadedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UploadedBy NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE AuditLog (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EntityType NVARCHAR(50) NOT NULL,
    EntityId INT NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    OldValues NVARCHAR(MAX) NULL,
    NewValues NVARCHAR(MAX) NULL,
    UserId NVARCHAR(100) NULL,
    Timestamp DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserName NVARCHAR(50) NOT NULL UNIQUE,
    DisplayName NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    RoleName NVARCHAR(50) NOT NULL,
    DepartmentId INT NULL REFERENCES Departments(Id),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO
