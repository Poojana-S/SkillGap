namespace SkillGap.Entity
{
    public class SkillGapAnalysisResult
    {
        #region Private Fields
        private int _employeeId;
        private string _employeeName = string.Empty;
        private int _targetRoleId;
        private string _targetRoleName = string.Empty;
        private List<SkillGapDetail> _skillDetails = new List<SkillGapDetail>();
        private List<SkillGapDetail> _skillsNeedingImprovement = new List<SkillGapDetail>();
        private int _totalGapScore;
        #endregion

        #region Constructors
        public SkillGapAnalysisResult() { }

        public SkillGapAnalysisResult(
            int employeeId,
            string employeeName,
            int targetRoleId,
            string targetRoleName,
            List<SkillGapDetail> skillDetails,
            List<SkillGapDetail> skillsNeedingImprovement,
            int totalGapScore)
        {
            _employeeId = employeeId;
            _employeeName = employeeName;
            _targetRoleId = targetRoleId;
            _targetRoleName = targetRoleName;
            _skillDetails = skillDetails ?? new List<SkillGapDetail>();
            _skillsNeedingImprovement = skillsNeedingImprovement ?? new List<SkillGapDetail>();
            _totalGapScore = totalGapScore;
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

        public int TargetRoleId
        {
            get { return _targetRoleId; }
            set { _targetRoleId = value; }
        }

        public string TargetRoleName
        {
            get { return _targetRoleName; }
            set { _targetRoleName = value; }
        }

        public List<SkillGapDetail> SkillDetails
        {
            get { return _skillDetails; }
            set { _skillDetails = value; }
        }

        public List<SkillGapDetail> SkillsNeedingImprovement
        {
            get { return _skillsNeedingImprovement; }
            set { _skillsNeedingImprovement = value; }
        }

        public int TotalGapScore
        {
            get { return _totalGapScore; }
            set { _totalGapScore = value; }
        }
        #endregion
    }
}
