# Skill-Gap and Upskilling Learning Platform

A database-backed, layered **C# (.NET 10)** console application built with **Microsoft SQL Server (T-SQL)** for the Hexaware Final Capstone. The platform enables **Employees**, **Managers**, and **L&D Admins** to manage role skill requirements, track employee skill levels, analyze skill gaps, enrol in courses with seat-limit and waitlist handling, and automatically upgrade employee skills upon course completion.

---

## Documentation & Project Tracking

* **Confluence Documentation:** [Skill Gap - Confluence Space](https://poojanas.atlassian.net/wiki/x/rgAr)
* **Agile Delivery Timeline:** `26/11/2026` – `17/12/2026` (3 Sprints across 16 working days)
  * **Sprint 1 (`26/11/2026` – `02/12/2026`):** Database and Domain Model
  * **Sprint 2 (`03/12/2026` – `10/12/2026`):** Data Access and Business Logic
  * **Sprint 3 (`11/12/2026` – `17/12/2026`):** Application, Testing and Delivery

---

## Technology Stack

| Component | Technology |
| :--- | :--- |
| **Application Type** | Console Application (`.NET 10`, C# 12+) |
| **Database** | Microsoft SQL Server (T-SQL) |
| **Database Driver** | ADO.NET (`Microsoft.Data.SqlClient` v8.0.0) |
| **Configuration** | `appsettings.json` (`Microsoft.Extensions.Configuration.Json`) |
| **Unit Testing** | `NUnit` v5.0.0 + `Moq` v4.21.0 |

---

## Project Structure

```text
SkillGap/
├── SkillGap.slnx                          # Visual Studio / .NET solution file
├── README.md                              # Project documentation
├── Screenshots/
│   ├── App/                               # Console app, reports & ER diagram screenshots
│   └── JIRA/                              # Jira Backlog & Sprint board screenshots
├── SkillGap/                              # Main console application
│   ├── Program.cs                         # Application entry point
│   ├── appsettings.json                   # SQL Server connection string configuration
│   ├── Database/
│   │   └── Queries.sql                    # T-SQL schema, seed data, views, transactions & reports
│   ├── Entity/                            # Domain entities & report DTOs (no business logic)
│   ├── Dao/                               # DAO interfaces (I*Dao) & parameterised SQL implementations
│   ├── Service/                           # Service interfaces (I*Service) & business rule enforcement
│   ├── Exception/                         # Custom SkillGapException hierarchy
│   ├── Util/                              # PropertyUtil & DBConnection helper
│   └── Main/                              # MainModule, ReportPrinter & ConsoleColorHelper
└── SkillGap.Tests/                        # NUnit + Moq unit test project
    ├── BusinessRuleTests.cs               # TC01–TC04 (BR1–BR4)
    ├── CoreLogicAndReportsTests.cs        # TC05–TC06 (Lifecycle, Gap Score, R1–R3)
    ├── ValidationAndExceptionTests.cs     # TC07–TC08 (RecordNotFound & Validation)
    └── ServiceCrudAndWorkflowTests.cs     # Service-layer CRUD & workflow coverage tests
```

---

## Database Design & Setup

### Entity-Relationship Overview (3NF)

```mermaid
erDiagram
    Roles ||--o{ Employees : "target role"
    Roles ||--o{ RoleSkills : requires
    Skills ||--o{ RoleSkills : "required in"
    Employees ||--o{ EmployeeSkills : possesses
    Skills ||--o{ EmployeeSkills : "held by"
    Courses ||--o{ CourseSkills : teaches
    Skills ||--o{ CourseSkills : "taught in"
    Employees ||--o{ Enrolments : enrols
    Courses ||--o{ Enrolments : receives
```

### Setup Steps (SQL Server)
1. Open **SQL Server Management Studio (SSMS)** or Azure Data Studio and connect to your SQL Server instance.
2. Open and execute [`SkillGap/Database/Queries.sql`](SkillGap/Database/Queries.sql). This script:
   * Creates database `SkillGapDB` and all **8 normalized tables** (`Roles`, `Skills`, `Employees`, `RoleSkills`, `EmployeeSkills`, `Courses`, `CourseSkills`, `Enrolments`) with primary keys, foreign keys, `UNIQUE`, `NOT NULL`, `CHECK` constraints (`1..5` skill levels), and the filtered unique index `UQ_Enrolment_ActiveOrCompleted`.
   * Inserts sample data (**5** Roles, **8** Skills, **5** Courses, **6** Employees, mappings, and **16** Enrolments).
   * Creates SQL views `vw_EmployeeSkillGap` (supports **R1**) and `vw_CourseCompletionSummary` (supports **R2**).
   * Demonstrates explicit multi-table transactions with `COMMIT` (course completion + skill upgrade) and `ROLLBACK` (`CHECK` constraint failure rollback).
   * Includes analytical queries for **R1** (Skill gap per employee), **R2** (Completion rate per course), and **R3** (Skills most required across roles).
3. Update [`SkillGap/appsettings.json`](SkillGap/appsettings.json) with your SQL Server instance name if different:
   ```json
   {
       "ConnectionStrings": {
           "SkillGapDB": "Server=YOUR_SERVER_NAME;Database=SkillGapDB;Trusted_Connection=True;TrustServerCertificate=True;"
       }
   }
   ```

---

## How to Build, Run & Test

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* Microsoft SQL Server (LocalDB / Express / Developer)

### Build the Solution
```powershell
dotnet build SkillGap.slnx
```

### Run the Console Application
```powershell
dotnet run --project SkillGap/SkillGap.csproj
```

### Run Unit Tests & Coverage Report
```powershell
dotnet test
```
The test suite contains **54 total test cases** using **NUnit 5** and **Moq** (in `Arrange / Act / Assert.That()` format), covering `TC01`–`TC08`, demo scenarios `A1`–`A2`, and Service-layer workflows independently of a live database.

To generate the **Coverlet + ReportGenerator** code coverage reports:
```powershell
dotnet tool install --global dotnet-reportgenerator-globaltool
dotnet test --coverlet --coverlet-output-format cobertura

# Full project coverage report
reportgenerator -reports:"**/coverage.cobertura.*.xml" -targetdir:"coverage-report" -reporttypes:"Html;TextSummary"

# Service-layer coverage report
reportgenerator -reports:"**/coverage.cobertura.*.xml" -targetdir:"coverage-report-service" -reporttypes:"Html;TextSummary" -classfilters:"+SkillGap.Service.*"

start coverage-report-service\index.html
```

---

## Functionalities, Business Rules & Demo Scenarios

### Key Functionalities (`FR1`–`FR5`) & Reports (`R1`–`R3`)
* **FR1:** Manage Skills, Roles, and Role-Skill required levels (`1–5`).
* **FR2:** Manage Employees and Employee current skill levels.
* **FR3:** Calculate and display the Skill Gap between an employee and a target role (`SUM(MAX(0, RequiredLevel - CurrentLevel))`).
* **FR4:** Manage Courses (`decimal` `CourseFee`), Course-Skill mappings, and Employee Enrolments with `SeatLimit` checks.
* **FR5:** Record Course Completion and automatically raise employee skill levels to the course's `TargetLevel`.
* **Reports:**
  * **R1:** Skill gap per employee
  * **R2:** Completion rate per course
  * **R3:** Most required skills across roles

### Business Rules (`BR1`–`BR4`) & Custom Exceptions
* **BR1:** When active `Enrolled` count reaches `SeatLimit`, new enrolments enter `Waitlisted` status. *(Optional Extra 4.8 also implemented: dropping an `Enrolled` employee automatically promotes the earliest `Waitlisted` employee.)*
* **BR2:** Duplicate active/completed enrolments for the same `(EmployeeId, CourseId)` throw `DuplicateEnrolmentException`.
* **BR3:** Employee skill levels cannot be manually increased outside course completion (`SkillUpdateNotAllowedException`).
* **BR4:** Skill levels outside `1–5` throw `InvalidSkillLevelException`.
* **Missing Records & Input Validation:** Throw `RecordNotFoundException` and `ValidationException`, handled gracefully in `MainModule` so the console menu never crashes.

### Demo Scenarios (`A1` & `A2`)
* **Scenario A1 (Waitlist & Duplicate Refusal):** Enrol an employee into a full course (e.g., `SeatLimit` reached) → status becomes `Waitlisted`; attempt to enrol the same employee again → refused with `DuplicateEnrolmentException`.
* **Scenario A2 (Gap Analysis & Reduction on Completion):** Run gap analysis for an employee's target role → lists missing/under-levelled skills and total gap score; L&D Admin marks a mapped course `Completed` → re-running gap analysis shows raised skill level and reduced gap score.

---

## Screenshots

### Jira Board & Sprint Planning
| Backlog (Sprints 1 & 2) | Backlog (Sprint 3 & Epics) |
| :---: | :---: |
| ![Jira Backlog 1](Screenshots/JIRA/Backlog%201.png) | ![Jira Backlog 2](Screenshots/JIRA/Backlog%202.png) |

| Sprint 1 Board | Sprint 2 Board | Sprint 3 Board |
| :---: | :---: | :---: |
| ![Sprint 1](Screenshots/JIRA/Sprint%201.png) | ![Sprint 2](Screenshots/JIRA/Sprint%202.png) | ![Sprint 3](Screenshots/JIRA/Sprint%203.png) |

### Application & Database

| Main Menu | Demo A1: Waitlist & Duplicate Refusal (`BR1`, `BR2`) |
| :---: | :---: |
| ![Main Menu](Screenshots/App/MainMenu.png) | ![Waitlist and Duplicate Refusal](Screenshots/App/Waitlist.png) |

| Skill Gap Report (`R1`) | Course Completion (`R2`) & Most Required Skills (`R3`) |
| :---: | :---: |
| ![Report R1](Screenshots/App/R1.png) | ![Reports R2 and R3](Screenshots/App/R2_R3.png) |

#### Database ER Diagram (3NF)
![ER Diagram](Screenshots/App/ER%20Diagram.png)

### Unit Testing & Code Coverage

Commands used to run tests and generate the Coverlet Cobertura coverage report:
```powershell
dotnet test --coverlet --coverlet-output-format cobertura
reportgenerator -reports:"**/coverage.cobertura.*.xml" -targetdir:"coverage-report-service" -reporttypes:"Html;TextSummary" -classfilters:"+SkillGap.Service.*"
start coverage-report-service\index.html
```

| Test Explorer (`54 / 54` Passed) | Service-Layer Coverage Report (`65.4%` Line / `68.4%` Branch) |
| :---: | :---: |
| ![Test Explorer (54 Passed)](Screenshots/App/Test%20case.png) | ![Coverage Report](Screenshots/App/Coverage%20Report.png) |
