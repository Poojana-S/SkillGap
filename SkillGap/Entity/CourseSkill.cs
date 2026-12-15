namespace SkillGap.Entity
{
    public class CourseSkill
    {
        #region Private Fields
        private int _courseSkillId;
        private int _courseId;
        private int _skillId;
        private int _targetLevel;
        #endregion

        #region Constructors
        public CourseSkill() { }

        public CourseSkill(int courseSkillId, int courseId, int skillId, int targetLevel)
        {
            _courseSkillId = courseSkillId;
            _courseId = courseId;
            _skillId = skillId;
            _targetLevel = targetLevel;
        }
        #endregion

        #region Public Properties

        public int CourseSkillId
        {
            get { return _courseSkillId; }
            set { _courseSkillId = value; }
        }

        public int CourseId
        {
            get { return _courseId; }
            set { _courseId = value; }
        }

        public int SkillId
        {
            get { return _skillId; }
            set { _skillId = value; }
        }

        public int TargetLevel
        {
            get { return _targetLevel; }
            set { _targetLevel = value; }
        }
        #endregion
    }
}
