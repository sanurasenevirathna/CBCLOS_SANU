using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.LicenseType
{
    public class LicenseTypeService:ILicenseTypeService
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public LicenseTypeService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response> AddLicenseTypeConfiguration(Models.Configuration.LicenseType licenseType)
        {
            try
            {
                response = await _storageBroker.AddLicenseTypeConfiguration(licenseType);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Response> DeleteLicenseTypeConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteLicenseTypeConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Models.Configuration.LicenseType>> GetAllLicenseTypesConfigurations()
        {
            try
            {
                List<Models.Configuration.LicenseType> licenseTypeList = await _storageBroker.GetAllLicenseTypesConfigurations();
                return licenseTypeList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> UpdateLicenseTypeConfiguration(Models.Configuration.LicenseType licenseType)
        {
            try
            {
                Response response = await _storageBroker.UpdateLicenseTypeConfiguration(licenseType);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
