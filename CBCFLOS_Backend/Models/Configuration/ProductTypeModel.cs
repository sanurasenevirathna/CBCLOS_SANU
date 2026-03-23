namespace CBCFLOS_Backend.Models.Configuration
{
    public class ProductTypeModel
    {
        public int ProductConfigId { get; set; }
        public int ProductType { get; set; }
        public int MaxTenor { get; set; }
        public string? TenorEffDate { get; set; }
        public decimal MinInterest { get; set; }
        public decimal MaxInterest { get; set; }
        public string? IntEffDate { get; set; }
        public string? UserId { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public string? ProductTypeDesc { get; set; }
    }
}
