using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSectors
{
    public class ManageSectorsService:IManageSectorsService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public ManageSectorsService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async  Task<Response>  AddManageSectorsConfiguration(Models.Configuration.ManageSectors manageSectors)
        {
            try
            {
                response = await _storageBroker.AddManageSectorsConfiguration(manageSectors);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response>  DeleteManageSectorsConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageSectorsConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }       

        public async Task<Response>  UpdateManageSectorsConfiguration(Models.Configuration.ManageSectors manageSectors)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageSectorsConfiguration(manageSectors);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Models.Configuration.ManageSectors>>  GetAllManageSectorsConfigurations()
        {
            try
            {
                List<Models.Configuration.ManageSectors> manageSectorsList = await _storageBroker.GetAllManageSectorsConfigurations();
                return manageSectorsList;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
