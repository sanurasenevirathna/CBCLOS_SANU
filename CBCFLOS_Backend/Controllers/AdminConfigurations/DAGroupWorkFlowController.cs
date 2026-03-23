using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.DAGroup;
using CBCFLOS_Backend.Services.Foundations.Configuration.DAGroupWorkFlow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Controllers.AdminConfigurations
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class DAGroupWorkFlowController : ControllerBase
    {
        private readonly IDAGroupWorkFlowService _dAGroupWorkFlowService;
        private readonly ILoggingBroker _loggingBroker;
        private readonly IUserContextService _userContextService;

        Response _requestreponce = null;

        public DAGroupWorkFlowController(IDAGroupWorkFlowService dAGroupWorkFlowService, ILoggingBroker loggingBroker, IUserContextService userContextService)
        {
            _dAGroupWorkFlowService = dAGroupWorkFlowService;
            _loggingBroker = loggingBroker;
            _userContextService = userContextService;
        }

        [MapToApiVersion("1.0")]
        [HttpPost("DAGroupConfigurationApprovals")]
        public async Task<Response> DAGroupConfigurationApprovals([FromBody] DAGroupWorkflow.DAGRoupDTO dAGRoupDTO)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            _requestreponce = new Response();
            try
            {
                if (ModelState.IsValid)
                {
                    _requestreponce = await _dAGroupWorkFlowService.DAGroupConfigurationApprovals(dAGRoupDTO);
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
        [HttpGet("GetToBeApprovedDAGroups")]
        public async Task<Response> GetToBeApprovedDAGroups()
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            _requestreponce = new Response();

            try
            {

                _requestreponce.Responce = await _dAGroupWorkFlowService.GetToBeApprovedDAGroups();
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
    }
}
