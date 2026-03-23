using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using static CBCFLOS_Backend.Models.Configuration.ManageExecutiveCreditCommittee;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker:IStorageBroker
    {
        public async Task<Response> AddManageExecutiveCreditCommitteeConfiguration(List<CommitteeDetails> committeeDetails)
        {
            Response response = new Response();
            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var dt = ToDataTable(committeeDetails);

                    var parameters = new DynamicParameters();
                    parameters.Add("@ECCCommitteeData", dt.AsTableValuedParameter("MasECCCommittee"));
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spSaveECCCommitteeData", parameters, commandType: CommandType.StoredProcedure);                   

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
        public async Task<Response> DeleteManageExecutiveCreditCommitteeConfiguration(dynamic _params)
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

                    var results = connection.Query("spDeleteExecutiveCreditCommittee", parameters, commandType: CommandType.StoredProcedure);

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
        public async Task<Response> UpdateManageExecutiveCreditCommitteeConfiguration(List<CommitteeDetails> committeeDetails)
        {
            Response response = new Response();
            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var dt = ToDataTable(committeeDetails);

                    var parameters = new DynamicParameters();
                    parameters.Add("@ECCCommitteeData", dt.AsTableValuedParameter("MasECCCommittee"));
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spUpdateECCCommitteeData", parameters, commandType: CommandType.StoredProcedure);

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
        public async Task<List<CommitteeDetails>> GetAllManageExecutiveCreditCommitteeConfigurations()
        {
            
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    List<CommitteeDetails> manageCommitteeDetailsList = new List<CommitteeDetails>();

                    var results = await connection.QueryAsync("spGetAllECCCommittee", commandType: CommandType.StoredProcedure);
                    if (results.Any())
                    {

                        foreach (var item in results)
                        {
                            manageCommitteeDetailsList.Add
                                (
                                 new CommitteeDetails
                                 {
                                     intId = item.intId,
                                     EmployeeAD = item.strEmpId,
                                     EmployeeName=item.strEmpName,
                                     DesignationCode=item.strDesignationCode,
                                     Designation=item.strDesignation,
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
                    return manageCommitteeDetailsList;
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        public DataTable ToDataTable(List<CommitteeDetails> list)
        {
            var table = new DataTable();
            table.Columns.Add("intId", typeof(int));
            table.Columns.Add("strEmpId", typeof(string));
            table.Columns.Add("strEmpName", typeof(string));
            table.Columns.Add("strDesignationCode", typeof(string));
            table.Columns.Add("strDesignation", typeof(string));
            table.Columns.Add("intStatus", typeof(int));
            table.Columns.Add("strRemark", typeof(string));
            table.Columns.Add("strEnteredBy", typeof(string));
            table.Columns.Add("dtmEnteredDate", typeof(DateTime));
            table.Columns.Add("strUpdatedBy", typeof(string));
            table.Columns.Add("dtmUpdatedDate", typeof(DateTime));
            table.Columns.Add("strDeletedBy", typeof(string));
            table.Columns.Add("dtmDeletedDate", typeof(DateTime));

            foreach (var item in list)
            {
                table.Rows.Add(
                    item.intId,
                    item.EmployeeAD,
                    item.EmployeeName,
                    item.DesignationCode,
                    item.Designation,
                    item.Status,
                    item.Remark,
                    _userContextService.CurrentUser.UserName               
                );
            }

            return table;
        }
    }
}
