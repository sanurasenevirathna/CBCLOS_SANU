using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddDAGroupConfiguration(DAGroup dAGroup);
        Task<Response> UpdatDAGroupConfiguration(DAGroup dAGroup);
        Task<Response> DeleteDAGroupConfiguration(dynamic _params);
        Task<List<DAGroup>> GetAllDAGroupConfigurations();     
    
    }
}
