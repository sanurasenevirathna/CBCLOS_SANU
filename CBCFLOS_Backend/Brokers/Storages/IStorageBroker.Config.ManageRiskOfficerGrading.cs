using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageRiskOfficerGradingConfiguration(ManageRiskOfficerGrading manageSectors);
        Task<Response> UpdateManageRiskOfficerGradingConfiguration(ManageRiskOfficerGrading manageSectors);
        Task<Response> DeleteManageRiskOfficerGradingConfiguration(dynamic _params);
        Task<List<ManageRiskOfficerGrading>> GetAllManageRiskOfficerGradingConfigurations();
    }
}
