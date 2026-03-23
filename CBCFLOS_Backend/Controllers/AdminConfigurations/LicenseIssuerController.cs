using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageCustomerType;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageLicenseIssuer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Controllers.AdminConfigurations
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class LicenseIssuerController : ControllerBase
    {
        private readonly ILicenseIssuerService _licIssuerService;
        private readonly ILoggingBroker _loggingBroker;
        private readonly IUserContextService _userContextService;

        Response _requestreponce = null;
        public LicenseIssuerController(ILicenseIssuerService licIssuerService, ILoggingBroker loggingBroker, IUserContextService userContextService)
        {
            _licIssuerService = licIssuerService;
            _loggingBroker = loggingBroker;
            _userContextService = userContextService;
        }

        [MapToApiVersion("1.0")]
        [HttpPost("AddLicenseIssuer")]
        public async Task<Response> AddLicenseIssuer([FromBody] List<LicenseIssuerModel> licenseIssuer)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _licIssuerService.AddLicenseIssuer(licenseIssuer);

                _loggingBroker.LogTrace("Data saved successfully", actionName, controllerName, _userContextService.CurrentUser.UserName);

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
        [HttpPut("UpdateLicenseIssuer")]
        public async Task<Response> UpdateLicenseIssuer([FromBody] List<LicenseIssuerModel> licenseIssuer)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _licIssuerService.UpdateLicenseIssuer(licenseIssuer);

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

        [MapToApiVersion("1.0")]
        [HttpPut("DeleteLicenseIssuer")]
        public async Task<Response> DeleteLicenseIssuer([FromBody] List<LicenseIssuerModel> licenseIssuer)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _licIssuerService.DeleteLicenseIssuer(licenseIssuer);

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
        [HttpGet("GetAllLicenseIssuer")]
        public async Task<Response> GetAllLicenseIssuer()
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            _requestreponce = new Response();

            try
            {

                _requestreponce.Responce = await _licIssuerService.GetAllLicenseIssuer();
                _requestreponce.CustomerMessage = "Data Retrieving Success";
                _requestreponce.Code = 200;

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
    }
}
