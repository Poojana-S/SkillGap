namespace SkillGap.Exceptions
{
    public class BusinessRuleException : SkillGapException
    {
        #region Constructors
        public BusinessRuleException() { }

        public BusinessRuleException(string message) : base(message) { }

        public BusinessRuleException(string message, Exception innerException)
            : base(message, innerException) { }
        #endregion
    }
}
