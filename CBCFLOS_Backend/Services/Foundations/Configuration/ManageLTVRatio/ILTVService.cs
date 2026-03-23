using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageLTVRatio
{
    public interface ILTVService
    {
        Task<Response> AddLTV(List<LTVConfigModel> ltvConfig);
        Task<Response> UpdateLTV(List<LTVConfigModel> ltvConfig);
        Task<Response> DeleteLTV(List<LTVConfigModel> ltvConfig);
        Task<List<LTVConfigModel>> GetAllLTV();
    }
}
