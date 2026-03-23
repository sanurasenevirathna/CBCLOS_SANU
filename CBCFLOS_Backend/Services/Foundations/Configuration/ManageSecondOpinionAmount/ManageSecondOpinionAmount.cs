using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSecondOpinionAmount
{
    public class ManageSecondOpinionAmount : IManageSecondOpinionAmount
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;
        public ManageSecondOpinionAmount(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddSecondOpinionConfiguration(SecondOpinionAmount secondOpinion)
        {
            try
            {
                response = await _storageBroker.AddSecondOpinionConfiguration(secondOpinion);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response> DeleteSecondOpinionConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteSecondOpinionConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<SecondOpinionAmount>> GetAllSecondOpinionConfigurations()
        {
            try
            {
                List<SecondOpinionAmount> ProductConfig = await _storageBroker.GetAllSecondOpinionConfigurations();
                return ProductConfig;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SecondOpinionAmount> GetSecondOpinionById(int Id)
        {
            try
            {
                SecondOpinionAmount ProductConfig = await _storageBroker.GetSecondOpinionById(Id);
                return ProductConfig;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> UpdateSecondOpinionConfiguration(SecondOpinionAmount secondOpinion)
        {
            try
            {
                Response response = await _storageBroker.UpdateSecondOpinionConfiguration(secondOpinion);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
