using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSubVehicleType
{
    public class ManageSubVehicleTypeService : IManageSubVehicleTypeService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public ManageSubVehicleTypeService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddManageSubVehicleTypeConfiguration(Models.Configuration.ManageSubVehicleType manageSubVehicleType)
        {
            try
            {
                response = await _storageBroker.AddManageSubVehicleTypeConfiguration(manageSubVehicleType);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response> DeleteManageSubVehicleTypeConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageSubVehicleTypeConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Models.Configuration.ManageSubVehicleType>> GetAllManageSubVehicleTypeConfigurations()
        {
            try
            {
                List<Models.Configuration.ManageSubVehicleType> manageSubVehicleList = await _storageBroker.GetAllManageSubVehicleTypeConfigurations();
                return manageSubVehicleList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> UpdateManageSubVehicleTypeConfiguration(Models.Configuration.ManageSubVehicleType manageSubVehicleType)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageSubVehicleTypeConfiguration(manageSubVehicleType);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
