using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class ManageUploadingDocument
    {
        public int intId { get; set; }
        public int ReqTypeId { get; set; }
        public string? RequestName { get; set; }
        public string? DocumentType { get; set; }
        public bool Mandatory { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }

    }
}
