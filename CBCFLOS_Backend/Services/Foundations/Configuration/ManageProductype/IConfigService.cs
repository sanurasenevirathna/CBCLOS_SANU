
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Services.Foundations.Configuration
{
    public interface IConfigService
    {
        Task<List<ProductReferenceModel>> GetProductReference();
        Task<Response> AddProductConfiguration(List<ProductTypeModel> proType);
        Task<Response> UpdateProductConfiguration(List<ProductTypeModel> proType);
        Task<Response> DeleteProductConfiguration(List<ProductTypeModel> proType);
        Task<List<ProductTypeModel>> GetAllProductConfigurations();
        Task<List<ProductTypeModel>> GetProductConfigById(int Id);
    }
}
