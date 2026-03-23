using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageUploadingDocuments
{
    public interface IManageUploadingDocuments
    {
        Task<Response> AddManageUploadingDocumentsConfiguration(ManageUploadingDocument manageUploadingDocuments);
        Task<Response> UpdateManageUploadingDocumentsConfiguration(ManageUploadingDocument manageUploadingDocuments);
        Task<Response> DeleteManageUploadingDocumentsConfiguration(dynamic _params);
        Task<List<ManageUploadingDocument>> GetAllManageUploadingDocumentsConfigurations();
    }
}
