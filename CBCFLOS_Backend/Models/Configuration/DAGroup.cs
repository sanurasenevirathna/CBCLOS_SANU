using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class DAGroup
    {
        public int intId { get; set; }
        public int DAGroupId { get; set; }
        public string? DAGroupName { get; set; }
        public int VehicleId { get; set; }
        public string VehicleType { get; set; }
        public int VehicleConditionId { get; set; }
        public string VehicleConditionType { get; set; }
        public decimal LTVRation { get; set; }
        public decimal DALimit { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
