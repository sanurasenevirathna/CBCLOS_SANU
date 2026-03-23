namespace CBCFLOS_Backend.Models.Common
{
    public class AlternativeUsers
    {
        public int intId { get; set; }
        public string? EmployeeAD { get; set; }
        public string? EmployeeName { get; set; }
        public string? DesignationCode { get; set; }
        public string? Designation { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
