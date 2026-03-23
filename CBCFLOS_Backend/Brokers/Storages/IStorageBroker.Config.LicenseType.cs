using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial interface IStorageBroker
    {
        Task<Response> AddLicenseTypeConfiguration(LicenseType licenseType);
        Task<Response> UpdateLicenseTypeConfiguration(LicenseType licenseType);
        Task<Response> DeleteLicenseTypeConfiguration(dynamic _params);
        Task<List<LicenseType>> GetAllLicenseTypesConfigurations();
    }
}
