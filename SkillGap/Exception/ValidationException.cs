namespace SkillGap.Exceptions
{
    public class ValidationException : SkillGapException
    {
        public ValidationException() { }

        public ValidationException(string message) : base(message) { }

        public ValidationException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
