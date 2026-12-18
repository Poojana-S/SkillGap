using Moq;
using NUnit.Framework;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Service;

namespace SkillGap.Tests
{
    [TestFixture]
    public class ValidationAndExceptionTests
    {
        #region Fields & Test Setup
        private Mock<IEmployeeDao> _employeeDaoMock = null!;
        private Mock<IRoleDao> _roleDaoMock = null!;
        private Mock<ISkillDao> _skillDaoMock = null!;
        private Mock<ICourseDao> _courseDaoMock = null!;
        private Mock<ISkillGapDao> _skillGapDaoMock = null!;
        private Mock<IEnrolmentDao> _enrolmentDaoMock = null!;
        private Mock<ICourseSkillDao> _courseSkillDaoMock = null!;
        private Mock<IEmployeeSkillDao> _employeeSkillDaoMock = null!;

        private IEmployeeService _employeeService = null!;
        private IRoleService _roleService = null!;
        private ISkillService _skillService = null!;
        private ICourseService _courseService = null!;
        private ISkillGapService _skillGapService = null!;
        private IEnrolmentService _enrolmentService = null!;

        [SetUp]
        public void SetUp()
        {
            _employeeDaoMock = new Mock<IEmployeeDao>();
            _roleDaoMock = new Mock<IRoleDao>();
            _skillDaoMock = new Mock<ISkillDao>();
            _courseDaoMock = new Mock<ICourseDao>();
            _skillGapDaoMock = new Mock<ISkillGapDao>();
            _enrolmentDaoMock = new Mock<IEnrolmentDao>();
            _courseSkillDaoMock = new Mock<ICourseSkillDao>();
            _employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            _employeeService = new EmployeeService(_employeeDaoMock.Object);
            _roleService = new RoleService(_roleDaoMock.Object, _employeeDaoMock.Object);
            _skillService = new SkillService(_skillDaoMock.Object);
            _courseService = new CourseService(_courseDaoMock.Object);
            _skillGapService = new SkillGapService(
                _skillGapDaoMock.Object,
                _employeeDaoMock.Object,
                _roleDaoMock.Object);
            _enrolmentService = new EnrolmentService(
                _enrolmentDaoMock.Object,
                _employeeDaoMock.Object,
                _courseDaoMock.Object,
                _courseSkillDaoMock.Object,
                _employeeSkillDaoMock.Object,
                useDatabaseTransaction: false);
        }
        #endregion

        #region Validation & Exception Tests (TC07-TC08)
        [Test]
        public void TC07_NotFound_GetEmployeeById_WhenMissing_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(999)).Returns((Employee?)null);

            // Act
            Action act = () => _employeeService.GetEmployeeById(999);

            // Assert
            Assert.That(act, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void TC07_NotFound_GetCourseById_WhenMissing_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            _courseDaoMock.Setup(d => d.GetCourseById(999)).Returns((Course?)null);

            // Act
            Action act = () => _courseService.GetCourseById(999);

            // Assert
            Assert.That(act, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void TC07_NotFound_AnalyzeSkillGap_WhenTargetRoleMissing_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _roleDaoMock.Setup(d => d.GetRoleById(999)).Returns((Role?)null);

            // Act
            Action act = () => _skillGapService.AnalyzeSkillGap(employeeId: 1, targetRoleId: 999);

            // Assert
            Assert.That(act, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void TC07_NotFound_MissingRoleSkillEnrolmentAndEnrolTargets_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            _roleDaoMock.Setup(d => d.GetRoleById(999)).Returns((Role?)null);
            _skillDaoMock.Setup(d => d.GetSkillById(999)).Returns((Skill?)null);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(999)).Returns((Enrolment?)null);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(999)).Returns((Employee?)null);
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(999)).Returns((Course?)null);

            // Act
            Action getRoleAct = () => _roleService.GetRoleById(999);
            Action getSkillAct = () => _skillService.GetSkillById(999);
            Action getEnrolmentAct = () => _enrolmentService.GetEnrolmentById(999);
            Action enrolMissingEmployeeAct = () => _enrolmentService.EnrolEmployee(employeeId: 999, courseId: 1);
            Action enrolMissingCourseAct = () => _enrolmentService.EnrolEmployee(employeeId: 1, courseId: 999);

            // Assert
            Assert.That(getRoleAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(getSkillAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(getEnrolmentAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(enrolMissingEmployeeAct, Throws.TypeOf<RecordNotFoundException>());
            Assert.That(enrolMissingCourseAct, Throws.TypeOf<RecordNotFoundException>());
        }

        [TestCase("", "valid@company.com", "Engineering")]
        [TestCase("John Doe", "invalid-email", "Engineering")]
        [TestCase("John Doe", "john@company.com", "")]
        public void TC08_Validation_AddEmployee_InvalidInput_ShouldThrowValidationException(
            string fullName, string email, string department)
        {
            // Arrange
            Employee invalidEmployee = new Employee(0, fullName, email, department, null);

            // Act
            Action act = () => _employeeService.AddEmployee(invalidEmployee);

            // Assert
            Assert.That(act, Throws.TypeOf<ValidationException>());
            _employeeDaoMock.Verify(d => d.AddEmployee(It.IsAny<Employee>()), Times.Never);
        }

        [TestCase("", 10, 10, 500)]
        [TestCase("Valid Course", 0, 10, 500)]
        [TestCase("Valid Course", 10, 0, 500)]
        [TestCase("Valid Course", 10, 10, -100)]
        public void TC08_Validation_AddCourse_InvalidInput_ShouldThrowValidationException(
            string title, int seatLimit, int durationHours, decimal fee)
        {
            // Arrange
            Course invalidCourse = new Course(0, title, seatLimit, durationHours, fee);

            // Act
            Action act = () => _courseService.AddCourse(invalidCourse);

            // Assert
            Assert.That(act, Throws.TypeOf<ValidationException>());
            _courseDaoMock.Verify(d => d.AddCourse(It.IsAny<Course>()), Times.Never);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void TC08_Validation_RoleSkillAndNonPositiveIds_ShouldThrowValidationException(int nonPositiveId)
        {
            // Arrange
            Role emptyRole = new Role(0, "", "Description");
            Role tooLongRole = new Role(0, new string('R', 101), "Description");
            Skill emptySkillName = new Skill(0, "", "Database");
            Skill emptySkillCategory = new Skill(0, "SQL", "");

            // Act
            Action addEmptyRoleAct = () => _roleService.AddRole(emptyRole);
            Action addLongRoleAct = () => _roleService.AddRole(tooLongRole);
            Action addEmptySkillNameAct = () => _skillService.AddSkill(emptySkillName);
            Action addEmptySkillCatAct = () => _skillService.AddSkill(emptySkillCategory);
            Action getEmpAct = () => _employeeService.GetEmployeeById(nonPositiveId);
            Action getRoleAct = () => _roleService.GetRoleById(nonPositiveId);
            Action getSkillAct = () => _skillService.GetSkillById(nonPositiveId);
            Action getCourseAct = () => _courseService.GetCourseById(nonPositiveId);
            Action getEnrolmentAct = () => _enrolmentService.GetEnrolmentById(nonPositiveId);

            // Assert
            Assert.That(addEmptyRoleAct, Throws.TypeOf<ValidationException>());
            Assert.That(addLongRoleAct, Throws.TypeOf<ValidationException>());
            Assert.That(addEmptySkillNameAct, Throws.TypeOf<ValidationException>());
            Assert.That(addEmptySkillCatAct, Throws.TypeOf<ValidationException>());
            Assert.That(getEmpAct, Throws.TypeOf<ValidationException>());
            Assert.That(getRoleAct, Throws.TypeOf<ValidationException>());
            Assert.That(getSkillAct, Throws.TypeOf<ValidationException>());
            Assert.That(getCourseAct, Throws.TypeOf<ValidationException>());
            Assert.That(getEnrolmentAct, Throws.TypeOf<ValidationException>());
            _roleDaoMock.Verify(d => d.AddRole(It.IsAny<Role>()), Times.Never);
            _skillDaoMock.Verify(d => d.AddSkill(It.IsAny<Skill>()), Times.Never);
        }
        #endregion
    }
}
