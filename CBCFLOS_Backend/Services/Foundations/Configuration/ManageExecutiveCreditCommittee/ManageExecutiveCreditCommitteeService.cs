using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using static CBCFLOS_Backend.Models.Configuration.ManageExecutiveCreditCommittee;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageExecutiveCreditCommittee
{
    public class ManageExecutiveCreditCommitteeService:IManageExecutiveCreditCommitteeService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public ManageExecutiveCreditCommitteeService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response>  AddManageExecutiveCreditCommitteeConfiguration(List<Models.Configuration.ManageExecutiveCreditCommittee.CommitteeDetails> committeeDetails)
        {
            try
            {
                response = await _storageBroker.AddManageExecutiveCreditCommitteeConfiguration(committeeDetails);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response>  DeleteManageExecutiveCreditCommitteeConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageExecutiveCreditCommitteeConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Models.Configuration.ManageExecutiveCreditCommittee.CommitteeDetails>>  GetAllManageExecutiveCreditCommitteeConfigurations()
        {
            try
            {
                List<Models.Configuration.ManageExecutiveCreditCommittee.CommitteeDetails> manageCommitteeDetailsList = await _storageBroker.GetAllManageExecutiveCreditCommitteeConfigurations();
                return manageCommitteeDetailsList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response>  UpdateManageExecutiveCreditCommitteeConfiguration(List<Models.Configuration.ManageExecutiveCreditCommittee.CommitteeDetails> committeeDetails)
        {
            try
            {
                response = await _storageBroker.UpdateManageExecutiveCreditCommitteeConfiguration(committeeDetails);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
