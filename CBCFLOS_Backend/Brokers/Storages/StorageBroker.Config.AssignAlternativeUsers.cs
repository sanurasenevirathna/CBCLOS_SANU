using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker:IStorageBroker
    {
        public async Task<Response> AddAlternativeUsersConfiguration(AlternativeUsers alternativeUsers)
        {
            Response response = new Response();
            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@strEmpId", alternativeUsers.EmployeeAD);
                    parameters.Add("@strEmpName", alternativeUsers.EmployeeName);
                    parameters.Add("@strDesignationCode", alternativeUsers.DesignationCode);
                    parameters.Add("@strDesignation", alternativeUsers.Designation);
                    parameters.Add("@dtmFromDate", alternativeUsers.FromDate);
                    parameters.Add("@dtmToDate", alternativeUsers.ToDate);
                    parameters.Add("@intRoleId", alternativeUsers.RoleId);
                    parameters.Add("@strRoleName", alternativeUsers.RoleName);
                    parameters.Add("@intStatus", alternativeUsers.Status);
                    parameters.Add("@strRemark", alternativeUsers.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spSaveAssignAlternativeUser", parameters, commandType: CommandType.StoredProcedure);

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
        public async Task<Response> DeleteAlternativeUsersConfiguration(dynamic _params)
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

                    var results = connection.Query("spDeleteAlternativeUsers", parameters, commandType: CommandType.StoredProcedure);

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
        public async Task<Response> UpdatAlternativeUsersConfiguration(AlternativeUsers alternativeUsers)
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
                    parameters.Add("@@intId", alternativeUsers.intId);
                    parameters.Add("@strEmpId", alternativeUsers.EmployeeAD);
                    parameters.Add("@strEmpName", alternativeUsers.EmployeeName);
                    parameters.Add("@strDesignationCode", alternativeUsers.DesignationCode);
                    parameters.Add("@strDesignation", alternativeUsers.Designation);
                    parameters.Add("@dtmFromDate", alternativeUsers.FromDate);
                    parameters.Add("@dtmToDate", alternativeUsers.ToDate);
                    parameters.Add("@intRoleId", alternativeUsers.RoleId);
                    parameters.Add("@strRoleName", alternativeUsers.RoleName);
                    parameters.Add("@intStatus", alternativeUsers.Status);
                    parameters.Add("@strRemark", alternativeUsers.Remark);
                    parameters.Add("@strUpdatedBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spUpdateAssignAlternativeUser", parameters, commandType: CommandType.StoredProcedure);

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
        public async Task<List<AlternativeUsers>> GetAllAlternativeUsersConfigurations()
        {

            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    List<AlternativeUsers> _alternativeUsers = new List<AlternativeUsers>();

                    var results = await connection.QueryAsync("spGetAllAssignAlternativeUsers", commandType: CommandType.StoredProcedure);
                    if (results.Any())
                    {

                        foreach (var item in results)
                        {
                            _alternativeUsers.Add
                                (
                                 new AlternativeUsers
                                 {
                                     intId = item.intId,
                                     EmployeeAD = item.strEmpId,
                                     EmployeeName = item.strEmpName,
                                     Designation = item.strDesignation,
                                     DesignationCode = item.strDesignationCode,
                                     FromDate = item.dtmFromDate.ToString("yyyy-MM-dd"),
                                     ToDate = item.dtmToDate.ToString("yyyy-MM-dd"),
                                     RoleId = item.intRoleId,
                                     RoleName=item.strRoleName,
                                     Status=item.intStatus,
                                     Remark=item.strRemark,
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
                    return _alternativeUsers;
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
    }
}
