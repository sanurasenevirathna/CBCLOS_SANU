using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class ManageSubSectors
    {
        public int intId { get; set; }
        public int MainSectorId { get; set; }
        public string? MainSector { get; set; }
        public string? SubSector { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
