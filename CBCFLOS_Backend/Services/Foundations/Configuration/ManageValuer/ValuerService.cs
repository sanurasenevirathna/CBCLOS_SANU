using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageValuer
{
    public class ValuerService : IValuerService
    {
        private readonly IStorageBroker _storageBroker;

        public ValuerService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddValuers(List<ValuerModel> valuers)
        {
            try
            {
                Response response = await _storageBroker.AddValuers(valuers);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateValuers(List<ValuerModel> valuers)
        {
            try
            {
                Response response = await _storageBroker.UpdateValuers(valuers);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteValuer(List<ValuerModel> valuers)
        {
            try
            {
                Response response = await _storageBroker.DeleteValuer(valuers);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ValuerModel>> GetAllValuers()
        {
            try
            {
                List<ValuerModel> lstValuers = await _storageBroker.GetAllValuers();
                return lstValuers;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ValuerContact>> GetValuersContacts(dynamic _params)
        {
            try
            {
                List<ValuerContact> lstValuerContacts = await _storageBroker.GetValuersContacts(_params);
                return lstValuerContacts;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
