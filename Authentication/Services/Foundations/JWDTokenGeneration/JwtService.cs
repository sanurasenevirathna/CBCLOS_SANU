using Authentication.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Services.Foundations.JWDTokenGeneration
{
    public class JwtService
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthTokenRepository _authTokenRepository; // Stores active tokens

        public JwtService(IConfiguration configuration, IAuthTokenRepository authTokenRepository)
        {
            _configuration = configuration;
            _authTokenRepository = authTokenRepository;
        }

        public string GenerateJWTTokenForUser(UserDetailsModal user)
        {
            //  Generate Unique Token ID (Jti) for preventing concurrent logins
            string tokenId = Guid.NewGuid().ToString();

            //  Define JWT claims (secure and meaningful)
            var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Jti, tokenId), // Unique Token ID
            new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new Claim("UserName",user.UserName),
                  new Claim("BranchCode",user.BranchCode),
                  new Claim("Branch",user.Branch),
                  new Claim("SalaryGrade",user.SalaryGrade),
                  new Claim("DesigCode",user.DesigCode),
                  new Claim("ShortName",user.ShortName),
                  new Claim("UserCode",user.UserCode),
        };

            //  Generate JWT Security Key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            //  Create JWT Token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60), // Token valid for 60 minutes
                signingCredentials: credentials
            );

            string jwt = new JwtSecurityTokenHandler().WriteToken(token);

            //  Store Token ID to prevent multiple logins
            _authTokenRepository.StoreAuthToken(user.UserId, tokenId);

            return jwt;
        }
    }
}
