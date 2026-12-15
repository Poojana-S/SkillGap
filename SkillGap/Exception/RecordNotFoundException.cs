namespace SkillGap.Exceptions
{
    public class RecordNotFoundException : SkillGapException
    {
        #region Constructors
        public RecordNotFoundException() { }

        public RecordNotFoundException(string message) : base(message) { }

        public RecordNotFoundException(string message, Exception innerException)
            : base(message, innerException) { }
        #endregion
    }
}
