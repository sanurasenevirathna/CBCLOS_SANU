using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.DAGroup
{
    public interface IDAGroupService
    {
        Task<Response> AddDAGroupConfiguration(Models.Configuration.DAGroup dAGroup);
        Task<Response> UpdatDAGroupConfiguration(Models.Configuration.DAGroup dAGroup);
        Task<Response> DeleteDAGroupConfiguration(dynamic _params);
        Task<List<Models.Configuration.DAGroup>> GetAllDAGroupConfigurations();
    }
}
