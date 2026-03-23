using CBCFLOS_Backend.Models.Common;
using static CBCFLOS_Backend.Models.Configuration.DAGroupWorkflow;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.DAGroupWorkFlow
{
    public interface IDAGroupWorkFlowService
    {
        Task<List<DAGroupWorkFlowDisplay>> GetToBeApprovedDAGroups();
        Task<Response> DAGroupConfigurationApprovals(DAGRoupDTO dAGRoupDTO);
    }
}
