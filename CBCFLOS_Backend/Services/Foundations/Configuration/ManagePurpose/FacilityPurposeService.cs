using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManagePurpose;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.FacilityPurpose
{
    public class FacilityPurposeService : IFacilityPurposeService
    {
        private readonly IStorageBroker _storageBroker;

        public FacilityPurposeService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddFacPurpose(List<FacilityPurposeModel> facPurpose)
        {
            try
            {
                Response response = await _storageBroker.AddFacPurpose(facPurpose);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateFacPurpose(List<FacilityPurposeModel> facPurpose)
        {
            try
            {
                Response response = await _storageBroker.UpdateFacPurpose(facPurpose);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteFacPurpose(List<FacilityPurposeModel> facPurpose)
        {
            try
            {
                Response response = await _storageBroker.DeleteFacPurpose(facPurpose);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<FacilityPurposeModel>> GetAllFacPurpose()
        {
            try
            {
                List<FacilityPurposeModel> lstFacPurpose = await _storageBroker.GetAllFacPurpose();
                return lstFacPurpose;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
