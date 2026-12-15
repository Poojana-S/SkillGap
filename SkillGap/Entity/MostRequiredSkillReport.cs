namespace SkillGap.Entity
{
    public class MostRequiredSkillReport
    {
        #region Private Fields
        private int _skillId;
        private string _skillName = string.Empty;
        private string _category = string.Empty;
        private int _rolesRequiringSkill;
        private decimal _avgRequiredLevel;
        private int _maxRequiredLevel;
        #endregion

        #region Constructors
        public MostRequiredSkillReport() { }

        public MostRequiredSkillReport(
            int skillId,
            string skillName,
            string category,
            int rolesRequiringSkill,
            decimal avgRequiredLevel,
            int maxRequiredLevel)
        {
            _skillId = skillId;
            _skillName = skillName;
            _category = category;
            _rolesRequiringSkill = rolesRequiringSkill;
            _avgRequiredLevel = avgRequiredLevel;
            _maxRequiredLevel = maxRequiredLevel;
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

        public int RolesRequiringSkill
        {
            get { return _rolesRequiringSkill; }
            set { _rolesRequiringSkill = value; }
        }

        public decimal AvgRequiredLevel
        {
            get { return _avgRequiredLevel; }
            set { _avgRequiredLevel = value; }
        }

        public int MaxRequiredLevel
        {
            get { return _maxRequiredLevel; }
            set { _maxRequiredLevel = value; }
        }
        #endregion
    }
}
