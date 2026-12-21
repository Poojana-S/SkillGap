using Microsoft.Data.SqlClient;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Service;

namespace SkillGap.Main
{
    public class MainModule
    {
        #region Fields & Constructors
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
        #endregion

        #region Main Menu Loop
        public void Run()
        {
            bool running = true;

            while (running)
            {
                ConsoleColorHelper.WriteHeading("\n==============================================");
                ConsoleColorHelper.WriteHeading("  Skill-Gap & Upskilling Learning Platform");
                ConsoleColorHelper.WriteHeading("==============================================");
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
                        ConsoleColorHelper.WriteSuccess("\nExiting Skill-Gap & Upskilling Learning Platform. Goodbye!");
                        running = false;
                        break;
                    default:
                        ConsoleColorHelper.WriteError("Invalid choice. Please enter 1, 2, 3, or 4.");
                        break;
                }
            }
        }
        #endregion

        #region Employee Menu
        private void ShowEmployeeMenu()
        {
            Employee? currentEmployee = null;
            bool back = false;

            while (!back)
            {
                string headerSuffix = currentEmployee != null ? $" ({currentEmployee.FullName})" : string.Empty;
                ConsoleColorHelper.WriteHeading($"\n--- Employee / User Menu{headerSuffix} ---");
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

                try
                {
                    switch (choice)
                    {
                        case "1":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            DisplayEmployeeProfile(currentEmployee.EmployeeId);
                            break;
                        case "2":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            DisplayEmployeeSkills(currentEmployee.EmployeeId);
                            break;
                        case "3":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            RunSkillGapAnalysisForEmployee(currentEmployee.EmployeeId);
                            break;
                        case "4":
                            DisplayAvailableCourses();
                            break;
                        case "5":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            EnrolEmployeeInCourse(currentEmployee.EmployeeId);
                            break;
                        case "6":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            DisplayEmployeeEnrolments(currentEmployee.EmployeeId);
                            break;
                        case "7":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            DisplayEmployeeLearningHistory(currentEmployee.EmployeeId);
                            break;
                        case "8":
                            if (currentEmployee == null)
                            {
                                currentEmployee = PromptAndLoadEmployee();
                            }
                            DropEmployeeEnrolment(currentEmployee.EmployeeId);
                            break;
                        case "9":
                            currentEmployee = PromptAndLoadEmployee();
                            ConsoleColorHelper.WriteSuccess($"Active employee switched to: {currentEmployee.FullName} (ID: {currentEmployee.EmployeeId})");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private Employee PromptAndLoadEmployee()
        {
            int employeeId = ReadInt("Enter your Employee ID: ");
            return _employeeService.GetEmployeeById(employeeId);
        }
        #endregion

        #region Manager Menu
        private void ShowManagerMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- Manager Menu ---");
                Console.WriteLine("1. View All Employees");
                Console.WriteLine("2. View Employee Skills");
                Console.WriteLine("3. Analyze Employee Skill Gap");
                Console.WriteLine("4. View Skill Gap Report (R1)");
                Console.WriteLine("5. View Course Completion Report (R2)");
                Console.WriteLine("6. View Most Required Skills Report (R3)");
                Console.WriteLine("0. Back to Main Menu");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DisplayAllEmployees();
                            break;
                        case "2":
                            DisplayAllEmployees();
                            int empIdForSkills = ReadInt("Enter Employee ID: ");
                            DisplayEmployeeSkills(empIdForSkills);
                            break;
                        case "3":
                            DisplayAllEmployees();
                            int empIdForGap = ReadInt("Enter Employee ID: ");
                            RunSkillGapAnalysisForEmployee(empIdForGap);
                            break;
                        case "4":
                            List<EmployeeSkillGapReport> gapRows = _reportService.GetEmployeeSkillGapReport();
                            ReportPrinter.PrintEmployeeSkillGapReport(gapRows);
                            break;
                        case "5":
                            List<CourseCompletionReport> completionRows = _reportService.GetCourseCompletionReport();
                            ReportPrinter.PrintCourseCompletionReport(completionRows);
                            break;
                        case "6":
                            List<MostRequiredSkillReport> skillRows = _reportService.GetMostRequiredSkillsReport();
                            ReportPrinter.PrintMostRequiredSkillsReport(skillRows);
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }
        #endregion

        #region Admin Menu
        private void ShowAdminMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- L&D Admin Menu ---");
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

                try
                {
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
                            MarkCourseCompletionAction();
                            break;
                        case "9":
                            List<CourseCompletionReport> rows = _reportService.GetCourseCompletionReport();
                            ReportPrinter.PrintCourseCompletionReport(rows);
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }
        #endregion

        #region Admin Sub-Menus
        private void ManageSkillsMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- Manage Skills ---");
                Console.WriteLine("1. Add Skill");
                Console.WriteLine("2. View All Skills");
                Console.WriteLine("3. Update Skill");
                Console.WriteLine("4. Delete Skill");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            string addName = ReadText("Skill Name: ");
                            string addCategory = ReadText("Category: ");
                            int newSkillId = _skillService.AddSkill(new Skill(0, addName, addCategory));
                            ConsoleColorHelper.WriteSuccess($"Skill added successfully with ID: {newSkillId}");
                            break;
                        case "2":
                            DisplayAllSkills();
                            break;
                        case "3":
                            DisplayAllSkills();
                            int updateId = ReadInt("Skill ID to update: ");
                            string newName = ReadText("New Skill Name: ");
                            string newCategory = ReadText("New Category: ");
                            bool updated = _skillService.UpdateSkill(new Skill(updateId, newName, newCategory));
                            if (updated) ConsoleColorHelper.WriteSuccess("Skill updated successfully.");
                            else ConsoleColorHelper.WriteError("Skill was not updated.");
                            break;
                        case "4":
                            DisplayAllSkills();
                            int deleteId = ReadInt("Skill ID to delete: ");
                            bool deleted = _skillService.DeleteSkill(deleteId);
                            if (deleted) ConsoleColorHelper.WriteSuccess("Skill deleted successfully.");
                            else ConsoleColorHelper.WriteError("Skill could not be deleted.");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private void ManageRolesMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- Manage Roles ---");
                Console.WriteLine("1. Add Role");
                Console.WriteLine("2. View All Roles");
                Console.WriteLine("3. Update Role");
                Console.WriteLine("4. Delete Role");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            string addName = ReadText("Role Name: ");
                            string addDesc = ReadText("Description (optional): ");
                            int newRoleId = _roleService.AddRole(new Role(0, addName, addDesc));
                            ConsoleColorHelper.WriteSuccess($"Role added successfully with ID: {newRoleId}");
                            break;
                        case "2":
                            DisplayAllRoles();
                            break;
                        case "3":
                            DisplayAllRoles();
                            int updateId = ReadInt("Role ID to update: ");
                            string newName = ReadText("New Role Name: ");
                            string newDesc = ReadText("New Description (optional): ");
                            bool updated = _roleService.UpdateRole(new Role(updateId, newName, newDesc));
                            if (updated) ConsoleColorHelper.WriteSuccess("Role updated successfully.");
                            else ConsoleColorHelper.WriteError("Role was not updated.");
                            break;
                        case "4":
                            DisplayAllRoles();
                            int deleteId = ReadInt("Role ID to delete: ");
                            bool deleted = _roleService.DeleteRole(deleteId);
                            if (deleted) ConsoleColorHelper.WriteSuccess("Role deleted successfully.");
                            else ConsoleColorHelper.WriteError("Role could not be deleted.");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private void ManageRoleSkillsMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- Map Skills to Roles ---");
                Console.WriteLine("1. Add Required Skill to Role");
                Console.WriteLine("2. View Required Skills for a Role");
                Console.WriteLine("3. Update Required Skill Level");
                Console.WriteLine("4. Remove Skill Requirement from Role");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DisplayAllRoles();
                            DisplayAllSkills();
                            int addRoleId = ReadInt("Role ID: ");
                            int addSkillId = ReadInt("Skill ID: ");
                            int addLevel = ReadInt("Required Level (1-5): ");
                            int id = _roleSkillService.AddRoleSkill(new RoleSkill(0, addRoleId, addSkillId, addLevel));
                            ConsoleColorHelper.WriteSuccess($"Role-skill requirement mapped with ID: {id}");
                            break;
                        case "2":
                            DisplayAllRoles();
                            int viewRoleId = ReadInt("Role ID: ");
                            DisplayRoleSkillRequirements(viewRoleId);
                            break;
                        case "3":
                            DisplayAllRoles();
                            int updateRoleId = ReadInt("Role ID: ");
                            DisplayRoleSkillRequirements(updateRoleId);
                            int updateSkillId = ReadInt("Skill ID to update: ");
                            int newLevel = ReadInt("New Required Level (1-5): ");
                            bool updated = _roleSkillService.UpdateRoleSkill(new RoleSkill(0, updateRoleId, updateSkillId, newLevel));
                            if (updated) ConsoleColorHelper.WriteSuccess("Required skill level updated.");
                            else ConsoleColorHelper.WriteError("Mapping was not updated.");
                            break;
                        case "4":
                            DisplayAllRoles();
                            int removeRoleId = ReadInt("Role ID: ");
                            DisplayRoleSkillRequirements(removeRoleId);
                            int removeSkillId = ReadInt("Skill ID to remove: ");
                            bool removed = _roleSkillService.RemoveRoleSkill(removeRoleId, removeSkillId);
                            if (removed) ConsoleColorHelper.WriteSuccess("Skill requirement removed.");
                            else ConsoleColorHelper.WriteError("Mapping was not removed.");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private void ManageCoursesMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- Manage Courses ---");
                Console.WriteLine("1. Add Course");
                Console.WriteLine("2. View All Courses");
                Console.WriteLine("3. Update Course");
                Console.WriteLine("4. Delete Course");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            string addTitle = ReadText("Course Title: ");
                            int addSeatLimit = ReadInt("Seat Limit: ");
                            int addDuration = ReadInt("Duration (Hours): ");
                            decimal addFee = ReadDecimal("Course Fee: ");
                            int newCourseId = _courseService.AddCourse(new Course(0, addTitle, addSeatLimit, addDuration, addFee));
                            ConsoleColorHelper.WriteSuccess($"Course added successfully with ID: {newCourseId}");
                            break;
                        case "2":
                            DisplayAllCourses();
                            break;
                        case "3":
                            DisplayAllCourses();
                            int updateId = ReadInt("Course ID to update: ");
                            string newTitle = ReadText("New Course Title: ");
                            int newSeatLimit = ReadInt("New Seat Limit: ");
                            int newDuration = ReadInt("New Duration (Hours): ");
                            decimal newFee = ReadDecimal("New Course Fee: ");
                            bool updated = _courseService.UpdateCourse(new Course(updateId, newTitle, newSeatLimit, newDuration, newFee));
                            if (updated) ConsoleColorHelper.WriteSuccess("Course updated successfully.");
                            else ConsoleColorHelper.WriteError("Course was not updated.");
                            break;
                        case "4":
                            DisplayAllCourses();
                            int deleteId = ReadInt("Course ID to delete: ");
                            bool deleted = _courseService.DeleteCourse(deleteId);
                            if (deleted) ConsoleColorHelper.WriteSuccess("Course deleted successfully.");
                            else ConsoleColorHelper.WriteError("Course could not be deleted.");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private void ManageCourseSkillsMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- Map Courses to Skills ---");
                Console.WriteLine("1. Map Skill to Course");
                Console.WriteLine("2. View Skills Covered by a Course");
                Console.WriteLine("3. Remove Course-Skill Mapping");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DisplayAllCourses();
                            DisplayAllSkills();
                            int addCourseId = ReadInt("Course ID: ");
                            int addSkillId = ReadInt("Skill ID: ");
                            int targetLevel = ReadInt("Target Skill Level Taught (1-5): ");
                            int id = _courseSkillService.AddCourseSkill(new CourseSkill(0, addCourseId, addSkillId, targetLevel));
                            ConsoleColorHelper.WriteSuccess($"Course-skill mapping created with ID: {id}");
                            break;
                        case "2":
                            DisplayAllCourses();
                            int viewCourseId = ReadInt("Course ID: ");
                            DisplayCourseMappedSkills(viewCourseId);
                            break;
                        case "3":
                            DisplayAllCourses();
                            int removeCourseId = ReadInt("Course ID: ");
                            DisplayCourseMappedSkills(removeCourseId);
                            int removeSkillId = ReadInt("Skill ID to remove: ");
                            bool removed = _courseSkillService.RemoveCourseSkill(removeCourseId, removeSkillId);
                            if (removed) ConsoleColorHelper.WriteSuccess("Course-skill mapping removed.");
                            else ConsoleColorHelper.WriteError("Mapping was not removed.");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private void ManageEmployeesMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- View & Manage Employees ---");
                Console.WriteLine("1. View All Employees");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Update Employee");
                Console.WriteLine("4. Assign Initial Skill to Employee");
                Console.WriteLine("5. Update Employee Skill Manually (Tests BR3)");
                Console.WriteLine("6. Delete Employee");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DisplayAllEmployees();
                            break;
                        case "2":
                            string addName = ReadText("Full Name: ");
                            string addEmail = ReadText("Email: ");
                            string addDept = ReadText("Department: ");
                            DisplayAllRoles();
                            int? addRoleId = ReadOptionalInt("Target Role ID (press Enter to skip): ");
                            int newEmpId = _employeeService.AddEmployee(new Employee(0, addName, addEmail, addDept, addRoleId));
                            ConsoleColorHelper.WriteSuccess($"Employee added successfully with ID: {newEmpId}");
                            break;
                        case "3":
                            DisplayAllEmployees();
                            int updateId = ReadInt("Employee ID to update: ");
                            string newName = ReadText("New Full Name: ");
                            string newEmail = ReadText("New Email: ");
                            string newDept = ReadText("New Department: ");
                            DisplayAllRoles();
                            int? newRoleId = ReadOptionalInt("New Target Role ID (press Enter to clear): ");
                            bool updated = _employeeService.UpdateEmployee(new Employee(updateId, newName, newEmail, newDept, newRoleId));
                            if (updated) ConsoleColorHelper.WriteSuccess("Employee updated successfully.");
                            else ConsoleColorHelper.WriteError("Employee was not updated.");
                            break;
                        case "4":
                            DisplayAllEmployees();
                            DisplayAllSkills();
                            int assignEmpId = ReadInt("Employee ID: ");
                            int assignSkillId = ReadInt("Skill ID: ");
                            int assignLevel = ReadInt("Initial Skill Level (1-5): ");
                            int empSkillId = _employeeSkillService.AssignInitialSkill(
                                new EmployeeSkill(0, assignEmpId, assignSkillId, assignLevel, DateTime.Now));
                            ConsoleColorHelper.WriteSuccess($"Initial skill assigned with ID: {empSkillId}");
                            break;
                        case "5":
                            DisplayAllEmployees();
                            int editEmpId = ReadInt("Employee ID: ");
                            DisplayEmployeeSkills(editEmpId);
                            int editSkillId = ReadInt("Skill ID to update: ");
                            int editLevel = ReadInt("New Skill Level (1-5): ");
                            bool skillUpdated = _employeeSkillService.UpdateEmployeeSkill(
                                new EmployeeSkill(0, editEmpId, editSkillId, editLevel, DateTime.Now),
                                isFromCourseCompletion: false);
                            if (skillUpdated) ConsoleColorHelper.WriteSuccess("Employee skill updated.");
                            else Console.WriteLine("No changes made.");
                            break;
                        case "6":
                            DisplayAllEmployees();
                            int deleteId = ReadInt("Employee ID to delete: ");
                            bool deleted = _employeeService.DeleteEmployee(deleteId);
                            if (deleted) ConsoleColorHelper.WriteSuccess("Employee deleted successfully.");
                            else ConsoleColorHelper.WriteError("Employee could not be deleted.");
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }

        private void ManageEnrolmentsViewMenu()
        {
            bool back = false;
            while (!back)
            {
                ConsoleColorHelper.WriteHeading("\n--- View Enrolments ---");
                Console.WriteLine("1. View All Enrolments");
                Console.WriteLine("2. View Enrolments by Course");
                Console.WriteLine("3. View Waitlisted Enrolments for a Course");
                Console.WriteLine("4. Promote Next Waitlisted Employee");
                Console.WriteLine("0. Back");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            PrintEnrolmentList(_enrolmentService.GetAllEnrolments(), "All Enrolments");
                            break;
                        case "2":
                            DisplayAllCourses();
                            int courseId = ReadInt("Course ID: ");
                            PrintEnrolmentList(_enrolmentService.GetEnrolmentsByCourseId(courseId), $"Enrolments for Course ID {courseId}");
                            break;
                        case "3":
                            DisplayAllCourses();
                            int waitlistCourseId = ReadInt("Course ID: ");
                            PrintEnrolmentList(_enrolmentService.GetWaitlistedEnrolmentsByCourseId(waitlistCourseId), $"Waitlist for Course ID {waitlistCourseId}");
                            break;
                        case "4":
                            DisplayAllCourses();
                            int promoteCourseId = ReadInt("Course ID: ");
                            PrintEnrolmentList(_enrolmentService.GetWaitlistedEnrolmentsByCourseId(promoteCourseId), $"Waitlist for Course ID {promoteCourseId}");
                            Enrolment? promoted = _enrolmentService.PromoteNextWaitlisted(promoteCourseId);
                            if (promoted != null)
                            {
                                ConsoleColorHelper.WriteSuccess(
                                    $"Promoted Enrolment ID {promoted.EnrolmentId} (Employee ID {promoted.EmployeeId}) to Enrolled.");
                            }
                            else
                            {
                                Console.WriteLine("No waitlisted employees found for this course.");
                            }
                            break;
                        case "0":
                            back = true;
                            break;
                        default:
                            ConsoleColorHelper.WriteError("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (SkillGapException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Error] {ex.Message}");
                }
                catch (SqlException ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Database Error] {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleColorHelper.WriteError($"\n[Unexpected Error] {ex.Message}");
                }
            }
        }
        #endregion

        private void DisplayEmployeeProfile(int employeeId)
        {
            Employee emp = _employeeService.GetEmployeeById(employeeId);
            string targetRoleDisplay = "Not Assigned";
            if (emp.TargetRoleId.HasValue)
            {
                Role role = _roleService.GetRoleById(emp.TargetRoleId.Value);
                targetRoleDisplay = $"{role.RoleName} (ID: {role.RoleId})";
            }

            ConsoleColorHelper.WriteHeading("\n=== Employee Profile ===");
            Console.WriteLine($"Employee ID : {emp.EmployeeId}");
            Console.WriteLine($"Full Name   : {emp.FullName}");
            Console.WriteLine($"Email       : {emp.Email}");
            Console.WriteLine($"Department  : {emp.Department}");
            Console.WriteLine($"Target Role : {targetRoleDisplay}");
        }

        private void DisplayEmployeeSkills(int employeeId)
        {
            List<EmployeeSkillDetail> skills = _skillGapService.GetEmployeeCurrentSkills(employeeId);
            ConsoleColorHelper.WriteHeading($"\n=== Current Skills (Employee ID {employeeId}) ===");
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

        private void DisplayRoleSkillRequirements(int roleId)
        {
            List<RoleSkillDetail> details = _skillGapService.GetRequiredSkillsForRole(roleId);
            ConsoleColorHelper.WriteHeading($"\nRequired Skills for Role ID {roleId}:");
            if (details.Count == 0)
            {
                Console.WriteLine("No skills mapped to this role yet.");
                return;
            }

            foreach (RoleSkillDetail d in details)
            {
                Console.WriteLine($"  Skill {d.SkillId}: {d.SkillName} ({d.Category}) - Required Level: {d.RequiredLevel}");
            }
        }

        private void DisplayCourseMappedSkills(int courseId)
        {
            List<CourseSkill> mappings = _courseSkillService.GetCourseSkillsByCourseId(courseId);
            ConsoleColorHelper.WriteHeading($"\nSkills mapped to Course ID {courseId}:");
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
        }

        private void RunSkillGapAnalysisForEmployee(int employeeId)
        {
            DisplayAllRoles();
            int targetRoleId = ReadInt("Enter Target Role ID: ");
            SkillGapAnalysisResult result = _skillGapService.AnalyzeSkillGap(employeeId, targetRoleId);

            ConsoleColorHelper.WriteHeading($"\n=== Skill Gap Analysis: {result.EmployeeName} -> {result.TargetRoleName} ===");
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
                ConsoleColorHelper.WriteSuccess("No skill gaps! Employee meets or exceeds all requirements for this role.");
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
            ConsoleColorHelper.WriteSuccess(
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
            if (dropped)
            {
                ConsoleColorHelper.WriteSuccess(
                    "Enrolment dropped successfully (any open seat automatically promotes the next waitlisted employee).");
            }
            else
            {
                ConsoleColorHelper.WriteError("Enrolment could not be dropped.");
            }
        }

        private void MarkCourseCompletionAction()
        {
            PrintEnrolmentList(_enrolmentService.GetAllEnrolments(), "Current Enrolments");
            int enrolmentId = ReadInt("Enter Enrolment ID to mark as Completed: ");
            bool completed = _enrolmentService.MarkCourseCompleted(enrolmentId);
            if (completed)
            {
                ConsoleColorHelper.WriteSuccess("Course marked as Completed and employee skill levels upgraded!");
            }
            else
            {
                ConsoleColorHelper.WriteError("Course completion could not be recorded.");
            }
        }

        private void DisplayAllEmployees()
        {
            List<Employee> employees = _employeeService.GetAllEmployees();
            ConsoleColorHelper.WriteHeading("\n=== All Employees ===");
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
            ConsoleColorHelper.WriteHeading("\n=== Roles ===");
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
            ConsoleColorHelper.WriteHeading("\n=== Skills ===");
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
            ConsoleColorHelper.WriteHeading($"\n=== {heading} ===");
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
            ConsoleColorHelper.WriteHeading($"\n=== {heading} ===");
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

                ConsoleColorHelper.WriteError("Invalid number. Please enter a valid integer.");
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

                ConsoleColorHelper.WriteError("Invalid number. Enter a valid integer or press Enter to skip.");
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

                ConsoleColorHelper.WriteError("Invalid amount. Please enter a valid decimal number.");
            }
        }

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }
    }
}
