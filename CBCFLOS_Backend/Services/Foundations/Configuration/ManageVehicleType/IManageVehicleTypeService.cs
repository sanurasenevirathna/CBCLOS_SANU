using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using System.Threading.Tasks;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageVehicleType
{
    public interface IManageVehicleTypeService
    {
        Task<Response> AddManageVehicleTypeConfiguration(CBCFLOS_Backend.Models.Configuration.ManageVehicleType manageVehicleType);
        Task<Response> UpdateManageVehicleTypeConfiguration(CBCFLOS_Backend.Models.Configuration.ManageVehicleType manageVehicleType);
        Task<Response> DeleteManageVehicleTypeConfiguration(dynamic _params);
        Task<List<CBCFLOS_Backend.Models.Configuration.ManageVehicleType>> GetAllManageVehicleTypeConfigurations();
    }
}
