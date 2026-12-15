using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class CourseService : ICourseService
    {
        #region Fields & Constructors
        private readonly ICourseDao _courseDao;

        public CourseService() : this(new CourseDao())
        {
        }

        public CourseService(ICourseDao courseDao)
        {
            _courseDao = courseDao ?? throw new ArgumentNullException(nameof(courseDao));
        }
        #endregion

        #region Course Business Operations
        public int AddCourse(Course course)
        {
            if (course == null)
            {
                throw new ValidationException("Course details cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(course.CourseTitle))
            {
                throw new ValidationException("Course title is required.");
            }

            if (course.CourseTitle.Trim().Length > 100)
            {
                throw new ValidationException("Course title cannot exceed 100 characters.");
            }

            if (course.SeatLimit <= 0)
            {
                throw new ValidationException("Seat limit must be greater than zero.");
            }

            if (course.DurationHours <= 0)
            {
                throw new ValidationException("Duration hours must be greater than zero.");
            }

            if (course.CourseFee < 0)
            {
                throw new ValidationException("Course fee cannot be negative.");
            }

            course.CourseTitle = course.CourseTitle.Trim();

            List<Course> existingCourses = _courseDao.GetAllCourses();
            foreach (Course existing in existingCourses)
            {
                if (string.Equals(existing.CourseTitle, course.CourseTitle, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"A course titled '{course.CourseTitle}' already exists.");
                }
            }

            try
            {
                return _courseDao.AddCourse(course);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"A course titled '{course.CourseTitle}' already exists.", ex);
            }
        }

        public Course GetCourseById(int courseId)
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

            return course;
        }

        public List<Course> GetAllCourses()
        {
            return _courseDao.GetAllCourses();
        }

        public bool UpdateCourse(Course course)
        {
            if (course == null)
            {
                throw new ValidationException("Course details cannot be null.");
            }

            if (course.CourseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            if (string.IsNullOrWhiteSpace(course.CourseTitle))
            {
                throw new ValidationException("Course title is required.");
            }

            if (course.CourseTitle.Trim().Length > 100)
            {
                throw new ValidationException("Course title cannot exceed 100 characters.");
            }

            if (course.SeatLimit <= 0)
            {
                throw new ValidationException("Seat limit must be greater than zero.");
            }

            if (course.DurationHours <= 0)
            {
                throw new ValidationException("Duration hours must be greater than zero.");
            }

            if (course.CourseFee < 0)
            {
                throw new ValidationException("Course fee cannot be negative.");
            }

            course.CourseTitle = course.CourseTitle.Trim();

            Course? existingCourse = _courseDao.GetCourseById(course.CourseId);
            if (existingCourse == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {course.CourseId} was not found.");
            }

            List<Course> allCourses = _courseDao.GetAllCourses();
            foreach (Course other in allCourses)
            {
                if (other.CourseId != course.CourseId &&
                    string.Equals(other.CourseTitle, course.CourseTitle, StringComparison.OrdinalIgnoreCase))
                {
                    throw new BusinessRuleException(
                        $"A course titled '{course.CourseTitle}' already exists.");
                }
            }

            try
            {
                return _courseDao.UpdateCourse(course);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"A course titled '{course.CourseTitle}' already exists.", ex);
            }
        }

        public bool DeleteCourse(int courseId)
        {
            if (courseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            Course? existingCourse = _courseDao.GetCourseById(courseId);
            if (existingCourse == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            try
            {
                return _courseDao.DeleteCourse(courseId);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new BusinessRuleException(
                    $"Cannot delete course ID {courseId} because it has mapped skills or active/historical enrolments.",
                    ex);
            }
        }

        public List<Course> GetAvailableCourses()
        {
            return _courseDao.GetAvailableCourses();
        }
        #endregion
    }
}
