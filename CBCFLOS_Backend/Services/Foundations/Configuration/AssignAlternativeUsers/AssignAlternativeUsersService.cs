using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.AssignAlternativeUsers
{
    public class AssignAlternativeUsersService : IAssignAlternativeUsersService
    {

        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public AssignAlternativeUsersService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response> AddAlternativeUsersConfiguration(AlternativeUsers alternativeUsers)
        {
            try
            {
                response = await _storageBroker.AddAlternativeUsersConfiguration(alternativeUsers);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

       public async Task<Response> DeleteAlternativeUsersConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteAlternativeUsersConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async  Task<List<AlternativeUsers>> GetAllAlternativeUsersConfigurations()
        {
            try
            {
                List<AlternativeUsers> manageRiskOfficerGradingList = await _storageBroker.GetAllAlternativeUsersConfigurations();
                return manageRiskOfficerGradingList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> UpdatAlternativeUsersConfiguration(AlternativeUsers alternativeUsers)
        {
            try
            {
                Response response = await _storageBroker.UpdatAlternativeUsersConfiguration(alternativeUsers);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
