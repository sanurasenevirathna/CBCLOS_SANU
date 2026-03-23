
using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageUploadingDocuments;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageVehicleType
{
    public class ManageVehicleTypeService : IManageVehicleTypeService
    { 
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public ManageVehicleTypeService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddManageVehicleTypeConfiguration(Models.Configuration.ManageVehicleType manageVehicleType)
        {
            try
            {
                response = await _storageBroker.AddManageVehicleTypeConfiguration(manageVehicleType);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<Response> DeleteManageVehicleTypeConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageVehicleTypeConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<Models.Configuration.ManageVehicleType>> GetAllManageVehicleTypeConfigurations()
        {
            try
            {
                List<Models.Configuration.ManageVehicleType> manageVehicleList = await _storageBroker.GetAllManageVehicleTypeConfigurations();
                return manageVehicleList;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateManageVehicleTypeConfiguration(Models.Configuration.ManageVehicleType manageVehicleType)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageVehicleTypeConfiguration(manageVehicleType);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
