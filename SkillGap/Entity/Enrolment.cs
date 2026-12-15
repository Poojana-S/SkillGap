namespace SkillGap.Entity
{
    public class Enrolment
    {
        #region Private Fields
        private int _enrolmentId;
        private int _employeeId;
        private int _courseId;
        private string _status = string.Empty;
        private DateTime _enrolledDate;
        private DateTime? _completedDate;
        #endregion

        #region Constructors
        public Enrolment()
        {
            _enrolledDate = DateTime.Now;
        }

        public Enrolment(int enrolmentId, int employeeId, int courseId, string status, DateTime enrolledDate, DateTime? completedDate)
        {
            _enrolmentId = enrolmentId;
            _employeeId = employeeId;
            _courseId = courseId;
            _status = status;
            _enrolledDate = enrolledDate;
            _completedDate = completedDate;
        }
        #endregion

        #region Public Properties

        public int EnrolmentId
        {
            get { return _enrolmentId; }
            set { _enrolmentId = value; }
        }

        public int EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }

        public int CourseId
        {
            get { return _courseId; }
            set { _courseId = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public DateTime EnrolledDate
        {
            get { return _enrolledDate; }
            set { _enrolledDate = value; }
        }

        public DateTime? CompletedDate
        {
            get { return _completedDate; }
            set { _completedDate = value; }
        }
        #endregion
    }
}
