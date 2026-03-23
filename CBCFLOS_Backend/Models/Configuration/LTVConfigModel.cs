namespace CBCFLOS_Backend.Models.Configuration
{
    public class LTVConfigModel
    {
        public int LTVConfigId { get; set; }
        public int ProductTypeId { get; set; }
        public int VehiceTypeId { get; set; }
        public int SubVehicleTypeId { get; set; }
        public int VehicleConditionId { get; set; }
        public decimal LTVRatio { get; set; }
        public string? UserId { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public string? ProductTypeDesc { get; set; }
        public string? VehicleTypeDesc { get; set; }
        public string? SubVehicleTypeDesc { get; set; }
        public string? VehicleConditionDesc { get; set; }

    }
}
