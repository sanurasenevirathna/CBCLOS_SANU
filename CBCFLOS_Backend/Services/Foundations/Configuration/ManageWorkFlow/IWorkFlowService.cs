using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using static CBCFLOS_Backend.Models.Configuration.DAGroupWorkflow;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageWorkFlow
{
    public interface IWorkFlowService
    {
        Task<Response> AddWorkFlow(List<WorkFlowConfigModel> workflow);
        Task<Response> UpdateWorkFlow(List<WorkFlowConfigModel> workflow);
        //Task<Response> DeleteWorkFlow(List<WorkFlowConfigModel> workflow);
        Task<List<WorkFlowConfigModel>> GetAllWorkFlow();
        Task<List<WorkFlowSequence>> GetWorkFlowSequence(dynamic _params);
        Task<Response> WorkFlowConfigurationApprovals(WorkFlowApproval workflowapproval);
    }
}
