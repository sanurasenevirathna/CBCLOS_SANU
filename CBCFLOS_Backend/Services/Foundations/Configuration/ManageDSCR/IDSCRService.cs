using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageDSCR
{
    public interface IDSCRService
    {
        Task<Response> AddDSCR(List<DSCRModel> dcsrPercentage);
        Task<Response> UpdateDSCR(List<DSCRModel> dcsrPercentage);
        Task<Response> DeleteDSCR(List<DSCRModel> dcsrPercentage);
        Task<List<DSCRModel>> GetAllDSCR();
    }
}
