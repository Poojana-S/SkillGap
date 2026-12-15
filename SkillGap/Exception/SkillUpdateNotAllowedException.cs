namespace SkillGap.Exceptions
{
    public class SkillUpdateNotAllowedException : SkillGapException
    {
        #region Constructors
        public SkillUpdateNotAllowedException() { }

        public SkillUpdateNotAllowedException(string message) : base(message) { }

        public SkillUpdateNotAllowedException(string message, Exception innerException)
            : base(message, innerException) { }
        #endregion
    }
}
