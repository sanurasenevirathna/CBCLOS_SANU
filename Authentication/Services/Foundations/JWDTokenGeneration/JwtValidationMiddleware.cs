using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Services.Foundations.JWDTokenGeneration
{
    public class JwtValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IAuthTokenRepository _authTokenRepository;

        public JwtValidationMiddleware(RequestDelegate next, IAuthTokenRepository authTokenRepository)
        {
            _next = next;
            _authTokenRepository = authTokenRepository;
        }

        public async Task Invoke(HttpContext context)
        {

            var path = context.Request.Path.Value.ToLower();

            //  Skip JWT validation for login endpoint
            if (path.StartsWith("/api/v1/auth/validateuser"))
            {
                
                await _next(context);
                return;
            }

            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                context.Response.StatusCode = 401; // Unauthorized
                return;
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var userId = int.Parse(jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value ?? "0");
            var tokenId = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

            //  Check if Token ID is Valid
            //if (!_authTokenRepository.IsTokenValid(userId, tokenId))
            //{
            //    context.Response.StatusCode = 401; // Unauthorized
            //    return;
            //}

            await _next(context);
        }
    }
}
