using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.BankAndFinancialInstitute
{
    public interface IBankAndFinancialInstituteService
    {
        Task<Response> AddManageBankAndFinancialInstituteConfiguration(ManageBankAndFinancialInstitute manageBankAndFinancialInstitute);
        Task<Response> UpdateManageBankAndFinancialInstituteConfiguration(ManageBankAndFinancialInstitute manageBankAndFinancialInstitute);
        Task<Response> DeleteManageBankAndFinancialInstituteConfiguration(dynamic _params);
        Task<List<ManageBankAndFinancialInstitute>> GetAllManageBankAndFinancialInstituteConfigurations();
    }
}
