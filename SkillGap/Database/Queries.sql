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



INSERT INTO Roles (RoleName, Description) VALUES
('Junior Backend Developer', 'Builds APIs and database services using C# and SQL Server'),
('Senior Backend Developer', 'Designs scalable backend systems, testing, and cloud services'),
('Cloud DevOps Engineer',    'Manages containers, CI/CD pipelines, and Azure infrastructure'),
('Data Analyst',             'Analyzes business data using SQL Server and Power BI'),
('Full Stack Developer',     'Delivers end-to-end web applications and database backends');


INSERT INTO Skills (SkillName, Category) VALUES
('C# Programming',         'Programming'),
('SQL Server & T-SQL',     'Database'),
('ASP.NET Core',           'Web Framework'),
('Unit Testing (xUnit)',   'Quality'),
('Docker & Containers',    'DevOps'),
('Azure Fundamentals',     'Cloud'),
('Git & CI/CD',            'DevOps'),
('Power BI & Analytics',   'Data');


INSERT INTO Courses (CourseTitle, SeatLimit, DurationHours, CourseFee) VALUES
('C# & OOP Mastery',                   3, 24, 4999.00),
('SQL Server & T-SQL Bootcamp',        2, 20, 3999.00),
('ASP.NET Core & xUnit Testing',       4, 30, 5999.00),
('Docker & Azure Cloud Essentials',    2, 18, 5499.00),
('Data Analytics with SQL & Power BI', 5, 16, 3499.00);


INSERT INTO Employees (FullName, Email, Department, TargetRoleId) VALUES
('Aarav Sharma',   'aarav.sharma@company.com',   'Engineering', 1),
('Priya Nair',     'priya.nair@company.com',     'Engineering', 2),
('Rohan Verma',    'rohan.verma@company.com',    'Cloud Ops',   3),
('Sneha Iyer',     'sneha.iyer@company.com',     'Analytics',   4),
('Karthik Reddy',  'karthik.reddy@company.com',  'Engineering', 5),
('Meera Krishnan', 'meera.krishnan@company.com', 'Engineering', 2);


INSERT INTO RoleSkills (RoleId, SkillId, RequiredLevel) VALUES
(1, 1, 3), (1, 2, 3), (1, 4, 2),                       -- Junior Backend Dev
(2, 1, 5), (2, 2, 4), (2, 3, 4), (2, 4, 4),            -- Senior Backend Dev
(3, 5, 4), (3, 6, 4), (3, 7, 4),                       -- Cloud DevOps Engineer
(4, 2, 4), (4, 8, 4),                                  -- Data Analyst
(5, 1, 4), (5, 2, 3), (5, 3, 4), (5, 7, 3);            -- Full Stack Dev


INSERT INTO EmployeeSkills (EmployeeId, SkillId, CurrentLevel) VALUES
(1, 1, 3), (1, 2, 1),                      -- Aarav: C# 3, SQL 1 (missing Unit Testing)
(2, 1, 4), (2, 2, 3), (2, 3, 2),           -- Priya: needs higher levels + Unit Testing
(3, 5, 2), (3, 6, 3),                      -- Rohan: needs higher Docker/Azure + Git
(4, 2, 2), (4, 8, 3),                      -- Sneha: needs higher SQL & Power BI
(5, 1, 3), (5, 3, 3),                      -- Karthik: needs SQL & Git
(6, 1, 3), (6, 2, 2);                      -- Meera: needs higher skills for Senior Backend


INSERT INTO CourseSkills (CourseId, SkillId, TargetLevel) VALUES
(1, 1, 4),                                 -- C# & OOP Mastery -> C# Level 4
(2, 2, 4),                                 -- SQL Server Bootcamp -> SQL Server Level 4
(3, 3, 4), (3, 4, 4),                      -- ASP.NET Core & xUnit -> ASP.NET Core 4, xUnit 4
(4, 5, 4), (4, 6, 4), (4, 7, 3),           -- Docker & Azure -> Docker 4, Azure 4, Git 3
(5, 2, 4), (5, 8, 4);                      -- Data Analytics -> SQL Server 4, Power BI 4


INSERT INTO Enrolments (EmployeeId, CourseId, Status, EnrolledDate, CompletedDate) VALUES
(1, 1, 'Completed',  '2026-10-05', '2026-10-20'),
(1, 2, 'Enrolled',   '2026-11-01', NULL),
(1, 3, 'Enrolled',   '2026-11-10', NULL),
(2, 1, 'Completed',  '2026-10-02', '2026-10-18'),
(2, 2, 'Enrolled',   '2026-11-02', NULL),
(2, 4, 'Enrolled',   '2026-11-12', NULL),
(3, 2, 'Waitlisted', '2026-11-03', NULL),
(3, 4, 'Completed',  '2026-10-10', '2026-10-28'),
(3, 5, 'Enrolled',   '2026-11-15', NULL),
(4, 5, 'Completed',  '2026-10-12', '2026-10-26'),
(4, 2, 'Waitlisted', '2026-11-04', NULL),
(4, 1, 'Dropped',    '2026-10-08', NULL),
(5, 1, 'Enrolled',   '2026-11-08', NULL),
(5, 3, 'Completed',  '2026-10-15', '2026-11-01'),
(6, 3, 'Enrolled',   '2026-11-14', NULL),
(6, 4, 'Dropped',    '2026-10-20', NULL);

-- Supports R1 (Skill gap per employee against TargetRoleId)
CREATE VIEW vw_EmployeeSkillGap AS
SELECT
    e.EmployeeId,
    e.FullName,
    e.Department,
    r.RoleId AS TargetRoleId,
    r.RoleName AS TargetRoleName,
    s.SkillId,
    s.SkillName,
    rs.RequiredLevel,
    ISNULL(es.CurrentLevel, 0) AS CurrentLevel,
    CASE
        WHEN rs.RequiredLevel > ISNULL(es.CurrentLevel, 0)
        THEN rs.RequiredLevel - ISNULL(es.CurrentLevel, 0)
        ELSE 0
    END AS SkillGap
FROM Employees e
INNER JOIN Roles r ON e.TargetRoleId = r.RoleId
INNER JOIN RoleSkills rs ON r.RoleId = rs.RoleId
INNER JOIN Skills s ON rs.SkillId = s.SkillId
LEFT JOIN EmployeeSkills es ON e.EmployeeId = es.EmployeeId AND rs.SkillId = es.SkillId;


-- Supports R2 (Course enrolment & completion metrics)
CREATE VIEW vw_CourseCompletionSummary AS
SELECT
    c.CourseId,
    c.CourseTitle,
    c.SeatLimit,
    COUNT(en.EnrolmentId) AS TotalEnrolments,
    SUM(CASE WHEN en.Status = 'Completed'  THEN 1 ELSE 0 END) AS CompletedCount,
    SUM(CASE WHEN en.Status = 'Enrolled'   THEN 1 ELSE 0 END) AS EnrolledCount,
    SUM(CASE WHEN en.Status = 'Waitlisted' THEN 1 ELSE 0 END) AS WaitlistedCount,
    SUM(CASE WHEN en.Status = 'Dropped'    THEN 1 ELSE 0 END) AS DroppedCount
FROM Courses c
LEFT JOIN Enrolments en ON c.CourseId = en.CourseId
GROUP BY c.CourseId, c.CourseTitle, c.SeatLimit;


-- Transaction 1 (COMMIT): Employee 1 completes Course 2 -> updates Enrolments & EmployeeSkills
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE Enrolments
    SET Status = 'Completed',
        CompletedDate = SYSDATETIME()
    WHERE EmployeeId = 1
      AND CourseId = 2
      AND Status = 'Enrolled';

    IF @@ROWCOUNT = 0
        RAISERROR('Active Enrolled record not found for EmployeeId=1, CourseId=2.', 16, 1);

    -- Raise existing skill level if course TargetLevel is higher (BR3 & BR4)
    UPDATE es
    SET es.CurrentLevel = cs.TargetLevel,
        es.LastUpdated = SYSDATETIME()
    FROM EmployeeSkills es
    INNER JOIN CourseSkills cs ON es.SkillId = cs.SkillId
    WHERE es.EmployeeId = 1
      AND cs.CourseId = 2
      AND es.CurrentLevel < cs.TargetLevel;

    -- Insert new skill if the employee did not have it yet
    INSERT INTO EmployeeSkills (EmployeeId, SkillId, CurrentLevel, LastUpdated)
    SELECT 1, cs.SkillId, cs.TargetLevel, SYSDATETIME()
    FROM CourseSkills cs
    WHERE cs.CourseId = 2
      AND NOT EXISTS (
          SELECT 1
          FROM EmployeeSkills es
          WHERE es.EmployeeId = 1 AND es.SkillId = cs.SkillId
      );

    COMMIT TRANSACTION;
    PRINT 'COMMIT succeeded: Enrolment completed and EmployeeSkills upgraded.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    PRINT 'Transaction failed and rolled back: ' + ERROR_MESSAGE();
END CATCH;


-- Transaction 2 (ROLLBACK): Demonstrates atomicity when CHECK (1..5) fails (BR4)
BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE Enrolments
    SET Status = 'Completed',
        CompletedDate = SYSDATETIME()
    WHERE EmployeeId = 5
      AND CourseId = 1
      AND Status = 'Enrolled';

    -- Invalid skill level 6 violates CHECK (CurrentLevel BETWEEN 1 AND 5)
    UPDATE EmployeeSkills
    SET CurrentLevel = 6
    WHERE EmployeeId = 5 AND SkillId = 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    PRINT 'ROLLBACK succeeded (both updates undone): ' + ERROR_MESSAGE();
END CATCH;


-- R1: Skill gap per employee (uses vw_EmployeeSkillGap)
SELECT
    EmployeeId,
    FullName,
    Department,
    TargetRoleName,
    COUNT(SkillId) AS RequiredSkillsCount,
    SUM(CASE WHEN SkillGap > 0 THEN 1 ELSE 0 END) AS SkillsWithGapCount,
    SUM(SkillGap) AS TotalGapScore
FROM vw_EmployeeSkillGap
GROUP BY EmployeeId, FullName, Department, TargetRoleName
ORDER BY TotalGapScore DESC, FullName;

-- R2: Completion rate per course (excludes Dropped from active denominator, handles 0 safely)
SELECT
    CourseId,
    CourseTitle,
    SeatLimit,
    CompletedCount,
    EnrolledCount,
    WaitlistedCount,
    DroppedCount,
    CASE
        WHEN (CompletedCount + EnrolledCount + WaitlistedCount) = 0 THEN CAST(0.00 AS DECIMAL(5,2))
        ELSE CAST(
            (CompletedCount * 100.0) / (CompletedCount + EnrolledCount + WaitlistedCount)
            AS DECIMAL(5,2)
        )
    END AS CompletionRatePercent
FROM vw_CourseCompletionSummary
ORDER BY CompletionRatePercent DESC, CourseTitle;

-- R3: Skills most required across roles
SELECT
    s.SkillId,
    s.SkillName,
    s.Category,
    COUNT(DISTINCT rs.RoleId) AS RolesRequiringSkill,
    CAST(AVG(CAST(rs.RequiredLevel AS DECIMAL(4,2))) AS DECIMAL(4,2)) AS AvgRequiredLevel,
    MAX(rs.RequiredLevel) AS MaxRequiredLevel
FROM Skills s
INNER JOIN RoleSkills rs ON s.SkillId = rs.SkillId
GROUP BY s.SkillId, s.SkillName, s.Category
ORDER BY RolesRequiringSkill DESC, AvgRequiredLevel DESC, s.SkillName;