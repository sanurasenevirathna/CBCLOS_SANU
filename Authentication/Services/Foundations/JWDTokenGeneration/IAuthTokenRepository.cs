using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Services.Foundations.JWDTokenGeneration
{
    public interface IAuthTokenRepository
    {
        void StoreAuthToken(int userId, string tokenId);
        bool IsTokenValid(int userId, string tokenId);
        void RevokeOldTokens(int userId);
    }
}
