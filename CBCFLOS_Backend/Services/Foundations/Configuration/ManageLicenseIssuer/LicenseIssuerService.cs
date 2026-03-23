using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageLicenseIssuer
{
    public class LicenseIssuerService : ILicenseIssuerService
    {
        private readonly IStorageBroker _storageBroker;

        public LicenseIssuerService(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<Response> AddLicenseIssuer(List<LicenseIssuerModel> licenseIssuer)
        {
            try
            {
                Response response = await _storageBroker.AddLicenseIssuer(licenseIssuer);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateLicenseIssuer(List<LicenseIssuerModel> licenseIssuer)
        {
            try
            {
                Response response = await _storageBroker.UpdateLicenseIssuer(licenseIssuer);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteLicenseIssuer(List<LicenseIssuerModel> licenseIssuer)
        {
            try
            {
                Response response = await _storageBroker.DeleteLicenseIssuer(licenseIssuer);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<LicenseIssuerModel>> GetAllLicenseIssuer()
        {
            try
            {
                List<LicenseIssuerModel> lstLicIssuer = await _storageBroker.GetAllLicenseIssuer();
                return lstLicIssuer;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
