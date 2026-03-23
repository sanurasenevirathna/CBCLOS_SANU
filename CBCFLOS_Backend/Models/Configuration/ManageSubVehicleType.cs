using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class ManageSubVehicleType
    {
        public int intId { get; set; }
        public int VehicleTypeId { get; set; }
        public string? VehicleType { get; set; }
        public string? SubVehicleType { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
