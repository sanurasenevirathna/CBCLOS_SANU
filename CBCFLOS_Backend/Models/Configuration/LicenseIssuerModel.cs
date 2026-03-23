namespace CBCFLOS_Backend.Models.Configuration
{
    public class LicenseIssuerModel
    {
        public int LicenseIssuerId { get; set; }
        public string? LicenseIssuer { get; set; }
        public string? UserId { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
    }
}
