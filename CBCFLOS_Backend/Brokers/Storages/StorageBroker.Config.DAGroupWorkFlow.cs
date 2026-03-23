using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;
using static CBCFLOS_Backend.Models.Configuration.DAGroupWorkflow;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker : IStorageBroker
    {
        public async Task<List<DAGroupWorkFlowDisplay>> GetToBeApprovedDAGroups()
        {

            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    List<DAGroupWorkFlowDisplay> dAGroupWorkFlowDisplayList = new List<DAGroupWorkFlowDisplay>();

                    var results = await connection.QueryAsync("spGetToBeApprovedDAGroups", commandType: CommandType.StoredProcedure);
                    if (results.Any())
                    {

                        foreach (var item in results)
                        {
                            dAGroupWorkFlowDisplayList.Add(new DAGroupWorkFlowDisplay { 
                             intId =item.intId,
                             GroupName = item.strDAGroupName,
                             AddedBy = item.strEnteredBy,
                             AddedDate=item.dtmEnteredDate.ToString("yyyy-MM-dd HH:mm:ss"),
                             Status= item.strStatus,
                             StatusDescription=item.strDescription
                            });
                        }
                    }
                    else
                    {
                        return null;
                    }
                    return dAGroupWorkFlowDisplayList;
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        public async Task<Response> DAGroupConfigurationApprovals(DAGRoupDTO dAGRoupDTO)
        {           

            Response response = new Response();

            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", dAGRoupDTO.intId);
                    parameters.Add("@strStatus", dAGRoupDTO.Status);
                    parameters.Add("@strRemark", dAGRoupDTO.Remark);
                    parameters.Add("@strUpdatedBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    var results = connection.Query("spUpdateDAGroupWorkFlow", parameters, commandType: CommandType.StoredProcedure);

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
