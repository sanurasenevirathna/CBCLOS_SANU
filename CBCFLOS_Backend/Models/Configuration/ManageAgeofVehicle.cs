using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class ManageAgeofVehicle
    {
        public int intId { get; set; }
        public string? Country { get; set; }
        public int Age { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
