using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageUploadingDocuments
{
    public class ManageUploadingDocuments:IManageUploadingDocuments
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;
        public ManageUploadingDocuments(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response> AddManageUploadingDocumentsConfiguration(ManageUploadingDocument manageUploadingDocuments)
        {
            try
            {
                response = await _storageBroker.AddManageUploadingDocumentsConfiguration(manageUploadingDocuments);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<List<ManageUploadingDocument>> GetAllManageUploadingDocumentsConfigurations()
        {
            try
            {
                List<ManageUploadingDocument> manageUploadingDocumentsList = await _storageBroker.GetAllManageUploadingDocumentsConfigurations();
                return manageUploadingDocumentsList;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> DeleteManageUploadingDocumentsConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageUploadingDocumentsConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateManageUploadingDocumentsConfiguration(ManageUploadingDocument manageUploadingDocument)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageUploadingDocumentsConfiguration(manageUploadingDocument);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
