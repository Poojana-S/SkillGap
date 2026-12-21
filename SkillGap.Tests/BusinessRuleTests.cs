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
        #region Business Rule Tests (TC01-TC04)
        [Test]
        public void TC01_BR1_EnrolEmployee_WhenSeatsAvailable_ShouldSetStatusEnrolled()
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            courseDaoMock.Setup(d => d.GetCourseById(2))
                .Returns(new Course(2, "NUnit & Clean Testing", seatLimit: 3, durationHours: 16, courseFee: 2999.00m));
            enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 2))
                .Returns((Enrolment?)null);
            enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(2))
                .Returns(1);
            enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Callback<Enrolment>(e => e.EnrolmentId = 10)
                .Returns(10);

            // Act
            var result = enrolmentService.EnrolEmployee(employeeId: 1, courseId: 2);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Enrolled"));
            Assert.That(result.EnrolmentId, Is.EqualTo(10));
            enrolmentDaoMock.Verify(d => d.AddEnrolment(It.Is<Enrolment>(e => e.Status == "Enrolled")), Times.Once);
        }

        [Test]
        public void TC01_BR1_EnrolEmployee_WhenCourseIsFull_ShouldPlaceOnWaitlist()
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(4))
                .Returns(new Employee(4, "Sneha Iyer", "sneha@company.com", "Analytics", 1));
            courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(4, 1))
                .Returns((Enrolment?)null);
            enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1))
                .Returns(2);
            enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Callback<Enrolment>(e => e.EnrolmentId = 11)
                .Returns(11);

            // Act
            var result = enrolmentService.EnrolEmployee(employeeId: 4, courseId: 1);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Waitlisted"));
            enrolmentDaoMock.Verify(d => d.AddEnrolment(It.Is<Enrolment>(e => e.Status == "Waitlisted")), Times.Once);
        }

        [Test]
        public void TC01_BR1_PromoteNextWaitlisted_WhenCourseIsFull_ShouldThrowBusinessRuleException()
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1))
                .Returns(2);

            // Act
            Action act = () => enrolmentService.PromoteNextWaitlisted(courseId: 1);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>()),
                Times.Never);
        }

        [Test]
        public void TC02_BR2_EnrolEmployee_WhenNoActiveOrCompletedEnrolment_ShouldSucceed()
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(3))
                .Returns(new Employee(3, "Rohan Verma", "rohan@company.com", "Cloud Ops", 1));
            courseDaoMock.Setup(d => d.GetCourseById(2))
                .Returns(new Course(2, "NUnit & Clean Testing", seatLimit: 3, durationHours: 16, courseFee: 2999.00m));
            enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(3, 2))
                .Returns((Enrolment?)null);
            enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(2))
                .Returns(0);
            enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Returns(12);

            // Act
            var result = enrolmentService.EnrolEmployee(employeeId: 3, courseId: 2);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Enrolled"));
            enrolmentDaoMock.Verify(d => d.AddEnrolment(It.IsAny<Enrolment>()), Times.Once);
        }

        [Test]
        public void TC02_BR2_EnrolEmployee_DuplicateActiveEnrolment_ShouldThrowDuplicateEnrolmentException()
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 1))
                .Returns(new Enrolment(1, 1, 1, "Enrolled", DateTime.Now.AddDays(-2), null));

            // Act
            Action act = () => enrolmentService.EnrolEmployee(employeeId: 1, courseId: 1);

            // Assert
            Assert.That(act, Throws.TypeOf<DuplicateEnrolmentException>());
            enrolmentDaoMock.Verify(d => d.AddEnrolment(It.IsAny<Enrolment>()), Times.Never);
        }

        [TestCase("Waitlisted")]
        [TestCase("Completed")]
        public void TC02_BR2_EnrolEmployee_WaitlistedOrCompleted_ShouldThrowDuplicateEnrolmentException(string existingStatus)
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 1))
                .Returns(new Enrolment(5, 1, 1, existingStatus, DateTime.Now.AddDays(-3), null));

            // Act
            Action act = () => enrolmentService.EnrolEmployee(employeeId: 1, courseId: 1);

            // Assert
            Assert.That(act, Throws.TypeOf<DuplicateEnrolmentException>());
            enrolmentDaoMock.Verify(d => d.AddEnrolment(It.IsAny<Enrolment>()), Times.Never);
        }

        [Test]
        public void TC02_BR2_EnrolEmployee_AfterDroppedEnrolment_ShouldAllowReEnrolment()
        {
            // Arrange
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            courseDaoMock.Setup(d => d.GetCourseById(1))
                .Returns(new Course(1, "SQL Server Bootcamp", seatLimit: 2, durationHours: 20, courseFee: 3999.00m));
            enrolmentDaoMock.Setup(d => d.GetActiveOrCompletedEnrolment(1, 1))
                .Returns((Enrolment?)null);
            enrolmentDaoMock.Setup(d => d.GetEnrolledCountByCourseId(1))
                .Returns(1);
            enrolmentDaoMock.Setup(d => d.AddEnrolment(It.IsAny<Enrolment>()))
                .Callback<Enrolment>(e => e.EnrolmentId = 15)
                .Returns(15);

            // Act
            var result = enrolmentService.EnrolEmployee(employeeId: 1, courseId: 1);

            // Assert
            Assert.That(result.Status, Is.EqualTo("Enrolled"));
            Assert.That(result.EnrolmentId, Is.EqualTo(15));
            enrolmentDaoMock.Verify(d => d.AddEnrolment(It.Is<Enrolment>(e => e.Status == "Enrolled")), Times.Once);
        }

        [Test]
        public void TC03_BR3_UpdateEmployeeSkill_FromCourseCompletion_ShouldIncreaseLevel()
        {
            // Arrange
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var skillDaoMock = new Mock<ISkillDao>();

            var employeeSkillService = new EmployeeSkillService(
                employeeSkillDaoMock.Object,
                employeeDaoMock.Object,
                skillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            skillDaoMock.Setup(d => d.GetSkillById(2))
                .Returns(new Skill(2, "SQL Server & T-SQL", "Database"));
            employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, 1, 2, currentLevel: 1, DateTime.Now.AddDays(-5)));
            employeeSkillDaoMock.Setup(d => d.UpdateEmployeeSkill(It.IsAny<EmployeeSkill>()))
                .Returns(true);

            // Act
            var updated = employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, employeeId: 1, skillId: 2, currentLevel: 4, DateTime.Now),
                isFromCourseCompletion: true);

            // Assert
            Assert.That(updated, Is.True);
            employeeSkillDaoMock.Verify(
                d => d.UpdateEmployeeSkill(It.Is<EmployeeSkill>(es => es.CurrentLevel == 4)),
                Times.Once);
        }

        [Test]
        public void TC03_BR3_UpdateEmployeeSkill_ManualIncrease_ShouldThrowSkillUpdateNotAllowedException()
        {
            // Arrange
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var skillDaoMock = new Mock<ISkillDao>();

            var employeeSkillService = new EmployeeSkillService(
                employeeSkillDaoMock.Object,
                employeeDaoMock.Object,
                skillDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            skillDaoMock.Setup(d => d.GetSkillById(2))
                .Returns(new Skill(2, "SQL Server & T-SQL", "Database"));
            employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, 1, 2, currentLevel: 1, DateTime.Now.AddDays(-5)));

            // Act
            Action act = () => employeeSkillService.UpdateEmployeeSkill(
                new EmployeeSkill(0, employeeId: 1, skillId: 2, currentLevel: 3, DateTime.Now),
                isFromCourseCompletion: false);

            // Assert
            Assert.That(act, Throws.TypeOf<SkillUpdateNotAllowedException>());
            employeeSkillDaoMock.Verify(d => d.UpdateEmployeeSkill(It.IsAny<EmployeeSkill>()), Times.Never);
        }

        [TestCase(1)]
        [TestCase(5)]
        public void TC04_BR4_RoleSkillLevel_Within1To5_ShouldSucceed(int validLevel)
        {
            // Arrange
            var roleSkillDaoMock = new Mock<IRoleSkillDao>();
            var roleDaoMock = new Mock<IRoleDao>();
            var skillDaoMock = new Mock<ISkillDao>();

            var roleSkillService = new RoleSkillService(
                roleSkillDaoMock.Object,
                roleDaoMock.Object,
                skillDaoMock.Object);

            roleDaoMock.Setup(d => d.GetRoleById(2))
                .Returns(new Role(2, "Senior Backend Developer", "Backend architecture"));
            skillDaoMock.Setup(d => d.GetSkillById(4))
                .Returns(new Skill(4, "Docker & Containers", "DevOps"));
            roleSkillDaoMock.Setup(d => d.GetRoleSkill(2, 4))
                .Returns((RoleSkill?)null);
            roleSkillDaoMock.Setup(d => d.AddRoleSkill(It.IsAny<RoleSkill>()))
                .Returns(20);

            // Act
            var newId = roleSkillService.AddRoleSkill(new RoleSkill(0, roleId: 2, skillId: 4, requiredLevel: validLevel));

            // Assert
            Assert.That(newId, Is.EqualTo(20));
            roleSkillDaoMock.Verify(d => d.AddRoleSkill(It.Is<RoleSkill>(rs => rs.RequiredLevel == validLevel)), Times.Once);
        }

        [TestCase(0)]
        [TestCase(6)]
        public void TC04_BR4_RoleSkillLevel_OutOfRange_ShouldThrowInvalidSkillLevelException(int invalidLevel)
        {
            // Arrange
            var roleSkillDaoMock = new Mock<IRoleSkillDao>();
            var roleDaoMock = new Mock<IRoleDao>();
            var skillDaoMock = new Mock<ISkillDao>();

            var roleSkillService = new RoleSkillService(
                roleSkillDaoMock.Object,
                roleDaoMock.Object,
                skillDaoMock.Object);

            var invalidRoleSkill = new RoleSkill(0, roleId: 2, skillId: 4, requiredLevel: invalidLevel);

            // Act
            Action act = () => roleSkillService.AddRoleSkill(invalidRoleSkill);

            // Assert
            Assert.That(act, Throws.TypeOf<InvalidSkillLevelException>());
            roleSkillDaoMock.Verify(d => d.AddRoleSkill(It.IsAny<RoleSkill>()), Times.Never);
        }

        [TestCase(0)]
        [TestCase(6)]
        public void TC04_BR4_CourseSkillAndEmployeeSkill_OutOfRangeLevel_ShouldThrowInvalidSkillLevelException(int invalidLevel)
        {
            // Arrange
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var skillDaoMock = new Mock<ISkillDao>();

            var courseSkillService = new CourseSkillService(
                courseSkillDaoMock.Object,
                courseDaoMock.Object,
                skillDaoMock.Object);

            var employeeSkillService = new EmployeeSkillService(
                employeeSkillDaoMock.Object,
                employeeDaoMock.Object,
                skillDaoMock.Object);

            var invalidCourseSkill = new CourseSkill(0, courseId: 1, skillId: 2, targetLevel: invalidLevel);
            var invalidEmployeeSkill = new EmployeeSkill(0, employeeId: 1, skillId: 2, currentLevel: invalidLevel, DateTime.Now);

            // Act
            Action addCourseSkillAct = () => courseSkillService.AddCourseSkill(invalidCourseSkill);
            Action assignEmployeeSkillAct = () => employeeSkillService.AssignInitialSkill(invalidEmployeeSkill);

            // Assert
            Assert.That(addCourseSkillAct, Throws.TypeOf<InvalidSkillLevelException>());
            Assert.That(assignEmployeeSkillAct, Throws.TypeOf<InvalidSkillLevelException>());
            courseSkillDaoMock.Verify(d => d.AddCourseSkill(It.IsAny<CourseSkill>()), Times.Never);
            employeeSkillDaoMock.Verify(d => d.AddEmployeeSkill(It.IsAny<EmployeeSkill>()), Times.Never);
        }
        #endregion
    }
}
