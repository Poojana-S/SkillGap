namespace SkillGap.Entity
{
    public class SkillGapDetail
    {
        #region Private Fields
        private int _employeeId;
        private string _employeeName = string.Empty;
        private int _roleId;
        private string _roleName = string.Empty;
        private int _skillId;
        private string _skillName = string.Empty;
        private string _category = string.Empty;
        private int _requiredLevel;
        private int _currentLevel;
        private int _gapScore;
        #endregion

        #region Constructors
        public SkillGapDetail() { }

        public SkillGapDetail(
            int employeeId,
            string employeeName,
            int roleId,
            string roleName,
            int skillId,
            string skillName,
            string category,
            int requiredLevel,
            int currentLevel,
            int gapScore = 0)
        {
            _employeeId = employeeId;
            _employeeName = employeeName;
            _roleId = roleId;
            _roleName = roleName;
            _skillId = skillId;
            _skillName = skillName;
            _category = category;
            _requiredLevel = requiredLevel;
            _currentLevel = currentLevel;
            _gapScore = gapScore;
        }
        #endregion

        #region Public Properties

        public int EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        public string EmployeeName
        {
            get { return _employeeName; }
            set { _employeeName = value; }
        }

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

        public int CurrentLevel
        {
            get { return _currentLevel; }
            set { _currentLevel = value; }
        }

        public int GapScore
        {
            get { return _gapScore; }
            set { _gapScore = value; }
        }
        #endregion
    }
}
