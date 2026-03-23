using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageLTVRatio
{
    public class LTVService : ILTVService
    {
        private readonly IStorageBroker _storageBroker;

        public LTVService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddLTV(List<LTVConfigModel> ltvConfig)
        {
            try
            {
                Response response = await _storageBroker.AddLTV(ltvConfig);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateLTV(List<LTVConfigModel> ltvConfig)
        {
            try
            {
                Response response = await _storageBroker.UpdateLTV(ltvConfig);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteLTV(List<LTVConfigModel> ltvConfig)
        {
            try
            {
                Response response = await _storageBroker.DeleteLTV(ltvConfig);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<LTVConfigModel>> GetAllLTV()
        {
            try
            {
                List<LTVConfigModel> lstDSCR = await _storageBroker.GetAllLTV();
                return lstDSCR;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
