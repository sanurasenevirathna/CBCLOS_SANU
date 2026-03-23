using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageDeviation
{
    public class DeviationService : IDeviationService
    {
        private readonly IStorageBroker _storageBroker;

        public DeviationService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddDeviation(List<DeviationConfigModel> deviationConfig)
        {
            try
            {
                Response response = await _storageBroker.AddDeviation(deviationConfig);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateDeviation(List<DeviationConfigModel> deviationConfig)
        {
            try
            {
                Response response = await _storageBroker.UpdateDeviation(deviationConfig);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteDeviation(List<DeviationConfigModel> deviationConfig)
        {
            try
            {
                Response response = await _storageBroker.DeleteDeviation(deviationConfig);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<DeviationConfigModel>> GetAllDeviation()
        {
            try
            {
                List<DeviationConfigModel> lstDeviation = await _storageBroker.GetAllDeviation();
                return lstDeviation;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<DeviationTypeModel>> GetAllDeviationTypes()
        {
            try
            {
                List<DeviationTypeModel> lstDeviationTyp = await _storageBroker.GetAllDeviationTypes();
                return lstDeviationTyp;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
