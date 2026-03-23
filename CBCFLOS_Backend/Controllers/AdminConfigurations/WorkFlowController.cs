using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageValuer;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageWorkFlow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Controllers.AdminConfigurations
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class WorkFlowController : ControllerBase
    {
        private readonly IWorkFlowService _workFlowService;
        private readonly ILoggingBroker _loggingBroker;
        private readonly IUserContextService _userContextService;

        Response _requestreponce = null;

        public WorkFlowController(IWorkFlowService workFlowService, ILoggingBroker loggingBroker, IUserContextService userContextService)
        {
            _workFlowService = workFlowService;
            _loggingBroker = loggingBroker;
            _userContextService = userContextService;
        }

        [MapToApiVersion("1.0")]
        [HttpPost("AddWorkFlow")]
        public async Task<Response> AddWorkFlow(List<WorkFlowConfigModel> workflow)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _workFlowService.AddWorkFlow(workflow);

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
		[HttpPost("UpdateWorkFlow")]
		public async Task<Response> UpdateWorkFlow(List<WorkFlowConfigModel> workflow)
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;
			Response response;

			_requestreponce = new Response();
			try
			{
				_requestreponce = await _workFlowService.UpdateWorkFlow(workflow);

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
		[HttpGet("GetAllWorkFlow")]
		public async Task<Response> GetAllValuers()
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;

			_requestreponce = new Response();

			try
			{

				_requestreponce.Responce = await _workFlowService.GetAllWorkFlow();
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

		[MapToApiVersion("1.0")]
		[HttpPost("GetWorkFlowSequence")]
		public async Task<Response> GetWorkFlowSequence([FromBody] dynamic WorkFlowId)
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;

			_requestreponce = new Response();

			try
			{

				_requestreponce.Responce = await _workFlowService.GetWorkFlowSequence(WorkFlowId);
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

        [MapToApiVersion("1.0")]
        [HttpPost("WorkFlowConfigurationApprovals")]
        public async Task<Response> WorkFlowConfigurationApprovals([FromBody] WorkFlowApproval workflowapproval)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;
            Response response;

            _requestreponce = new Response();
            try
            {
                _requestreponce = await _workFlowService.WorkFlowConfigurationApprovals(workflowapproval);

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
    }
}
