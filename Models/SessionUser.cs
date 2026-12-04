namespace BH_Admin.Models
{
    public class SessionUser
    {
        public long EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string JwtToken { get; set; } = string.Empty;
        public string RoleDesc { get; set; } = string.Empty;
        public bool DisclaimerAccepted { get; set; }
        public bool IsSuperAdmin =>
            RoleDesc.Equals("Super Admin", StringComparison.OrdinalIgnoreCase);
    }
}
