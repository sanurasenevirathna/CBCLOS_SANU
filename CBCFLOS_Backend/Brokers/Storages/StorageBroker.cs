using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker : IStorageBroker
    {
        private readonly IConfiguration _configuration;

        private readonly string strHRLib;


        private readonly IUserContextService _userContextService;

        public StorageBroker(IConfiguration configuration, IUserContextService userContextService)
        {
            _configuration = configuration;
            strHRLib = _configuration["HRDB"];

            _userContextService = userContextService;

        }
              

        private string GetAS400ConnectionString()
        {
            return this._configuration.GetConnectionString("AS400Connection");
        }

        private string GetConnectionString()
        {
            return this._configuration.GetConnectionString("SQLConnect");
        }
        private string GetLOSConnectionString()
        {
            return this._configuration.GetConnectionString("LOSSQLConnect");
        }
    }
}

