using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.DAGroup
{
    public class DAGroupService : IDAGroupService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public DAGroupService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response> AddDAGroupConfiguration(Models.Configuration.DAGroup dAGroup)
        {
            try
            {
                response = await _storageBroker.AddDAGroupConfiguration(dAGroup);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response> DeleteDAGroupConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteDAGroupConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Models.Configuration.DAGroup>> GetAllDAGroupConfigurations()
        {
            try
            {
                List<Models.Configuration.DAGroup> dAGroupList = await _storageBroker.GetAllDAGroupConfigurations();
                return dAGroupList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> UpdatDAGroupConfiguration(Models.Configuration.DAGroup dAGroup)
        {
            try
            {
                Response response = await _storageBroker.UpdatDAGroupConfiguration(dAGroup);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
