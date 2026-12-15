namespace SkillGap.Exceptions
{
    public class SkillGapException : Exception
    {
        #region Constructors
        public SkillGapException() { }

        public SkillGapException(string message) : base(message) { }

        public SkillGapException(string message, Exception innerException)
            : base(message, innerException) { }
        #endregion
    }
}
