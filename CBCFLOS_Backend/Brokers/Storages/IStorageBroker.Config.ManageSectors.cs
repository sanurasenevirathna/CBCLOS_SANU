using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageSectorsConfiguration(ManageSectors manageSectors);
        Task<Response> UpdateManageSectorsConfiguration(ManageSectors manageSectors);
        Task<Response> DeleteManageSectorsConfiguration(dynamic _params);
        Task<List<ManageSectors>> GetAllManageSectorsConfigurations();
    }
}
