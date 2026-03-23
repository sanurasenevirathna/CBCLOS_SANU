namespace Authentication.Models
{
    public class AuthModel
    {
        public string UserAd { get; set; }
        public string Password { get; set; }
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string ValidationMessage { get; set; } = string.Empty;
        public int Code { get; set; }
        public bool IsValid()
        {
            if (string.IsNullOrWhiteSpace(UserAd))
            {
                ValidationMessage = "User AD cannot be empty.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(Password))
            {
                ValidationMessage = "Password cannot be empty.";
                return false;
            }
            return true;
        }
    }
}
