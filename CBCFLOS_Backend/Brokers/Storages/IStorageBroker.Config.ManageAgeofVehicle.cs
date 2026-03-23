using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddManageAgeofVehicleConfiguration(ManageAgeofVehicle manageUploadingDocuments);
        Task<Response> UpdateManageAgeofVehicleConfiguration(ManageAgeofVehicle manageUploadingDocuments);
        Task<Response> DeleteManageAgeofVehicleConfiguration(dynamic _params);
        Task<List<ManageAgeofVehicle>> GetAllManageAgeofVehicleConfigurations();
    }
}
