using Microsoft.Data.SqlClient;
using SkillGap.Dao;
using SkillGap.Entity;
using SkillGap.Exceptions;

namespace SkillGap.Service
{
    public class CourseSkillService : ICourseSkillService
    {
        #region Fields & Constructors
        private readonly ICourseSkillDao _courseSkillDao;
        private readonly ICourseDao _courseDao;
        private readonly ISkillDao _skillDao;

        public CourseSkillService()
            : this(new CourseSkillDao(), new CourseDao(), new SkillDao())
        {
        }

        public CourseSkillService(
            ICourseSkillDao courseSkillDao,
            ICourseDao courseDao,
            ISkillDao skillDao)
        {
            _courseSkillDao = courseSkillDao ?? throw new ArgumentNullException(nameof(courseSkillDao));
            _courseDao = courseDao ?? throw new ArgumentNullException(nameof(courseDao));
            _skillDao = skillDao ?? throw new ArgumentNullException(nameof(skillDao));
        }
        #endregion

        #region Course-Skill Business Operations
        public int AddCourseSkill(CourseSkill courseSkill)
        {
            if (courseSkill == null)
            {
                throw new ValidationException("Course-skill details cannot be null.");
            }

            if (courseSkill.CourseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            if (courseSkill.SkillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            if (courseSkill.TargetLevel < 1 || courseSkill.TargetLevel > 5)
            {
                throw new InvalidSkillLevelException(
                    "Course target skill level must be between 1 and 5.");
            }

            Course? course = _courseDao.GetCourseById(courseSkill.CourseId);
            if (course == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseSkill.CourseId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(courseSkill.SkillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {courseSkill.SkillId} was not found.");
            }

            CourseSkill? existingMapping = _courseSkillDao.GetCourseSkill(
                courseSkill.CourseId,
                courseSkill.SkillId);
            if (existingMapping != null)
            {
                throw new BusinessRuleException(
                    $"Skill ID {courseSkill.SkillId} is already mapped to Course ID {courseSkill.CourseId}.");
            }

            try
            {
                return _courseSkillDao.AddCourseSkill(courseSkill);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new BusinessRuleException(
                    $"Skill ID {courseSkill.SkillId} is already mapped to Course ID {courseSkill.CourseId}.", ex);
            }
        }

        public List<CourseSkill> GetCourseSkillsByCourseId(int courseId)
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

            return _courseSkillDao.GetCourseSkillsByCourseId(courseId);
        }

        public List<CourseSkill> GetCourseSkillsBySkillId(int skillId)
        {
            if (skillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            Skill? skill = _skillDao.GetSkillById(skillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skillId} was not found.");
            }

            return _courseSkillDao.GetCourseSkillsBySkillId(skillId);
        }

        public bool RemoveCourseSkill(int courseId, int skillId)
        {
            if (courseId <= 0)
            {
                throw new ValidationException("Course ID must be a positive number.");
            }

            if (skillId <= 0)
            {
                throw new ValidationException("Skill ID must be a positive number.");
            }

            Course? course = _courseDao.GetCourseById(courseId);
            if (course == null)
            {
                throw new RecordNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            Skill? skill = _skillDao.GetSkillById(skillId);
            if (skill == null)
            {
                throw new RecordNotFoundException(
                    $"Skill with ID {skillId} was not found.");
            }

            CourseSkill? existingMapping = _courseSkillDao.GetCourseSkill(courseId, skillId);
            if (existingMapping == null)
            {
                throw new RecordNotFoundException(
                    $"No mapping exists for Course ID {courseId} and Skill ID {skillId}.");
            }

            return _courseSkillDao.RemoveCourseSkill(courseId, skillId);
        }
        #endregion
    }
}
