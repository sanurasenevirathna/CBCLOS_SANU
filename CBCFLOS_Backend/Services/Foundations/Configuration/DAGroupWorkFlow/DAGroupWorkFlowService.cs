using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using System.Text.RegularExpressions;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.DAGroupWorkFlow
{
    public class DAGroupWorkFlowService : IDAGroupWorkFlowService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public DAGroupWorkFlowService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> DAGroupConfigurationApprovals(DAGroupWorkflow.DAGRoupDTO dAGRoupDTO)
        {
            try
            {
                response = await _storageBroker.DAGroupConfigurationApprovals(dAGRoupDTO);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<DAGroupWorkflow.DAGroupWorkFlowDisplay>> GetToBeApprovedDAGroups()
        {
            try
            {
                List<DAGroupWorkflow.DAGroupWorkFlowDisplay> dAGroupList = await _storageBroker.GetToBeApprovedDAGroups();
                return dAGroupList;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
