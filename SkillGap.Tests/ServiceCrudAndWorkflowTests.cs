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
        #region RoleService & SkillService Tests
        [Test]
        public void RoleService_CrudAndRules_ShouldWorkAsExpected()
        {
            // Arrange
            var roleDaoMock = new Mock<IRoleDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var roleService = new RoleService(roleDaoMock.Object, employeeDaoMock.Object);

            var existing = new Role(2, "QA Engineer", "Testing");
            roleDaoMock.Setup(d => d.GetRoleById(2)).Returns(existing);
            roleDaoMock.Setup(d => d.GetRoleById(99)).Returns((Role?)null);
            roleDaoMock.Setup(d => d.GetAllRoles()).Returns(new List<Role>
            {
                new Role(1, "Backend Developer", "APIs"),
                existing
            });
            roleDaoMock.Setup(d => d.AddRole(It.IsAny<Role>())).Returns(10);
            roleDaoMock.Setup(d => d.UpdateRole(It.IsAny<Role>())).Returns(true);
            roleDaoMock.Setup(d => d.DeleteRole(2)).Returns(true);
            employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee>
            {
                new Employee(1, "Aarav", "aarav@company.com", "Engineering", 1)
            });

            var newRole = new Role(0, "  Cloud Architect  ", "   ");

            // Act
            var addedId = roleService.AddRole(newRole);
            Action duplicateAddAct = () => roleService.AddRole(new Role(0, "backend developer", "Dup"));
            var allRoles = roleService.GetAllRoles();
            var updated = roleService.UpdateRole(new Role(2, " Senior QA Engineer ", " Automation "));
            Action duplicateUpdateAct = () => roleService.UpdateRole(new Role(2, "backend developer", "Dup"));
            var deleted = roleService.DeleteRole(2);

            // Assert
            Assert.That(addedId, Is.EqualTo(10));
            Assert.That(newRole.RoleName, Is.EqualTo("Cloud Architect"));
            Assert.That(newRole.Description, Is.Null);
            Assert.That(duplicateAddAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(allRoles.Count, Is.EqualTo(2));
            Assert.That(updated, Is.True);
            Assert.That(duplicateUpdateAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);

            // Arrange assigned role
            employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee>
            {
                new Employee(1, "Aarav", "aarav@company.com", "Engineering", 2)
            });

            // Act
            Action deleteAssignedAct = () => roleService.DeleteRole(2);

            // Assert
            Assert.That(deleteAssignedAct, Throws.TypeOf<BusinessRuleException>());
        }

        [Test]
        public void SkillService_CrudAndRules_ShouldWorkAsExpected()
        {
            // Arrange
            var skillDaoMock = new Mock<ISkillDao>();
            var skillService = new SkillService(skillDaoMock.Object);

            var existing = new Skill(1, "C# Programming", "Programming");
            skillDaoMock.Setup(d => d.GetAllSkills()).Returns(new List<Skill>
            {
                existing,
                new Skill(2, "SQL Server", "Database")
            });
            skillDaoMock.Setup(d => d.AddSkill(It.IsAny<Skill>())).Returns(5);
            skillDaoMock.Setup(d => d.GetSkillById(1)).Returns(existing);
            skillDaoMock.Setup(d => d.GetSkillById(99)).Returns((Skill?)null);
            skillDaoMock.Setup(d => d.UpdateSkill(It.IsAny<Skill>())).Returns(true);
            skillDaoMock.Setup(d => d.DeleteSkill(1)).Returns(true);

            // Act
            var addedId = skillService.AddSkill(new Skill(0, "  Docker  ", "  DevOps  "));
            Action dupAddAct = () => skillService.AddSkill(new Skill(0, "c# programming", "Programming"));
            var fetched = skillService.GetSkillById(1);
            var allSkills = skillService.GetAllSkills();
            var updated = skillService.UpdateSkill(new Skill(1, "C# 12", "Programming"));
            Action dupUpdateAct = () => skillService.UpdateSkill(new Skill(1, "sql server", "Database"));
            var deleted = skillService.DeleteSkill(1);
            Action deleteMissingAct = () => skillService.DeleteSkill(99);

            // Assert
            Assert.That(addedId, Is.EqualTo(5));
            Assert.That(dupAddAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(fetched.SkillName, Is.EqualTo("C# Programming"));
            Assert.That(allSkills.Count, Is.EqualTo(2));
            Assert.That(updated, Is.True);
            Assert.That(dupUpdateAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteMissingAct, Throws.TypeOf<RecordNotFoundException>());
        }
        #endregion

        #region EmployeeService & CourseService Tests
        [Test]
        public void EmployeeService_CrudAndDuplicateEmail_ShouldWorkAsExpected()
        {
            // Arrange
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var employeeService = new EmployeeService(employeeDaoMock.Object);

            var emp1 = new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1);
            var emp2 = new Employee(2, "Priya Nair", "priya@company.com", "Analytics", 2);
            employeeDaoMock.Setup(d => d.GetAllEmployees()).Returns(new List<Employee> { emp1, emp2 });
            employeeDaoMock.Setup(d => d.AddEmployee(It.IsAny<Employee>())).Returns(3);
            employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp1);
            employeeDaoMock.Setup(d => d.GetEmployeeById(99)).Returns((Employee?)null);
            employeeDaoMock.Setup(d => d.UpdateEmployee(It.IsAny<Employee>())).Returns(true);
            employeeDaoMock.Setup(d => d.DeleteEmployee(1)).Returns(true);

            // Act
            var addedId = employeeService.AddEmployee(new Employee(0, "  Karan Mehta  ", "  karan@company.com ", "  Cloud  ", 1));
            Action dupAddAct = () => employeeService.AddEmployee(new Employee(0, "Dup", "AARAV@company.com", "Eng", 1));
            var allEmployees = employeeService.GetAllEmployees();
            var updated = employeeService.UpdateEmployee(new Employee(1, "Aarav S", "aarav@company.com", "Engineering", 1));
            Action updateDupAct = () => employeeService.UpdateEmployee(new Employee(1, "Aarav", "priya@company.com", "Eng", 1));
            var deleted = employeeService.DeleteEmployee(1);
            Action deleteMissingAct = () => employeeService.DeleteEmployee(99);

            // Assert
            Assert.That(addedId, Is.EqualTo(3));
            Assert.That(dupAddAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(allEmployees.Count, Is.EqualTo(2));
            Assert.That(updated, Is.True);
            Assert.That(updateDupAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteMissingAct, Throws.TypeOf<RecordNotFoundException>());
        }

        [Test]
        public void CourseService_CrudAndAvailableCourses_ShouldWorkAsExpected()
        {
            // Arrange
            var courseDaoMock = new Mock<ICourseDao>();
            var courseService = new CourseService(courseDaoMock.Object);

            var course1 = new Course(1, "C# Fundamentals", 10, 24, 1999m);
            var course2 = new Course(2, "SQL Bootcamp", 5, 16, 1499m);
            courseDaoMock.Setup(d => d.GetAllCourses()).Returns(new List<Course> { course1, course2 });
            courseDaoMock.Setup(d => d.GetAvailableCourses()).Returns(new List<Course> { course1 });
            courseDaoMock.Setup(d => d.AddCourse(It.IsAny<Course>())).Returns(3);
            courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course1);
            courseDaoMock.Setup(d => d.GetCourseById(99)).Returns((Course?)null);
            courseDaoMock.Setup(d => d.UpdateCourse(It.IsAny<Course>())).Returns(true);
            courseDaoMock.Setup(d => d.DeleteCourse(1)).Returns(true);

            // Act
            var addedId = courseService.AddCourse(new Course(0, "  Docker Basics ", 15, 12, 0m));
            Action dupAddAct = () => courseService.AddCourse(new Course(0, "c# fundamentals", 10, 10, 100m));
            var allCourses = courseService.GetAllCourses();
            var availableCourses = courseService.GetAvailableCourses();
            var updated = courseService.UpdateCourse(new Course(1, "C# Pro", 12, 24, 2499m));
            Action updateDupAct = () => courseService.UpdateCourse(new Course(1, "sql bootcamp", 10, 10, 0m));
            var deleted = courseService.DeleteCourse(1);
            Action deleteMissingAct = () => courseService.DeleteCourse(99);

            // Assert
            Assert.That(addedId, Is.EqualTo(3));
            Assert.That(dupAddAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(allCourses.Count, Is.EqualTo(2));
            Assert.That(availableCourses.Count, Is.EqualTo(1));
            Assert.That(updated, Is.True);
            Assert.That(updateDupAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(deleted, Is.True);
            Assert.That(deleteMissingAct, Throws.TypeOf<RecordNotFoundException>());
        }
        #endregion

        #region CourseSkill, RoleSkill & SkillGap Helper Tests
        [Test]
        public void CourseSkillService_AddGetAndRemove_ShouldWorkAsExpected()
        {
            // Arrange
            var courseSkillDaoMock = new Mock<ICourseSkillDao>();
            var courseDaoMock = new Mock<ICourseDao>();
            var skillDaoMock = new Mock<ISkillDao>();
            var courseSkillService = new CourseSkillService(courseSkillDaoMock.Object, courseDaoMock.Object, skillDaoMock.Object);

            var course = new Course(1, "SQL Bootcamp", 10, 20, 1500m);
            var skill = new Skill(2, "SQL Server", "Database");
            var mapping = new CourseSkill(10, 1, 2, 4);

            courseDaoMock.Setup(d => d.GetCourseById(1)).Returns(course);
            skillDaoMock.Setup(d => d.GetSkillById(2)).Returns(skill);
            courseSkillDaoMock.Setup(d => d.GetCourseSkill(1, 2)).Returns((CourseSkill?)null);
            courseSkillDaoMock.Setup(d => d.AddCourseSkill(It.IsAny<CourseSkill>())).Returns(10);
            courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(new List<CourseSkill> { mapping });
            courseSkillDaoMock.Setup(d => d.GetCourseSkillsBySkillId(2)).Returns(new List<CourseSkill> { mapping });
            courseSkillDaoMock.Setup(d => d.RemoveCourseSkill(1, 2)).Returns(true);

            // Act
            var addedId = courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 4));
            var byCourse = courseSkillService.GetCourseSkillsByCourseId(1);
            var bySkill = courseSkillService.GetCourseSkillsBySkillId(2);

            // Assert
            Assert.That(addedId, Is.EqualTo(10));
            Assert.That(byCourse.Count, Is.EqualTo(1));
            Assert.That(bySkill.Count, Is.EqualTo(1));

            // Arrange existing mapping
            courseSkillDaoMock.Setup(d => d.GetCourseSkill(1, 2)).Returns(mapping);

            // Act
            Action dupAddAct = () => courseSkillService.AddCourseSkill(new CourseSkill(0, 1, 2, 4));
            var removed = courseSkillService.RemoveCourseSkill(1, 2);

            // Assert
            Assert.That(dupAddAct, Throws.TypeOf<BusinessRuleException>());
            Assert.That(removed, Is.True);
        }

        [Test]
        public void RoleSkillAndSkillGapServices_RemainingOperations_ShouldWorkAsExpected()
        {
            // Arrange
            var roleSkillDaoMock = new Mock<IRoleSkillDao>();
            var skillGapDaoMock = new Mock<ISkillGapDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var roleDaoMock = new Mock<IRoleDao>();
            var skillDaoMock = new Mock<ISkillDao>();

            var roleSkillService = new RoleSkillService(roleSkillDaoMock.Object, roleDaoMock.Object, skillDaoMock.Object);
            var skillGapService = new SkillGapService(skillGapDaoMock.Object, employeeDaoMock.Object, roleDaoMock.Object);

            var emp = new Employee(1, "Aarav", "aarav@company.com", "Eng", 1);
            var role = new Role(1, "Backend Dev", "APIs");
            var skill = new Skill(2, "SQL", "Database");
            var mapping = new RoleSkill(10, 1, 2, 3);

            employeeDaoMock.Setup(d => d.GetEmployeeById(1)).Returns(emp);
            roleDaoMock.Setup(d => d.GetRoleById(1)).Returns(role);
            skillDaoMock.Setup(d => d.GetSkillById(2)).Returns(skill);
            roleSkillDaoMock.Setup(d => d.GetRoleSkillsByRoleId(1)).Returns(new List<RoleSkill> { mapping });
            roleSkillDaoMock.Setup(d => d.GetRoleSkill(1, 2)).Returns(mapping);
            roleSkillDaoMock.Setup(d => d.UpdateRoleSkill(It.IsAny<RoleSkill>())).Returns(true);
            roleSkillDaoMock.Setup(d => d.RemoveRoleSkill(1, 2)).Returns(true);
            skillGapDaoMock.Setup(d => d.GetRequiredSkillsForRole(1)).Returns(new List<RoleSkillDetail>
            {
                new RoleSkillDetail(1, "Backend Dev", 2, "SQL", "Database", 4)
            });
            skillGapDaoMock.Setup(d => d.GetEmployeeCurrentSkills(1)).Returns(new List<EmployeeSkillDetail>
            {
                new EmployeeSkillDetail(1, "Aarav", 2, "SQL", "Database", 2, DateTime.Now)
            });
            skillGapDaoMock.Setup(d => d.GetEmployeeVsRoleSkillData(1, 1)).Returns(new List<SkillGapDetail>
            {
                new SkillGapDetail(1, "Aarav", 1, "Backend Dev", 2, "SQL", "Database", 4, 2)
            });

            // Act
            var roleSkills = roleSkillService.GetRoleSkillsByRoleId(1);
            var updated = roleSkillService.UpdateRoleSkill(new RoleSkill(10, 1, 2, 4));
            var removed = roleSkillService.RemoveRoleSkill(1, 2);
            var required = skillGapService.GetRequiredSkillsForRole(1);
            var current = skillGapService.GetEmployeeCurrentSkills(1);
            var gaps = skillGapService.GetSkillsNeedingImprovement(1, 1);

            // Assert
            Assert.That(roleSkills.Count, Is.EqualTo(1));
            Assert.That(updated, Is.True);
            Assert.That(removed, Is.True);
            Assert.That(required.Count, Is.EqualTo(1));
            Assert.That(current.Count, Is.EqualTo(1));
            Assert.That(gaps.Count, Is.EqualTo(1));
            Assert.That(gaps[0].GapScore, Is.EqualTo(2));
        }
        #endregion
    }
}
