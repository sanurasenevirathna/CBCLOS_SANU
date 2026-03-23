using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using System.Data;
using System.Data.Odbc;
using Microsoft.Data.SqlClient;
using System.Diagnostics.Metrics;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker:IStorageBroker
    {
        public async Task<List<ProductReferenceModel>> GetProductReference()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<ProductReferenceModel>("spGetProductRef", commandType: CommandType.StoredProcedure);

                    List<ProductReferenceModel> productRef = new List<ProductReferenceModel>();

                    foreach (ProductReferenceModel row in results)
                    {
                        var ProRef = new ProductReferenceModel();

                        ProRef.RefProdId = row.RefProdId;
                        ProRef.RefprodName = row.RefprodName;
                        ProRef.RefProdPrefix = row.RefProdPrefix;

                        productRef.Add(ProRef);
                    }

                    return productRef;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> AddProductConfiguration(List<ProductTypeModel> proType)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {                
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                ProductTypeModel saveProType = new ProductTypeModel();

                saveProType = proType[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();                    

                    var parameters = new DynamicParameters();
                    parameters.Add("@intProType", saveProType.ProductType);
                    parameters.Add("@intMaxTenure", saveProType.MaxTenor);
                    parameters.Add("@strTenureEffDate", saveProType.TenorEffDate);
                    parameters.Add("@decMinInterest", saveProType.MinInterest);
                    parameters.Add("@decMaxInterest", saveProType.MaxInterest);
                    parameters.Add("@strIntEffDate", saveProType.IntEffDate);
                    parameters.Add("@intStatus", saveProType.Status);
                    parameters.Add("@strRemark", saveProType.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spSaveProductConfig", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spSaveProductConfig", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "Product configuration alredy exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "Product configuration saved successfully";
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
        public async Task<Response> UpdateProductConfiguration(List<ProductTypeModel> proType)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                ProductTypeModel saveProType = new ProductTypeModel();

                saveProType = proType[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intProConfigId", saveProType.ProductConfigId);
                    parameters.Add("@intProType", saveProType.ProductType);
                    parameters.Add("@intMaxTenure", saveProType.MaxTenor);
                    parameters.Add("@strTenureEffDate", saveProType.TenorEffDate);
                    parameters.Add("@decMinInterest", saveProType.MinInterest);
                    parameters.Add("@decMaxInterest", saveProType.MaxInterest);
                    parameters.Add("@strIntEffDate", saveProType.IntEffDate);
                    parameters.Add("@intStatus", saveProType.Status);
                    parameters.Add("@strRemark", saveProType.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    //var results = connection.Query<ProductTypeModel>("spUpdateProductConfig", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spUpdateProductConfig", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 0)
                    {
                        response.CustomerMessage = "Product configuration alredy exists";
                        response.Code = 300;
                        response.Responce = null;
                    }

                    if (output == 1)
                    {
                        response.CustomerMessage = "Product configuration updated successfully";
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
        public async Task<Response> DeleteProductConfiguration(List<ProductTypeModel> proType)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                ProductTypeModel saveProType = new ProductTypeModel();

                saveProType = proType[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intProConfigId", saveProType.ProductConfigId);
                    parameters.Add("@strRemark", saveProType.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);

                    //var results = connection.Query<ProductTypeModel>("spDeleteProductConfig", parameters, commandType: CommandType.StoredProcedure);

                    int results = await connection.ExecuteAsync("spDeleteProductConfig", parameters, commandType: CommandType.StoredProcedure);


                    response.CustomerMessage = "Product configuration deleted successfully";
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
        public async Task<List<ProductTypeModel>> GetAllProductConfigurations()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<ProductTypeModel>("spGetAllProConfigurations", commandType: CommandType.StoredProcedure);

                    List<ProductTypeModel> productType = new List<ProductTypeModel>();

                    foreach (ProductTypeModel row in results)
                    {
                        var ProTyp = new ProductTypeModel();

                        ProTyp.ProductConfigId = row.ProductConfigId;
                        ProTyp.ProductType = row.ProductType;
                        ProTyp.MaxTenor = row.MaxTenor;
                        ProTyp.TenorEffDate = row.TenorEffDate;
                        ProTyp.MinInterest = row.MinInterest;
                        ProTyp.MaxInterest = row.MaxInterest;
                        ProTyp.IntEffDate = row.IntEffDate;
                        ProTyp.Status = row.Status;
                        ProTyp.Remark = row.Remark;
                        ProTyp.ProductTypeDesc = row.ProductTypeDesc;

                        productType.Add(ProTyp);
                    }

                    return productType;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ProductTypeModel>> GetProductConfigById(int Id)
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intProConfigId", Id);

                    var results = connection.Query<ProductTypeModel>("spGetProConfigById", parameters, commandType: CommandType.StoredProcedure);

                    List<ProductTypeModel> productType = new List<ProductTypeModel>();

                    foreach (ProductTypeModel row in results)
                    {
                        var ProTyp = new ProductTypeModel();

                        ProTyp.ProductConfigId = row.ProductConfigId;
                        ProTyp.ProductType = row.ProductType;
                        ProTyp.MaxTenor = row.MaxTenor;
                        ProTyp.TenorEffDate = row.TenorEffDate;
                        ProTyp.MinInterest = row.MinInterest;
                        ProTyp.MaxInterest = row.MaxInterest;
                        ProTyp.IntEffDate = row.IntEffDate;
                        ProTyp.Status = row.Status;
                        ProTyp.Remark = row.Remark;

                        productType.Add(ProTyp);
                    }

                    return productType;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
