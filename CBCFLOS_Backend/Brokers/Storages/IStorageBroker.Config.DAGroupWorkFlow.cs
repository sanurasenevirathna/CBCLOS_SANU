using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using static CBCFLOS_Backend.Models.Configuration.DAGroupWorkflow;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<List<DAGroupWorkFlowDisplay>> GetToBeApprovedDAGroups();
        Task<Response> DAGroupConfigurationApprovals(DAGRoupDTO dAGRoupDTO);
    }
}
