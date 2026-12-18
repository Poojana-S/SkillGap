using Moq;
using NUnit.Framework;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Service;

namespace SkillGap.Tests
{
    [TestFixture]
    public class BusinessRuleTests
    {
        #region Fields & Test Setup
        private Mock<IEnrolmentDao> _enrolmentDaoMock = null!;
        private Mock<IEmployeeDao> _employeeDaoMock = null!;
        private Mock<ICourseDao> _courseDaoMock = null!;
        private Mock<ICourseSkillDao> _courseSkillDaoMock = null!;
        private Mock<IEmployeeSkillDao> _employeeSkillDaoMock = null!;
        private Mock<IRoleSkillDao> _roleSkillDaoMock = null!;
        private Mock<IRoleDao> _roleDaoMock = null!;
        private Mock<ISkillDao> _skillDaoMock = null!;

        private IEnrolmentService _enrolmentService = null!;
        private IEmployeeSkillService _employeeSkillService = null!;
        private IRoleSkillService _roleSkillService = null!;
        private ICourseSkillService _courseSkillService = null!;

        [SetUp]
        public void SetUp()
        {
            _enrolmentDaoMock = new Mock<IEnrolmentDao>();
            _employeeDaoMock = new Mock<IEmployeeDao>();
            _courseDaoMock = new Mock<ICourseDao>();
            _courseSkillDaoMock = new Mock<ICourseSkillDao>();
            _employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();
            _roleSkillDaoMock = new Mock<IRoleSkillDao>();
            _roleDaoMock = new Mock<IRoleDao>();
            _skillDaoMock = new Mock<ISkillDao>();

            _enrolmentService = new EnrolmentService(
                _enrolmentDaoMock.Object,
                _employeeDaoMock.Object,
                _courseDaoMock.Object,
                _courseSkillDaoMock.Object,
                _employeeSkillDaoMock.Object,
                useDatabaseTransaction: false);

            _employeeSkillService = new EmployeeSkillService(
                _employeeSkillDaoMock.Object,
                _employeeDaoMock.Object,
                _skillDaoMock.Object);

            _roleSkillService = new RoleSkillService(
                _roleSkillDaoMock.Object,
                _roleDaoMock.Object,
                _skillDaoMock.Object);

            _courseSkillService = new CourseSkillService(
                _courseSkillDaoMock.Object,
                _courseDaoMock.Object,
                _skillDaoMock.Object);
        }
        #endregion

        #region Business Rule Tests (TC01-TC04)
        [Test]
        public void TC01_BR1_EnrolEmployee_WhenSeatsAvailable_ShouldSetStatusEnrolled()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(2))
                .Returns(new Course(2, "NUnit & Clean Testing", seatLimit: 3, durationHours: 16, courseFee: 2999.00m));
            _enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 2))
                .Returns((Enrolment?)null);
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(2))
                .Returns(1);
            _enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Callback<Enrolment>(e => e.EnrolmentId = 10)
                .Returns(10);

            // Act
            Enrolment result = _enrolmentService.EnrolEmployee(employeeId: 1, courseId: 2);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Enrolled"));
            Assert.That(result.EnrolmentId, Is.EqualTo(10));
            _enrolmentDaoMock.Verify(d => d.AddEnrolment(It.Is<Enrolment>(e => e.Status == "Enrolled")), Times.Once);
        }

        [Test]
        public void TC01_BR1_EnrolEmployee_WhenCourseIsFull_ShouldPlaceOnWaitlist()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(4))
                .Returns(new Employee(4, "Sneha Iyer", "sneha@company.com", "Analytics", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            _enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(4, 1))
                .Returns((Enrolment?)null);
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1))
                .Returns(2);
            _enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Callback<Enrolment>(e => e.EnrolmentId = 11)
                .Returns(11);

            // Act
            Enrolment result = _enrolmentService.EnrolEmployee(employeeId: 4, courseId: 1);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Waitlisted"));
            _enrolmentDaoMock.Verify(d => d.AddEnrolment(It.Is<Enrolment>(e => e.Status == "Waitlisted")), Times.Once);
        }

        [Test]
        public void TC01_BR1_PromoteNextWaitlisted_WhenCourseIsFull_ShouldThrowBusinessRuleException()
        {
            // Arrange
            _courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1))
                .Returns(2);

            // Act
            Action act = () => _enrolmentService.PromoteNextWaitlisted(courseId: 1);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            _enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>()),
                Times.Never);
        }

        [Test]
        public void TC02_BR2_EnrolEmployee_WhenNoActiveOrCompletedEnrolment_ShouldSucceed()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(3))
                .Returns(new Employee(3, "Rohan Verma", "rohan@company.com", "Cloud Ops", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(2))
                .Returns(new Course(2, "NUnit & Clean Testing", seatLimit: 3, durationHours: 16, courseFee: 2999.00m));
            _enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(3, 2))
                .Returns((Enrolment?)null);
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(2))
                .Returns(0);
            _enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Returns(12);

            // Act
            Enrolment result = _enrolmentService.EnrolEmployee(employeeId: 3, courseId: 2);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Enrolled"));
            _enrolmentDaoMock.Verify(d => d.AddEnrolment(It.IsAny<Enrolment>()), Times.Once);
        }

        [Test]
        public void TC02_BR2_EnrolEmployee_DuplicateActiveEnrolment_ShouldThrowDuplicateEnrolmentException()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            _enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 1))
                .Returns(new Enrolment(1, 1, 1, "Enrolled", DateTime.Now.AddDays(-2), null));

            // Act
            Action act = () => _enrolmentService.EnrolEmployee(employeeId: 1, courseId: 1);

            // Assert
            Assert.That(act, Throws.TypeOf<DuplicateEnrolmentException>());
            _enrolmentDaoMock.Verify(d => d.AddEnrolment(It.IsAny<Enrolment>()), Times.Never);
        }

        [TestCase("Waitlisted")]
        [TestCase("Completed")]
        public void TC02_BR2_EnrolEmployee_WaitlistedOrCompleted_ShouldThrowDuplicateEnrolmentException(string existingStatus)
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            _enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 1))
                .Returns(new Enrolment(5, 1, 1, existingStatus, DateTime.Now.AddDays(-3), null));

            // Act
            Action act = () => _enrolmentService.EnrolEmployee(employeeId: 1, courseId: 1);

            // Assert
            Assert.That(act, Throws.TypeOf<DuplicateEnrolmentException>());
            _enrolmentDaoMock.Verify(d => d.AddEnrolment(It.IsAny<Enrolment>()), Times.Never);
        }

        [Test]
        public void TC02_BR2_EnrolEmployee_AfterDroppedEnrolment_ShouldAllowReEnrolment()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            _enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 1))
                .Returns((Enrolment?)null);
            _enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1))
                .Returns(1);
            _enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Callback<Enrolment>(e => e.EnrolmentId = 15)
                .Returns(15);

            // Act
            Enrolment result = _enrolmentService.EnrolEmployee(employeeId: 1, courseId: 1);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Enrolled"));
            Assert.That(result.EnrolmentId, Is.EqualTo(15));
            _enrolmentDaoMock.Verify(d => d.AddEnrolment(It.Is<Enrolment>(e => e.Status == "Enrolled")), Times.Once);
        }

        [Test]
        public void TC03_BR3_UpdateEmployeeSkill_FromCourseCompletion_ShouldIncreaseLevel()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _skillDaoMock.Setup(d => d.GetSkillById(2))
                .Returns(new Skill(2, "SQL Server & T-SQL", "Database"));
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, 1, 2, currentLevel: 1, DateTime.Now.AddDays(-5)));
            _employeeSkillDaoMock.Setup(d => d.UpdateEmployeeSkill(It.IsAny<EmployeeSkill>()))
                .Returns(true);

            // Act
            bool updated = _employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, employeeId: 1, skillId: 2, currentLevel: 4, DateTime.Now),
                isFromCourseCompletion: true);

            // Assert
            Assert.That(updated, Is.True);
            _employeeSkillDaoMock.Verify(
                d => d.UpdateEmployeeSkill(It.Is<EmployeeSkill>(es => es.CurrentLevel == 4)),
                Times.Once);
        }

        [Test]
        public void TC03_BR3_UpdateEmployeeSkill_ManualIncrease_ShouldThrowSkillUpdateNotAllowedException()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _skillDaoMock.Setup(d => d.GetSkillById(2))
                .Returns(new Skill(2, "SQL Server & T-SQL", "Database"));
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, 1, 2, currentLevel: 1, DateTime.Now.AddDays(-5)));

            // Act
            Action act = () => _employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, employeeId: 1, skillId: 2, currentLevel: 3, DateTime.Now),
                isFromCourseCompletion: false);

            // Assert
            Assert.That(act, Throws.TypeOf<SkillUpdateNotAllowedException>());
            _employeeSkillDaoMock.Verify(d => d.UpdateEmployeeSkill(It.IsAny<EmployeeSkill>()), Times.Never);
        }

        [TestCase(1)]
        [TestCase(5)]
        public void TC04_BR4_RoleSkillLevel_Within1To5_ShouldSucceed(int validLevel)
        {
            // Arrange
            _roleDaoMock.Setup(d => d.GetRoleById(2))
                .Returns(new Role(2, "Senior Backend Developer", "Backend architecture"));
            _skillDaoMock.Setup(d => d.GetSkillById(4))
                .Returns(new Skill(4, "Docker & Containers", "DevOps"));
            _roleSkillDaoMock.Setup(d => d.GetRoleSkill(2, 4))
                .Returns((RoleSkill?)null);
            _roleSkillDaoMock.Setup(d => d.AddRoleSkill(It.IsAny<RoleSkill>()))
                .Returns(20);

            // Act
            int newId = _roleSkillService.AddRoleSkill(new RoleSkill(0, roleId: 2, skillId: 4, requiredLevel: validLevel));

            // Assert
            Assert.That(newId, Is.EqualTo(20));
            _roleSkillDaoMock.Verify(d => d.AddRoleSkill(It.Is<RoleSkill>(rs => rs.RequiredLevel == validLevel)), Times.Once);
        }

        [TestCase(0)]
        [TestCase(6)]
        public void TC04_BR4_RoleSkillLevel_OutOfRange_ShouldThrowInvalidSkillLevelException(int invalidLevel)
        {
            // Arrange
            RoleSkill invalidRoleSkill = new RoleSkill(0, roleId: 2, skillId: 4, requiredLevel: invalidLevel);

            // Act
            Action act = () => _roleSkillService.AddRoleSkill(invalidRoleSkill);

            // Assert
            Assert.That(act, Throws.TypeOf<InvalidSkillLevelException>());
            _roleSkillDaoMock.Verify(d => d.AddRoleSkill(It.IsAny<RoleSkill>()), Times.Never);
        }

        [TestCase(0)]
        [TestCase(6)]
        public void TC04_BR4_CourseSkillAndEmployeeSkill_OutOfRangeLevel_ShouldThrowInvalidSkillLevelException(int invalidLevel)
        {
            // Arrange
            CourseSkill invalidCourseSkill = new CourseSkill(0, courseId: 1, skillId: 2, targetLevel: invalidLevel);
            EmployeeSkill invalidEmployeeSkill = new EmployeeSkill(0, employeeId: 1, skillId: 2, currentLevel: invalidLevel, DateTime.Now);

            // Act
            Action addCourseSkillAct = () => _courseSkillService.AddCourseSkill(invalidCourseSkill);
            Action assignEmployeeSkillAct = () => _employeeSkillService.AssignInitialSkill(invalidEmployeeSkill);

            // Assert
            Assert.That(addCourseSkillAct, Throws.TypeOf<InvalidSkillLevelException>());
            Assert.That(assignEmployeeSkillAct, Throws.TypeOf<InvalidSkillLevelException>());
            _courseSkillDaoMock.Verify(d => d.AddCourseSkill(It.IsAny<CourseSkill>()), Times.Never);
            _employeeSkillDaoMock.Verify(d => d.AddEmployeeSkill(It.IsAny<EmployeeSkill>()), Times.Never);
        }
        #endregion
    }
}
