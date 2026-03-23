using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Authentication.Services.Foundations.JWDTokenGeneration
{
    public class AuthTokenRepository : IAuthTokenRepository
    {
        private static Dictionary<int, string> _activeTokens = new Dictionary<int, string>();

        public void StoreAuthToken(int userId, string tokenId)
        {
            _activeTokens[userId] = tokenId; // Replace old token with new one
        }

        public bool IsTokenValid(int userId, string tokenId)
        {
            return _activeTokens.ContainsKey(userId) && _activeTokens[userId] == tokenId;
        }

        public void RevokeOldTokens(int userId)
        {
            _activeTokens.Remove(userId);
        }
    }
}
