namespace CBCFLOS_Backend.Models.Common
{
    public class Response
    {
        public int Code { get; set; }
        public string CustomerMessage { get; set; }
        public string ActualMessage { get; set; }
        public dynamic Responce { get; set; }
    }
}
