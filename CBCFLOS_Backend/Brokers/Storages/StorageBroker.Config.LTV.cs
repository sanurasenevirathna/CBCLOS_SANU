using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker : IStorageBroker
    {
        public async Task<Response> AddLTV(List<LTVConfigModel> ltvConfig)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                LTVConfigModel saveLTV = new LTVConfigModel();

                saveLTV = ltvConfig[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intProdTypId", saveLTV.ProductTypeId);
                    parameters.Add("@intVehicleTypId", saveLTV.VehiceTypeId);
                    parameters.Add("@intSubVehicleTypId", saveLTV.SubVehicleTypeId);
                    parameters.Add("@intVehicleConditionId", saveLTV.VehicleConditionId);
                    parameters.Add("@decLTV", saveLTV.LTVRatio);
                    parameters.Add("@intStatus", saveLTV.Status);
                    parameters.Add("@strRemark", saveLTV.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spSaveLTVConfig", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "LTV configuration already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "LTV configuration saved successfully";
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
        public async Task<Response> UpdateLTV(List<LTVConfigModel> ltvConfig)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                LTVConfigModel saveLTV = new LTVConfigModel();

                saveLTV = ltvConfig[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intLTVConfigId", saveLTV.LTVConfigId);
                    parameters.Add("@intProdTypId", saveLTV.ProductTypeId);
                    parameters.Add("@intVehicleTypId", saveLTV.VehiceTypeId);
                    parameters.Add("@intSubVehicleTypId", saveLTV.SubVehicleTypeId);
                    parameters.Add("@intVehicleConditionId", saveLTV.VehicleConditionId);
                    parameters.Add("@decLTV", saveLTV.LTVRatio); 
                    parameters.Add("@intStatus", saveLTV.Status);
                    parameters.Add("@strRemark", saveLTV.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);


                    //var results = connection.Query<ProductTypeModel>("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spUpdateLTVConfig", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "LTV configuration already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "LTV configuration updated successfully";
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
        public async Task<Response> DeleteLTV(List<LTVConfigModel> ltvConfig)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                LTVConfigModel saveLTV = new LTVConfigModel();

                saveLTV = ltvConfig[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intLTVConfigId", saveLTV.LTVConfigId);
                    parameters.Add("@strRemark", saveLTV.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);

                    //var results = connection.Query<ProductTypeModel>("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spDeleteLTVConfig", parameters, commandType: CommandType.StoredProcedure);

                    response.CustomerMessage = "LTV configuraion deleted successfully";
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
        public async Task<List<LTVConfigModel>> GetAllLTV()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<LTVConfigModel>("spGetAllLTVConfig", commandType: CommandType.StoredProcedure);

                    List<LTVConfigModel> lstLTV = new List<LTVConfigModel>();

                    foreach (LTVConfigModel row in results)
                    {
                        var ltv = new LTVConfigModel();

                        ltv.LTVConfigId = row.LTVConfigId;
                        ltv.ProductTypeId = row.ProductTypeId;
                        ltv.VehiceTypeId = row.VehiceTypeId;
                        ltv.SubVehicleTypeId = row.SubVehicleTypeId;
                        ltv.VehicleConditionId = row.VehicleConditionId;
                        ltv.LTVRatio = row.LTVRatio;
                        ltv.Status = row.Status;
                        ltv.Remark = row.Remark;
                        ltv.ProductTypeDesc = row.ProductTypeDesc;
                        ltv.VehicleTypeDesc = row.VehicleTypeDesc;
                        ltv.SubVehicleTypeDesc = row.SubVehicleTypeDesc;
                        ltv.VehicleConditionDesc = row.VehicleConditionDesc;

                        lstLTV.Add(ltv);
                    }

                    return lstLTV;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
