using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageAgeofVehicle
{
    public interface IManageAgeofVehicles
    {
        Task<Response> AddManageAgeofVehicleConfiguration(CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle manageUploadingDocuments);
        Task<Response> UpdateManageAgeofVehicleConfiguration(CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle manageUploadingDocuments);
        Task<Response> DeleteManageAgeofVehicleConfiguration(dynamic _params);
        Task<List<CBCFLOS_Backend.Models.Configuration.ManageAgeofVehicle>> GetAllManageAgeofVehicleConfigurations();
    }
}
