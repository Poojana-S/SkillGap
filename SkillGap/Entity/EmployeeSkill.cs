namespace SkillGap.Entity
{
    public class EmployeeSkill
    {
        #region Private Fields
        private int _employeeSkillId;
        private int _employeeId;
        private int _skillId;
        private int _currentLevel;
        private DateTime _lastUpdated;
        #endregion

        #region Constructors
        public EmployeeSkill()
        {
            _lastUpdated = DateTime.Now;
        }

        public EmployeeSkill(int employeeSkillId, int employeeId, int skillId, int currentLevel, DateTime lastUpdated)
        {
            _employeeSkillId = employeeSkillId;
            _employeeId = employeeId;
            _skillId = skillId;
            _currentLevel = currentLevel;
            _lastUpdated = lastUpdated;
        }
        #endregion

        #region Public Properties

        public int EmployeeSkillId
        {
            get { return _employeeSkillId; }
            set { _employeeSkillId = value; }
        }

        public int EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        public int SkillId
        {
            get { return _skillId; }
            set { _skillId = value; }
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
