using CBCFLOS_Backend.Models.Common;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.LicenseType
{
    public interface ILicenseTypeService
    {
        Task<Response> AddLicenseTypeConfiguration(Models.Configuration.LicenseType licenseType);
        Task<Response> UpdateLicenseTypeConfiguration(Models.Configuration.LicenseType licenseType);
        Task<Response> DeleteLicenseTypeConfiguration(dynamic _params);
        Task<List<Models.Configuration.LicenseType>> GetAllLicenseTypesConfigurations();
    }
}
