using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<List<ProductReferenceModel>> GetProductReference();
        Task<Response> AddProductConfiguration(List<ProductTypeModel> proType);
        Task<Response> UpdateProductConfiguration(List<ProductTypeModel> proType);
        Task<Response> DeleteProductConfiguration(List<ProductTypeModel> proType);
        Task<List<ProductTypeModel>> GetAllProductConfigurations();
        Task<List<ProductTypeModel>> GetProductConfigById(int Id);
    }
}
