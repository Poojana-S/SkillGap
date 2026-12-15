namespace SkillGap.Exceptions
{
    public class ValidationException : SkillGapException
    {
        #region Constructors
        public ValidationException() { }

        public ValidationException(string message) : base(message) { }

        public ValidationException(string message, Exception innerException)
            : base(message, innerException) { }
        #endregion
    }
}
