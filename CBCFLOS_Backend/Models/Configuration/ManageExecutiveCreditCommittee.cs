using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class ManageExecutiveCreditCommittee
    {
        public class EmployeeDetails 
        {
            public string? EmployeeName { get; set; }
            public string? DesignationCode { get; set; }
            public string? Designation { get; set; }
        }

        public class CommitteeDetails
        {
            public int intId { get; set; }
            public string? EmployeeAD { get; set; }
            public string? EmployeeName { get; set; }
            public string? DesignationCode { get; set; }
            public string? Designation { get; set; }
            public int Status { get; set; }
            public string? Remark { get; set; }
            public UserAudit? userAudit { get; set; }
        }
    }
}
