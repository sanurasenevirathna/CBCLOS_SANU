using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddFacPurpose(List<FacilityPurposeModel> facPurpose);
        Task<Response> UpdateFacPurpose(List<FacilityPurposeModel> facPurpose);
        Task<Response> DeleteFacPurpose(List<FacilityPurposeModel> facPurpose);
        Task<List<FacilityPurposeModel>> GetAllFacPurpose();
    }
}
