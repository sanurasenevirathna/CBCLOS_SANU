using CBCFLOS_Backend.Models.Common;
using static CBCFLOS_Backend.Models.Configuration.ManageExecutiveCreditCommittee;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageExecutiveCreditCommittee
{
    public interface IManageExecutiveCreditCommitteeService
    {
        Task<Response> AddManageExecutiveCreditCommitteeConfiguration(List<CommitteeDetails> committeeDetails);
        Task<Response> UpdateManageExecutiveCreditCommitteeConfiguration(List<CommitteeDetails> committeeDetails);
        Task<Response> DeleteManageExecutiveCreditCommitteeConfiguration(dynamic _params);
        Task<List<CommitteeDetails>> GetAllManageExecutiveCreditCommitteeConfigurations();
    }
}
