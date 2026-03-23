using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageVehicleTypeConfiguration(ManageVehicleType manageVehicleType );
        Task<Response> UpdateManageVehicleTypeConfiguration(ManageVehicleType manageVehicleType);
        Task<Response> DeleteManageVehicleTypeConfiguration(dynamic _params);
        Task<List<ManageVehicleType>> GetAllManageVehicleTypeConfigurations();
    }
}
