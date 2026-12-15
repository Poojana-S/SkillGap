namespace SkillGap.Exceptions
{
    public class DuplicateEnrolmentException : SkillGapException
    {
        public DuplicateEnrolmentException() { }

        public DuplicateEnrolmentException(string message) : base(message) { }

        public DuplicateEnrolmentException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
