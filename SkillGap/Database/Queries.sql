CREATE DATABASE SkillGapDB;
GO

USE SkillGapDB;
GO

CREATE TABLE Roles(
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName VARCHAR(100) NOT NULL UNIQUE,
    Description VARCHAR(255)
)

CREATE TABLE Skills(
    SkillId INT IDENTITY(1,1) PRIMARY KEY,
    SkillName VARCHAR(100) NOT NULL UNIQUE,
    Category VARCHAR(80) NOT NULL
)

CREATE TABLE Employees(
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Department VARCHAR(50) NOT NULL,
    TargetRoleId INT NULL FOREIGN KEY REFERENCES Roles (RoleId)
)

CREATE TABLE RoleSkills(
    RoleSkillId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles (RoleId),
    SkillId INT NOT NULL FOREIGN KEY REFERENCES Skills (SkillId),
    RequiredLevel INT NOT NULL CHECK (RequiredLevel BETWEEN 1 AND 5),
    UNIQUE (RoleId,SkillId)
)

CREATE TABLE EmployeeSkills(
    EmployeeSkillId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeId),
    SkillId INT NOT NULL FOREIGN KEY REFERENCES Skills(SkillId),
    CurrentLevel INT NOT NULL CHECK (CurrentLevel BETWEEN 1 AND 5),
    LastUpdated DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UNIQUE (EmployeeId, SkillId)
)

CREATE TABLE Courses(
    CourseId INT IDENTITY(1,1) PRIMARY KEY,
    CourseTitle VARCHAR(100) NOT NULL UNIQUE,
    SeatLimit INT NOT NULL CHECK (SeatLimit > 0),
    DurationHours INT NOT NULL CHECK (DurationHours > 0),
    CourseFee DECIMAL(10,2) NOT NULL DEFAULT 0.00 CHECK (CourseFee >= 0)
 )


 CREATE TABLE CourseSkills(
    CourseSkillId INT IDENTITY(1,1) PRIMARY KEY,
    CourseId INT NOT NULL FOREIGN KEY REFERENCES Courses(CourseId),
    SkillId INT NOT NULL FOREIGN KEY REFERENCES Skills(SkillId),
    TargetLevel INT NOT NULL CHECK (TargetLevel BETWEEN 1 AND 5),
    UNIQUE (CourseId,SkillId)
 )

 CREATE TABLE Enrolments(
    EnrolmentId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeId),
    CourseId INT NOT NULL FOREIGN KEY REFERENCES Courses(CourseId),
    Status VARCHAR(20) NOT NULL CHECK (Status IN ('Waitlisted','Enrolled','Completed','Dropped')),
    EnrolledDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CompletedDate DATETIME2 NULL
 )

CREATE UNIQUE INDEX UQ_Enrolment_ActiveOrCompleted ON Enrolments(EmployeeId, CourseId)
WHERE Status IN ('Waitlisted', 'Enrolled', 'Completed');
