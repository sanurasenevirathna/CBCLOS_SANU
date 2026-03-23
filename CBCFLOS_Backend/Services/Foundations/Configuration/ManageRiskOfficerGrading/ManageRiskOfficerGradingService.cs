using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageRiskOfficerGrading
{
    public class ManageRiskOfficerGradingService:IManageRiskOfficerGradingService
    {

        private readonly IStorageBroker _storageBroker;
        Response? response = null;


       public ManageRiskOfficerGradingService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
 
       public async Task<Response> DeleteManageRiskOfficerGradingConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageRiskOfficerGradingConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }             
       
       public async Task<Response> AddManageRiskOfficerGradingConfiguration(Models.Configuration.ManageRiskOfficerGrading manageRiskOfficerGrading)
        {
            try
            {
                response = await _storageBroker.AddManageRiskOfficerGradingConfiguration(manageRiskOfficerGrading);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

       public async Task<Response>  UpdateManageRiskOfficerGradingConfiguration(Models.Configuration.ManageRiskOfficerGrading manageRiskOfficerGrading)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageRiskOfficerGradingConfiguration(manageRiskOfficerGrading);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

       public async Task<List<Models.Configuration.ManageRiskOfficerGrading>>  GetAllManageRiskOfficerGradingConfigurations()
        {
            try
            {
                List<Models.Configuration.ManageRiskOfficerGrading> manageRiskOfficerGradingList = await _storageBroker.GetAllManageRiskOfficerGradingConfigurations();
                return manageRiskOfficerGradingList;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
