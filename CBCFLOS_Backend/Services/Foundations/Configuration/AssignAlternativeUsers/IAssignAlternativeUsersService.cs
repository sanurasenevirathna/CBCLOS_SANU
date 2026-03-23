using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.AssignAlternativeUsers
{
    public interface IAssignAlternativeUsersService
    {
        Task<Response> AddAlternativeUsersConfiguration(AlternativeUsers alternativeUsers);
        Task<Response> UpdatAlternativeUsersConfiguration(AlternativeUsers alternativeUsers);
        Task<Response> DeleteAlternativeUsersConfiguration(dynamic _params);
        Task<List<AlternativeUsers>> GetAllAlternativeUsersConfigurations();
    }
}
