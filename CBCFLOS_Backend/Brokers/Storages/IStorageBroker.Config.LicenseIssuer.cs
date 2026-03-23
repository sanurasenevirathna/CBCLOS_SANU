using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddLicenseIssuer(List<LicenseIssuerModel> licenseIssuer);
        Task<Response> UpdateLicenseIssuer(List<LicenseIssuerModel> licenseIssuer);
        Task<Response> DeleteLicenseIssuer(List<LicenseIssuerModel> licenseIssuer);
        Task<List<LicenseIssuerModel>> GetAllLicenseIssuer();
    }
}
