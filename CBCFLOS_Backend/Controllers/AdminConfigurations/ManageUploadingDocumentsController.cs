using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageSecondOpinionAmount;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageUploadingDocuments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Controllers.AdminConfigurations
{

    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class ManageUploadingDocumentsController : ControllerBase
    {

        private readonly IManageUploadingDocuments _manageUploadingDocuments;
        private readonly ILoggingBroker _loggingBroker;
        private readonly IUserContextService _userContextService;

        Response _requestreponce = null;

        public ManageUploadingDocumentsController(IManageUploadingDocuments manageUploadingDocuments, ILoggingBroker loggingBroker, IUserContextService userContextService)
        {
            _manageUploadingDocuments = manageUploadingDocuments;
            _loggingBroker = loggingBroker;
            _userContextService = userContextService;
        }

               
        [MapToApiVersion("1.0")]
        [HttpPost("AddManageUploadingDocumentsConfiguration")]
        public async Task<Response> AddManageUploadingDocumentsConfiguration([FromBody] ManageUploadingDocument manageUploadingDocuments)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            _requestreponce = new Response();
            try
            {
                if (ModelState.IsValid)
                {

                    _requestreponce = await _manageUploadingDocuments.AddManageUploadingDocumentsConfiguration(manageUploadingDocuments);
                    _loggingBroker.LogTrace("Data saved successfully", actionName, controllerName, _userContextService.CurrentUser.UserName);
                }
                else
                {
                    _requestreponce.Code = 400;
                    _requestreponce.CustomerMessage = "Validation failed.";
                    _requestreponce.Responce = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                        );
                }


            }
            catch (Exception ex)
            {
                _loggingBroker.LogError(ex, actionName, controllerName, _userContextService.CurrentUser.UserName);

                _requestreponce.CustomerMessage = "An unexpected error occurred. Please try again later or contact support.";
                _requestreponce.Code = 500;
            }

            return _requestreponce;
        }

        [MapToApiVersion("1.0")]
        [HttpGet("GetAllManageUploadingDocumentsConfigurations")]
        public async Task<Response> GetAllManageUploadingDocumentsConfigurations()
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            _requestreponce = new Response();

            try
            {

                _requestreponce.Responce = await _manageUploadingDocuments.GetAllManageUploadingDocumentsConfigurations();
                if (_requestreponce.Responce != null)
                {
                    _requestreponce.CustomerMessage = "Data Retrieving Success";
                    _requestreponce.Code = 200;
                }
                else
                {
                    _requestreponce.CustomerMessage = "No Record Found";
                    _requestreponce.Code = 200;
                }
                _loggingBroker.LogTrace("Data Retrieving Success", actionName, controllerName, _userContextService.CurrentUser.UserName);

            }
            catch (Exception ex)
            {
                _loggingBroker.LogError(ex, actionName, controllerName, _userContextService.CurrentUser.UserName);

                _requestreponce.CustomerMessage = "An unexpected error occurred. Please try again later or contact support.";
                _requestreponce.Code = 500;

            }

            return _requestreponce;
        }

        [MapToApiVersion("1.0")]
        [HttpDelete("DeleteManageUploadingDocumentsConfiguration")]
        public async Task<Response> DeleteManageUploadingDocumentsConfiguration([FromBody] dynamic _params)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _manageUploadingDocuments.DeleteManageUploadingDocumentsConfiguration(_params);

                _loggingBroker.LogTrace("Data deleted successfully", actionName, controllerName, _userContextService.CurrentUser.UserName);

            }
            catch (Exception ex)
            {
                _loggingBroker.LogError(ex, actionName, controllerName, _userContextService.CurrentUser.UserName);

                _requestreponce.CustomerMessage = "An unexpected error occurred. Please try again later or contact support.";
                _requestreponce.Code = 500;
            }

            return _requestreponce;
        }

        [MapToApiVersion("1.0")]
        [HttpPatch("UpdateManageUploadingDocumentsConfiguration")]
        public async Task<Response> UpdateManageUploadingDocumentsConfiguration([FromBody] ManageUploadingDocument manageUploadingDocuments)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _manageUploadingDocuments.UpdateManageUploadingDocumentsConfiguration(manageUploadingDocuments);
 
                _loggingBroker.LogTrace("Data updated successfully", actionName, controllerName, _userContextService.CurrentUser.UserName);

            }
            catch (Exception ex)
            {
                _loggingBroker.LogError(ex, actionName, controllerName, _userContextService.CurrentUser.UserName);

                _requestreponce.CustomerMessage = "An unexpected error occurred. Please try again later or contact support.";
                _requestreponce.Code = 500;
            }

            return _requestreponce;
        }

    }
}
