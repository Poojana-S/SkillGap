namespace SkillGap.Entity
{
    public class Skill
    {
        #region Private Fields
        private int _skillId;
        private string _skillName = string.Empty;
        private string _category = string.Empty;
        #endregion

        #region Constructors
        public Skill() { }

        public Skill(int skillId, string skillName, string category)
        {
            _skillId = skillId;
            _skillName = skillName;
            _category = category;
        }
        #endregion

        #region Public Properties

        public int SkillId
        {
            get { return _skillId; }
            set { _skillId = value; }
        }

        public string SkillName
        {
            get { return _skillName; }
            set { _skillName = value; }
        }

        public string Category
        {
            get { return _category; }
            set { _category = value; }
        }
        #endregion
    }
}
