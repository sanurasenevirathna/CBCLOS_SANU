using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageLicenseIssuer
{
    public interface ILicenseIssuerService
    {
        Task<Response> AddLicenseIssuer(List<LicenseIssuerModel> licenseIssuer);
        Task<Response> UpdateLicenseIssuer(List<LicenseIssuerModel> licenseIssuer);
        Task<Response> DeleteLicenseIssuer(List<LicenseIssuerModel> licenseIssuer);
        Task<List<LicenseIssuerModel>> GetAllLicenseIssuer();
    }
}
