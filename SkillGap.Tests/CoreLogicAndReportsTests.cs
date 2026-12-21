using Moq;
using NUnit.Framework;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Service;

namespace SkillGap.Tests
{
    [TestFixture]
    public class CoreLogicAndReportsTests
    {
        #region Core Logic & Reports Tests (TC05-TC06)
        [Test]
        public void TC05_Lifecycle_DropEnrolledEmployee_ShouldPromoteFirstWaitlisted()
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

            var enrolled = new Enrolment(2, employeeId: 2, courseId: 1, "Enrolled", DateTime.Now.AddDays(-4), null);
            var waitlisted = new Enrolment(3, employeeId: 3, courseId: 1, "Waitlisted", DateTime.Now.AddDays(-3), null);

            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(2)).Returns(enrolled);
            enrolmentDaoMock.Setup(d => d.GetEnrolmentsByCourseId(1))
                .Returns(new List<Enrolment> { enrolled, waitlisted });
            enrolmentDaoMock.Setup(d => d.DropEnrolmentAndPromoteWaitlisted(2, 3)).Returns(true);

            // Act
            var dropped = enrolmentService.DropEnrolment(enrolmentId: 2);

            // Assert
            Assert.That(dropped, Is.True);
            enrolmentDaoMock.Verify(d => d.DropEnrolmentAndPromoteWaitlisted(2, 3), Times.Once);
        }

        [Test]
        public void TC05_Lifecycle_MarkCourseCompleted_ShouldUpdateStatusAndUpgradeRelevantSkills()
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

            var enrolment = new Enrolment(1, employeeId: 1, courseId: 1, "Enrolled", DateTime.Now.AddDays(-5), null);
            var mappedSkills = new List<CourseSkill>
            {
                new CourseSkill(1, courseId: 1, skillId: 2, targetLevel: 4),
                new CourseSkill(2, courseId: 1, skillId: 3, targetLevel: 3)
            };

            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(1)).Returns(enrolment);
            courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(mappedSkills);
            employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, 1, 2, currentLevel: 1, DateTime.Now.AddDays(-10)));
            employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 3))
                .Returns((EmployeeSkill?)null);
            enrolmentDaoMock.Setup(d => d.CompleteEnrolmentAndUpgradeSkills(
                1,
                It.IsAny<DateTime>(),
                It.IsAny<List<EmployeeSkill>>(),
                It.IsAny<List<EmployeeSkill>>()))
                .Returns(true);

            // Act
            var completed = enrolmentService.MarkCourseCompleted(enrolmentId: 1);

            // Assert
            Assert.That(completed, Is.True);
            enrolmentDaoMock.Verify(
                d => d.CompleteEnrolmentAndUpgradeSkills(
                    1,
                    It.IsAny<DateTime>(),
                    It.Is<List<EmployeeSkill>>(add => add.Count == 1 && add[0].SkillId == 3 && add[0].CurrentLevel == 3),
                    It.Is<List<EmployeeSkill>>(upd => upd.Count == 1 && upd[0].SkillId == 2 && upd[0].CurrentLevel == 4)),
                Times.Once);
        }

        [Test]
        public void TC05_Lifecycle_MarkWaitlistedAsCompleted_ShouldThrowBusinessRuleException()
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

            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(3))
                .Returns(new Enrolment(3, employeeId: 3, courseId: 1, "Waitlisted", DateTime.Now.AddDays(-3), null));

            // Act
            Action act = () => enrolmentService.MarkCourseCompleted(enrolmentId: 3);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            enrolmentDaoMock.Verify(
                d => d.CompleteEnrolmentAndUpgradeSkills(
                    It.IsAny<int>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<List<EmployeeSkill>>(),
                    It.IsAny<List<EmployeeSkill>>()),
                Times.Never);
        }

        [TestCase("Completed")]
        [TestCase("Dropped")]
        public void TC05_Lifecycle_DropEnrolment_WhenCompletedOrDropped_ShouldThrowBusinessRuleException(string existingStatus)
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

            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(6))
                .Returns(new Enrolment(6, employeeId: 2, courseId: 1, existingStatus, DateTime.Now.AddDays(-5), null));

            // Act
            Action act = () => enrolmentService.DropEnrolment(enrolmentId: 6);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            enrolmentDaoMock.Verify(
                d => d.DropEnrolmentAndPromoteWaitlisted(It.IsAny<int>(), It.IsAny<int?>()),
                Times.Never);
        }

        [TestCase("Completed")]
        [TestCase("Dropped")]
        public void TC05_Lifecycle_MarkCourseCompleted_WhenAlreadyCompletedOrDropped_ShouldThrowBusinessRuleException(string existingStatus)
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

            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(7))
                .Returns(new Enrolment(7, employeeId: 2, courseId: 1, existingStatus, DateTime.Now.AddDays(-5), null));

            // Act
            Action act = () => enrolmentService.MarkCourseCompleted(enrolmentId: 7);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            enrolmentDaoMock.Verify(
                d => d.CompleteEnrolmentAndUpgradeSkills(
                    It.IsAny<int>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<List<EmployeeSkill>>(),
                    It.IsAny<List<EmployeeSkill>>()),
                Times.Never);
        }

        [Test]
        public void TC05_Lifecycle_MarkCourseCompleted_WhenExistingSkillIsHigher_ShouldNotDowngrade()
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

            var enrolment = new Enrolment(8, employeeId: 1, courseId: 1, "Enrolled", DateTime.Now.AddDays(-4), null);
            var mappedSkills = new List<CourseSkill>
            {
                new CourseSkill(1, courseId: 1, skillId: 2, targetLevel: 3)
            };

            enrolmentDaoMock.Setup(d => d.GetEnrolmentById(8)).Returns(enrolment);
            courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(mappedSkills);
            employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, employeeId: 1, skillId: 2, currentLevel: 5, DateTime.Now.AddDays(-10)));
            enrolmentDaoMock.Setup(d => d.CompleteEnrolmentAndUpgradeSkills(
                8,
                It.IsAny<DateTime>(),
                It.IsAny<List<EmployeeSkill>>(),
                It.IsAny<List<EmployeeSkill>>()))
                .Returns(true);

            // Act
            var completed = enrolmentService.MarkCourseCompleted(enrolmentId: 8);

            // Assert
            Assert.That(completed, Is.True);
            enrolmentDaoMock.Verify(
                d => d.CompleteEnrolmentAndUpgradeSkills(
                    8,
                    It.IsAny<DateTime>(),
                    It.Is<List<EmployeeSkill>>(add => add.Count == 0),
                    It.Is<List<EmployeeSkill>>(upd => upd.Count == 0)),
                Times.Once);
        }

        [Test]
        public void TC05_Calculation_Set1_MissingAndPartialSkills_ShouldComputeExactGapScore()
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
            roleDaoMock.Setup(d => d.GetRoleById(1))
                .Returns(new Role(1, "Junior Backend Developer", "Backend APIs"));
            skillGapDaoMock.Setup(d => d.GetEmployeeVsRoleSkillData(1, 1))
                .Returns(new List<SkillGapDetail>
                {
                    new SkillGapDetail(1, "Aarav Sharma", 1, "Junior Backend Developer", 1, "C# Programming", "Programming", requiredLevel: 3, currentLevel: 3),
                    new SkillGapDetail(1, "Aarav Sharma", 1, "Junior Backend Developer", 2, "SQL Server & T-SQL", "Database", requiredLevel: 3, currentLevel: 1),
                    new SkillGapDetail(1, "Aarav Sharma", 1, "Junior Backend Developer", 3, "Unit Testing", "Quality", requiredLevel: 2, currentLevel: 0)
                });

            // Act
            var result = skillGapService.AnalyzeSkillGap(employeeId: 1, targetRoleId: 1);

            // Assert
            Assert.That(result.TotalGapScore, Is.EqualTo(4));
            Assert.That(result.SkillsNeedingImprovement.Count, Is.EqualTo(2));
            Assert.That(result.SkillDetails[0].GapScore, Is.EqualTo(0));
            Assert.That(result.SkillDetails[1].GapScore, Is.EqualTo(2));
            Assert.That(result.SkillDetails[2].GapScore, Is.EqualTo(2));
        }

        [Test]
        public void TC05_Calculation_Set2_ExceedingSkillShouldFloorAtZero_AndCourseReducesGap()
        {
            // Arrange
            var skillGapDaoMock = new Mock<ISkillGapDao>();
            var employeeDaoMock = new Mock<IEmployeeDao>();
            var roleDaoMock = new Mock<IRoleDao>();

            var skillGapService = new SkillGapService(
                skillGapDaoMock.Object,
                employeeDaoMock.Object,
                roleDaoMock.Object);

            employeeDaoMock.Setup(d => d.GetEmployeeById(2))
                .Returns(new Employee(2, "Priya Nair", "priya@company.com", "Engineering", 2));
            roleDaoMock.Setup(d => d.GetRoleById(2))
                .Returns(new Role(2, "Senior Backend Developer", "Senior Backend"));

            skillGapDaoMock.SetupSequence(d => d.GetEmployeeVsRoleSkillData(2, 2))
                .Returns(new List<SkillGapDetail>
                {
                    new SkillGapDetail(2, "Priya Nair", 2, "Senior Backend Developer", 1, "C# Programming", "Programming", requiredLevel: 4, currentLevel: 5),
                    new SkillGapDetail(2, "Priya Nair", 2, "Senior Backend Developer", 2, "SQL Server & T-SQL", "Database", requiredLevel: 4, currentLevel: 2),
                    new SkillGapDetail(2, "Priya Nair", 2, "Senior Backend Developer", 3, "Unit Testing", "Quality", requiredLevel: 4, currentLevel: 0)
                })
                .Returns(new List<SkillGapDetail>
                {
                    new SkillGapDetail(2, "Priya Nair", 2, "Senior Backend Developer", 1, "C# Programming", "Programming", requiredLevel: 4, currentLevel: 5),
                    new SkillGapDetail(2, "Priya Nair", 2, "Senior Backend Developer", 2, "SQL Server & T-SQL", "Database", requiredLevel: 4, currentLevel: 4),
                    new SkillGapDetail(2, "Priya Nair", 2, "Senior Backend Developer", 3, "Unit Testing", "Quality", requiredLevel: 4, currentLevel: 0)
                });

            // Act
            var before = skillGapService.AnalyzeSkillGap(employeeId: 2, targetRoleId: 2);
            var after = skillGapService.AnalyzeSkillGap(employeeId: 2, targetRoleId: 2);

            // Assert
            Assert.That(before.TotalGapScore, Is.EqualTo(6));
            Assert.That(before.SkillDetails[0].GapScore, Is.EqualTo(0));
            Assert.That(after.TotalGapScore, Is.EqualTo(4));
        }

        [Test]
        public void TC06_ReportR1_GetEmployeeSkillGapReport_ShouldReturnExpectedResults()
        {
            // Arrange
            var reportDaoMock = new Mock<IReportDao>();
            var reportService = new ReportService(reportDaoMock.Object);

            var expected = new List<EmployeeSkillGapReport>
            {
                new EmployeeSkillGapReport(3, "Rohan Verma", "Cloud Ops", "Junior Backend Developer", 3, 3, 8),
                new EmployeeSkillGapReport(1, "Aarav Sharma", "Engineering", "Junior Backend Developer", 3, 2, 4)
            };
            reportDaoMock.Setup(d => d.GetEmployeeSkillGapReport()).Returns(expected);

            // Act
            var actual = reportService.GetEmployeeSkillGapReport();

            // Assert
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].TotalGapScore, Is.EqualTo(8));
            Assert.That(actual[1].TotalGapScore, Is.EqualTo(4));
            reportDaoMock.Verify(d => d.GetEmployeeSkillGapReport(), Times.Once);
        }

        [Test]
        public void TC06_ReportR2_GetCourseCompletionReport_ShouldReturnExpectedResults()
        {
            // Arrange
            var reportDaoMock = new Mock<IReportDao>();
            var reportService = new ReportService(reportDaoMock.Object);

            var expected = new List<CourseCompletionReport>
            {
                new CourseCompletionReport(2, "NUnit & Clean Testing", 3, 1, 0, 0, 1, 100.00m),
                new CourseCompletionReport(1, "SQL Server Bootcamp", 2, 0, 2, 1, 0, 0.00m)
            };
            reportDaoMock.Setup(d => d.GetCourseCompletionReport()).Returns(expected);

            // Act
            var actual = reportService.GetCourseCompletionReport();

            // Assert
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].CompletionRatePercent, Is.EqualTo(100.00m));
            Assert.That(actual[1].CompletionRatePercent, Is.EqualTo(0.00m));
            reportDaoMock.Verify(d => d.GetCourseCompletionReport(), Times.Once);
        }

        [Test]
        public void TC06_ReportR3_GetMostRequiredSkillsReport_ShouldReturnExpectedResults()
        {
            // Arrange
            var reportDaoMock = new Mock<IReportDao>();
            var reportService = new ReportService(reportDaoMock.Object);

            var expected = new List<MostRequiredSkillReport>
            {
                new MostRequiredSkillReport(1, "C# Programming", "Programming", 2, 4.00m, 5),
                new MostRequiredSkillReport(2, "SQL Server & T-SQL", "Database", 2, 3.50m, 4)
            };
            reportDaoMock.Setup(d => d.GetMostRequiredSkillsReport()).Returns(expected);

            // Act
            var actual = reportService.GetMostRequiredSkillsReport();

            // Assert
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].RolesRequiringSkill, Is.EqualTo(2));
            Assert.That(actual[0].AvgRequiredLevel, Is.EqualTo(4.00m));
            reportDaoMock.Verify(d => d.GetMostRequiredSkillsReport(), Times.Once);
        }
        #endregion
    }
}
