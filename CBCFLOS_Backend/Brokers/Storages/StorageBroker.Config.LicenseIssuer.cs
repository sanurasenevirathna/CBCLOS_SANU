using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker : IStorageBroker
    {
        public async Task<Response> AddLicenseIssuer(List<LicenseIssuerModel> licenseIssuer)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                LicenseIssuerModel savelicIsser = new LicenseIssuerModel();

                savelicIsser = licenseIssuer[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@strLicIssuer", savelicIsser.LicenseIssuer);
                    parameters.Add("@intStatus", savelicIsser.Status);
                    parameters.Add("@strRemark", savelicIsser.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spSaveLicenseIssuer", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "License issuer already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "License issuer saved successfully";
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
        public async Task<Response> UpdateLicenseIssuer(List<LicenseIssuerModel> licenseIssuer)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                LicenseIssuerModel savelicIsser = new LicenseIssuerModel();

                savelicIsser = licenseIssuer[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intLicIssuerId", savelicIsser.LicenseIssuerId);
                    parameters.Add("@strLicIssuer", savelicIsser.LicenseIssuer);
                    parameters.Add("@intStatus", savelicIsser.Status);
                    parameters.Add("@strRemark", savelicIsser.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);


                    //var results = connection.Query<ProductTypeModel>("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spUpdateLicenseIssuer", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "License issuer already exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "License issuer updated successfully";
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
        public async Task<Response> DeleteLicenseIssuer(List<LicenseIssuerModel> licenseIssuer)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                LicenseIssuerModel savelicIsser = new LicenseIssuerModel();

                savelicIsser = licenseIssuer[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intLicIssuerId", savelicIsser.LicenseIssuerId);
                    parameters.Add("@strRemark", savelicIsser.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);

                    //var results = connection.Query<ProductTypeModel>("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spDeleteLicenseIssuer", parameters, commandType: CommandType.StoredProcedure);

                    response.CustomerMessage = "License issuer deleted successfully";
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
        public async Task<List<LicenseIssuerModel>> GetAllLicenseIssuer()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<LicenseIssuerModel>("spGetAllLicenseIssuer", commandType: CommandType.StoredProcedure);

                    List<LicenseIssuerModel> lstLicIssuer = new List<LicenseIssuerModel>();

                    foreach (LicenseIssuerModel row in results)
                    {
                        var LicIssuer = new LicenseIssuerModel();

                        LicIssuer.LicenseIssuerId = row.LicenseIssuerId;
                        LicIssuer.LicenseIssuer = row.LicenseIssuer;
                        LicIssuer.Status = row.Status;
                        LicIssuer.Remark = row.Remark;

                        lstLicIssuer.Add(LicIssuer);
                    }

                    return lstLicIssuer;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
