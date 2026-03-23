using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageAgeofVehicle;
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
    public class ManageAgeofVehiclesController : ControllerBase
    {
        private readonly IManageAgeofVehicles _manageAgeofVehicles;
        private readonly ILoggingBroker _loggingBroker;
        private readonly IUserContextService _userContextService;

        Response _requestreponce = null;

        public ManageAgeofVehiclesController(IManageAgeofVehicles manageAgeofVehicles, ILoggingBroker loggingBroker, IUserContextService userContextService)
        {
            _manageAgeofVehicles = manageAgeofVehicles;
            _loggingBroker = loggingBroker;
            _userContextService = userContextService;
        }


        [MapToApiVersion("1.0")]
        [HttpPost("AddManageAgeofVehicleConfiguration")]
        public async Task<Response> AddManageUploadingDocumentsConfiguration([FromBody] ManageAgeofVehicle manageAgeofVehicle)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            _requestreponce = new Response();
            try
            {
                if (ModelState.IsValid)
                {

                    _requestreponce = await _manageAgeofVehicles.AddManageAgeofVehicleConfiguration(manageAgeofVehicle);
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
        [HttpGet("GetAllManageAgeofVehicleConfigurations")]
        public async Task<Response> GetAllManageAgeofVehicleConfigurations()
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            _requestreponce = new Response();

            try
            {

                _requestreponce.Responce = await _manageAgeofVehicles.GetAllManageAgeofVehicleConfigurations();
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
        [HttpDelete("DeleteManageAgeofVehicleConfiguration")]
        public async Task<Response> DeleteManageAgeofVehicleConfiguration([FromBody] dynamic _params)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _manageAgeofVehicles.DeleteManageAgeofVehicleConfiguration(_params);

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
        [HttpPatch("UpdateManageAgeofVehicleConfiguration")]
        public async Task<Response> UpdateManageAgeofVehicleConfiguration([FromBody] ManageAgeofVehicle manageAgeofVehicle)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _manageAgeofVehicles.UpdateManageAgeofVehicleConfiguration(manageAgeofVehicle);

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
