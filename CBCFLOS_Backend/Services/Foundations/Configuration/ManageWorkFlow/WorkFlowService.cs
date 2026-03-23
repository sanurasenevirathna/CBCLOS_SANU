using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using static CBCFLOS_Backend.Models.Configuration.DAGroupWorkflow;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageWorkFlow
{
    public class WorkFlowService : IWorkFlowService
    {
        private readonly IStorageBroker _storageBroker;

        public WorkFlowService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddWorkFlow(List<WorkFlowConfigModel> workflow)
        {
            try
            {
                Response response = await _storageBroker.AddWorkFlow(workflow);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
		public async Task<Response> UpdateWorkFlow(List<WorkFlowConfigModel> workflow)
		{
			try
			{
				Response response = await _storageBroker.UpdateWorkFlow(workflow);
				return response;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<List<WorkFlowConfigModel>> GetAllWorkFlow()
		{
			try
			{
				List<WorkFlowConfigModel> lstWorkFlow = await _storageBroker.GetAllWorkFlow();
				return lstWorkFlow;
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<List<WorkFlowSequence>> GetWorkFlowSequence(dynamic _params)
		{
			try
			{
				List<WorkFlowSequence> lstWorkFlowSeq = await _storageBroker.GetWorkFlowSequence(_params);
				return lstWorkFlowSeq;
			}
			catch (Exception)
			{
				throw;
			}
		}
        public async Task<Response> WorkFlowConfigurationApprovals(WorkFlowApproval workflowapproval)
        {
            try
            {
                Response response = await _storageBroker.WorkFlowConfigurationApprovals(workflowapproval);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
