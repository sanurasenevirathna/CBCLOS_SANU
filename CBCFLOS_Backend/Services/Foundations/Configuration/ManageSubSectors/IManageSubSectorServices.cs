using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSubSectors
{
    public interface IManageSubSectorServices
    {
        Task<Response> AddManageSubSectorsConfiguration(CBCFLOS_Backend.Models.Configuration.ManageSubSectors manageSectors);
        Task<Response> UpdateManageSubSectorsConfiguration(CBCFLOS_Backend.Models.Configuration.ManageSubSectors manageSectors);
        Task<Response> DeleteManageSubSectorsConfiguration(dynamic _params);
        Task<List<CBCFLOS_Backend.Models.Configuration.ManageSubSectors>> GetAllManageSubSectorsConfigurations();
    }
}
