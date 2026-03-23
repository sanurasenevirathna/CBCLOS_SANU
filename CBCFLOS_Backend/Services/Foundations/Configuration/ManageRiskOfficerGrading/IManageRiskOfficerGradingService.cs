using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageRiskOfficerGrading
{
    public interface IManageRiskOfficerGradingService
    {
        Task<Response> AddManageRiskOfficerGradingConfiguration(Models.Configuration.ManageRiskOfficerGrading manageRiskOfficerGrading);
        Task<Response> UpdateManageRiskOfficerGradingConfiguration(Models.Configuration.ManageRiskOfficerGrading manageRiskOfficerGrading);
        Task<Response> DeleteManageRiskOfficerGradingConfiguration(dynamic _params);
        Task<List<Models.Configuration.ManageRiskOfficerGrading>> GetAllManageRiskOfficerGradingConfigurations();
    }
}
