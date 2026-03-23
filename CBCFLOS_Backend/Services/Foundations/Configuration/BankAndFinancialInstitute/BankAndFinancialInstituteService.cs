using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.BankAndFinancialInstitute
{
    public class BankAndFinancialInstituteService : IBankAndFinancialInstituteService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public BankAndFinancialInstituteService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddManageBankAndFinancialInstituteConfiguration(ManageBankAndFinancialInstitute manageBankAndFinancialInstitute)
        {
            try
            {
                response = await _storageBroker.AddManageBankAndFinancialInstituteConfiguration(manageBankAndFinancialInstitute);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response>  DeleteManageBankAndFinancialInstituteConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageBankAndFinancialInstituteConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ManageBankAndFinancialInstitute>>  GetAllManageBankAndFinancialInstituteConfigurations()
        {
            try
            {
                List<ManageBankAndFinancialInstitute> manageBankAndFinancialInstituteList = await _storageBroker.GetAllManageBankAndFinancialInstituteConfigurations();
                return manageBankAndFinancialInstituteList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response>  UpdateManageBankAndFinancialInstituteConfiguration(ManageBankAndFinancialInstitute manageBankAndFinancialInstitute)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageBankAndFinancialInstituteConfiguration(manageBankAndFinancialInstitute);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
