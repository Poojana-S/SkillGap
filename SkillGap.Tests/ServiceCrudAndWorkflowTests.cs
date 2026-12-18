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
            _roleDaoMock.Setup(d => d.GetAllRoles()).Returns(new List<Role>());
            _roleDaoMock.Setup(d => d.AddRole(It.IsAny<Role>())).Returns(10);

            Role role = new Role(0, "  Cloud Architect  ", "   ");
            int newId = _roleService.AddRole(role);

            Assert.That(newId, Is.EqualTo(10));
            Assert.That(role.RoleName, Is.EqualTo("Cloud Architect"));
            Assert.That(role.Description, Is.Null);
        }

        [Test]
        public void RoleService_AddRole_DuplicateName_ShouldThrowBusinessRuleException()
        {
            _roleDaoMock.Setup(d => d.GetAllRoles()).Returns(new List<Role>
            {
                new Role(1, "Backend Developer", "Builds APIs")
            });

            Assert.Throws<BusinessRuleException>(() =>
                _roleService.AddRole(new Role(0, "backend developer", "Duplicate")));
        }

        [Test]
        public void RoleService_AddRole_InvalidInputs_ShouldThrowValidationException()
        {
            Assert.Throws<ValidationException>(() => _roleService.AddRole(null!));
            Assert.Throws<ValidationException>(() => _roleService.AddRole(new Role(0, "", "Desc")));
            Assert.Throws<ValidationException>(() => _roleService.AddRole(new Role(0, new string('A', 101), "Desc")));
            Assert.Throws<ValidationException>(() => _roleService.AddRole(new Role(0, "Valid", new string('D', 256))));
        }

        [Test]
        public void RoleService_GetAndUpdateAndDelete_ShouldHandleValidAndErrorCases()
        {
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

            Assert.That(_roleService.GetRoleById(2).RoleName, Is.EqualTo("QA Engineer"));
            Assert.That(_roleService.GetAllRoles().Count, Is.EqualTo(2));
            Assert.Throws<ValidationException>(() => _roleService.GetRoleById(0));
            Assert.Throws<RecordNotFoundException>(() => _roleService.GetRoleById(99));

            Assert.Throws<ValidationException>(() => _roleService.UpdateRole(null!));
            Assert.Throws<ValidationException>(() => _roleService.UpdateRole(new Role(0, "QA", null)));
            Assert.Throws<ValidationException>(() => _roleService.UpdateRole(new Role(2, "", null)));
            Assert.Throws<RecordNotFoundException>(() => _roleService.UpdateRole(new Role(99, "QA", null)));
            Assert.Throws<BusinessRuleException>(() => _roleService.UpdateRole(new Role(2, "backend developer", "Dup")));
            Assert.That(_roleService.UpdateRole(new Role(2, " Senior QA Engineer ", " Automation ")), Is.True);

            _employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee>
            {
                new Employee(1, "Aarav", "aarav@company.com", "Engineering", 1)
            });
            Assert.That(_roleService.DeleteRole(2), Is.True);

            _employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee>
            {
                new Employee(1, "Aarav", "aarav@company.com", "Engineering", 2)
            });
            Assert.Throws<BusinessRuleException>(() => _roleService.DeleteRole(2));
            Assert.Throws<ValidationException>(() => _roleService.DeleteRole(0));
            Assert.Throws<RecordNotFoundException>(() => _roleService.DeleteRole(99));
        }
        #endregion

        #region SkillService Tests
        [Test]
        public void SkillService_AddUpdateDeleteAndGet_ShouldCoverAllValidationAndRules()
        {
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

            Skill toAdd = new Skill(0, "  Docker  ", "  DevOps  ");
            Assert.That(_skillService.AddSkill(toAdd), Is.EqualTo(5));
            Assert.Throws<ValidationException>(() => _skillService.AddSkill(null!));
            Assert.Throws<ValidationException>(() => _skillService.AddSkill(new Skill(0, "", "DevOps")));
            Assert.Throws<ValidationException>(() => _skillService.AddSkill(new Skill(0, new string('S', 101), "DevOps")));
            Assert.Throws<ValidationException>(() => _skillService.AddSkill(new Skill(0, "Docker", "")));
            Assert.Throws<ValidationException>(() => _skillService.AddSkill(new Skill(0, "Docker", new string('C', 81))));
            Assert.Throws<BusinessRuleException>(() => _skillService.AddSkill(new Skill(0, "c# programming", "Programming")));

            Assert.That(_skillService.GetSkillById(1).SkillName, Is.EqualTo("C# Programming"));
            Assert.That(_skillService.GetAllSkills().Count, Is.EqualTo(2));
            Assert.Throws<ValidationException>(() => _skillService.GetSkillById(0));
            Assert.Throws<RecordNotFoundException>(() => _skillService.GetSkillById(99));

            Assert.Throws<ValidationException>(() => _skillService.UpdateSkill(null!));
            Assert.Throws<ValidationException>(() => _skillService.UpdateSkill(new Skill(0, "C#", "Prog")));
            Assert.Throws<ValidationException>(() => _skillService.UpdateSkill(new Skill(1, "", "Prog")));
            Assert.Throws<ValidationException>(() => _skillService.UpdateSkill(new Skill(1, "C#", "")));
            Assert.Throws<RecordNotFoundException>(() => _skillService.UpdateSkill(new Skill(99, "C#", "Prog")));
            Assert.Throws<BusinessRuleException>(() => _skillService.UpdateSkill(new Skill(1, "sql server", "Database")));
            Assert.That(_skillService.UpdateSkill(new Skill(1, "C# 12", "Programming")), Is.True);

            Assert.Throws<ValidationException>(() => _skillService.DeleteSkill(0));
            Assert.Throws<RecordNotFoundException>(() => _skillService.DeleteSkill(99));
            Assert.That(_skillService.DeleteSkill(1), Is.True);
        }
        #endregion

        #region CourseSkillService Tests
        [Test]
        public void CourseSkillService_AddGetAndRemove_ShouldCoverValidationAndMappings()
        {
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

            Assert.That(_courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 4)), Is.EqualTo(10));
            Assert.Throws<ValidationException>(() => _courseSkillService.AddCourseSkill(null!));
            Assert.Throws<ValidationException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 0, 2, 4)));
            Assert.Throws<ValidationException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 0, 4)));
            Assert.Throws<InvalidSkillLevelException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 0)));
            Assert.Throws<InvalidSkillLevelException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 6)));
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 99, 2, 4)));
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 99, 4)));

            _courseSkillDaoMock.Setup(d => d.GetCourseSkill(1, 2)).Returns(mapping);
            Assert.Throws<BusinessRuleException>(() => _courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 4)));

            Assert.That(_courseSkillService.GetCourseSkillsByCourseId(1).Count, Is.EqualTo(1));
            Assert.Throws<ValidationException>(() => _courseSkillService.GetCourseSkillsByCourseId(0));
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.GetCourseSkillsByCourseId(99));

            Assert.That(_courseSkillService.GetCourseSkillsBySkillId(2).Count, Is.EqualTo(1));
            Assert.Throws<ValidationException>(() => _courseSkillService.GetCourseSkillsBySkillId(0));
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.GetCourseSkillsBySkillId(99));

            Assert.That(_courseSkillService.RemoveCourseSkill(1, 2), Is.True);
            Assert.Throws<ValidationException>(() => _courseSkillService.RemoveCourseSkill(0, 2));
            Assert.Throws<ValidationException>(() => _courseSkillService.RemoveCourseSkill(1, 0));
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.RemoveCourseSkill(99, 2));
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.RemoveCourseSkill(1, 99));

            _courseSkillDaoMock.Setup(d => d.GetCourseSkill(1, 2)).Returns((CourseSkill?)null);
            Assert.Throws<RecordNotFoundException>(() => _courseSkillService.RemoveCourseSkill(1, 2));
        }
        #endregion

        #region EmployeeService & CourseService Remaining Operations Tests
        [Test]
        public void EmployeeService_CrudAndDuplicateValidation_ShouldWorkAsExpected()
        {
            Employee emp1 = new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1);
            Employee emp2 = new Employee(2, "Priya Nair", "priya@company.com", "Analytics", 2);

            _employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee> { emp1, emp2 });
            _employeeDaoMock.Setup(d => d.AddEmployee(It.IsAny<Employee>())).Returns(3);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp1);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(99)).Returns((Employee?)null);
            _employeeDaoMock.Setup(d => d.UpdateEmployee(It.IsAny<Employee>())).Returns(true);
            _employeeDaoMock.Setup(d => d.DeleteEmployee(1)).Returns(true);

            Employee newEmp = new Employee(0, "  Karan Mehta  ", "  karan@company.com ", "  Cloud  ", 1);
            Assert.That(_employeeService.AddEmployee(newEmp), Is.EqualTo(3));
            Assert.Throws<ValidationException>(() => _employeeService.AddEmployee(null!));
            Assert.Throws<ValidationException>(() => _employeeService.AddEmployee(new Employee(0, new string('N', 101), "a@b.com", "Eng", null)));
            Assert.Throws<ValidationException>(() => _employeeService.AddEmployee(new Employee(0, "Karan", "k@company.com", "Eng", 0)));
            Assert.Throws<BusinessRuleException>(() => _employeeService.AddEmployee(new Employee(0, "Dup", "AARAV@company.com", "Eng", 1)));

            Assert.That(_employeeService.GetEmployeeById(1).FullName, Is.EqualTo("Aarav Sharma"));
            Assert.Throws<ValidationException>(() => _employeeService.GetEmployeeById(0));
            Assert.That(_employeeService.GetAllEmployees().Count, Is.EqualTo(2));

            Assert.Throws<ValidationException>(() => _employeeService.UpdateEmployee(null!));
            Assert.Throws<ValidationException>(() => _employeeService.UpdateEmployee(new Employee(0, "A", "a@b.com", "Eng", null)));
            Assert.Throws<RecordNotFoundException>(() => _employeeService.UpdateEmployee(new Employee(99, "A", "a@b.com", "Eng", null)));
            Assert.Throws<BusinessRuleException>(() => _employeeService.UpdateEmployee(new Employee(1, "Aarav", "priya@company.com", "Eng", 1)));
            Assert.That(_employeeService.UpdateEmployee(new Employee(1, "Aarav S", "aarav@company.com", "Engineering", 1)), Is.True);

            Assert.Throws<ValidationException>(() => _employeeService.DeleteEmployee(0));
            Assert.Throws<RecordNotFoundException>(() => _employeeService.DeleteEmployee(99));
            Assert.That(_employeeService.DeleteEmployee(1), Is.True);
        }

        [Test]
        public void CourseService_CrudAndAvailableCourses_ShouldWorkAsExpected()
        {
            Course course1 = new Course(1, "C# Fundamentals", 10, 24, 1999m);
            Course course2 = new Course(2, "SQL Bootcamp", 5, 16, 1499m);

            _courseDaoMock.Setup(d => d.GetAllCourses()).Returns(new List<Course> { course1, course2 });
            _courseDaoMock.Setup(d => d.GetAvailableCourses()).Returns(new List<Course> { course1 });
            _courseDaoMock.Setup(d => d.AddCourse(It.IsAny<Course>())).Returns(3);
            _courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course1);
            _courseDaoMock.Setup(d => d.GetCourseById(99)).Returns((Course?)null);
            _courseDaoMock.Setup(d => d.UpdateCourse(It.IsAny<Course>())).Returns(true);
            _courseDaoMock.Setup(d => d.DeleteCourse(1)).Returns(true);

            Assert.That(_courseService.AddCourse(new Course(0, "  Docker Basics ", 15, 12, 0m)), Is.EqualTo(3));
            Assert.Throws<ValidationException>(() => _courseService.AddCourse(null!));
            Assert.Throws<ValidationException>(() => _courseService.AddCourse(new Course(0, new string('T', 101), 10, 10, 0m)));
            Assert.Throws<BusinessRuleException>(() => _courseService.AddCourse(new Course(0, "c# fundamentals", 10, 10, 100m)));

            Assert.That(_courseService.GetCourseById(1).CourseTitle, Is.EqualTo("C# Fundamentals"));
            Assert.Throws<ValidationException>(() => _courseService.GetCourseById(0));
            Assert.That(_courseService.GetAllCourses().Count, Is.EqualTo(2));
            Assert.That(_courseService.GetAvailableCourses().Count, Is.EqualTo(1));

            Assert.Throws<ValidationException>(() => _courseService.UpdateCourse(null!));
            Assert.Throws<ValidationException>(() => _courseService.UpdateCourse(new Course(0, "Title", 10, 10, 0m)));
            Assert.Throws<ValidationException>(() => _courseService.UpdateCourse(new Course(1, "", 10, 10, 0m)));
            Assert.Throws<ValidationException>(() => _courseService.UpdateCourse(new Course(1, "Title", 0, 10, 0m)));
            Assert.Throws<ValidationException>(() => _courseService.UpdateCourse(new Course(1, "Title", 10, 0, 0m)));
            Assert.Throws<ValidationException>(() => _courseService.UpdateCourse(new Course(1, "Title", 10, 10, -1m)));
            Assert.Throws<RecordNotFoundException>(() => _courseService.UpdateCourse(new Course(99, "Title", 10, 10, 0m)));
            Assert.Throws<BusinessRuleException>(() => _courseService.UpdateCourse(new Course(1, "sql bootcamp", 10, 10, 0m)));
            Assert.That(_courseService.UpdateCourse(new Course(1, "C# Pro", 12, 24, 2499m)), Is.True);

            Assert.Throws<ValidationException>(() => _courseService.DeleteCourse(0));
            Assert.Throws<RecordNotFoundException>(() => _courseService.DeleteCourse(99));
            Assert.That(_courseService.DeleteCourse(1), Is.True);
        }
        #endregion

        #region RoleSkillService & EmployeeSkillService Remaining Operations Tests
        [Test]
        public void RoleSkillService_GetUpdateAndRemove_ShouldWorkAndValidate()
        {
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

            Assert.Throws<ValidationException>(() => _roleSkillService.AddRoleSkill(null!));
            Assert.Throws<ValidationException>(() => _roleSkillService.AddRoleSkill(new RoleSkill(0, 0, 2, 3)));
            Assert.Throws<ValidationException>(() => _roleSkillService.AddRoleSkill(new RoleSkill(0, 1, 0, 3)));
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.AddRoleSkill(new RoleSkill(0, 99, 2, 3)));
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.AddRoleSkill(new RoleSkill(0, 1, 99, 3)));
            Assert.Throws<BusinessRuleException>(() => _roleSkillService.AddRoleSkill(new RoleSkill(0, 1, 2, 3)));

            Assert.That(_roleSkillService.GetRoleSkillsByRoleId(1).Count, Is.EqualTo(1));
            Assert.Throws<ValidationException>(() => _roleSkillService.GetRoleSkillsByRoleId(0));
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.GetRoleSkillsByRoleId(99));

            Assert.That(_roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 4)), Is.True);
            Assert.Throws<ValidationException>(() => _roleSkillService.UpdateRoleSkill(null!));
            Assert.Throws<InvalidSkillLevelException>(() => _roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 6)));
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.UpdateRoleSkill(new RoleSkill(10, 99, 2, 4)));

            Assert.That(_roleSkillService.RemoveRoleSkill(1, 2), Is.True);
            Assert.Throws<ValidationException>(() => _roleSkillService.RemoveRoleSkill(0, 2));
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.RemoveRoleSkill(1, 99));

            _roleSkillDaoMock.Setup(d => d.GetRoleSkill(1, 2)).Returns((RoleSkill?)null);
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 4)));
            Assert.Throws<RecordNotFoundException>(() => _roleSkillService.RemoveRoleSkill(1, 2));
        }

        [Test]
        public void EmployeeSkillService_AssignGetAndUpdateEdgeCases_ShouldEnforceBR3AndBR4()
        {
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

            Assert.That(_employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now)), Is.EqualTo(5));
            Assert.Throws<ValidationException>(() => _employeeSkillService.AssignInitialSkill(null!));
            Assert.Throws<InvalidSkillLevelException>(() => _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 1, 2, 0, DateTime.Now)));
            Assert.Throws<RecordNotFoundException>(() => _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 99, 2, 2, DateTime.Now)));
            Assert.Throws<RecordNotFoundException>(() => _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 1, 99, 2, DateTime.Now)));

            Assert.That(_employeeSkillService.GetEmployeeSkillsByEmployeeId(1).Count, Is.EqualTo(1));
            Assert.Throws<ValidationException>(() => _employeeSkillService.GetEmployeeSkillsByEmployeeId(0));
            Assert.Throws<RecordNotFoundException>(() => _employeeSkillService.GetEmployeeSkillsByEmployeeId(99));

            Assert.Throws<RecordNotFoundException>(() => _employeeSkillService.GetEmployeeSkill(1, 2));
            Assert.Throws<RecordNotFoundException>(() =>
                _employeeSkillService.UpdateEmployeeSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now), isFromCourseCompletion: false));
            Assert.That(
                _employeeSkillService.UpdateEmployeeSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now), isFromCourseCompletion: true),
                Is.True);

            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2)).Returns(existing);
            Assert.Throws<BusinessRuleException>(() => _employeeSkillService.AssignInitialSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now)));
            Assert.That(_employeeSkillService.GetEmployeeSkill(1, 2).CurrentLevel, Is.EqualTo(3));

            // Course completion with lower target level must not downgrade existing higher level
            Assert.That(
                _employeeSkillService.UpdateEmployeeSkill(new EmployeeSkill(0, 1, 2, 2, DateTime.Now), isFromCourseCompletion: true),
                Is.False);

            // Manual update that does not increase level succeeds
            Assert.That(
                _employeeSkillService.UpdateEmployeeSkill(new EmployeeSkill(0, 1, 2, 3, DateTime.Now), isFromCourseCompletion: false),
                Is.True);
        }
        #endregion

        #region EnrolmentService & SkillGapService Remaining Operations Tests
        [Test]
        public void EnrolmentService_QueriesDropPromoteAndCompletionGuards_ShouldWorkAsExpected()
        {
            Employee emp = new Employee(1, "Aarav", "aarav@company.com", "Eng", 1);
            Course course = new Course(1, "SQL Bootcamp", 2, 16, 1500m);
            Enrolment enrolled = new Enrolment(1, 1, 1, "Enrolled", DateTime.Now.AddDays(-5), null);
            Enrolment waitlisted = new Enrolment(2, 2, 1, "Waitlisted", DateTime.Now.AddDays(-3), null);
            Enrolment completed = new Enrolment(3, 3, 1, "Completed", DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-1));
            Enrolment dropped = new Enrolment(4, 4, 1, "Dropped", DateTime.Now.AddDays(-8), null);

            _employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(99)).Returns((Employee?)null);
            _courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course);
            _courseDaoMock.Setup(d => d.GetCourseById(99)).Returns((Course?)null);

            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(1)).Returns(enrolled);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(2)).Returns(waitlisted);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(3)).Returns(completed);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(4)).Returns(dropped);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(99)).Returns((Enrolment?)null);

            _enrolmentDaoMock.Setup(d => d.GetEnrolmentsByEmployeeId(1)).Returns(new List<Enrolment> { enrolled });
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentsByCourseId(1)).Returns(new List<Enrolment> { enrolled, waitlisted });
            _enrolmentDaoMock.Setup(d => d.GetAllEnrolments()).Returns(new List<Enrolment> { enrolled, waitlisted, completed, dropped });
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1)).Returns(1);
            _enrolmentDaoMock.Setup(d => d.UpdateEnrolmentStatus(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>())).Returns(true);

            Assert.Throws<ValidationException>(() => _enrolmentService.EnrolEmployee(0, 1));
            Assert.Throws<ValidationException>(() => _enrolmentService.EnrolEmployee(1, 0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.EnrolEmployee(99, 1));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.EnrolEmployee(1, 99));

            Assert.That(_enrolmentService.GetEnrolmentById(1).Status, Is.EqualTo("Enrolled"));
            Assert.Throws<ValidationException>(() => _enrolmentService.GetEnrolmentById(0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.GetEnrolmentById(99));

            Assert.That(_enrolmentService.GetEnrolmentsByEmployeeId(1).Count, Is.EqualTo(1));
            Assert.Throws<ValidationException>(() => _enrolmentService.GetEnrolmentsByEmployeeId(0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.GetEnrolmentsByEmployeeId(99));

            Assert.That(_enrolmentService.GetEnrolmentsByCourseId(1).Count, Is.EqualTo(2));
            Assert.Throws<ValidationException>(() => _enrolmentService.GetEnrolmentsByCourseId(0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.GetEnrolmentsByCourseId(99));

            Assert.That(_enrolmentService.GetWaitlistedEnrolmentsByCourseId(1).Count, Is.EqualTo(1));
            Assert.That(_enrolmentService.GetAllEnrolments().Count, Is.EqualTo(4));

            Assert.Throws<ValidationException>(() => _enrolmentService.DropEnrolment(0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.DropEnrolment(99));
            Assert.Throws<BusinessRuleException>(() => _enrolmentService.DropEnrolment(3));
            Assert.Throws<BusinessRuleException>(() => _enrolmentService.DropEnrolment(4));
            Assert.That(_enrolmentService.DropEnrolment(2), Is.True);

            Enrolment? promoted = _enrolmentService.PromoteNextWaitlisted(1);
            Assert.That(promoted, Is.Not.Null);
            Assert.That(promoted!.Status, Is.EqualTo("Enrolled"));
            Assert.Throws<ValidationException>(() => _enrolmentService.PromoteNextWaitlisted(0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.PromoteNextWaitlisted(99));

            Assert.Throws<ValidationException>(() => _enrolmentService.MarkCourseCompleted(0));
            Assert.Throws<RecordNotFoundException>(() => _enrolmentService.MarkCourseCompleted(99));
            Assert.Throws<BusinessRuleException>(() => _enrolmentService.MarkCourseCompleted(3));
            Assert.Throws<BusinessRuleException>(() => _enrolmentService.MarkCourseCompleted(4));

            _courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(new List<CourseSkill>
            {
                new CourseSkill(1, 1, 2, 6)
            });
            Assert.Throws<InvalidSkillLevelException>(() => _enrolmentService.MarkCourseCompleted(1));
        }

        [Test]
        public void SkillGapService_HelperMethodsAndValidation_ShouldWorkAsExpected()
        {
            Employee emp = new Employee(1, "Aarav", "aarav@company.com", "Eng", 1);
            Role role = new Role(1, "Backend Dev", "APIs");

            _employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(99)).Returns((Employee?)null);
            _roleDaoMock.Setup(d => d.GetRoleById(1)).Returns(role);
            _roleDaoMock.Setup(d => d.GetRoleById(99)).Returns((Role?)null);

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

            Assert.Throws<ValidationException>(() => _skillGapService.AnalyzeSkillGap(0, 1));
            Assert.Throws<ValidationException>(() => _skillGapService.AnalyzeSkillGap(1, 0));
            Assert.Throws<RecordNotFoundException>(() => _skillGapService.AnalyzeSkillGap(99, 1));

            List<RoleSkillDetail> required = _skillGapService.GetRequiredSkillsForRole(1);
            Assert.That(required.Count, Is.EqualTo(1));
            Assert.That(required[0].RequiredLevel, Is.EqualTo(4));
            Assert.Throws<ValidationException>(() => _skillGapService.GetRequiredSkillsForRole(0));
            Assert.Throws<RecordNotFoundException>(() => _skillGapService.GetRequiredSkillsForRole(99));

            List<EmployeeSkillDetail> current = _skillGapService.GetEmployeeCurrentSkills(1);
            Assert.That(current.Count, Is.EqualTo(1));
            Assert.That(current[0].CurrentLevel, Is.EqualTo(2));
            Assert.Throws<ValidationException>(() => _skillGapService.GetEmployeeCurrentSkills(0));
            Assert.Throws<RecordNotFoundException>(() => _skillGapService.GetEmployeeCurrentSkills(99));

            List<SkillGapDetail> gaps = _skillGapService.GetSkillsNeedingImprovement(1, 1);
            Assert.That(gaps.Count, Is.EqualTo(1));
            Assert.That(gaps[0].GapScore, Is.EqualTo(2));
        }
        #endregion
    }
}
