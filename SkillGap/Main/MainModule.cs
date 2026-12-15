using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Service;

namespace SkillGap.Main
{
    public class MainModule
    {
        private readonly IEmployeeService _employeeService;
        private readonly IRoleService _roleService;
        private readonly ISkillService _skillService;
        private readonly IRoleSkillService _roleSkillService;
        private readonly IEmployeeSkillService _employeeSkillService;
        private readonly ICourseService _courseService;
        private readonly ICourseSkillService _courseSkillService;
        private readonly IEnrolmentService _enrolmentService;
        private readonly ISkillGapService _skillGapService;
        private readonly IReportService _reportService;

        public MainModule()
            : this(
                new EmployeeService(),
                new RoleService(),
                new SkillService(),
                new RoleSkillService(),
                new EmployeeSkillService(),
                new CourseService(),
                new CourseSkillService(),
                new EnrolmentService(),
                new SkillGapService(),
                new ReportService())
        {
        }

        public MainModule(
            IEmployeeService employeeService,
            IRoleService roleService,
            ISkillService skillService,
            IRoleSkillService roleSkillService,
            IEmployeeSkillService employeeSkillService,
            ICourseService courseService,
            ICourseSkillService courseSkillService,
            IEnrolmentService enrolmentService,
            ISkillGapService skillGapService,
            IReportService reportService)
        {
            _employeeService = employeeService;
            _roleService = roleService;
            _skillService = skillService;
            _roleSkillService = roleSkillService;
            _employeeSkillService = employeeSkillService;
            _courseService = courseService;
            _courseSkillService = courseSkillService;
            _enrolmentService = enrolmentService;
            _skillGapService = skillGapService;
            _reportService = reportService;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==============================================");
                Console.WriteLine("  Skill-Gap & Upskilling Learning Platform");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Employee / User");
                Console.WriteLine("2. Manager");
                Console.WriteLine("3. L&D Admin");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option (1-4): ");

                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        ShowEmployeeMenu();
                        break;
                    case "2":
                        ShowManagerMenu();
                        break;
                    case "3":
                        ShowAdminMenu();
                        break;
                    case "4":
                        Console.WriteLine("\nExiting Skill-Gap & Upskilling Learning Platform. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
                        break;
                }
            }
        }

        private void ShowEmployeeMenu()
        {
            Employee? currentEmployee = null;
            bool back = false;

            while (!back)
            {
                string headerSuffix = currentEmployee != null ? $" ({currentEmployee.FullName})" : string.Empty;
                Console.WriteLine($"\n--- Employee / User Menu{headerSuffix} ---");
                Console.WriteLine("1. View Profile");
                Console.WriteLine("2. View My Skills");
                Console.WriteLine("3. View Skill Gap for a Target Role");
                Console.WriteLine("4. View Available Courses");
                Console.WriteLine("5. Enrol in a Course");
                Console.WriteLine("6. View My Enrolments");
                Console.WriteLine("7. View Learning History");
                Console.WriteLine("8. Drop a Course Enrolment");
                Console.WriteLine("9. Switch Employee ID");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            DisplayEmployeeProfile(currentEmployee.EmployeeId);
                        });
                        break;
                    case "2":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            DisplayEmployeeSkills(currentEmployee.EmployeeId);
                        });
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            RunSkillGapAnalysisForEmployee(currentEmployee.EmployeeId);
                        });
                        break;
                    case "4":
                        ExecuteSafely(DisplayAvailableCourses);
                        break;
                    case "5":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            EnrolEmployeeInCourse(currentEmployee.EmployeeId);
                        });
                        break;
                    case "6":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            DisplayEmployeeEnrolments(currentEmployee.EmployeeId);
                        });
                        break;
                    case "7":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            DisplayEmployeeLearningHistory(currentEmployee.EmployeeId);
                        });
                        break;
                    case "8":
                        ExecuteSafely(() =>
                        {
                            currentEmployee ??= PromptAndLoadEmployee();
                            DropEmployeeEnrolment(currentEmployee.EmployeeId);
                        });
                        break;
                    case "9":
                        ExecuteSafely(() =>
                        {
                            currentEmployee = PromptAndLoadEmployee();
                            Console.WriteLine($"Active employee switched to: {currentEmployee.FullName} (ID: {currentEmployee.EmployeeId})");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private Employee PromptAndLoadEmployee()
        {
            int employeeId = ReadInt("Enter your Employee ID: ");
            return _employeeService.GetEmployeeById(employeeId);
        }

        private void ShowManagerMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Manager Menu ---");
                Console.WriteLine("1. View All Employees");
                Console.WriteLine("2. View Employee Skills");
                Console.WriteLine("3. Analyze Employee Skill Gap");
                Console.WriteLine("4. View Skill Gap Report (R1)");
                Console.WriteLine("5. View Course Completion Report (R2)");
                Console.WriteLine("6. View Most Required Skills Report (R3)");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(DisplayAllEmployees);
                        break;
                    case "2":
                        ExecuteSafely(() =>
                        {
                            int employeeId = ReadInt("Enter Employee ID: ");
                            DisplayEmployeeSkills(employeeId);
                        });
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int employeeId = ReadInt("Enter Employee ID: ");
                            RunSkillGapAnalysisForEmployee(employeeId);
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            List<EmployeeSkillGapReport> rows = _reportService.GetEmployeeSkillGapReport();
                            ReportPrinter.PrintEmployeeSkillGapReport(rows);
                        });
                        break;
                    case "5":
                        ExecuteSafely(() =>
                        {
                            List<CourseCompletionReport> rows = _reportService.GetCourseCompletionReport();
                            ReportPrinter.PrintCourseCompletionReport(rows);
                        });
                        break;
                    case "6":
                        ExecuteSafely(() =>
                        {
                            List<MostRequiredSkillReport> rows = _reportService.GetMostRequiredSkillsReport();
                            ReportPrinter.PrintMostRequiredSkillsReport(rows);
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ShowAdminMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- L&D Admin Menu ---");
                Console.WriteLine("1. Manage Skills");
                Console.WriteLine("2. Manage Roles");
                Console.WriteLine("3. Map Skills to Roles");
                Console.WriteLine("4. Manage Courses");
                Console.WriteLine("5. Map Courses to Skills");
                Console.WriteLine("6. View & Manage Employees");
                Console.WriteLine("7. View Enrolments");
                Console.WriteLine("8. Mark Course Completion");
                Console.WriteLine("9. View Course Completion Report (R2)");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ManageSkillsMenu();
                        break;
                    case "2":
                        ManageRolesMenu();
                        break;
                    case "3":
                        ManageRoleSkillsMenu();
                        break;
                    case "4":
                        ManageCoursesMenu();
                        break;
                    case "5":
                        ManageCourseSkillsMenu();
                        break;
                    case "6":
                        ManageEmployeesMenu();
                        break;
                    case "7":
                        ManageEnrolmentsViewMenu();
                        break;
                    case "8":
                        ExecuteSafely(MarkCourseCompletionAction);
                        break;
                    case "9":
                        ExecuteSafely(() =>
                        {
                            List<CourseCompletionReport> rows = _reportService.GetCourseCompletionReport();
                            ReportPrinter.PrintCourseCompletionReport(rows);
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageSkillsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Manage Skills ---");
                Console.WriteLine("1. Add Skill");
                Console.WriteLine("2. View All Skills");
                Console.WriteLine("3. Update Skill");
                Console.WriteLine("4. Delete Skill");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() =>
                        {
                            string name = ReadText("Skill Name: ");
                            string category = ReadText("Category: ");
                            int id = _skillService.AddSkill(new Skill(0, name, category));
                            Console.WriteLine($"Skill added successfully with ID: {id}");
                        });
                        break;
                    case "2":
                        ExecuteSafely(DisplayAllSkills);
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Skill ID to update: ");
                            string name = ReadText("New Skill Name: ");
                            string category = ReadText("New Category: ");
                            bool updated = _skillService.UpdateSkill(new Skill(id, name, category));
                            Console.WriteLine(updated ? "Skill updated successfully." : "Skill was not updated.");
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Skill ID to delete: ");
                            bool deleted = _skillService.DeleteSkill(id);
                            Console.WriteLine(deleted ? "Skill deleted successfully." : "Skill could not be deleted.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageRolesMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Manage Roles ---");
                Console.WriteLine("1. Add Role");
                Console.WriteLine("2. View All Roles");
                Console.WriteLine("3. Update Role");
                Console.WriteLine("4. Delete Role");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() =>
                        {
                            string name = ReadText("Role Name: ");
                            string description = ReadText("Description (optional): ");
                            int id = _roleService.AddRole(new Role(0, name, description));
                            Console.WriteLine($"Role added successfully with ID: {id}");
                        });
                        break;
                    case "2":
                        ExecuteSafely(DisplayAllRoles);
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Role ID to update: ");
                            string name = ReadText("New Role Name: ");
                            string description = ReadText("New Description (optional): ");
                            bool updated = _roleService.UpdateRole(new Role(id, name, description));
                            Console.WriteLine(updated ? "Role updated successfully." : "Role was not updated.");
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Role ID to delete: ");
                            bool deleted = _roleService.DeleteRole(id);
                            Console.WriteLine(deleted ? "Role deleted successfully." : "Role could not be deleted.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageRoleSkillsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Map Skills to Roles ---");
                Console.WriteLine("1. Add Required Skill to Role");
                Console.WriteLine("2. View Required Skills for a Role");
                Console.WriteLine("3. Update Required Skill Level");
                Console.WriteLine("4. Remove Skill Requirement from Role");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() =>
                        {
                            DisplayAllRoles();
                            DisplayAllSkills();
                            int roleId = ReadInt("Role ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            int requiredLevel = ReadInt("Required Level (1-5): ");
                            int id = _roleSkillService.AddRoleSkill(new RoleSkill(0, roleId, skillId, requiredLevel));
                            Console.WriteLine($"Role-skill requirement mapped with ID: {id}");
                        });
                        break;
                    case "2":
                        ExecuteSafely(() =>
                        {
                            int roleId = ReadInt("Role ID: ");
                            List<RoleSkillDetail> details = _skillGapService.GetRequiredSkillsForRole(roleId);
                            Console.WriteLine($"\nRequired Skills for Role ID {roleId}:");
                            if (details.Count == 0)
                            {
                                Console.WriteLine("No skills mapped to this role yet.");
                                return;
                            }

                            foreach (RoleSkillDetail d in details)
                            {
                                Console.WriteLine($"  Skill {d.SkillId}: {d.SkillName} ({d.Category}) - Required Level: {d.RequiredLevel}");
                            }
                        });
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int roleId = ReadInt("Role ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            int requiredLevel = ReadInt("New Required Level (1-5): ");
                            bool updated = _roleSkillService.UpdateRoleSkill(new RoleSkill(0, roleId, skillId, requiredLevel));
                            Console.WriteLine(updated ? "Required skill level updated." : "Mapping was not updated.");
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            int roleId = ReadInt("Role ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            bool removed = _roleSkillService.RemoveRoleSkill(roleId, skillId);
                            Console.WriteLine(removed ? "Skill requirement removed." : "Mapping was not removed.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageCoursesMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Manage Courses ---");
                Console.WriteLine("1. Add Course");
                Console.WriteLine("2. View All Courses");
                Console.WriteLine("3. Update Course");
                Console.WriteLine("4. Delete Course");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() =>
                        {
                            string title = ReadText("Course Title: ");
                            int seatLimit = ReadInt("Seat Limit: ");
                            int durationHours = ReadInt("Duration (Hours): ");
                            decimal fee = ReadDecimal("Course Fee: ");
                            int id = _courseService.AddCourse(new Course(0, title, seatLimit, durationHours, fee));
                            Console.WriteLine($"Course added successfully with ID: {id}");
                        });
                        break;
                    case "2":
                        ExecuteSafely(DisplayAllCourses);
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Course ID to update: ");
                            string title = ReadText("New Course Title: ");
                            int seatLimit = ReadInt("New Seat Limit: ");
                            int durationHours = ReadInt("New Duration (Hours): ");
                            decimal fee = ReadDecimal("New Course Fee: ");
                            bool updated = _courseService.UpdateCourse(new Course(id, title, seatLimit, durationHours, fee));
                            Console.WriteLine(updated ? "Course updated successfully." : "Course was not updated.");
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Course ID to delete: ");
                            bool deleted = _courseService.DeleteCourse(id);
                            Console.WriteLine(deleted ? "Course deleted successfully." : "Course could not be deleted.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageCourseSkillsMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- Map Courses to Skills ---");
                Console.WriteLine("1. Map Skill to Course");
                Console.WriteLine("2. View Skills Covered by a Course");
                Console.WriteLine("3. Remove Course-Skill Mapping");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() =>
                        {
                            DisplayAllCourses();
                            DisplayAllSkills();
                            int courseId = ReadInt("Course ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            int targetLevel = ReadInt("Target Skill Level Taught (1-5): ");
                            int id = _courseSkillService.AddCourseSkill(new CourseSkill(0, courseId, skillId, targetLevel));
                            Console.WriteLine($"Course-skill mapping created with ID: {id}");
                        });
                        break;
                    case "2":
                        ExecuteSafely(() =>
                        {
                            int courseId = ReadInt("Course ID: ");
                            List<CourseSkill> mappings = _courseSkillService.GetCourseSkillsByCourseId(courseId);
                            Console.WriteLine($"\nSkills mapped to Course ID {courseId}:");
                            if (mappings.Count == 0)
                            {
                                Console.WriteLine("No skills mapped to this course yet.");
                                return;
                            }

                            foreach (CourseSkill cs in mappings)
                            {
                                Skill skill = _skillService.GetSkillById(cs.SkillId);
                                Console.WriteLine($"  Skill {cs.SkillId}: {skill.SkillName} -> Target Level {cs.TargetLevel}");
                            }
                        });
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int courseId = ReadInt("Course ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            bool removed = _courseSkillService.RemoveCourseSkill(courseId, skillId);
                            Console.WriteLine(removed ? "Course-skill mapping removed." : "Mapping was not removed.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageEmployeesMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- View & Manage Employees ---");
                Console.WriteLine("1. View All Employees");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Assign Initial Skill to Employee");
                Console.WriteLine("5. Update Employee Skill Manually (Tests BR3)");
                Console.WriteLine("6. Delete Employee");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(DisplayAllEmployees);
                        break;
                    case "2":
                        ExecuteSafely(() =>
                        {
                            string fullName = ReadText("Full Name: ");
                            string email = ReadText("Email: ");
                            string department = ReadText("Department: ");
                            DisplayAllRoles();
                            int? targetRoleId = ReadOptionalInt("Target Role ID (press Enter to skip): ");
                            int id = _employeeService.AddEmployee(new Employee(0, fullName, email, department, targetRoleId));
                            Console.WriteLine($"Employee added successfully with ID: {id}");
                        });
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Employee ID to update: ");
                            string fullName = ReadText("New Full Name: ");
                            string email = ReadText("New Email: ");
                            string department = ReadText("New Department: ");
                            int? targetRoleId = ReadOptionalInt("New Target Role ID (press Enter to clear): ");
                            bool updated = _employeeService.UpdateEmployee(new Employee(id, fullName, email, department, targetRoleId));
                            Console.WriteLine(updated ? "Employee updated successfully." : "Employee was not updated.");
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            DisplayAllSkills();
                            int employeeId = ReadInt("Employee ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            int level = ReadInt("Initial Skill Level (1-5): ");
                            int id = _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, employeeId, skillId, level, DateTime.Now));
                            Console.WriteLine($"Initial skill assigned with ID: {id}");
                        });
                        break;
                    case "5":
                        ExecuteSafely(() =>
                        {
                            int employeeId = ReadInt("Employee ID: ");
                            int skillId = ReadInt("Skill ID: ");
                            int level = ReadInt("New Skill Level (1-5): ");
                            bool updated = _employeeSkillService.UpdateEmployeeSkill(
                                new EmployeeSkill(0, employeeId, skillId, level, DateTime.Now),
                                isFromCourseCompletion: false);
                            Console.WriteLine(updated ? "Employee skill updated." : "No changes made.");
                        });
                        break;
                    case "6":
                        ExecuteSafely(() =>
                        {
                            int id = ReadInt("Employee ID to delete: ");
                            bool deleted = _employeeService.DeleteEmployee(id);
                            Console.WriteLine(deleted ? "Employee deleted successfully." : "Employee could not be deleted.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void ManageEnrolmentsViewMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n--- View Enrolments ---");
                Console.WriteLine("1. View All Enrolments");
                Console.WriteLine("2. View Enrolments by Course");
                Console.WriteLine("3. View Waitlisted Enrolments for a Course");
                Console.WriteLine("4. Promote Next Waitlisted Employee");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        ExecuteSafely(() => PrintEnrolmentList(_enrolmentService.GetAllEnrolments(), "All Enrolments"));
                        break;
                    case "2":
                        ExecuteSafely(() =>
                        {
                            int courseId = ReadInt("Course ID: ");
                            PrintEnrolmentList(_enrolmentService.GetEnrolmentsByCourseId(courseId), $"Enrolments for Course ID {courseId}");
                        });
                        break;
                    case "3":
                        ExecuteSafely(() =>
                        {
                            int courseId = ReadInt("Course ID: ");
                            PrintEnrolmentList(_enrolmentService.GetWaitlistedEnrolmentsByCourseId(courseId), $"Waitlist for Course ID {courseId}");
                        });
                        break;
                    case "4":
                        ExecuteSafely(() =>
                        {
                            int courseId = ReadInt("Course ID: ");
                            Enrolment? promoted = _enrolmentService.PromoteNextWaitlisted(courseId);
                            Console.WriteLine(promoted != null
                                ? $"Promoted Enrolment ID {promoted.EnrolmentId} (Employee ID {promoted.EmployeeId}) to Enrolled."
                                : "No waitlisted employees found for this course.");
                        });
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        private void DisplayEmployeeProfile(int employeeId)
        {
            Employee emp = _employeeService.GetEmployeeById(employeeId);
            string targetRoleDisplay = "Not Assigned";
            if (emp.TargetRoleId.HasValue)
            {
                Role role = _roleService.GetRoleById(emp.TargetRoleId.Value);
                targetRoleDisplay = $"{role.RoleName} (ID: {role.RoleId})";
            }

            Console.WriteLine("\n=== Employee Profile ===");
            Console.WriteLine($"Employee ID : {emp.EmployeeId}");
            Console.WriteLine($"Full Name   : {emp.FullName}");
            Console.WriteLine($"Email       : {emp.Email}");
            Console.WriteLine($"Department  : {emp.Department}");
            Console.WriteLine($"Target Role : {targetRoleDisplay}");
        }

        private void DisplayEmployeeSkills(int employeeId)
        {
            List<EmployeeSkillDetail> skills = _skillGapService.GetEmployeeCurrentSkills(employeeId);
            Console.WriteLine($"\n=== Current Skills (Employee ID {employeeId}) ===");
            if (skills.Count == 0)
            {
                Console.WriteLine("No skills recorded for this employee yet.");
                return;
            }

            Console.WriteLine($"{"ID",-4} {"Skill Name",-25} {"Category",-15} {"Level",-6} {"Last Updated",-20}");
            Console.WriteLine(new string('-', 74));
            foreach (EmployeeSkillDetail s in skills)
            {
                Console.WriteLine(
                    $"{s.SkillId,-4} {s.SkillName,-25} {s.Category,-15} {s.CurrentLevel,-6} {s.LastUpdated:yyyy-MM-dd HH:mm}");
            }
        }

        private void RunSkillGapAnalysisForEmployee(int employeeId)
        {
            DisplayAllRoles();
            int targetRoleId = ReadInt("Enter Target Role ID: ");
            SkillGapAnalysisResult result = _skillGapService.AnalyzeSkillGap(employeeId, targetRoleId);

            Console.WriteLine($"\n=== Skill Gap Analysis: {result.EmployeeName} -> {result.TargetRoleName} ===");
            if (result.SkillDetails.Count == 0)
            {
                Console.WriteLine("No required skills are mapped for this target role yet.");
                return;
            }

            Console.WriteLine($"{"Skill",-25} {"Category",-15} {"Required",-9} {"Current",-8} {"Gap",-5}");
            Console.WriteLine(new string('-', 66));
            foreach (SkillGapDetail item in result.SkillDetails)
            {
                Console.WriteLine(
                    $"{item.SkillName,-25} {item.Category,-15} {item.RequiredLevel,-9} {item.CurrentLevel,-8} {item.GapScore,-5}");
            }

            Console.WriteLine(new string('-', 66));
            Console.WriteLine($"Total Skill Gap Score: {result.TotalGapScore}");

            if (result.SkillsNeedingImprovement.Count == 0)
            {
                Console.WriteLine("No skill gaps! Employee meets or exceeds all requirements for this role.");
            }
            else
            {
                Console.WriteLine("Skills needing improvement:");
                foreach (SkillGapDetail need in result.SkillsNeedingImprovement)
                {
                    Console.WriteLine($"  - {need.SkillName}: need +{need.GapScore} level(s)");
                }
            }
        }

        private void DisplayAvailableCourses()
        {
            PrintCourseList(
                _courseService.GetAvailableCourses(),
                "Available Courses (Open Seats)",
                "No courses currently have open seats (new enrolments will be waitlisted).");
        }

        private void EnrolEmployeeInCourse(int employeeId)
        {
            DisplayAllCourses();
            int courseId = ReadInt("Enter Course ID to enrol in: ");
            Enrolment enrolment = _enrolmentService.EnrolEmployee(employeeId, courseId);
            Console.WriteLine(
                $"Enrolment created! Enrolment ID: {enrolment.EnrolmentId} | Status: {enrolment.Status}");
        }

        private void DisplayEmployeeEnrolments(int employeeId)
        {
            List<Enrolment> enrolments = _enrolmentService.GetEnrolmentsByEmployeeId(employeeId);
            PrintEnrolmentList(enrolments, $"Enrolments for Employee ID {employeeId}");
        }

        private void DisplayEmployeeLearningHistory(int employeeId)
        {
            List<Enrolment> enrolments = _enrolmentService.GetEnrolmentsByEmployeeId(employeeId);
            List<Enrolment> completed = new List<Enrolment>();
            foreach (Enrolment e in enrolments)
            {
                if (string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    completed.Add(e);
                }
            }

            PrintEnrolmentList(completed, $"Learning History (Completed Courses) for Employee ID {employeeId}");
        }

        private void DropEmployeeEnrolment(int employeeId)
        {
            DisplayEmployeeEnrolments(employeeId);
            int enrolmentId = ReadInt("Enter Enrolment ID to drop: ");
            Enrolment enrolment = _enrolmentService.GetEnrolmentById(enrolmentId);
            if (enrolment.EmployeeId != employeeId)
            {
                throw new BusinessRuleException("You can only drop your own enrolments.");
            }

            bool dropped = _enrolmentService.DropEnrolment(enrolmentId);
            Console.WriteLine(dropped
                ? "Enrolment dropped successfully (any open seat automatically promotes the next waitlisted employee)."
                : "Enrolment could not be dropped.");
        }

        private void MarkCourseCompletionAction()
        {
            PrintEnrolmentList(_enrolmentService.GetAllEnrolments(), "Current Enrolments");
            int enrolmentId = ReadInt("Enter Enrolment ID to mark as Completed: ");
            bool completed = _enrolmentService.MarkCourseCompleted(enrolmentId);
            Console.WriteLine(completed
                ? "Course marked as Completed and employee skill levels upgraded!"
                : "Course completion could not be recorded.");
        }

        private void DisplayAllEmployees()
        {
            List<Employee> employees = _employeeService.GetAllEmployees();
            Console.WriteLine("\n=== All Employees ===");
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
                return;
            }

            Console.WriteLine($"{"ID",-4} {"Name",-20} {"Email",-28} {"Department",-14} {"TargetRoleId",-12}");
            Console.WriteLine(new string('-', 82));
            foreach (Employee e in employees)
            {
                string roleText = e.TargetRoleId.HasValue ? e.TargetRoleId.Value.ToString() : "None";
                Console.WriteLine($"{e.EmployeeId,-4} {e.FullName,-20} {e.Email,-28} {e.Department,-14} {roleText,-12}");
            }
        }

        private void DisplayAllRoles()
        {
            List<Role> roles = _roleService.GetAllRoles();
            Console.WriteLine("\n=== Roles ===");
            if (roles.Count == 0)
            {
                Console.WriteLine("No roles found.");
                return;
            }

            foreach (Role r in roles)
            {
                Console.WriteLine($"  {r.RoleId}. {r.RoleName} — {r.Description ?? "No description"}");
            }
        }

        private void DisplayAllSkills()
        {
            List<Skill> skills = _skillService.GetAllSkills();
            Console.WriteLine("\n=== Skills ===");
            if (skills.Count == 0)
            {
                Console.WriteLine("No skills found.");
                return;
            }

            foreach (Skill s in skills)
            {
                Console.WriteLine($"  {s.SkillId}. {s.SkillName} [{s.Category}]");
            }
        }

        private void DisplayAllCourses()
        {
            PrintCourseList(_courseService.GetAllCourses(), "Courses", "No courses found.");
        }

        private static void PrintCourseList(List<Course> courses, string heading, string emptyMessage)
        {
            Console.WriteLine($"\n=== {heading} ===");
            if (courses.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            Console.WriteLine($"{"ID",-4} {"Title",-36} {"Seats",-6} {"Hours",-6} {"Fee",10}");
            Console.WriteLine(new string('-', 66));
            foreach (Course c in courses)
            {
                Console.WriteLine($"{c.CourseId,-4} {c.CourseTitle,-36} {c.SeatLimit,-6} {c.DurationHours,-6} {c.CourseFee,10:C}");
            }
        }

        private void PrintEnrolmentList(List<Enrolment> enrolments, string heading)
        {
            Console.WriteLine($"\n=== {heading} ===");
            if (enrolments.Count == 0)
            {
                Console.WriteLine("No enrolment records found.");
                return;
            }

            Console.WriteLine($"{"ID",-4} {"EmpId",-6} {"CourseId",-9} {"Status",-12} {"Enrolled",-12} {"Completed",-12}");
            Console.WriteLine(new string('-', 62));
            foreach (Enrolment e in enrolments)
            {
                string completedText = e.CompletedDate.HasValue ? e.CompletedDate.Value.ToString("yyyy-MM-dd") : "-";
                Console.WriteLine(
                    $"{e.EnrolmentId,-4} {e.EmployeeId,-6} {e.CourseId,-9} {e.Status,-12} {e.EnrolledDate:yyyy-MM-dd}   {completedText,-12}");
            }
        }

        private static void ExecuteSafely(Action action)
        {
            try
            {
                action();
            }
            catch (DuplicateEnrolmentException ex)
            {
                Console.WriteLine($"\n[Duplicate Enrolment] {ex.Message}");
            }
            catch (InvalidSkillLevelException ex)
            {
                Console.WriteLine($"\n[Invalid Skill Level] {ex.Message}");
            }
            catch (SkillUpdateNotAllowedException ex)
            {
                Console.WriteLine($"\n[Skill Rule Violation] {ex.Message}");
            }
            catch (RecordNotFoundException ex)
            {
                Console.WriteLine($"\n[Not Found] {ex.Message}");
            }
            catch (ValidationException ex)
            {
                Console.WriteLine($"\n[Validation Error] {ex.Message}");
            }
            catch (BusinessRuleException ex)
            {
                Console.WriteLine($"\n[Business Rule] {ex.Message}");
            }
            catch (SkillGapException ex)
            {
                Console.WriteLine($"\n[Application Error] {ex.Message}");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"\n[Database Error] Could not complete database operation: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Unexpected Error] {ex.Message}");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Please enter a valid integer.");
            }
        }

        private static int? ReadOptionalInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input))
                {
                    return null;
                }

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Enter a valid integer or press Enter to skip.");
            }
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (decimal.TryParse(input, out decimal value))
                {
                    return value;
                }

                Console.WriteLine("Invalid amount. Please enter a valid decimal number.");
            }
        }

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }
    }
}
