namespace CBCFLOS_Backend.Models.Common
{
    public class Referances
    {
        public class RequestType 
        {
            public int intId { get; set; }
            public string? RequsetType { get; set; }
            public string? RequestPrefix  { get; set; }
        }

        public class VehicleTypes
        {
            public int intId { get; set; }
            public string? VehicleType { get; set; }             
        }

        public class MainSectors
        {
            public int intId { get; set; }
            public string? MainSector { get; set; }
        }

        public class ADUserDetails 
        {
            public string? UserName { get; set; }
            public string? BranchCode { get; set; }
            public string? BranchDescription { get; set; }
            public string? Designation { get; set; }
            public string? DesignationDescription { get; set; }
            public string? Department { get; set; }
            public string? SalaryGrade { get; set; }
            public string? IsBranchUSer { get; set; }
            public string? Region { get; set; }
        }
        public class VehicleSubTypes
        {
            public int intId { get; set; }
            public string? VehicleSubType { get; set; }
        }
        public class VehicleCondition
        {
            public int intId { get; set; }
            public string? VehCondition { get; set; }
        }

        public class UserRoleWithDA
        {
            public int intId { get; set; }
            public string? RoleName { get; set; }

        }

        public class RoleUsers
        {
            public string? UserName { get; set; }
            public string? UserAd { get; set; }
            public string? Designation { get; set; }

        }
    }
}
