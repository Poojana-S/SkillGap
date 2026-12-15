namespace SkillGap.Entity
{
    public class CourseCompletionReport
    {
        #region Private Fields
        private int _courseId;
        private string _courseTitle = string.Empty;
        private int _seatLimit;
        private int _completedCount;
        private int _enrolledCount;
        private int _waitlistedCount;
        private int _droppedCount;
        private decimal _completionRatePercent;
        #endregion

        #region Constructors
        public CourseCompletionReport() { }

        public CourseCompletionReport(
            int courseId,
            string courseTitle,
            int seatLimit,
            int completedCount,
            int enrolledCount,
            int waitlistedCount,
            int droppedCount,
            decimal completionRatePercent)
        {
            _courseId = courseId;
            _courseTitle = courseTitle;
            _seatLimit = seatLimit;
            _completedCount = completedCount;
            _enrolledCount = enrolledCount;
            _waitlistedCount = waitlistedCount;
            _droppedCount = droppedCount;
            _completionRatePercent = completionRatePercent;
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

        public int CompletedCount
        {
            get { return _completedCount; }
            set { _completedCount = value; }
        }

        public int EnrolledCount
        {
            get { return _enrolledCount; }
            set { _enrolledCount = value; }
        }

        public int WaitlistedCount
        {
            get { return _waitlistedCount; }
            set { _waitlistedCount = value; }
        }

        public int DroppedCount
        {
            get { return _droppedCount; }
            set { _droppedCount = value; }
        }

        public decimal CompletionRatePercent
        {
            get { return _completionRatePercent; }
            set { _completionRatePercent = value; }
        }
        #endregion
    }
}
