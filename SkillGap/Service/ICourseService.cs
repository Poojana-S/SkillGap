using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface ICourseService
    {
        #region Course Business Operations
        int AddCourse(Course course);
        Course GetCourseById(int courseId);
        List<Course> GetAllCourses();
        bool UpdateCourse(Course course);
        bool DeleteCourse(int courseId);
        List<Course> GetAvailableCourses();
        #endregion
    }
}
