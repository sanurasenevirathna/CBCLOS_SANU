using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddDSCRConfiguration(List<DSCRModel> dcsrPercentage);
        Task<Response> UpdateDSCRConfiguration(List<DSCRModel> dcsrPercentage);
        Task<Response> DeleteDSCRConfiguration(List<DSCRModel> dcsrPercentage);
        Task<List<DSCRModel>> GetAllDSCRConfigurations();
    }
}
