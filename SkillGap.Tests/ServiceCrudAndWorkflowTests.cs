using Moq;
using NUnit.Framework;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Service;

namespace SkillGap.Tests
{
    [TestFixture]
    public class ServiceCrudAndWorkflowTests
    {
        #region Fields & Test Setup
        private Mock<IEmployeeDao> _employeeDaoMock = null!;
        private Mock<IRoleDao> _roleDaoMock = null!;
        private Mock<ISkillDao> _skillDaoMock = null!;
        private Mock<IRoleSkillDao> _roleSkillDaoMock = null!;
        private Mock<IEmployeeSkillDao> _employeeSkillDaoMock = null!;
        private Mock<ICourseDao> _courseDaoMock = null!;
        private Mock<ICourseSkillDao> _courseSkillDaoMock = null!;
        private Mock<IEnrolmentDao> _enrolmentDaoMock = null!;
        private Mock<ISkillGapDao> _skillGapDaoMock = null!;

        private IEmployeeService _employeeService = null!;
        private IRoleService _roleService = null!;
        private ISkillService _skillService = null!;
        private IRoleSkillService _roleSkillService = null!;
        private IEmployeeSkillService _employeeSkillService = null!;
        private ICourseService _courseService = null!;
        private ICourseSkillService _courseSkillService = null!;
        private IEnrolmentService _enrolmentService = null!;
        private ISkillGapService _skillGapService = null!;

        [SetUp]
        public void SetUp()
        {
            _employeeDaoMock = new Mock<IEmployeeDao>();
            _roleDaoMock = new Mock<IRoleDao>();
            _skillDaoMock = new Mock<ISkillDao>();
            _roleSkillDaoMock = new Mock<IRoleSkillDao>();
            _employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();
            _courseDaoMock = new Mock<ICourseDao>();
            _courseSkillDaoMock = new Mock<ICourseSkillDao>();
            _enrolmentDaoMock = new Mock<IEnrolmentDao>();
            _skillGapDaoMock = new Mock<ISkillGapDao>();

            _employeeService = new EmployeeService(_employeeDaoMock.Object);
            _roleService = new RoleService(_roleDaoMock.Object, _employeeDaoMock.Object);
            _skillService = new SkillService(_skillDaoMock.Object);
            _roleSkillService = new RoleSkillService(_roleSkillDaoMock.Object, _roleDaoMock.Object, _skillDaoMock.Object);
            _employeeSkillService = new EmployeeSkillService(_employeeSkillDaoMock.Object, _employeeDaoMock.Object, _skillDaoMock.Object);
            _courseService = new CourseService(_courseDaoMock.Object);
            _courseSkillService = new CourseSkillService(_courseSkillDaoMock.Object, _courseDaoMock.Object, _skillDaoMock.Object);
            _enrolmentService = new EnrolmentService(
                _enrolmentDaoMock.Object,
                _employeeDaoMock.Object,
                _courseDaoMock.Object,
                _courseSkillDaoMock.Object,
                _employeeSkillDaoMock.Object,
                useDatabaseTransaction: false);
            _skillGapService = new SkillGapService(_skillGapDaoMock.Object, _employeeDaoMock.Object, _roleDaoMock.Object);
        }
        #endregion

        #region RoleService Tests
        [Test]
        public void RoleService_AddRole_Valid_ShouldTrimAndReturnNewId()
        {
            // Arrange
            _roleDaoMock.Setup(d => d.GetAllRoles()).Returns(new List<Role>());
            _roleDaoMock.Setup(d => d.AddRole(It.IsAny<Role>())).Returns(10);
            Role role = new Role(0, "  Cloud Architect  ", "   ");

            // Act
            int newId = _roleService.AddRole(role);

            // Assert
            Assert.That(newId, Is.EqualTo(10));
            Assert.That(role.RoleName, Is.EqualTo("Cloud Architect"));
            Assert.That(role.Description, Is.Null);
        }

        [Test]
        public void RoleService_AddRole_DuplicateAndInvalid_ShouldThrowExpectedExceptions()
        {
            // Arrange
            _roleDaoMock.Setup(d => d.GetAllRoles()).Returns(new List<Role>
            {
                new Role(1, "Backend Developer", "Builds APIs")
            });

            // Act
            Action nullAct = () => _roleService.AddRole(null!);
            Action longDescAct = () => _roleService.AddRole(new Role(0, "Valid", new string('D', 256)));
            Action duplicateAct = () => _roleService.AddRole(new Role(0, "backend developer", "Duplicate"));

            // Assert
            Assert.That(nullAct, Throws.TypeOf<ValidationException>());
            Assert.That(longDescAct, Throws.TypeOf<ValidationException>());
            Assert.That(duplicateAct, Throws.TypeOf<BusinessRuleException>());
        }

        [Test]
        public void RoleService_GetUpdateAndDelete_ShouldHandleValidAndErrorCases()
        {
            // Arrange
            Role existing = new Role(2, "QA Engineer", "Testing");
            _roleDaoMock.Setup(d => d.GetRoleById(2)).Returns(existing);
            _roleDaoMock.Setup(d => d.GetRoleById(99)).Returns((Role?)null);
            _roleDaoMock.Setup(d => d.GetAllRoles()).Returns(new List<Role>
            {
                new Role(1, "Backend Developer", "APIs"),
                existing
            });
            _roleDaoMock.Setup(d => d.UpdateRole(It.IsAny<Role>())).Returns(true);
            _roleDaoMock.Setup(d => d.DeleteRole(2)).Returns(true);
            _employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee>
            {
                new Employee(1, "Aarav", "aarav@company.com", "Engineering", 1)
            });

            // Act
            Role fetched = _roleService.GetRoleById(2);
            List<Role> allRoles = _roleService.GetAllRoles();
            bool updated = _roleService.UpdateRole(new Role(2, " Senior QA Engineer ", " Automation "));
            Action updateNullAct = () => _roleService.UpdateRole(null!);
            Action updateDuplicateAct = () => _roleService.UpdateRole(new Role(2, "backend developer", "Dup"));
            bool deleted = _roleService.DeleteRole(2);

            _employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee>
            {
                new Employee(1, "Aarav", "aarav@company.com", "Engineering", 2)
            });
            Action deleteAssignedAct = () => _roleService.DeleteRole(2);

            // Assert
            Assert.That(fetched.RoleName, Is.EqualTo("QA Engineer"));
            Assert.That(allRoles.Count, Is.EqualTo(2));
            Assert.That(updated, Is.True);
            Assert.That(updateNullAct, Throws.TypeOf<ValidationException>());
            Assert.That(updateDuplicateAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteAssignedAct, Throws.TypeOf<BusinessRuleException>());
        }
        #endregion

        #region SkillService Tests
        [Test]
        public void SkillService_AddUpdateDeleteAndGet_ShouldCoverValidationDuplicatesAndCrud()
        {
            // Arrange
            Skill existing = new Skill(1, "C# Programming", "Programming");
            _skillDaoMock.Setup(d => d.GetAllSkills()).Returns(new List<Skill>
            {
                existing,
                new Skill(2, "SQL Server", "Database")
            });
            _skillDaoMock.Setup(d => d.AddSkill(It.IsAny<Skill>())).Returns(5);
            _skillDaoMock.Setup(d => d.GetSkillById(1)).Returns(existing);
            _skillDaoMock.Setup(d => d.GetSkillById(99)).Returns((Skill?)null);
            _skillDaoMock.Setup(d => d.UpdateSkill(It.IsAny<Skill>())).Returns(true);
            _skillDaoMock.Setup(d => d.DeleteSkill(1)).Returns(true);

            // Act
            int addedId = _skillService.AddSkill(new Skill(0, "  Docker  ", "  DevOps  "));
            Action addNullAct = () => _skillService.AddSkill(null!);
            Action addDupAct = () => _skillService.AddSkill(new Skill(0, "c# programming", "Programming"));
            Skill fetched = _skillService.GetSkillById(1);
            List<Skill> allSkills = _skillService.GetAllSkills();
            bool updated = _skillService.UpdateSkill(new Skill(1, "C# 12", "Programming"));
            Action updateMissingAct = () => _skillService.UpdateSkill(new Skill(99, "C#", "Prog"));
            Action updateDupAct = () => _skillService.UpdateSkill(new Skill(1, "sql server", "Database"));
            bool deleted = _skillService.DeleteSkill(1);
            Action deleteMissingAct = () => _skillService.DeleteSkill(99);

            // Assert
            Assert.That(addedId, Is.EqualTo(5));
            Assert.That(addNullAct, Throws.TypeOf<ValidationException>());
            Assert.That(addDupAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(fetched.SkillName, Is.EqualTo("C# Programming"));
            Assert.That(allSkills.Count, Is.EqualTo(2));
            Assert.That(updated, Is.True);
            Assert.That(updateMissingAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(updateDupAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteMissingAct, Throws.TypeOf<RecordNotFoundException>());
        }
        #endregion

        #region CourseSkillService Tests
        [Test]
        public void CourseSkillService_AddGetAndRemove_ShouldCoverValidationAndMappings()
        {
            // Arrange
            Course course = new Course(1, "SQL Bootcamp", 10, 20, 1500m);
            Skill skill = new Skill(2, "SQL Server", "Database");
            CourseSkill mapping = new CourseSkill(10, 1, 2, 4);

            _courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course);
            _courseDaoMock.Setup(d => d.GetCourseById(99)).Returns((Course?)null);
            _skillDaoMock.Setup(d => d.GetSkillById(2)).Returns(skill);
            _skillDaoMock.Setup(d => d.GetSkillById(99)).Returns((Skill?)null);
            _courseSkillDaoMock.Setup(d => d.GetCourseSkill(1, 2)).Returns((CourseSkill?)null);
            _courseSkillDaoMock.Setup(d => d.AddCourseSkill(It.IsAny<CourseSkill>())).Returns(10);
            _courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(new List<CourseSkill> { mapping });
            _courseSkillDaoMock.Setup(d => d.GetCourseSkillsBySkillId(2)).Returns(new List<CourseSkill> { mapping });
            _courseSkillDaoMock.Setup(d => d.RemoveCourseSkill(1, 2)).Returns(true);

            // Act
            int addedId = _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 4));
            Action nullAct = () => _courseSkillService.AddCourseSkill(null!);
            Action missingCourseAct = () => _courseSkillService.AddCourseSkill(new CourseSkill(0, 99, 2, 4));
            List<CourseSkill> byCourse = _courseSkillService.GetCourseSkillsByCourseId(1);
            List<CourseSkill> bySkill = _courseSkillService.GetCourseSkillsBySkillId(2);
            Action getMissingCourseAct = () => _courseSkillService.GetCourseSkillsByCourseId(99);
            Action getMissingSkillAct = () => _courseSkillService.GetCourseSkillsBySkillId(99);
            Action removeWhenMissingAct = () => _courseSkillService.RemoveCourseSkill(1, 2);

            // Assert
            Assert.That(addedId, Is.EqualTo(10));
            Assert.That(nullAct, Throws.TypeOf<ValidationException>());
            Assert.That(missingCourseAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(byCourse.Count, Is.EqualTo(1));
            Assert.That(bySkill.Count, Is.EqualTo(1));
            Assert.That(getMissingCourseAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(getMissingSkillAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(removeWhenMissingAct, Throws.TypeOf<RecordNotFoundException>());

            // Arrange duplicate & existing remove
            _courseSkillDaoMock.Setup(d => d.GetCourseSkill(1, 2)).Returns(mapping);

            // Act
            Action duplicateAct = () => _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 4));
            bool removed = _courseSkillService.RemoveCourseSkill(1, 2);

            // Assert
            Assert.That(duplicateAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(removed, Is.True);
        }
        #endregion

        #region EmployeeService & CourseService Tests
        [Test]
        public void EmployeeService_CrudAndDuplicateEmail_ShouldBehaveAsExpected()
        {
            // Arrange
            Employee emp1 = new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1);
            Employee emp2 = new Employee(2, "Priya Nair", "priya@company.com", "Analytics", 2);
            _employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee> { emp1, emp2 });
            _employeeDaoMock.Setup(d => d.AddEmployee(It.IsAny<Employee>())).Returns(3);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp1);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(99)).Returns((Employee?)null);
            _employeeDaoMock.Setup(d => d.UpdateEmployee(It.IsAny<Employee>())).Returns(true);
            _employeeDaoMock.Setup(d => d.DeleteEmployee(1)).Returns(true);

            // Act
            int newId = _employeeService.AddEmployee(new Employee(0, "  Karan Mehta  ", "  karan@company.com ", "  Cloud  ", 1));
            Action dupEmailAct = () => _employeeService.AddEmployee(new Employee(0, "Dup", "AARAV@company.com", "Eng", 1));
            List<Employee> allEmployees = _employeeService.GetAllEmployees();
            bool updated = _employeeService.UpdateEmployee(new Employee(1, "Aarav S", "aarav@company.com", "Engineering", 1));
            Action updateMissingAct = () => _employeeService.UpdateEmployee(new Employee(99, "A", "a@b.com", "Eng", null));
            Action updateDupAct = () => _employeeService.UpdateEmployee(new Employee(1, "Aarav", "priya@company.com", "Eng", 1));
            bool deleted = _employeeService.DeleteEmployee(1);
            Action deleteMissingAct = () => _employeeService.DeleteEmployee(99);

            // Assert
            Assert.That(newId, Is.EqualTo(3));
            Assert.That(dupEmailAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(allEmployees.Count, Is.EqualTo(2));
            Assert.That(updated, Is.True);
            Assert.That(updateMissingAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(updateDupAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteMissingAct, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void CourseService_CrudAndAvailableCourses_ShouldBehaveAsExpected()
        {
            // Arrange
            Course course1 = new Course(1, "C# Fundamentals", 10, 24, 1999m);
            Course course2 = new Course(2, "SQL Bootcamp", 5, 16, 1499m);
            _courseDaoMock.Setup(d => d.GetAllCourses()).Returns(new List<Course> { course1, course2 });
            _courseDaoMock.Setup(d => d.GetAvailableCourses()).Returns(new List<Course> { course1 });
            _courseDaoMock.Setup(d => d.AddCourse(It.IsAny<Course>())).Returns(3);
            _courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course1);
            _courseDaoMock.Setup(d => d.GetCourseById(99)).Returns((Course?)null);
            _courseDaoMock.Setup(d => d.UpdateCourse(It.IsAny<Course>())).Returns(true);
            _courseDaoMock.Setup(d => d.DeleteCourse(1)).Returns(true);

            // Act
            int newId = _courseService.AddCourse(new Course(0, "  Docker Basics ", 15, 12, 0m));
            Action dupTitleAct = () => _courseService.AddCourse(new Course(0, "c# fundamentals", 10, 10, 100m));
            List<Course> allCourses = _courseService.GetAllCourses();
            List<Course> availableCourses = _courseService.GetAvailableCourses();
            bool updated = _courseService.UpdateCourse(new Course(1, "C# Pro", 12, 24, 2499m));
            Action updateMissingAct = () => _courseService.UpdateCourse(new Course(99, "Title", 10, 10, 0m));
            Action updateDupAct = () => _courseService.UpdateCourse(new Course(1, "sql bootcamp", 10, 10, 0m));
            bool deleted = _courseService.DeleteCourse(1);
            Action deleteMissingAct = () => _courseService.DeleteCourse(99);

            // Assert
            Assert.That(newId, Is.EqualTo(3));
            Assert.That(dupTitleAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(allCourses.Count, Is.EqualTo(2));
            Assert.That(availableCourses.Count, Is.EqualTo(1));
            Assert.That(updated, Is.True);
            Assert.That(updateMissingAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(updateDupAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteMissingAct, Throws.TypeOf<RecordNotFoundException>());
        }
        #endregion

        #region RoleSkillService & EmployeeSkillService Tests
        [Test]
        public void RoleSkillService_GetUpdateAndRemove_ShouldBehaveAsExpected()
        {
            // Arrange
            Role role = new Role(1, "Backend Dev", "APIs");
            Skill skill = new Skill(2, "SQL", "Database");
            RoleSkill mapping = new RoleSkill(10, 1, 2, 3);

            _roleDaoMock.Setup(d => d.GetRoleById(1)).Returns(role);
            _roleDaoMock.Setup(d => d.GetRoleById(99)).Returns((Role?)null);
            _skillDaoMock.Setup(d => d.GetSkillById(2)).Returns(skill);
            _skillDaoMock.Setup(d => d.GetSkillById(99)).Returns((Skill?)null);
            _roleSkillDaoMock.Setup(d => d.GetRoleSkillsByRoleId(1)).Returns(new List<RoleSkill> { mapping });
            _roleSkillDaoMock.Setup(d => d.GetRoleSkill(1, 2)).Returns(mapping);
            _roleSkillDaoMock.Setup(d => d.UpdateRoleSkill(It.IsAny<RoleSkill>())).Returns(true);
            _roleSkillDaoMock.Setup(d => d.RemoveRoleSkill(1, 2)).Returns(true);

            // Act
            List<RoleSkill> roleSkills = _roleSkillService.GetRoleSkillsByRoleId(1);
            Action dupAddAct = () => _roleSkillService.AddRoleSkill(new RoleSkill(0, 1, 2, 3));
            bool updated = _roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 4));
            Action invalidUpdateLevelAct = () => _roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 6));
            bool removed = _roleSkillService.RemoveRoleSkill(1, 2);

            // Assert
            Assert.That(roleSkills.Count, Is.EqualTo(1));
            Assert.That(dupAddAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(updated, Is.True);
            Assert.That(invalidUpdateLevelAct, Throws.TypeOf<InvalidSkillLevelException>());
            Assert.That(removed, Is.True);

            // Arrange missing mapping
            _roleSkillDaoMock.Setup(d => d.GetRoleSkill(1, 2)).Returns((RoleSkill?)null);

            // Act
            Action updateMissingMapAct = () => _roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 4));
            Action removeMissingMapAct = () => _roleSkillService.RemoveRoleSkill(1, 2);

            // Assert
            Assert.That(updateMissingMapAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(removeMissingMapAct, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void EmployeeSkillService_AssignGetAndUpdate_ShouldEnforceRules()
        {
            // Arrange
            Employee emp = new Employee(1, "Aarav", "aarav@company.com", "Eng", 1);
            Skill skill = new Skill(2, "SQL", "Database");
            EmployeeSkill existing = new EmployeeSkill(5, 1, 2, 3, DateTime.Now.AddDays(-2));

            _employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(99)).Returns((Employee?)null);
            _skillDaoMock.Setup(d => d.GetSkillById(2)).Returns(skill);
            _skillDaoMock.Setup(d => d.GetSkillById(99)).Returns((Skill?)null);
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2)).Returns((EmployeeSkill?)null);
            _employeeSkillDaoMock.Setup(d => d.AddEmployeeSkill(It.IsAny<EmployeeSkill>())).Returns(5);
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkillsByEmployeeId(1)).Returns(new List<EmployeeSkill> { existing });
            _employeeSkillDaoMock.Setup(d => d.UpdateEmployeeSkill(It.IsAny<EmployeeSkill>())).Returns(true);

            // Act
            int assignedId = _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now));
            List<EmployeeSkill> list = _employeeSkillService.GetEmployeeSkillsByEmployeeId(1);
            Action missingSkillAct = () => _employeeSkillService.GetEmployeeSkill(1, 2);
            bool addedViaCourse = _employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, 1, 2, 2, DateTime.Now),
                isFromCourseCompletion: true);

            // Assert
            Assert.That(assignedId, Is.EqualTo(5));
            Assert.That(list.Count, Is.EqualTo(1));
            Assert.That(missingSkillAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(addedViaCourse, Is.True);

            // Arrange existing skill
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2)).Returns(existing);

            // Act
            Action dupAssignAct = () => _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now));
            EmployeeSkill fetched = _employeeSkillService.GetEmployeeSkill(1, 2);
            bool noDowngrade = _employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, 1, 2, 2, DateTime.Now),
                isFromCourseCompletion: true);
            bool manualSameLevel = _employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, 1, 2, 3, DateTime.Now),
                isFromCourseCompletion: false);

            // Assert
            Assert.That(dupAssignAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(fetched.CurrentLevel, Is.EqualTo(3));
            Assert.That(noDowngrade, Is.False);
            Assert.That(manualSameLevel, Is.True);
        }
        #endregion

        #region EnrolmentService & SkillGapService Remaining Tests
        [Test]
        public void EnrolmentService_QueriesAndPromoteNextWaitlisted_ShouldBehaveAsExpected()
        {
            // Arrange
            Employee emp = new Employee(1, "Aarav", "aarav@company.com", "Eng", 1);
            Course course = new Course(1, "SQL Bootcamp", 2, 16, 1500m);
            Enrolment enrolled = new Enrolment(1, 1, 1, "Enrolled", DateTime.Now.AddDays(-5), null);
            Enrolment waitlisted = new Enrolment(2, 2, 1, "Waitlisted", DateTime.Now.AddDays(-3), null);

            _employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp);
            _courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(1)).Returns(enrolled);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentsByEmployeeId(1)).Returns(new List<Enrolment> { enrolled });
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentsByCourseId(1)).Returns(new List<Enrolment> { enrolled, waitlisted });
            _enrolmentDaoMock.Setup(d => d.GetAllEnrolments()).Returns(new List<Enrolment> { enrolled, waitlisted });
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1)).Returns(1);
            _enrolmentDaoMock.Setup(d => d.UpdateEnrolmentStatus(2, "Enrolled", null)).Returns(true);

            // Act
            Enrolment byId = _enrolmentService.GetEnrolmentById(1);
            List<Enrolment> byEmployee = _enrolmentService.GetEnrolmentsByEmployeeId(1);
            List<Enrolment> byCourse = _enrolmentService.GetEnrolmentsByCourseId(1);
            List<Enrolment> waitlistedOnly = _enrolmentService.GetWaitlistedEnrolmentsByCourseId(1);
            List<Enrolment> all = _enrolmentService.GetAllEnrolments();
            Enrolment? promoted = _enrolmentService.PromoteNextWaitlisted(1);

            // Assert
            Assert.That(byId.Status, Is.EqualTo("Enrolled"));
            Assert.That(byEmployee.Count, Is.EqualTo(1));
            Assert.That(byCourse.Count, Is.EqualTo(2));
            Assert.That(waitlistedOnly.Count, Is.EqualTo(1));
            Assert.That(all.Count, Is.EqualTo(2));
            Assert.That(promoted, Is.Not.Null);
            Assert.That(promoted!.Status, Is.EqualTo("Enrolled"));
        }

        [Test]
        public void EnrolmentService_MarkCourseCompleted_InvalidTargetLevel_ShouldThrowInvalidSkillLevelException()
        {
            // Arrange
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(1))
                .Returns(new Enrolment(1, 1, 1, "Enrolled", DateTime.Now.AddDays(-5), null));
            _courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(new List<CourseSkill>
            {
                new CourseSkill(1, courseId: 1, skillId: 2, targetLevel: 6)
            });

            // Act
            Action act = () => _enrolmentService.MarkCourseCompleted(1);

            // Assert
            Assert.That(act, Throws.TypeOf<InvalidSkillLevelException>());
        }

        [Test]
        public void SkillGapService_GetRequiredAndCurrentAndNeedingImprovement_ShouldBehaveAsExpected()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav", "aarav@company.com", "Eng", 1));
            _roleDaoMock.Setup(d => d.GetRoleById(1))
                .Returns(new Role(1, "Backend Dev", "APIs"));
            _skillGapDaoMock.Setup(d => d.GetRequiredSkillsForRole(1)).Returns(new List<RoleSkillDetail>
            {
                new RoleSkillDetail(1, "Backend Dev", 2, "SQL", "Database", 4)
            });
            _skillGapDaoMock.Setup(d => d.GetEmployeeCurrentSkills(1)).Returns(new List<EmployeeSkillDetail>
            {
                new EmployeeSkillDetail(1, "Aarav", 2, "SQL", "Database", 2, DateTime.Now)
            });
            _skillGapDaoMock.Setup(d => d.GetEmployeeVsRoleSkillData(1, 1)).Returns(new List<SkillGapDetail>
            {
                new SkillGapDetail(1, "Aarav", 1, "Backend Dev", 2, "SQL", "Database", 4, 2)
            });

            // Act
            List<RoleSkillDetail> required = _skillGapService.GetRequiredSkillsForRole(1);
            List<EmployeeSkillDetail> current = _skillGapService.GetEmployeeCurrentSkills(1);
            List<SkillGapDetail> gaps = _skillGapService.GetSkillsNeedingImprovement(1, 1);

            // Assert
            Assert.That(required.Count, Is.EqualTo(1));
            Assert.That(required[0].RequiredLevel, Is.EqualTo(4));
            Assert.That(current.Count, Is.EqualTo(1));
            Assert.That(current[0].CurrentLevel, Is.EqualTo(2));
            Assert.That(gaps.Count, Is.EqualTo(1));
            Assert.That(gaps[0].GapScore, Is.EqualTo(2));
        }
        #endregion
    }
}
