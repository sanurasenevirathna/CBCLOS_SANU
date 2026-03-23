using CBCFLOS_Backend.Brokers.Loggings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Runtime.CompilerServices;
using CBCFLOS_Backend.Services.Foundations.Login;
using Authentication.Services.Foundations.UserContext;
using Authentication.Services.Foundations.JWDTokenGeneration;
using Authentication.Models;

namespace CBCFLOS_Backend.Controllers.Auth
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    
    public class AuthController : ControllerBase
    {

        private readonly ILoginValidationService _loginValidationService;
        private readonly ILoggingBroker _loggingBroker;
        private readonly JwtService _jwtService;
        public AuthController(ILoginValidationService loginValidationService, ILoggingBroker loggingBroker, JwtService jwtService)
        {
            _loginValidationService = loginValidationService;
            _loggingBroker = loggingBroker;
            _jwtService = jwtService;
        }


        [MapToApiVersion("1.0")]
        [HttpPost("ValidateUser")]
        public async Task<IActionResult> ValidateUser([FromBody] AuthModel user)
        {
            string actionName = ControllerContext.ActionDescriptor.ActionName;
            string controllerName = ControllerContext.ActionDescriptor.ControllerName;

            try
            {
                UserDetailsModal _userDetails = new UserDetailsModal();
                UserDetailsModal _userHierarchi = new UserDetailsModal();
                bool auth = true;

                //auth = await _loginValidationService.AuthenticateUserAD(user.UserAd, user.Password);

                if (auth)
                {
                    _loggingBroker.LogInformation("Authenticate UserAD Success", actionName, controllerName, user.UserAd);

                    _userDetails = await _loginValidationService.GetUserDetails(user.UserAd);

                    if (_userDetails.UserCode != null)
                    {
                        _loggingBroker.LogInformation("UserDetails Fetch Success", actionName, controllerName, user.UserAd);

                        AuthModel authModel = new AuthModel();

                        authModel.Token =  _jwtService.GenerateJWTTokenForUser(_userDetails);

                        user.Token = authModel.Token;

                        user.Message = "Login Success";
                        user.Code = 1;
                    }
                    else
                    {
                        user.Message = "Invalid User";
                        user.Code = 0;
                    }
                }
                else
                {
                    user.Message = "Invalid Credentials Or User";
                    user.Code = 0;
                }

            }
            catch (Exception ex)
            {
                user.Code = 0;
                user.Message = "An unexpected error occurred. Please try again later or contact support.";

                _loggingBroker.LogError(ex, actionName, controllerName, user.UserAd);
            }

            return Ok(user);

        }
    }
}
