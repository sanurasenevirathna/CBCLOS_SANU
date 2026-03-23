using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageDSCR
{
    public class DSCRService : IDSCRService
    {
        private readonly IStorageBroker _storageBroker;

        public DSCRService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddDSCR(List<DSCRModel> dcsrPercentage)
        {
            try
            {
                Response response = await _storageBroker.AddDSCRConfiguration(dcsrPercentage);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateDSCR(List<DSCRModel> dcsrPercentage)
        {
            try
            {
                Response response = await _storageBroker.UpdateDSCRConfiguration(dcsrPercentage);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteDSCR(List<DSCRModel> dcsrPercentage)
        {
            try
            {
                Response response = await _storageBroker.DeleteDSCRConfiguration(dcsrPercentage);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<DSCRModel>> GetAllDSCR()
        {
            try
            {
                List<DSCRModel> lstDSCR = await _storageBroker.GetAllDSCRConfigurations();
                return lstDSCR;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
