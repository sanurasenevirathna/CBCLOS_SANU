using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageSubSectorsConfiguration(ManageSubSectors manageSectors);
        Task<Response> UpdateManageSubSectorsConfiguration(ManageSubSectors manageSectors);
        Task<Response> DeleteManageSubSectorsConfiguration(dynamic _params);
        Task<List<ManageSubSectors>> GetAllManageSubSectorsConfigurations();
    }
}
