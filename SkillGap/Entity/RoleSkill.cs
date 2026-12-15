namespace SkillGap.Entity
{
    public class RoleSkill
    {
        #region Private Fields
        private int _roleSkillId;
        private int _roleId;
        private int _skillId;
        private int _requiredLevel;
        #endregion

        #region Constructors
        public RoleSkill() { }

        public RoleSkill(int roleSkillId, int roleId, int skillId, int requiredLevel)
        {
            _roleSkillId = roleSkillId;
            _roleId = roleId;
            _skillId = skillId;
            _requiredLevel = requiredLevel;
        }
        #endregion

        #region Public Properties

        public int RoleSkillId
        {
            get { return _roleSkillId; }
            set { _roleSkillId = value; }
        }

        public int RoleId
        {
            get { return _roleId; }
            set { _roleId = value; }
        }

        public int SkillId
        {
            get { return _skillId; }
            set { _skillId = value; }
        }

        public int RequiredLevel
        {
            get { return _requiredLevel; }
            set { _requiredLevel = value; }
        }
        #endregion
    }
}
