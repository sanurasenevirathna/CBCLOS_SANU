
using CBCFLOS_Backend.Brokers.Storages;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Microsoft.Extensions.Configuration;
using System.Data.Odbc;
using static CBCFLOS_Backend.Models.Common.Referances;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.Referances
{
    public class Referances : IReferances
    {
        private readonly IStorageBroker _storageBroker;
        Response? response = null;
        public Referances(IStorageBroker storageBroker)
        {
            _storageBroker = storageBroker;
        }
        public async Task<List<RequestType>> GetAllRequestTypes()
        {
            try
            {
                List<RequestType> RequestTypeList = await _storageBroker.GetAllRequestTypes();
                return RequestTypeList;
            }
            catch (Exception)
            {
                throw;
            }
        }        

        public async Task<List<VehicleTypes>> GetAllVehicleTypes()
        {
            List<VehicleTypes> VehicleTypesList = await _storageBroker.GetAllVehicleTypes();
            return VehicleTypesList;
        }

        public async Task<List<MainSectors>> GetAllMainSectors()
        {
            try
            {
                List<MainSectors> MainSectorsList = await _storageBroker.GetAllMainSectors();
                return MainSectorsList;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ADUserDetails> GetUserDetailsFromAD(dynamic _params)
        {
            try
            {
                ADUserDetails adUserDetails = await _storageBroker.GetUserDetailsFromAD(_params);
                return adUserDetails;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<VehicleSubTypes>> GetAllVehicleSubTypes()
        {
            List<VehicleSubTypes> VehicleSubTypesList = await _storageBroker.GetAllVehicleSubTypes();
            return VehicleSubTypesList;
        }

        public async Task<List<VehicleCondition>> GetAllVehicleCondition()
        {
            List<VehicleCondition> VehicleConditionList = await _storageBroker.GetAllVehicleCondition();
            return VehicleConditionList;
        }
        public async Task<List<VehicleSubTypes>> GetAllSubTypesForVehicleType(dynamic _params)
        {
            List<VehicleSubTypes> VehicleSubTypesList = await _storageBroker.GetAllSubTypesForVehicleType(_params);
            return VehicleSubTypesList;
        }

        async Task<List<UserRoleWithDA>> IReferances.GetAllDaGroups()
        {
            List<UserRoleWithDA> DAApprovedGroupList = await _storageBroker.GetAllDaGroups();
            return DAApprovedGroupList;
        }

        async Task<List<RoleUsers>> IReferances.GetAllUsersFromRoleName(dynamic _params)
        {
            List<RoleUsers> RoleUsersList = await _storageBroker.GetAllUsersFromRoleName(_params);
            return RoleUsersList;
        }
    }
}
