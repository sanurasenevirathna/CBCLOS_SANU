using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSecondOpinionAmount
{
    public interface IManageSecondOpinionAmount
    {
        Task<Response> AddSecondOpinionConfiguration(SecondOpinionAmount  secondOpinion);
        Task<Response> UpdateSecondOpinionConfiguration(SecondOpinionAmount secondOpinion);
        Task<Response> DeleteSecondOpinionConfiguration(dynamic _params);
        Task<List<SecondOpinionAmount>> GetAllSecondOpinionConfigurations();
        Task<SecondOpinionAmount> GetSecondOpinionById(int Id);
    }
}
