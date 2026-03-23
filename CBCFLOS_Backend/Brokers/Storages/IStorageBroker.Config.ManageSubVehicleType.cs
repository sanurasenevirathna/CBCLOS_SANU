using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageSubVehicleTypeConfiguration(ManageSubVehicleType manageSubVehicleType);
        Task<Response> UpdateManageSubVehicleTypeConfiguration(ManageSubVehicleType manageSubVehicleType);
        Task<Response> DeleteManageSubVehicleTypeConfiguration(dynamic _params);
        Task<List<ManageSubVehicleType>> GetAllManageSubVehicleTypeConfigurations();
    }
}
