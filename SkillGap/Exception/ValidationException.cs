namespace SkillGap.Exceptions
{
    /// <summary>
    /// Thrown when user or domain input fails validation (empty values, invalid IDs, invalid email, etc.).
    /// </summary>
    public class ValidationException : SkillGapException
    {
        public ValidationException() { }

        public ValidationException(string message) : base(message) { }

        public ValidationException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
