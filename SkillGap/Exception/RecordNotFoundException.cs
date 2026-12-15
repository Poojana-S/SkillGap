namespace SkillGap.Exceptions
{
    /// <summary>
    /// Thrown when a requested entity record (Employee, Role, Skill, Course, or Enrolment) cannot be found.
    /// </summary>
    public class RecordNotFoundException : SkillGapException
    {
        public RecordNotFoundException() { }

        public RecordNotFoundException(string message) : base(message) { }

        public RecordNotFoundException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
