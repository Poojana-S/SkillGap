namespace SkillGap.Exceptions
{
    public class InvalidSkillLevelException : SkillGapException
    {
        public InvalidSkillLevelException() { }

        public InvalidSkillLevelException(string message) : base(message) { }

        public InvalidSkillLevelException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
