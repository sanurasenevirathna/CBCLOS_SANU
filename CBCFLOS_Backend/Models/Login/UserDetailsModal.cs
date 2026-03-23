namespace KYC_BackEnd.Web.API.Models.Login
{
    public class UserDetailsModal
    {
        public int UserId { get; set; }
        public string EmpName { get; set; } = string.Empty;
        public static string strRegionCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string SalaryGrade { get; set; } = string.Empty;
        public string DesigCode { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string DepatmentCode { get; set; } = string.Empty;
        public string DepatmentName { get; set; } = string.Empty;
        public bool IsDepartmentUser { get; set; }
        public string DepartmentesigCode { get; set; } = string.Empty;
        public string BranchOrDpt { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string SalaryGradeName { get; set; } = string.Empty;
        public string UserCode { get; set; } = string.Empty;
        public string ProfileImg { get; set; } = string.Empty;
        public bool Gender { get; set; }
        public string RegionCode { get; set; } = string.Empty;
        public string ReportingOffCode { get; set; } = string.Empty;
        public string ReportingOffName { get; set; } = string.Empty;
        public bool IsApprover { get; set; }
        public string BrnCostCenter { get; set; } = string.Empty;
        public string DepCostCenter { get; set; } = string.Empty;
        public string SalaryGradeDes { get; set; } = string.Empty;
        public int IsCommonLoginUser { get; set; }
        public string EmpType { get; set; } = string.Empty;
        public string EmpAccountNo { get; set; } = string.Empty;
    }
}
