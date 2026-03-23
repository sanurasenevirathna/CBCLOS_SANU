using Authentication.Models;


namespace CBCFLOS_Backend.Services.Foundations.Login
{
    public interface ILoginValidationService
    {
        Task<bool> AuthenticateUserAD(string username, string password);
        Task<UserDetailsModal> GetUserDetails(string username);
    }
}
