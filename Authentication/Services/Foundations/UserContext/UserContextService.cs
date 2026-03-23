using Authentication.Models;
using Jil;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Services.Foundations.UserContext
{
    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            InitializeUserDetails();
        }

        public UserDetailsModal CurrentUser { get; private set; }

        private void InitializeUserDetails()
        {
            if (CurrentUser == null)
            {
                ExtractUserDetailsFromToken();
            }
        }


        private void ExtractUserDetailsFromToken()
        {
            const string HeaderKeyName = "Authorization";
            var context = _httpContextAccessor.HttpContext;

            if (context != null && context.Request.Headers.TryGetValue(HeaderKeyName, out var headerValue))
            {
                string token = headerValue.ToString();
                if (!string.IsNullOrEmpty(token) && token.StartsWith("Bearer "))
                {
                    token = token.Substring(7); // Remove "Bearer "
                    var decodedParts = token.Split('.');
                    if (decodedParts.Length > 1)
                    {
                        string payload = decodedParts[1].Replace('-', '+').Replace('_', '/');
                        switch (payload.Length % 4)
                        {
                            case 2: payload += "=="; break;
                            case 3: payload += "="; break;
                        }

                        try
                        {
                            var partAsBytes = Convert.FromBase64String(payload);
                            var partAsUTF8String = Encoding.UTF8.GetString(partAsBytes);

                            dynamic jwtDecoded = JSON.DeserializeDynamic(partAsUTF8String);

                            CurrentUser = new UserDetailsModal
                            {
                                UserName = jwtDecoded.UserName,
                                BranchCode = jwtDecoded.BranchCode,
                                Branch = jwtDecoded.Branch,
                                SalaryGrade = jwtDecoded.SalaryGrade,
                                DesigCode = jwtDecoded.DesigCode,                               
                                ShortName = jwtDecoded.ShortName,                               
                                UserCode = jwtDecoded.UserCode,
                               
                            };
                        }
                        catch (Exception)
                        {
                            CurrentUser = null;
                        }
                    }
                }
            }
        }
    }
}
