namespace KYC_BackEnd.Web.API.Models.Common.Exceptions
{
    public class UnhandledException : Exception
    {
        public UnhandledException() : base(message: "An unexpected error occurred. Please try again later or contact support.") { }
    }
}
