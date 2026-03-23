using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker : IStorageBroker
    {
        public async Task<Response> AddDeviation(List<DeviationConfigModel> deviationConfig)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                DeviationConfigModel saveDeviation = new DeviationConfigModel();

                saveDeviation = deviationConfig[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intDeviationTypeId", saveDeviation.DeviationTypeId);
                    parameters.Add("@decValue", saveDeviation.DeviationValue);
                    parameters.Add("@intStatus", saveDeviation.Status);
                    parameters.Add("@strRemark", saveDeviation.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spSaveDeviationConfig", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "Deviation configuration already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "Deviation configuration saved successfully";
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
        public async Task<Response> UpdateDeviation(List<DeviationConfigModel> deviationConfig)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                DeviationConfigModel saveDeviation = new DeviationConfigModel();

                saveDeviation = deviationConfig[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intDeviationConfigId", saveDeviation.DeviationConfigId);
                    parameters.Add("@intDeviationTypeId", saveDeviation.DeviationTypeId);
                    parameters.Add("@decValue", saveDeviation.DeviationValue);
                    parameters.Add("@intStatus", saveDeviation.Status);
                    parameters.Add("@strRemark", saveDeviation.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);


                    //var results = connection.Query<ProductTypeModel>("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spUpdateDeviationConfig", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "Deviation configuration already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "Deviation configuration updated successfully";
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
        public async Task<Response> DeleteDeviation(List<DeviationConfigModel> deviationConfig)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                DeviationConfigModel saveDeviation = new DeviationConfigModel();

                saveDeviation = deviationConfig[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intDeviationConfigId", saveDeviation.DeviationConfigId);
                    parameters.Add("@strRemark", saveDeviation.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);

                    //var results = connection.Query<ProductTypeModel>("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spDeleteDeviationConfig", parameters, commandType: CommandType.StoredProcedure);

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
        public async Task<List<DeviationConfigModel>> GetAllDeviation()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<DeviationConfigModel>("spGetAllDeviation", commandType: CommandType.StoredProcedure);

                    List<DeviationConfigModel> lstDeviation = new List<DeviationConfigModel>();

                    foreach (DeviationConfigModel row in results)
                    {
                        var deviationConfig = new DeviationConfigModel();

                        deviationConfig.DeviationConfigId = row.DeviationConfigId;
                        deviationConfig.DeviationTypeId = row.DeviationTypeId;
                        deviationConfig.DeviationValue = row.DeviationValue;
                        deviationConfig.Status = row.Status;
                        deviationConfig.Remark = row.Remark;
                        deviationConfig.DeviationType = row.DeviationType;

                        lstDeviation.Add(deviationConfig);
                    }

                    return lstDeviation;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<DeviationTypeModel>> GetAllDeviationTypes()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<DeviationTypeModel>("spGetAllDeviationTypes", commandType: CommandType.StoredProcedure);

                    List<DeviationTypeModel> lstDeviationTyp = new List<DeviationTypeModel>();

                    foreach (DeviationTypeModel row in results)
                    {
                        var deviationTyp = new DeviationTypeModel();

                        deviationTyp.DeviationTypeId = row.DeviationTypeId;
                        deviationTyp.Deviation = row.Deviation;

                        lstDeviationTyp.Add(deviationTyp);
                    }

                    return lstDeviationTyp;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
