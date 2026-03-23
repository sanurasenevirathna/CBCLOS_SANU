using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageAgeofVehicle
{
    public class ManageAgeofVehicles:IManageAgeofVehicles
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;
        public ManageAgeofVehicles(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response> AddManageAgeofVehicleConfiguration(CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle manageAgeofVehicle)
        {
            try
            {
                response = await _storageBroker.AddManageAgeofVehicleConfiguration(manageAgeofVehicle);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response> DeleteManageAgeofVehicleConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageAgeofVehicleConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle>> GetAllManageAgeofVehicleConfigurations()
        {
            try
            {
                List<CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle> AgeofVehicleConfig = await _storageBroker.GetAllManageAgeofVehicleConfigurations();
                return AgeofVehicleConfig;
            }
            catch (Exception)
            {
                throw;
            }
        }       

        public async Task<Response> UpdateManageAgeofVehicleConfiguration(CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle manageAgeofVehicle)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageAgeofVehicleConfiguration(manageAgeofVehicle);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
