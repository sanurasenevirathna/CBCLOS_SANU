using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Brokers.Loggings;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManageCustomerType;
using CBCFLOS_Backend.Services.Foundations.Configuration.ManagePurpose;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBCFLOS_Backend.Controllers.AdminConfigurations
{
	[ApiVersion("1.0")]
	[Route("api/v{version:apiVersion}/[controller]")]
	[ApiController]
	[Authorize]
	public class CustomerTypeController : ControllerBase
	{
		private readonly ICustomerTypeService _cusTypService;
		private readonly ILoggingBroker _loggingBroker;
		private readonly IUserContextService _userContextService;

		Response _requestreponce = null;
		public CustomerTypeController(ICustomerTypeService cusTypService, ILoggingBroker loggingBroker, IUserContextService userContextService)
		{
			_cusTypService = cusTypService;
			_loggingBroker = loggingBroker;
			_userContextService = userContextService;
		}

		[MapToApiVersion("1.0")]
		[HttpPost("AddCusType")]
		public async Task<Response> AddCusType([FromBody] List<CustomerTypeModel> cusType)
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;
			Response response;

			_requestreponce = new Response();
			try
			{
				_requestreponce = await _cusTypService.AddCustomerType(cusType);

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
		[HttpPut("UpdateCusType")]
		public async Task<Response> UpdateCusType([FromBody] List<CustomerTypeModel> cusType)
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;
			Response response;

			_requestreponce = new Response();
			try
			{
				_requestreponce = await _cusTypService.UpdateCustomerType(cusType);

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
		[HttpPut("DeleteCusType")]
		public async Task<Response> DeleteCusType([FromBody] List<CustomerTypeModel> cusType)
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;
			Response response;

			_requestreponce = new Response();
			try
			{
				_requestreponce = await _cusTypService.DeleteCustomerType(cusType);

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
		[HttpGet("GetAllCustomerType")]
		public async Task<Response> GetAllCustomerType()
		{
			string actionName = ControllerContext.ActionDescriptor.ActionName;
			string controllerName = ControllerContext.ActionDescriptor.ControllerName;

			_requestreponce = new Response();

			try
			{

				_requestreponce.Responce = await _cusTypService.GetAllCustomerType();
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
