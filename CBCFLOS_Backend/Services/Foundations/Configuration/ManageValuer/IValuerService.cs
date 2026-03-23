using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageValuer
{
    public interface IValuerService
    {
        Task<Response> AddValuers(List<ValuerModel> valuers);
        Task<Response> UpdateValuers(List<ValuerModel> valuers);
        Task<Response> DeleteValuer(List<ValuerModel> valuers);
        Task<List<ValuerModel>> GetAllValuers();
        Task<List<ValuerContact>> GetValuersContacts(dynamic _params);
    }
}
