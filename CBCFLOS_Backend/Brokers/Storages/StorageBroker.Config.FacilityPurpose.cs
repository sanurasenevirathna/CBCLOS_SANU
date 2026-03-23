using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker:IStorageBroker
    {
        public async Task<Response> AddFacPurpose(List<FacilityPurposeModel> facPurpose)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                FacilityPurposeModel savePurpose = new FacilityPurposeModel();

                savePurpose = facPurpose[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@strPurpose", savePurpose.FacPurpose);
                    parameters.Add("@intStatus", savePurpose.Status);
                    parameters.Add("@strRemark", savePurpose.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "Purpose of facility alredy exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "Purpose of facility saved successfully";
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
        public async Task<Response> UpdateFacPurpose(List<FacilityPurposeModel> facPurpose)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                FacilityPurposeModel savePurpose = new FacilityPurposeModel();

                savePurpose = facPurpose[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intPurposeId", savePurpose.FacPurposeId);
                    parameters.Add("@strPurpose", savePurpose.FacPurpose);
                    parameters.Add("@intStatus", savePurpose.Status);
                    parameters.Add("@strRemark", savePurpose.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);


                    //var results = connection.Query<ProductTypeModel>("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "Purpose of facility alredy exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "Purpose of facility updated successfully";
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
        public async Task<Response> DeleteFacPurpose(List<FacilityPurposeModel> facPurpose)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                FacilityPurposeModel savePurpose = new FacilityPurposeModel();

                savePurpose = facPurpose[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intPurposeId", savePurpose.FacPurposeId);
                    parameters.Add("@strRemark", savePurpose.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);

                    //var results = connection.Query<ProductTypeModel>("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    response.CustomerMessage = "Purpose of facility deleted successfully";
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
        public async Task<List<FacilityPurposeModel>> GetAllFacPurpose()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<FacilityPurposeModel>("spGetAllFacilityPurpose", commandType: CommandType.StoredProcedure);

                    List<FacilityPurposeModel> lstPurpose = new List<FacilityPurposeModel>();

                    foreach (FacilityPurposeModel row in results)
                    {
                        var purpose = new FacilityPurposeModel();

                        purpose.FacPurposeId = row.FacPurposeId;
                        purpose.FacPurpose = row.FacPurpose;
                        purpose.Status = row.Status;
                        purpose.Remark = row.Remark;

                        lstPurpose.Add(purpose);
                    }

                    return lstPurpose;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
