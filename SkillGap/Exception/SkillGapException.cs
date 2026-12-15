namespace SkillGap.Exceptions
{
    /// <summary>
    /// Base custom exception for all domain, validation, and rule errors in the Skill-Gap platform.
    /// </summary>
    public class SkillGapException : Exception
    {
        public SkillGapException() { }

        public SkillGapException(string message) : base(message) { }

        public SkillGapException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
