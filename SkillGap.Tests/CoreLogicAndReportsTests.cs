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
        #region Fields & Test Setup
        private Mock<IEnrolmentDao> _enrolmentDaoMock = null!;
        private Mock<IEmployeeDao> _employeeDaoMock = null!;
        private Mock<ICourseDao> _courseDaoMock = null!;
        private Mock<ICourseSkillDao> _courseSkillDaoMock = null!;
        private Mock<IEmployeeSkillDao> _employeeSkillDaoMock = null!;
        private Mock<IRoleDao> _roleDaoMock = null!;
        private Mock<ISkillGapDao> _skillGapDaoMock = null!;
        private Mock<IReportDao> _reportDaoMock = null!;

        private IEnrolmentService _enrolmentService = null!;
        private ISkillGapService _skillGapService = null!;
        private IReportService _reportService = null!;

        [SetUp]
        public void SetUp()
        {
            _enrolmentDaoMock = new Mock<IEnrolmentDao>();
            _employeeDaoMock = new Mock<IEmployeeDao>();
            _courseDaoMock = new Mock<ICourseDao>();
            _courseSkillDaoMock = new Mock<ICourseSkillDao>();
            _employeeSkillDaoMock = new Mock<IEmployeeSkillDao>();
            _roleDaoMock = new Mock<IRoleDao>();
            _skillGapDaoMock = new Mock<ISkillGapDao>();
            _reportDaoMock = new Mock<IReportDao>();

            _enrolmentService = new EnrolmentService(
                _enrolmentDaoMock.Object,
                _employeeDaoMock.Object,
                _courseDaoMock.Object,
                _courseSkillDaoMock.Object,
                _employeeSkillDaoMock.Object,
                useDatabaseTransaction: false);

            _skillGapService = new SkillGapService(
                _skillGapDaoMock.Object,
                _employeeDaoMock.Object,
                _roleDaoMock.Object);

            _reportService = new ReportService(_reportDaoMock.Object);
        }
        #endregion

        #region Core Logic & Reports Tests (TC05-TC06)
        [Test]
        public void TC05_Lifecycle_DropEnrolledEmployee_ShouldPromoteFirstWaitlisted()
        {
            // Arrange
            var enrolled = new Enrolment(2, employeeId: 2, courseId: 1, "Enrolled", DateTime.Now.AddDays(-4), null);
            var waitlisted = new Enrolment(3, employeeId: 3, courseId: 1, "Waitlisted", DateTime.Now.AddDays(-3), null);

            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(2)).Returns(enrolled);
            _enrolmentDaoMock.Setup(d => d.UpdateEnrolmentStatus(2, "Dropped", null)).Returns(true);
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentsByCourseId(1))
                .Returns(new List<Enrolment> { enrolled, waitlisted });
            _enrolmentDaoMock.Setup(d => d.UpdateEnrolmentStatus(3, "Enrolled", null)).Returns(true);

            // Act
            bool dropped = _enrolmentService.DropEnrolment(enrolmentId: 2);

            // Assert
            Assert.That(dropped, Is.True);
            _enrolmentDaoMock.Verify(d => d.UpdateEnrolmentStatus(2, "Dropped", null), Times.Once);
            _enrolmentDaoMock.Verify(d => d.UpdateEnrolmentStatus(3, "Enrolled", null), Times.Once);
        }

        [Test]
        public void TC05_Lifecycle_MarkCourseCompleted_ShouldUpdateStatusAndUpgradeRelevantSkills()
        {
            // Arrange
            var enrolment = new Enrolment(1, employeeId: 1, courseId: 1, "Enrolled", DateTime.Now.AddDays(-5), null);
            var mappedSkills = new List<CourseSkill>
            {
                new CourseSkill(1, courseId: 1, skillId: 2, targetLevel: 4),
                new CourseSkill(2, courseId: 1, skillId: 3, targetLevel: 3)
            };

            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(1)).Returns(enrolment);
            _courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(mappedSkills);
            _enrolmentDaoMock.Setup(d => d.UpdateEnrolmentStatus(1, "Completed", It.IsAny<DateTime?>())).Returns(true);
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, 1, 2, currentLevel: 1, DateTime.Now.AddDays(-10)));
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 3))
                .Returns((EmployeeSkill?)null);

            // Act
            bool completed = _enrolmentService.MarkCourseCompleted(enrolmentId: 1);

            // Assert
            Assert.That(completed, Is.True);
            _enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(1, "Completed", It.Is<DateTime?>(dt => dt.HasValue)),
                Times.Once);
            _employeeSkillDaoMock.Verify(
                d => d.UpdateEmployeeSkill(It.Is<EmployeeSkill>(es => es.SkillId == 2 && es.CurrentLevel == 4)),
                Times.Once);
            _employeeSkillDaoMock.Verify(
                d => d.AddEmployeeSkill(It.Is<EmployeeSkill>(es => es.SkillId == 3 && es.CurrentLevel == 3)),
                Times.Once);
        }

        [Test]
        public void TC05_Lifecycle_MarkWaitlistedAsCompleted_ShouldThrowBusinessRuleException()
        {
            // Arrange
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(3))
                .Returns(new Enrolment(3, employeeId: 3, courseId: 1, "Waitlisted", DateTime.Now.AddDays(-3), null));

            // Act
            Action act = () => _enrolmentService.MarkCourseCompleted(enrolmentId: 3);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            _enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>()),
                Times.Never);
        }

        [TestCase("Completed")]
        [TestCase("Dropped")]
        public void TC05_Lifecycle_DropEnrolment_WhenCompletedOrDropped_ShouldThrowBusinessRuleException(string existingStatus)
        {
            // Arrange
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(6))
                .Returns(new Enrolment(6, employeeId: 2, courseId: 1, existingStatus, DateTime.Now.AddDays(-5), null));

            // Act
            Action act = () => _enrolmentService.DropEnrolment(enrolmentId: 6);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            _enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>()),
                Times.Never);
        }

        [TestCase("Completed")]
        [TestCase("Dropped")]
        public void TC05_Lifecycle_MarkCourseCompleted_WhenAlreadyCompletedOrDropped_ShouldThrowBusinessRuleException(string existingStatus)
        {
            // Arrange
            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(7))
                .Returns(new Enrolment(7, employeeId: 2, courseId: 1, existingStatus, DateTime.Now.AddDays(-5), null));

            // Act
            Action act = () => _enrolmentService.MarkCourseCompleted(enrolmentId: 7);

            // Assert
            Assert.That(act, Throws.TypeOf<BusinessRuleException>());
            _enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime?>()),
                Times.Never);
        }

        [Test]
        public void TC05_Lifecycle_MarkCourseCompleted_WhenExistingSkillIsHigher_ShouldNotDowngrade()
        {
            // Arrange
            var enrolment = new Enrolment(8, employeeId: 1, courseId: 1, "Enrolled", DateTime.Now.AddDays(-4), null);
            var mappedSkills = new List<CourseSkill>
            {
                new CourseSkill(1, courseId: 1, skillId: 2, targetLevel: 3)
            };

            _enrolmentDaoMock.Setup(d => d.GetEnrolmentById(8)).Returns(enrolment);
            _courseSkillDaoMock.Setup(d => d.GetCourseSkillsByCourseId(1)).Returns(mappedSkills);
            _enrolmentDaoMock.Setup(d => d.UpdateEnrolmentStatus(8, "Completed", It.IsAny<DateTime?>())).Returns(true);
            _employeeSkillDaoMock.Setup(d => d.GetEmployeeSkill(1, 2))
                .Returns(new EmployeeSkill(2, employeeId: 1, skillId: 2, currentLevel: 5, DateTime.Now.AddDays(-10)));

            // Act
            bool completed = _enrolmentService.MarkCourseCompleted(enrolmentId: 8);

            // Assert
            Assert.That(completed, Is.True);
            _enrolmentDaoMock.Verify(
                d => d.UpdateEnrolmentStatus(8, "Completed", It.Is<DateTime?>(dt => dt.HasValue)),
                Times.Once);
            _employeeSkillDaoMock.Verify(d => d.UpdateEmployeeSkill(It.IsAny<EmployeeSkill>()), Times.Never);
            _employeeSkillDaoMock.Verify(d => d.AddEmployeeSkill(It.IsAny<EmployeeSkill>()), Times.Never);
        }

        [Test]
        public void TC05_Calculation_Set1_MissingAndPartialSkills_ShouldComputeExactGapScore()
        {
            // Arrange
            _employeeDaoMock.Setup(d => d.GetEmployeeById(1))
                .Returns(new Employee(1, "Aarav Sharma", "aarav@company.com", "Engineering", 1));
            _roleDaoMock.Setup(d => d.GetRoleById(1))
                .Returns(new Role(1, "Junior Backend Developer", "Backend APIs"));
            _skillGapDaoMock.Setup(d => d.GetEmployeeVsRoleSkillData(1, 1))
                .Returns(new List<SkillGapDetail>
                {
                    new SkillGapDetail(1, "Aarav Sharma", 1, "Junior Backend Developer", 1, "C# Programming", "Programming", requiredLevel: 3, currentLevel: 3),
                    new SkillGapDetail(1, "Aarav Sharma", 1, "Junior Backend Developer", 2, "SQL Server & T-SQL", "Database", requiredLevel: 3, currentLevel: 1),
                    new SkillGapDetail(1, "Aarav Sharma", 1, "Junior Backend Developer", 3, "Unit Testing", "Quality", requiredLevel: 2, currentLevel: 0)
                });

            // Act
            SkillGapAnalysisResult result = _skillGapService.AnalyzeSkillGap(employeeId: 1, targetRoleId: 1);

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
            _employeeDaoMock.Setup(d => d.GetEmployeeById(2))
                .Returns(new Employee(2, "Priya Nair", "priya@company.com", "Engineering", 2));
            _roleDaoMock.Setup(d => d.GetRoleById(2))
                .Returns(new Role(2, "Senior Backend Developer", "Senior Backend"));

            _skillGapDaoMock.SetupSequence(d => d.GetEmployeeVsRoleSkillData(2, 2))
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
            SkillGapAnalysisResult before = _skillGapService.AnalyzeSkillGap(employeeId: 2, targetRoleId: 2);
            SkillGapAnalysisResult after = _skillGapService.AnalyzeSkillGap(employeeId: 2, targetRoleId: 2);

            // Assert
            Assert.That(before.TotalGapScore, Is.EqualTo(6));
            Assert.That(before.SkillDetails[0].GapScore, Is.EqualTo(0));
            Assert.That(after.TotalGapScore, Is.EqualTo(4));
        }

        [Test]
        public void TC06_ReportR1_GetEmployeeSkillGapReport_ShouldReturnExpectedResults()
        {
            // Arrange
            var expected = new List<EmployeeSkillGapReport>
            {
                new EmployeeSkillGapReport(3, "Rohan Verma", "Cloud Ops", "Junior Backend Developer", 3, 3, 8),
                new EmployeeSkillGapReport(1, "Aarav Sharma", "Engineering", "Junior Backend Developer", 3, 2, 4)
            };
            _reportDaoMock.Setup(d => d.GetEmployeeSkillGapReport()).Returns(expected);

            // Act
            List<EmployeeSkillGapReport> actual = _reportService.GetEmployeeSkillGapReport();

            // Assert
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].TotalGapScore, Is.EqualTo(8));
            Assert.That(actual[1].TotalGapScore, Is.EqualTo(4));
            _reportDaoMock.Verify(d => d.GetEmployeeSkillGapReport(), Times.Once);
        }

        [Test]
        public void TC06_ReportR2_GetCourseCompletionReport_ShouldReturnExpectedResults()
        {
            // Arrange
            var expected = new List<CourseCompletionReport>
            {
                new CourseCompletionReport(2, "NUnit & Clean Testing", 3, 1, 0, 0, 1, 100.00m),
                new CourseCompletionReport(1, "SQL Server Bootcamp", 2, 0, 2, 1, 0, 0.00m)
            };
            _reportDaoMock.Setup(d => d.GetCourseCompletionReport()).Returns(expected);

            // Act
            List<CourseCompletionReport> actual = _reportService.GetCourseCompletionReport();

            // Assert
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].CompletionRatePercent, Is.EqualTo(100.00m));
            Assert.That(actual[1].CompletionRatePercent, Is.EqualTo(0.00m));
            _reportDaoMock.Verify(d => d.GetCourseCompletionReport(), Times.Once);
        }

        [Test]
        public void TC06_ReportR3_GetMostRequiredSkillsReport_ShouldReturnExpectedResults()
        {
            // Arrange
            var expected = new List<MostRequiredSkillReport>
            {
                new MostRequiredSkillReport(1, "C# Programming", "Programming", 2, 4.00m, 5),
                new MostRequiredSkillReport(2, "SQL Server & T-SQL", "Database", 2, 3.50m, 4)
            };
            _reportDaoMock.Setup(d => d.GetMostRequiredSkillsReport()).Returns(expected);

            // Act
            List<MostRequiredSkillReport> actual = _reportService.GetMostRequiredSkillsReport();

            // Assert
            Assert.That(actual.Count, Is.EqualTo(2));
            Assert.That(actual[0].RolesRequiringSkill, Is.EqualTo(2));
            Assert.That(actual[0].AvgRequiredLevel, Is.EqualTo(4.00m));
            _reportDaoMock.Verify(d => d.GetMostRequiredSkillsReport(), Times.Once);
        }
        #endregion
    }
}
