namespace CBCFLOS_Backend.Models.Common
{
    public class UserAudit
    {
        public string? EnteredBy { get; set; }
        public string? EnteredDate { get; set; }
        public string? UpdatedBy { get; set; }
        public string? UpdatedDate { get; set; }
        public string? DeletedBy { get; set; }
        public string? DeletedDate { get; set; }
    }
}
