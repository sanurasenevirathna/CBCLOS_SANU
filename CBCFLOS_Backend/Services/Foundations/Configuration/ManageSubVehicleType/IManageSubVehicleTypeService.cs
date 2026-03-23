using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSubVehicleType
{
    public interface IManageSubVehicleTypeService
    {
        Task<Response> AddManageSubVehicleTypeConfiguration(CBCFLOS_Backend.Models.Configuration.ManageSubVehicleType manageSubVehicleType);
        Task<Response> UpdateManageSubVehicleTypeConfiguration(CBCFLOS_Backend.Models.Configuration.ManageSubVehicleType manageSubVehicleType);
        Task<Response> DeleteManageSubVehicleTypeConfiguration(dynamic _params);
        Task<List<CBCFLOS_Backend.Models.Configuration.ManageSubVehicleType>> GetAllManageSubVehicleTypeConfigurations();
    }
}
