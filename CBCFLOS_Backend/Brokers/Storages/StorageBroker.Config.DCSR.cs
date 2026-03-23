using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker:IStorageBroker
    {
        public async Task<Response> AddDSCRConfiguration(List<DSCRModel> dcsrPercentage)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                DSCRModel saveDSCR = new DSCRModel();

                saveDSCR = dcsrPercentage[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intReqType", saveDSCR.RequestTypeId);
                    parameters.Add("@decMinValue", saveDSCR.MinPercentage); 
                    parameters.Add("@decMaxValue", saveDSCR.MaxPercentage);
                    parameters.Add("@dtmEffDate", saveDSCR.DSCREffDate);
                    parameters.Add("@intStatus", saveDSCR.Status);
                    parameters.Add("@strRemark", saveDSCR.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spSaveDSCR", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "DSCR already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "DSCR saved successfully";
                        response.Code = 200;
                        response.Responce = null;
                    }

                    return response;
                }
            }
            catch (Exception ex)
            {
                response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }
        }
        public async Task<Response> UpdateDSCRConfiguration(List<DSCRModel> dcsrPercentage)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                DSCRModel saveDSCR = new DSCRModel();

                saveDSCR = dcsrPercentage[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intDSCRId", saveDSCR.DSCRPercentageId);
                    parameters.Add("@intReqType", saveDSCR.RequestTypeId);
                    parameters.Add("@decMinValue", saveDSCR.MinPercentage);
                    parameters.Add("@decMaxValue", saveDSCR.MaxPercentage);
                    parameters.Add("@dtmEffDate", saveDSCR.DSCREffDate);
                    parameters.Add("@intStatus", saveDSCR.Status);
                    parameters.Add("@strRemark", saveDSCR.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);


                    //var results = connection.Query<ProductTypeModel>("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spUpdateDSCR", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "DSCR already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "DSCR updated successfully";
                        response.Code = 200;
                        response.Responce = null;
                    }

                    return response;
                }
            }
            catch (Exception ex)
            {
                response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }
        }
        public async Task<Response> DeleteDSCRConfiguration(List<DSCRModel> dcsrPercentage)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                DSCRModel saveDSCR = new DSCRModel();

                saveDSCR = dcsrPercentage[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intDSCRId", saveDSCR.DSCRPercentageId);
                    parameters.Add("@strRemark", saveDSCR.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);

                    //var results = connection.Query<ProductTypeModel>("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spDeleteDSCR", parameters, commandType: CommandType.StoredProcedure);

                    response.CustomerMessage = "DSCR deleted successfully";
                    response.Code = 200;
                    response.Responce = null;

                    return response;
                }
            }
            catch (Exception ex)
            {
                response.CustomerMessage = ex.Message;
                response.Code = 500;
                response.Responce = null;
                return response;
            }
        }
        public async Task<List<DSCRModel>> GetAllDSCRConfigurations()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<DSCRModel>("spGetAllDSCR", commandType: CommandType.StoredProcedure);

                    List<DSCRModel> lstDSCR = new List<DSCRModel>();

                    foreach (DSCRModel row in results)
                    {
                        var dscr = new DSCRModel();

                        dscr.DSCRPercentageId = row.DSCRPercentageId;
                        dscr.RequestTypeId = row.RequestTypeId;
                        dscr.RequestTypeDesc = row.RequestTypeDesc;
                        dscr.MinPercentage = row.MinPercentage;
                        dscr.MaxPercentage = row.MaxPercentage;
                        dscr.DSCREffDate = row.DSCREffDate;
                        dscr.Status = row.Status;
                        dscr.Remark = row.Remark;

                        lstDSCR.Add(dscr);
                    }

                    return lstDSCR;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
