using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSectors
{
    public interface IManageSectorsService
    {
        Task<Response> AddManageSectorsConfiguration(Models.Configuration.ManageSectors manageSectors);
        Task<Response> UpdateManageSectorsConfiguration(Models.Configuration.ManageSectors manageSectors);
        Task<Response> DeleteManageSectorsConfiguration(dynamic _params);
        Task<List<Models.Configuration.ManageSectors>> GetAllManageSectorsConfigurations();
    }
}
