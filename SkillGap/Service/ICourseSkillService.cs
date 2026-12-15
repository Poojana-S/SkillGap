using SkillGap.Entity;

namespace SkillGap.Service
{
    public interface ICourseSkillService
    {
        #region Course-Skill Business Operations
        int AddCourseSkill(CourseSkill courseSkill);
        List<CourseSkill> GetCourseSkillsByCourseId(int courseId);
        List<CourseSkill> GetCourseSkillsBySkillId(int skillId);
        bool RemoveCourseSkill(int courseId, int skillId);
        #endregion
    }
}
