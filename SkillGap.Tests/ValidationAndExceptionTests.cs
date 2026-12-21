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
        #region Validation & Exception Tests (TC07-TC08)
        [Test]
        public void TC07_NotFound_GetEmployeeById_WhenMissing_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var employeeService = new EmployeeService(employeeDaoMock.Object);
            employeeDaoMock.Setup(d => d.GetEmployeeById(999)).Returns((Employee?)null);

            // Act
            Action act = () => employeeService.GetEmployeeById(999);

            // Assert
            Assert.That(act, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void TC07_NotFound_GetCourseById_WhenMissing_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            var courseDaoMock = new Mock<ICourseDao>();
            var courseService = new CourseService(courseDaoMock.Object);
            courseDaoMock.Setup(d => d.GetCourseById(999)).Returns((Course?)null);

            // Act
            Action act = () => courseService.GetCourseById(999);

            // Assert
            Assert.That(act, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void TC07_NotFound_AnalyzeSkillGap_WhenTargetRoleMissing_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            var skillGapDaoMock = new Mock<ISkillGapDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var roleDaoMock = new Mock<IRoleDao>();

            var skillGapService = new SkillGapService(
                skillGapDaoMock.Object,
                employeeDaoMock.Object,
                roleDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            roleDaoMock.Setup(d => d.GetRoleById(999)).Returns((Role?)null);

            // Act
            Action act = () => skillGapService.AnalyzeSkillGap(employeeId: 1, targetRoleId: 999);

            // Assert
            Assert.That(act, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void TC07_NotFound_MissingRoleSkillEnrolmentAndEnrolTargets_ShouldThrowRecordNotFoundException()
        {
            // Arrange
            var roleDaoMock = new Mock<IRoleDao>();
            var skillDaoMock = new Mock<ISkillDao>();
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var roleService = new RoleService(roleDaoMock.Object, employeeDaoMock.Object);
            var skillService = new SkillService(skillDaoMock.Object);
            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            roleDaoMock.Setup(d => d.GetRoleById(999)).Returns((Role?)null);
            skillDaoMock.Setup(d => d.GetSkillById(999)).Returns((Skill?)null);
            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(999)).Returns((Enrolment?)null);
            employeeDaoMock.Setup(d => d.GetEmployeeById(999)).Returns((Employee?)null);
            employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            courseDaoMock.Setup(d => d.GetCourseById(999)).Returns((Course?)null);

            // Act
            Action getRoleAct = () => roleService.GetRoleById(999);
            Action getSkillAct = () => skillService.GetSkillById(999);
            Action getEnrolmentAct = () => enrolmentService.GetEnrolmentById(999);
            Action enrolMissingEmployeeAct = () => enrolmentService.EnrolEmployee(employeeId: 999, courseId: 1);
            Action enrolMissingCourseAct = () => enrolmentService.EnrolEmployee(employeeId: 1, courseId: 999);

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
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var employeeService = new EmployeeService(employeeDaoMock.Object);
            var invalidEmployee = new Employee(0, fullName, email, department, null);

            // Act
            Action act = () => employeeService.AddEmployee(invalidEmployee);

            // Assert
            Assert.That(act, Throws.TypeOf<ValidationException>());
            employeeDaoMock.Verify(d => d.AddEmployee(It.IsAny<Employee>()), Times.Never);
        }

        [TestCase("", 10, 10, 500)]
        [TestCase("Valid Course", 0, 10, 500)]
        [TestCase("Valid Course", 10, 0, 500)]
        [TestCase("Valid Course", 10, 10, -100)]
        public void TC08_Validation_AddCourse_InvalidInput_ShouldThrowValidationException(
            string title, int seatLimit, int durationHours, decimal fee)
        {
            // Arrange
            var courseDaoMock = new Mock<ICourseDao>();
            var courseService = new CourseService(courseDaoMock.Object);
            var invalidCourse = new Course(0, title, seatLimit, durationHours, fee);

            // Act
            Action act = () => courseService.AddCourse(invalidCourse);

            // Assert
            Assert.That(act, Throws.TypeOf<ValidationException>());
            courseDaoMock.Verify(d => d.AddCourse(It.IsAny<Course>()), Times.Never);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void TC08_Validation_RoleSkillAndNonPositiveIds_ShouldThrowValidationException(int nonPositiveId)
        {
            // Arrange
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var roleDaoMock = new Mock<IRoleDao>();
            var skillDaoMock = new Mock<ISkillDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var enrolmentDaoMock = new Mock<IEnrolmentDao>();
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();

            var employeeService = new EmployeeService(employeeDaoMock.Object);
            var roleService = new RoleService(roleDaoMock.Object, employeeDaoMock.Object);
            var skillService = new SkillService(skillDaoMock.Object);
            var courseService = new CourseService(courseDaoMock.Object);
            var enrolmentService = new EnrolmentService(
                enrolmentDaoMock.Object,
                employeeDaoMock.Object,
                courseDaoMock.Object,
                courseSkillDaoMock.Object,
                employeeSkillDaoMock.Object);

            var emptyRole = new Role(0, "", "Description");
            var tooLongRole = new Role(0, new string('R', 101), "Description");
            var emptySkillName = new Skill(0, "", "Database");
            var emptySkillCategory = new Skill(0, "SQL", "");

            // Act
            Action addEmptyRoleAct = () => roleService.AddRole(emptyRole);
            Action addLongRoleAct = () => roleService.AddRole(tooLongRole);
            Action addEmptySkillNameAct = () => skillService.AddSkill(emptySkillName);
            Action addEmptySkillCatAct = () => skillService.AddSkill(emptySkillCategory);
            Action getEmpAct = () => employeeService.GetEmployeeById(nonPositiveId);
            Action getRoleAct = () => roleService.GetRoleById(nonPositiveId);
            Action getSkillAct = () => skillService.GetSkillById(nonPositiveId);
            Action getCourseAct = () => courseService.GetCourseById(nonPositiveId);
            Action getEnrolmentAct = () => enrolmentService.GetEnrolmentById(nonPositiveId);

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
            roleDaoMock.Verify(d => d.AddRole(It.IsAny<Role>()), Times.Never);
            skillDaoMock.Verify(d => d.AddSkill(It.IsAny<Skill>()), Times.Never);
        }
        #endregion
    }
}
