using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration
{
    public class ConfigService : IConfigService
    {
        private readonly IStorageBroker _storageBroker;

        public ConfigService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<List<ProductReferenceModel>> GetProductReference()
        {
            try
            {
                List<ProductReferenceModel> ProductReferences = await _storageBroker.GetProductReference();
                return ProductReferences;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> AddProductConfiguration(List<ProductTypeModel> proType)
        {
            try
            {
                Response response = await _storageBroker.AddProductConfiguration(proType);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateProductConfiguration(List<ProductTypeModel> proType)
        {
            try
            {
                Response response = await _storageBroker.UpdateProductConfiguration(proType);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteProductConfiguration(List<ProductTypeModel> proType)
        {
            try
            {
                Response response = await _storageBroker.DeleteProductConfiguration(proType);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ProductTypeModel>> GetAllProductConfigurations()
        {
            try
            {
                List<ProductTypeModel> ProductConfig = await _storageBroker.GetAllProductConfigurations();
                return ProductConfig;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ProductTypeModel>> GetProductConfigById(int Id)
        {
            try
            {
                List<ProductTypeModel> ProductConfig = await _storageBroker.GetProductConfigById(Id);
                return ProductConfig;
            }
            catch (Exception)
            {
                throw;
            }
        }
       
    }
}
