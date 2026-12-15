namespace SkillGap.Entity
{
    public class RoleSkillDetail
    {
        #region Private Fields
        private int _roleId;
        private string _roleName = string.Empty;
        private int _skillId;
        private string _skillName = string.Empty;
        private string _category = string.Empty;
        private int _requiredLevel;
        #endregion

        #region Constructors
        public RoleSkillDetail() { }

        public RoleSkillDetail(int roleId, string roleName, int skillId, string skillName, string category, int requiredLevel)
        {
            _roleId = roleId;
            _roleName = roleName;
            _skillId = skillId;
            _skillName = skillName;
            _category = category;
            _requiredLevel = requiredLevel;
        }
        #endregion

        #region Public Properties

        public int RoleId
        {
            get { return _roleId; }
            set { _roleId = value; }
        }

        public string RoleName
        {
            get { return _roleName; }
            set { _roleName = value; }
        }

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

        public int RequiredLevel
        {
            get { return _requiredLevel; }
            set { _requiredLevel = value; }
        }
        #endregion
    }
}
