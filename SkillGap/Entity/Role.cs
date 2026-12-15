namespace SkillGap.Entity
{
    public class Role
    {
        #region Private Fields
        private int _roleId;
        private string _roleName = string.Empty;
        private string? _description;
        #endregion

        #region Constructors
        public Role() { }

        public Role(int roleId, string roleName, string? description)
        {
            _roleId = roleId;
            _roleName = roleName;
            _description = description;
        }
        #endregion

        #region Public Properties

        public int RoleId
        {
            get { return _roleId; }
            set { _roleId = value; }
        }

        public string RoleName
        {
            get { return _roleName; }
            set { _roleName = value; }
        }

        public string? Description
        {
            get { return _description; }
            set { _description = value; }
        }
        #endregion
    }
}
