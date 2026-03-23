using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.ManageSubSectors
{
    public class ManageSubSectorServices:IManageSubSectorServices
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;

        public ManageSubSectorServices(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }

        public async Task<Response> AddManageSubSectorsConfiguration(Models.Configuration.ManageSubSectors manageSubSectors)
        {
            try
            {
                response = await _storageBroker.AddManageSubSectorsConfiguration(manageSubSectors);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<Response> DeleteManageSubSectorsConfiguration(dynamic _params)
        {
            try
            {
                Response response = await _storageBroker.DeleteManageSubSectorsConfiguration(_params);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Models.Configuration.ManageSubSectors>> GetAllManageSubSectorsConfigurations()
        {
            try
            {
                List<Models.Configuration.ManageSubSectors> manageSubSectorsList = await _storageBroker.GetAllManageSubSectorsConfigurations();
                return manageSubSectorsList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Response> UpdateManageSubSectorsConfiguration(Models.Configuration.ManageSubSectors manageSubSectors)
        {
            try
            {
                Response response = await _storageBroker.UpdateManageSubSectorsConfiguration(manageSubSectors);
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
