using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using static CBCFLOS_Backend.Models.Configuration.ManageExecutiveCreditCommittee;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageExecutiveCreditCommitteeConfiguration(List<CommitteeDetails> committeeDetails);
        Task<Response> UpdateManageExecutiveCreditCommitteeConfiguration(List<CommitteeDetails> committeeDetails);
        Task<Response> DeleteManageExecutiveCreditCommitteeConfiguration(dynamic _params);
        Task<List<CommitteeDetails>> GetAllManageExecutiveCreditCommitteeConfigurations();
    }
}
