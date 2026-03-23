using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddDeviation(List<DeviationConfigModel> deviationConfig);
        Task<Response> UpdateDeviation(List<DeviationConfigModel> deviationConfig);
        Task<Response> DeleteDeviation(List<DeviationConfigModel> deviationConfig);
        Task<List<DeviationConfigModel>> GetAllDeviation();
        Task<List<DeviationTypeModel>> GetAllDeviationTypes();
    }
}
