using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker: IStorageBroker
    {
        public async Task<Response> AddManageSubVehicleTypeConfiguration(ManageSubVehicleType manageSubVehicleType)
        {
            Response response = new Response();
            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intVehicleType", manageSubVehicleType.VehicleTypeId);
                    parameters.Add("@strSubVehicleType", manageSubVehicleType.SubVehicleType);
                    parameters.Add("@intStatus", manageSubVehicleType.Status);
                    parameters.Add("@strRemark", manageSubVehicleType.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spSaveSubVehicleType", parameters, commandType: CommandType.StoredProcedure);

                    string resultMessage = parameters.Get<string>("@Responce");

                    string codeStr = new string(resultMessage.Reverse().Take(3).Reverse().ToArray());
                    string message = resultMessage.Substring(0, resultMessage.Length - 3);
                    int code = int.TryParse(codeStr, out var c) ? c : 500;

                    response.CustomerMessage = message;
                    response.Code = code;
                    response.Responce = resultMessage;
                }
            }
            catch (Exception ex)
            {
                //response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = "Error while data saving. Please contact admin";
                return response;
            }
            return response;
        }
        public async Task<List<ManageSubVehicleType>> GetAllManageSubVehicleTypeConfigurations()
        {


            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    List<ManageSubVehicleType> manageSubVehicleTypes = new List<ManageSubVehicleType>();

                    var results = await connection.QueryAsync("spGetAllSubVehicleTypes", commandType: CommandType.StoredProcedure);
                    if (results.Any())
                    {

                        foreach (var item in results)
                        {
                            manageSubVehicleTypes.Add
                                (
                                 new ManageSubVehicleType
                                 {
                                     intId = item.intId,
                                     VehicleTypeId=item.intVehicleType,
                                     VehicleType = item.strVehicleType,
                                     SubVehicleType = item.SubVehicleType,
                                     Status = item.intStatus,
                                     Remark = item.strRemark,
                                     userAudit = new UserAudit
                                     {
                                         EnteredBy = item.strEnteredBy,
                                         EnteredDate = item.dtmEnteredDate.ToString("yyyy-MM-dd HH:mm:ss"),
                                         UpdatedBy = item.strUpdatedBy,
                                         UpdatedDate = item.dtmUpdatedDate != null ? item.dtmUpdatedDate.ToString("yyyy-MM-dd HH:mm:ss") : null,
                                         DeletedBy = item.strDeletedBy,
                                         DeletedDate = item.dtmDeletedDate != null ? item.dtmDeletedDate.ToString("yyyy-MM-dd HH:mm:ss") : null
                                     }
                                 }
                                );

                        }
                    }
                    else
                    {
                        return null;
                    }
                    return manageSubVehicleTypes;
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
        public async Task<Response> DeleteManageSubVehicleTypeConfiguration(dynamic _params)
        {
            dynamic _param = JsonSerializer.Deserialize<JsonElement>(_params);

            JsonElement element = (JsonElement)_params;

            int intId = element.GetProperty("intId").GetInt32();
            string remark = element.GetProperty("Remark").GetString();

            Response response = new Response();

            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", intId);
                    parameters.Add("@strRemark", remark);
                    parameters.Add("@strDeletedBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    var results = connection.Query("spDeleteSubVehicleType", parameters, commandType: CommandType.StoredProcedure);

                    string resultMessage = parameters.Get<string>("@Responce");

                    string codeStr = new string(resultMessage.Reverse().Take(3).Reverse().ToArray());
                    string message = resultMessage.Substring(0, resultMessage.Length - 3);
                    int code = int.TryParse(codeStr, out var c) ? c : 500;

                    response.CustomerMessage = message;
                    response.Code = code;
                    response.Responce = resultMessage;


                    return response;
                }
            }
            catch (Exception ex)
            {
                // response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }

        }
        public async Task<Response> UpdateManageSubVehicleTypeConfiguration(ManageSubVehicleType manageSubVehicleType )
        {
            Response response = new Response();
            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", manageSubVehicleType.intId);
                    parameters.Add("@intVehicleTypeId", manageSubVehicleType.VehicleTypeId);
                    parameters.Add("@strSubVehicleType", manageSubVehicleType.SubVehicleType);
                    parameters.Add("@intStatus", manageSubVehicleType.Status);
                    parameters.Add("@strRemark", manageSubVehicleType.Remark);
                    parameters.Add("@strUpdatedBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spUpdateSubVehicleType", parameters, commandType: CommandType.StoredProcedure);

                    string resultMessage = parameters.Get<string>("@Responce");

                    string codeStr = new string(resultMessage.Reverse().Take(3).Reverse().ToArray());
                    string message = resultMessage.Substring(0, resultMessage.Length - 3);
                    int code = int.TryParse(codeStr, out var c) ? c : 500;

                    response.CustomerMessage = message;
                    response.Code = code;
                    response.Responce = resultMessage;

                    return response;
                }
            }
            catch (Exception ex)
            {
                // response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }
        }
    }
}
