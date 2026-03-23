namespace CBCFLOS_Backend.Models.Configuration
{
    public class DeviationConfigModel
    {
        public int DeviationConfigId { get; set; }
        public int DeviationTypeId { get; set; }
        public decimal DeviationValue { get; set; }       
        public int Status { get; set; }
        public string? Remark { get; set; }
        public string? DeviationType { get; set; }
    }
}
