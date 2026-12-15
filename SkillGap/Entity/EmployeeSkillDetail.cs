namespace SkillGap.Entity
{
    public class EmployeeSkillDetail
    {
        #region Private Fields
        private int _employeeId;
        private string _employeeName = string.Empty;
        private int _skillId;
        private string _skillName = string.Empty;
        private string _category = string.Empty;
        private int _currentLevel;
        private DateTime _lastUpdated;
        #endregion

        #region Constructors
        public EmployeeSkillDetail() { }

        public EmployeeSkillDetail(
            int employeeId,
            string employeeName,
            int skillId,
            string skillName,
            string category,
            int currentLevel,
            DateTime lastUpdated)
        {
            _employeeId = employeeId;
            _employeeName = employeeName;
            _skillId = skillId;
            _skillName = skillName;
            _category = category;
            _currentLevel = currentLevel;
            _lastUpdated = lastUpdated;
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

        public int CurrentLevel
        {
            get { return _currentLevel; }
            set { _currentLevel = value; }
        }

        public DateTime LastUpdated
        {
            get { return _lastUpdated; }
            set { _lastUpdated = value; }
        }
        #endregion
    }
}
