using static CBCFLOS_Backend.Models.Common.Referances;

namespace CBCFLOS_Backend.Services.Foundations.Configuration.Referances
{
    public interface IReferances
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
