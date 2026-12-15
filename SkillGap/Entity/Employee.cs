namespace SkillGap.Entity
{
    public class Employee
    {
        #region Private Fields
        private int _employeeId;
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        private string _department = string.Empty;
        private int? _targetRoleId;
        #endregion

        #region Constructors
        public Employee() { }

        public Employee(int employeeId, string fullName, string email, string department, int? targetRoleId)
        {
            _employeeId = employeeId;
            _fullName = fullName;
            _email = email;
            _department = department;
            _targetRoleId = targetRoleId;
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

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Department
        {
            get { return _department; }
            set { _department = value; }
        }

        public int? TargetRoleId
        {
            get { return _targetRoleId; }
            set { _targetRoleId = value; }
        }
        #endregion
    }
}
