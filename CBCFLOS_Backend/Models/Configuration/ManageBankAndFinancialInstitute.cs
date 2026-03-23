using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class ManageBankAndFinancialInstitute
    {
        public int intId { get; set; }
        public string? BankOrInstituteName { get; set; }
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
