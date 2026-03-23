using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Odbc;
using System.Globalization;
using System.Text.Json;
using System.Web;
using static CBCFLOS_Backend.Models.Common.Referances;

namespace CBCFLOS_Backend.Brokers.Storages
{
    partial class StorageBroker : IStorageBroker
    {
        public async Task<List<RequestType>> GetAllRequestTypes()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    return (List<RequestType>)await connection.QueryAsync<RequestType>("spGetAllRequestTypes", commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<VehicleTypes>> GetAllVehicleTypes()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    return (List<VehicleTypes>)await connection.QueryAsync<VehicleTypes>("spGetVehicleTypeList", commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<MainSectors>> GetAllMainSectors()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    return (List<MainSectors>)await connection.QueryAsync<MainSectors>("spGetMainSectorList", commandType: CommandType.StoredProcedure);
                }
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
                dynamic _param = JsonSerializer.Deserialize<JsonElement>(_params);

                JsonElement element = (JsonElement)_params;                
                string UserAD = element.GetProperty("userAD").GetString();

                string strCode = string.Empty;
                ADUserDetails _adUserDetails = new ADUserDetails();

                using (OdbcConnection connection = new OdbcConnection(_configuration.GetConnectionString("AS400Connection")))
                {
                    await connection.OpenAsync();
                    string strHRDB = _configuration["HRDB"];


                    string query = " SELECT A.SD01NIN, B.SD02BRN, C.SA04BLN, B.SD02DSG, D.SA02DLN, B.SD02DEP,  B.SD02SLG, C.SA04ACT, C.SA04REG " +
                                    " FROM " + strHRDB + ".SDP001 A, " +
                                    " " + strHRDB + ".SDL00210 B, " +
                                    " " + strHRDB + ".SAP004 C, " +
                                    " " + strHRDB + ".SAP002 D " +
                                    " WHERE A.SD01ECD = '" + UserAD.Substring(2) + "' " +
                                    " AND B.SD02CCD = 'SFL' " +
                                    " AND B.SD02RFC <> 'RS' " +
                                    " AND B.SD02ECD = A.SD01ECD " +
                                    " AND B.SD02BRN = C.SA04BCD " +
                                    " AND C.SA04CCD = 'SFL' " +
                                    " AND C.SA04ACT IN ('A', 'N') " +
                                    " AND D.SA02CCD = 'CB' " +
                                    " AND D.SA02CTP = 'DSGC' " +
                                    " AND D.SA02SCD = B.SD02DSG ";


                    using (OdbcCommand command = new OdbcCommand(query, connection))
                    {
                        using (OdbcDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {

                                _adUserDetails= new ADUserDetails
                                {
                                    UserName= reader.GetString(0).Trim(),
                                    BranchCode= reader.GetString(1).Trim(),
                                    BranchDescription= reader.GetString(2).Trim(),
                                    Designation= reader.GetString(3).Trim(),
                                    DesignationDescription= reader.GetString(4).Trim(),
                                    Department= reader.GetString(5).Trim(),
                                    SalaryGrade= reader.GetString(6).Trim(),
                                    IsBranchUSer= reader.GetString(7).Trim(),                                  

                                };
                                 

                            }

                            return _adUserDetails;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<List<VehicleSubTypes>> GetAllVehicleSubTypes()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    return (List<VehicleSubTypes>)await connection.QueryAsync<VehicleSubTypes>("spGetVehicleSubTypeList", commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<VehicleCondition>> GetAllVehicleCondition()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    return (List<VehicleCondition>)await connection.QueryAsync<VehicleCondition>("spGetVehicleConditionList", commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<VehicleSubTypes>> GetAllSubTypesForVehicleType(dynamic _params)
        {
            try
            {
                dynamic _param = JsonSerializer.Deserialize<JsonElement>(_params);

                JsonElement element = (JsonElement)_params;
                string VehicleId = element.GetProperty("VehicleId").GetString();

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@strVehicleType", VehicleId);

                    return (List<VehicleSubTypes>)await connection.QueryAsync<VehicleSubTypes>("spGetSubTypeForVehicleTypeList",parameters, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<UserRoleWithDA>> GetAllDaGroups()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    return (List<UserRoleWithDA>)await connection.QueryAsync<UserRoleWithDA>("GetApprovedDAGroup", commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<RoleUsers>> GetAllUsersFromRoleName(dynamic _params)
        {
            try
            {
                dynamic _param = JsonSerializer.Deserialize<JsonElement>(_params);

                JsonElement element = (JsonElement)_params;
                string VehicleId = element.GetProperty("RoleName").GetString();

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@strRoleName", VehicleId);

                    return (List<RoleUsers>)await connection.QueryAsync<RoleUsers>("spGetUsersFromRoleName", parameters, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
