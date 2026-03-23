using CBCFLOS_Backend.Models.Configuration;
using static CBCFLOS_Backend.Models.Common.Referances;

namespace CBCFLOS_Backend.Brokers.Storages
{
   public partial interface IStorageBroker
    {
        Task<List<RequestType>> GetAllRequestTypes();
        Task<List<VehicleTypes>> GetAllVehicleTypes();
        Task<List<MainSectors>> GetAllMainSectors();
        Task<ADUserDetails> GetUserDetailsFromAD(dynamic _params);
        Task<List<VehicleSubTypes>> GetAllVehicleSubTypes();
        Task<List<VehicleCondition>> GetAllVehicleCondition();
        Task<List<VehicleSubTypes>> GetAllSubTypesForVehicleType(dynamic _params);
        Task<List<UserRoleWithDA>> GetAllDaGroups();
        Task<List<RoleUsers>> GetAllUsersFromRoleName(dynamic _params);
    }
}
