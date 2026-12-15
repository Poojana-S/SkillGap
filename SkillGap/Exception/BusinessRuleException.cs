namespace SkillGap.Exceptions
{
    /// <summary>
    /// Thrown when an operation violates a business rule or relational integrity rule.
    /// </summary>
    public class BusinessRuleException : SkillGapException
    {
        public BusinessRuleException() { }

        public BusinessRuleException(string message) : base(message) { }

        public BusinessRuleException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
