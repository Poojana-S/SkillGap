using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;
using SkillGap.Util;

namespace SkillGap.Service
{
    public class EnrolmentService : IEnrolmentService
    {
        #region Fields & Constructors
        private readonly IEnrolmentDao _enrolmentDao;
        private readonly IEmployeeDao _employeeDao;
        private readonly ICourseDao _courseDao;
        private readonly ICourseSkillDao _courseSkillDao;
        private readonly IEmployeeSkillDao _employeeSkillDao;
        private readonly bool _useDatabaseTransaction;

        public EnrolmentService()
            : this(
                new EnrolmentDao(),
                new EmployeeDao(),
                new CourseDao(),
                new CourseSkillDao(),
                new EmployeeSkillDao(),
                useDatabaseTransaction: true)
        {
        }

        public EnrolmentService(
            IEnrolmentDao enrolmentDao,
            IEmployeeDao employeeDao,
            ICourseDao courseDao,
            ICourseSkillDao courseSkillDao,
            IEmployeeSkillDao employeeSkillDao,
            bool useDatabaseTransaction = false)
        {
            _enrolmentDao = enrolmentDao ?? throw new ArgumentNullException(nameof(enrolmentDao));
            _employeeDao = employeeDao ?? throw new ArgumentNullException(nameof(employeeDao));
            _courseDao = courseDao ?? throw new ArgumentNullException(nameof(courseDao));
            _courseSkillDao = courseSkillDao ?? throw new ArgumentNullException(nameof(courseSkillDao));
            _employeeSkillDao = employeeSkillDao ?? throw new ArgumentNullException(nameof(employeeSkillDao));
            _useDatabaseTransaction = useDatabaseTransaction;
        }
        #endregion

        #region Enrolment Business Operations
        public Enrolment EnrolEmployee(int employeeId, int courseId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            if (courseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            Course? course = _courseDao.GetCourseById(courseId);
            if (course == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            // BR2: An employee cannot enrol twice in the same course
            Enrolment? existingEnrolment = _enrolmentDao.GetActiveOrCompletedEnrolment(employeeId, courseId);
            if (existingEnrolment != null)
            {
                throw new DuplicateEnrolmentException(
                    $"Employee ID {employeeId} already has an enrolment with status '{existingEnrolment.Status}' in Course ID {courseId} (BR2).");
            }

            // BR1: When a course is full, a new enrolment goes to the waitlist
            int enrolledCount = _enrolmentDao.GetEnrolledCountByCourseId(courseId);
            string assignedStatus = enrolledCount < course.SeatLimit ? "Enrolled" : "Waitlisted";

            Enrolment newEnrolment = new Enrolment(
                0,
                employeeId,
                courseId,
                assignedStatus,
                DateTime.Now,
                null);

            try
            {
                _enrolmentDao.AddEnrolment(newEnrolment);
                return newEnrolment;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new DuplicateEnrolmentException(
                    $"Employee ID {employeeId} is already enrolled or waitlisted in Course ID {courseId} (BR2).",
                    ex);
            }
        }

        public Enrolment GetEnrolmentById(int enrolmentId)
        {
            if (enrolmentId <= 0)
            {
                throw new ValidationException("Enrolment ID must be a positive number.");
            }

            Enrolment? enrolment = _enrolmentDao.GetEnrolmentById(enrolmentId);
            if (enrolment == null)
            {
                throw new RecordNotFoundException(
                    $"Enrolment with ID {enrolmentId} was not found.");
            }

            return enrolment;
        }

        public List<Enrolment> GetEnrolmentsByEmployeeId(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ValidationException("Employee ID must be a positive number.");
            }

            Employee? employee = _employeeDao.GetEmployeeById(employeeId);
            if (employee == null)
            {
                throw new RecordNotFoundException(
                    $"Employee with ID {employeeId} was not found.");
            }

            return _enrolmentDao.GetEnrolmentsByEmployeeId(employeeId);
        }

        public List<Enrolment> GetEnrolmentsByCourseId(int courseId)
        {
            if (courseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            Course? course = _courseDao.GetCourseById(courseId);
            if (course == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            return _enrolmentDao.GetEnrolmentsByCourseId(courseId);
        }

        public List<Enrolment> GetWaitlistedEnrolmentsByCourseId(int courseId)
        {
            if (courseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            Course? course = _courseDao.GetCourseById(courseId);
            if (course == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            List<Enrolment> courseEnrolments = _enrolmentDao.GetEnrolmentsByCourseId(courseId);
            List<Enrolment> waitlisted = new List<Enrolment>();
            foreach (Enrolment item in courseEnrolments)
            {
                if (string.Equals(item.Status, "Waitlisted", StringComparison.OrdinalIgnoreCase))
                {
                    waitlisted.Add(item);
                }
            }

            return waitlisted;
        }

        public List<Enrolment> GetAllEnrolments()
        {
            return _enrolmentDao.GetAllEnrolments();
        }

        public bool DropEnrolment(int enrolmentId)
        {
            if (enrolmentId <= 0)
            {
                throw new ValidationException("Enrolment ID must be a positive number.");
            }

            Enrolment? enrolment = _enrolmentDao.GetEnrolmentById(enrolmentId);
            if (enrolment == null)
            {
                throw new RecordNotFoundException(
                    $"Enrolment with ID {enrolmentId} was not found.");
            }

            if (string.Equals(enrolment.Status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "Cannot drop an enrolment that has already been completed.");
            }

            if (string.Equals(enrolment.Status, "Dropped", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "This enrolment is already marked as Dropped.");
            }

            bool wasEnrolled = string.Equals(enrolment.Status, "Enrolled", StringComparison.OrdinalIgnoreCase);

            if (_useDatabaseTransaction)
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();
                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    bool updated = _enrolmentDao.UpdateEnrolmentStatus(
                        enrolmentId, "Dropped", null, conn, transaction);

                    if (!updated)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // If an Enrolled seat opened up, automatically promote the first Waitlisted employee
                    if (wasEnrolled)
                    {
                        List<Enrolment> courseEnrolments = _enrolmentDao.GetEnrolmentsByCourseId(
                            enrolment.CourseId, conn, transaction);

                        foreach (Enrolment candidate in courseEnrolments)
                        {
                            if (string.Equals(candidate.Status, "Waitlisted", StringComparison.OrdinalIgnoreCase))
                            {
                                _enrolmentDao.UpdateEnrolmentStatus(
                                    candidate.EnrolmentId, "Enrolled", null, conn, transaction);
                                break;
                            }
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            bool dropped = _enrolmentDao.UpdateEnrolmentStatus(enrolmentId, "Dropped", null);
            if (dropped && wasEnrolled)
            {
                List<Enrolment> courseEnrolments = _enrolmentDao.GetEnrolmentsByCourseId(enrolment.CourseId);
                foreach (Enrolment candidate in courseEnrolments)
                {
                    if (string.Equals(candidate.Status, "Waitlisted", StringComparison.OrdinalIgnoreCase))
                    {
                        _enrolmentDao.UpdateEnrolmentStatus(candidate.EnrolmentId, "Enrolled", null);
                        break;
                    }
                }
            }

            return dropped;
        }

        public Enrolment? PromoteNextWaitlisted(int courseId)
        {
            if (courseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            Course? course = _courseDao.GetCourseById(courseId);
            if (course == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            int enrolledCount = _enrolmentDao.GetEnrolledCountByCourseId(courseId);
            if (enrolledCount >= course.SeatLimit)
            {
                throw new BusinessRuleException(
                    $"Course ID {courseId} is at full capacity ({enrolledCount}/{course.SeatLimit} seats occupied).");
            }

            List<Enrolment> courseEnrolments = _enrolmentDao.GetEnrolmentsByCourseId(courseId);
            foreach (Enrolment candidate in courseEnrolments)
            {
                if (string.Equals(candidate.Status, "Waitlisted", StringComparison.OrdinalIgnoreCase))
                {
                    _enrolmentDao.UpdateEnrolmentStatus(candidate.EnrolmentId, "Enrolled", null);
                    candidate.Status = "Enrolled";
                    candidate.CompletedDate = null;
                    return candidate;
                }
            }

            return null;
        }

        public bool MarkCourseCompleted(int enrolmentId)
        {
            if (enrolmentId <= 0)
            {
                throw new ValidationException("Enrolment ID must be a positive number.");
            }

            Enrolment? enrolment = _enrolmentDao.GetEnrolmentById(enrolmentId);
            if (enrolment == null)
            {
                throw new RecordNotFoundException(
                    $"Enrolment with ID {enrolmentId} was not found.");
            }

            if (string.Equals(enrolment.Status, "Completed", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException("This enrolment is already marked as Completed.");
            }

            if (string.Equals(enrolment.Status, "Waitlisted", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "Waitlisted employees must be enrolled in the course before it can be completed.");
            }

            if (string.Equals(enrolment.Status, "Dropped", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "A dropped enrolment cannot be marked as Completed.");
            }

            List<CourseSkill> mappedSkills = _courseSkillDao.GetCourseSkillsByCourseId(enrolment.CourseId);
            foreach (CourseSkill cs in mappedSkills)
            {
                if (cs.TargetLevel < 1 || cs.TargetLevel > 5)
                {
                    throw new InvalidSkillLevelException(
                        $"Course skill target level {cs.TargetLevel} must be between 1 and 5 (BR4).");
                }
            }

            DateTime completionTime = DateTime.Now;

            if (_useDatabaseTransaction)
            {
                using SqlConnection conn = DBConnection.GetConnection();
                conn.Open();
                using SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    bool statusUpdated = _enrolmentDao.UpdateEnrolmentStatus(
                        enrolmentId, "Completed", completionTime, conn, transaction);

                    if (!statusUpdated)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // FR5 & BR3: Raise employee skill levels upon course completion
                    foreach (CourseSkill courseSkill in mappedSkills)
                    {
                        EmployeeSkill? existingSkill = _employeeSkillDao.GetEmployeeSkill(
                            enrolment.EmployeeId, courseSkill.SkillId, conn, transaction);

                        if (existingSkill == null)
                        {
                            EmployeeSkill newSkill = new EmployeeSkill(
                                0,
                                enrolment.EmployeeId,
                                courseSkill.SkillId,
                                courseSkill.TargetLevel,
                                completionTime);

                            _employeeSkillDao.AddEmployeeSkill(newSkill, conn, transaction);
                        }
                        else if (existingSkill.CurrentLevel < courseSkill.TargetLevel)
                        {
                            existingSkill.CurrentLevel = courseSkill.TargetLevel;
                            existingSkill.LastUpdated = completionTime;
                            _employeeSkillDao.UpdateEmployeeSkill(existingSkill, conn, transaction);
                        }
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }

            bool updatedInMemory = _enrolmentDao.UpdateEnrolmentStatus(enrolmentId, "Completed", completionTime);
            if (!updatedInMemory)
            {
                return false;
            }

            foreach (CourseSkill courseSkill in mappedSkills)
            {
                EmployeeSkill? existingSkill = _employeeSkillDao.GetEmployeeSkill(
                    enrolment.EmployeeId, courseSkill.SkillId);

                if (existingSkill == null)
                {
                    EmployeeSkill newSkill = new EmployeeSkill(
                        0,
                        enrolment.EmployeeId,
                        courseSkill.SkillId,
                        courseSkill.TargetLevel,
                        completionTime);

                    _employeeSkillDao.AddEmployeeSkill(newSkill);
                }
                else if (existingSkill.CurrentLevel < courseSkill.TargetLevel)
                {
                    existingSkill.CurrentLevel = courseSkill.TargetLevel;
                    existingSkill.LastUpdated = completionTime;
                    _employeeSkillDao.UpdateEmployeeSkill(existingSkill);
                }
            }

            return true;
        }
        #endregion
    }
}
