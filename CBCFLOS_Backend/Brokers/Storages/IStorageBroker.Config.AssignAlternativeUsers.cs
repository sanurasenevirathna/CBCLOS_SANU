using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddAlternativeUsersConfiguration(AlternativeUsers alternativeUsers);
        Task<Response> UpdatAlternativeUsersConfiguration(AlternativeUsers alternativeUsers);
        Task<Response> DeleteAlternativeUsersConfiguration(dynamic _params);
        Task<List<AlternativeUsers>> GetAllAlternativeUsersConfigurations();
       
    }
}
