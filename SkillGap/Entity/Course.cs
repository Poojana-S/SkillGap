namespace SkillGap.Entity
{
    public class Course
    {
        #region Private Fields
        private int _courseId;
        private string _courseTitle = string.Empty;
        private int _seatLimit;
        private int _durationHours;
        private decimal _courseFee;
        #endregion

        #region Constructors
        public Course() { }

        public Course(int courseId, string courseTitle, int seatLimit, int durationHours, decimal courseFee)
        {
            _courseId = courseId;
            _courseTitle = courseTitle;
            _seatLimit = seatLimit;
            _durationHours = durationHours;
            _courseFee = courseFee;
        }
        #endregion

        #region Public Properties

        public int CourseId
        {
            get { return _courseId; }
            set { _courseId = value; }
        }

        public string CourseTitle
        {
            get { return _courseTitle; }
            set { _courseTitle = value; }
        }

        public int SeatLimit
        {
            get { return _seatLimit; }
            set { _seatLimit = value; }
        }

        public int DurationHours
        {
            get { return _durationHours; }
            set { _durationHours = value; }
        }

        public decimal CourseFee
        {
            get { return _courseFee; }
            set { _courseFee = value; }
        }
        #endregion
    }
}
