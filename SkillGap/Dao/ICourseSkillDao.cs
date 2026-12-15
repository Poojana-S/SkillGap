using SkillGap.Entity;

namespace SkillGap.Dao
{
    public interface ICourseSkillDao
    {
        #region Course-Skill Mapping Operations
        int AddCourseSkill(CourseSkill courseSkill);
        List<CourseSkill> GetCourseSkillsByCourseId(int courseId);
        List<CourseSkill> GetCourseSkillsBySkillId(int skillId);
        CourseSkill? GetCourseSkill(int courseId, int skillId);
        bool RemoveCourseSkill(int courseId, int skillId);
        #endregion
    }
}
