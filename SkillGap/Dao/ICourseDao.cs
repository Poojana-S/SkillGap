using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface ICourseDao
    {
        int AddCourse(Course course);
        Course? GetCourseById(int courseId);
        List<Course> GetAllCourses();
        bool UpdateCourse(Course course);
        bool DeleteCourse(int courseId);
        List<Course> GetAvailableCourses();
    }
}
