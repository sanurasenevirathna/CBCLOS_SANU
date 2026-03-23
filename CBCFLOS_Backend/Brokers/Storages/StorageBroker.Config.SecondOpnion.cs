using Authentication.Services.Foundations.UserContext;
using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Jil;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker :IStorageBroker
    {
        public async Task<Response> AddSecondOpinionConfiguration(SecondOpinionAmount secondOpinion)
        {

            Response response = new Response();

            try
            {

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@decFacilityAmt", secondOpinion.SecondOpinionAmt);
                    parameters.Add("@dtmEffectDate", secondOpinion.EffectiveDate);
                    parameters.Add("@intStatus", secondOpinion.Status);
                    parameters.Add("@strRemark", secondOpinion.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spSaveSecondOpinionConfig", parameters, commandType: CommandType.StoredProcedure);

                    string resultMessage = parameters.Get<string>("@Responce");

                    // Extract message and code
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
              //  response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = "Error while data saving. Please contact admin";
                return response;
            }
        }
        public async Task<Response> DeleteSecondOpinionConfiguration(dynamic _params)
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
                    parameters.Add("@intSecondOpinionConfig", intId);
                    parameters.Add("@strRemark", remark);
                    parameters.Add("@strDeletedBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spDeleteSecondOpinionConfig", parameters, commandType: CommandType.StoredProcedure);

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
              //  response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }
        }
        public async Task<List<SecondOpinionAmount>> GetAllSecondOpinionConfigurations()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    List<SecondOpinionAmount> secondOpinionList = new List<SecondOpinionAmount>();

                    var results =await connection.QueryAsync("spGetSecondOpinionConfigs", commandType: CommandType.StoredProcedure);
                    if (results.Any())
                    {                       

                        foreach (var item in results)
                        {
                            secondOpinionList.Add
                                (
                                 new SecondOpinionAmount
                                 {
                                     secondOpinionId=item.intId,
                                     SecondOpinionAmt = item.decFacilityAmt,
                                     EffectiveDate = item.dtmEffectDate.ToString("yyyy-MM-dd"),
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
                    return secondOpinionList;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<SecondOpinionAmount> GetSecondOpinionById(int Id)
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", Id);

                    var results = await connection.QueryAsync("spGetSecondOpinionConfigsById", parameters, commandType: CommandType.StoredProcedure);
                    var result = results.FirstOrDefault();
                    if (results.Any())
                    {

                        return new SecondOpinionAmount
                        {
                            SecondOpinionAmt = result.decFacilityAmt,
                            EffectiveDate = result.dtmEffectDate.ToString("yyyy-MM-dd HH:mm:ss"),
                            Status = result.intStatus,
                            Remark = result.strRemark,
                            userAudit = new UserAudit
                            {
                                EnteredBy = result.strEnteredBy,
                                EnteredDate = result.dtmEnteredDate.ToString("yyyy-MM-dd HH:mm:ss"),
                                UpdatedBy = result.strUpdatedBy,
                                UpdatedDate = result.dtmUpdatedDate != null ? result.dtmUpdatedDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : null,
                                DeletedBy = result.strDeletedBy,
                                DeletedDate = result.dtmDeletedDate != null ? result.dtmDeletedDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : null
                            }
                            // }
                            //  );

                        };

                    }
                    else 
                    {
                        return null;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> UpdateSecondOpinionConfiguration(SecondOpinionAmount secondOpinion)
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
                    parameters.Add("@intSecondOpinionConfig", secondOpinion.secondOpinionId);
                    parameters.Add("@decFacilityAmt", secondOpinion.SecondOpinionAmt);
                    parameters.Add("@dtmEffectDate", secondOpinion.EffectiveDate);
                    parameters.Add("@intStatus", secondOpinion.Status);
                    parameters.Add("@strRemark", secondOpinion.Remark);
                    parameters.Add("@strUpdatedBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@Responce", dbType: DbType.AnsiString, size: 250, direction: ParameterDirection.Output);

                    await connection.ExecuteAsync("spUpdateSecondOpinionConfig", parameters, commandType: CommandType.StoredProcedure);

                    string resultMessage = parameters.Get<string>("@Responce");

                    // Extract message and code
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
                //response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }
        }
     }
}
