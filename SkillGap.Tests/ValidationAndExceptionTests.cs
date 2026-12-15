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
        private Mock<ICourseDao> _courseDaoMock = null!;
        private Mock<ISkillGapDao> _skillGapDaoMock = null!;

        private IEmployeeService _employeeService = null!;
        private ICourseService _courseService = null!;
        private ISkillGapService _skillGapService = null!;

        [SetUp]
        public void SetUp()
        {
            _employeeDaoMock = new Mock<IEmployeeDao>();
            _roleDaoMock = new Mock<IRoleDao>();
            _courseDaoMock = new Mock<ICourseDao>();
            _skillGapDaoMock = new Mock<ISkillGapDao>();

            _employeeService = new EmployeeService(_employeeDaoMock.Object);
            _courseService = new CourseService(_courseDaoMock.Object);
            _skillGapService = new SkillGapService(
                _skillGapDaoMock.Object,
                _employeeDaoMock.Object,
                _roleDaoMock.Object);
        }
        #endregion

        #region Validation & Exception Tests (TC07-TC08)
        [Test]
        public void TC07_NotFound_GetEmployeeById_WhenMissing_ShouldThrowRecordNotFoundException()
        {
            _employeeDaoMock.Setup(d => d.GetEmployeeById(999)).Returns((Employee?)null);

            Assert.Throws<RecordNotFoundException>(() => _employeeService.GetEmployeeById(999));
        }

        [Test]
        public void TC07_NotFound_GetCourseById_WhenMissing_ShouldThrowRecordNotFoundException()
        {
            _courseDaoMock.Setup(d => d.GetCourseById(999)).Returns((Course?)null);

            Assert.Throws<RecordNotFoundException>(() => _courseService.GetCourseById(999));
        }

        [Test]
        public void TC07_NotFound_AnalyzeSkillGap_WhenTargetRoleMissing_ShouldThrowRecordNotFoundException()
        {
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _roleDaoMock.Setup(d => d.GetRoleById(999)).Returns((Role?)null);

            Assert.Throws<RecordNotFoundException>(() =>
                _skillGapService.AnalyzeSkillGap(employeeId: 1, targetRoleId: 999));
        }

        [TestCase("", "valid@company.com", "Engineering")]
        [TestCase("John Doe", "invalid-email", "Engineering")]
        [TestCase("John Doe", "john@company.com", "")]
        public void TC08_Validation_AddEmployee_InvalidInput_ShouldThrowValidationException(
            string fullName, string email, string department)
        {
            Assert.Throws<ValidationException>(() =>
                _employeeService.AddEmployee(new Employee(0, fullName, email, department, null)));

            _employeeDaoMock.Verify(d => d.AddEmployee(It.IsAny<Employee>()), Times.Never);
        }

        [TestCase("", 10, 10, 500)]
        [TestCase("Valid Course", 0, 10, 500)]
        [TestCase("Valid Course", 10, 0, 500)]
        [TestCase("Valid Course", 10, 10, -100)]
        public void TC08_Validation_AddCourse_InvalidInput_ShouldThrowValidationException(
            string title, int seatLimit, int durationHours, decimal fee)
        {
            Assert.Throws<ValidationException>(() =>
                _courseService.AddCourse(new Course(0, title, seatLimit, durationHours, fee)));

            _courseDaoMock.Verify(d => d.AddCourse(It.IsAny<Course>()), Times.Never);
        }
        #endregion
    }
}
