namespace SkillGap.Entity
{
    public class EmployeeSkillGapReport
    {
        #region Private Fields
        private int _employeeId;
        private string _fullName = string.Empty;
        private string _department = string.Empty;
        private string _targetRoleName = string.Empty;
        private int _requiredSkillsCount;
        private int _skillsWithGapCount;
        private int _totalGapScore;
        #endregion

        #region Constructors
        public EmployeeSkillGapReport() { }

        public EmployeeSkillGapReport(
            int employeeId,
            string fullName,
            string department,
            string targetRoleName,
            int requiredSkillsCount,
            int skillsWithGapCount,
            int totalGapScore)
        {
            _employeeId = employeeId;
            _fullName = fullName;
            _department = department;
            _targetRoleName = targetRoleName;
            _requiredSkillsCount = requiredSkillsCount;
            _skillsWithGapCount = skillsWithGapCount;
            _totalGapScore = totalGapScore;
        }
        #endregion

        #region Public Properties

        public int EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        public string Department
        {
            get { return _department; }
            set { _department = value; }
        }

        public string TargetRoleName
        {
            get { return _targetRoleName; }
            set { _targetRoleName = value; }
        }

        public int RequiredSkillsCount
        {
            get { return _requiredSkillsCount; }
            set { _requiredSkillsCount = value; }
        }

        public int SkillsWithGapCount
        {
            get { return _skillsWithGapCount; }
            set { _skillsWithGapCount = value; }
        }

        public int TotalGapScore
        {
            get { return _totalGapScore; }
            set { _totalGapScore = value; }
        }
        #endregion
    }
}
