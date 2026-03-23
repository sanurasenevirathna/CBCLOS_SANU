namespace CBCFLOS_Backend.Models.Configuration
{
    public class DSCRModel
    {
        public int DSCRPercentageId { get; set; }
        public int RequestTypeId { get; set; }
        public decimal MinPercentage { get; set; }
        public decimal MaxPercentage { get; set; }
        public string? DSCREffDate { get; set; }
        public string? UserId { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public string? RequestTypeDesc { get; set; }
    }
}
