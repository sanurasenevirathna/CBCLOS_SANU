using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CBCFLOS_Backend.Brokers.Storages
{
	public partial class StorageBroker : IStorageBroker
	{
		public async Task<Response> AddCustomerType(List<CustomerTypeModel> cusType)
		{
			int rowsAffected = 0;
			Response response = new Response();

			try
			{
				DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

				CustomerTypeModel saveCusType = new CustomerTypeModel();

				saveCusType = cusType[0];

				string connectionString = GetLOSConnectionString();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					await connection.OpenAsync();

					var parameters = new DynamicParameters();
					parameters.Add("@strCusType", saveCusType.CustomerType);
					parameters.Add("@intStatus", saveCusType.Status);
					parameters.Add("@strRemark", saveCusType.Remark);
					parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
					parameters.Add("@dtmEnteredDate", CurrentDateTime);
					parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

					//var results = connection.Query<ProductTypeModel>("spSaveFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

					int results = await connection.ExecuteAsync("spSaveCustomerType", parameters, commandType: CommandType.StoredProcedure);

					int output = parameters.Get<int>("@intOutput");

					if (output == 0)
					{
						response.CustomerMessage = "Customer type already exists";
						response.Code = 300;
						response.Responce = null;
					}

					if (output == 1)
					{
						response.CustomerMessage = "Customer type saved successfully";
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

		public async Task<Response> UpdateCustomerType(List<CustomerTypeModel> cusType)
		{
			int rowsAffected = 0;
			Response response = new Response();

			try
			{
				DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

				CustomerTypeModel saveCusType = new CustomerTypeModel();

				saveCusType = cusType[0];

				string connectionString = GetLOSConnectionString();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					await connection.OpenAsync();

					var parameters = new DynamicParameters();
					parameters.Add("@intCusTypId", saveCusType.CustomerTypeId);
					parameters.Add("@strCusType", saveCusType.CustomerType);
					parameters.Add("@intStatus", saveCusType.Status);
					parameters.Add("@strRemark", saveCusType.Remark);
					parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
					parameters.Add("@dtmEnteredDate", CurrentDateTime);
					parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);


					//var results = connection.Query<ProductTypeModel>("spUpdateFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

					int results = await connection.ExecuteAsync("spUpdateCustomerType", parameters, commandType: CommandType.StoredProcedure);

					int output = parameters.Get<int>("@intOutput");

					if (output == 0)
					{
						response.CustomerMessage = "Customer type already exists";
						response.Code = 300;
						response.Responce = null;
					}

					if (output == 1)
					{
						response.CustomerMessage = "Customer type updated successfully";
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

		public async Task<Response> DeleteCustomerType(List<CustomerTypeModel> cusType)
		{
			int rowsAffected = 0;
			Response response = new Response();

			try
			{
				DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

				CustomerTypeModel saveCusType = new CustomerTypeModel();

				saveCusType = cusType[0];

				string connectionString = GetLOSConnectionString();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					await connection.OpenAsync();

					var parameters = new DynamicParameters();
					parameters.Add("@intCusTypId", saveCusType.CustomerTypeId);
					parameters.Add("@strRemark", saveCusType.Remark);
					parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
					parameters.Add("@dtmEnteredDate", CurrentDateTime);

					//var results = connection.Query<ProductTypeModel>("spDeleteFacilityPurpose", parameters, commandType: CommandType.StoredProcedure);

					int results = await connection.ExecuteAsync("spDeleteCustomerType", parameters, commandType: CommandType.StoredProcedure);

					response.CustomerMessage = "Customer type deleted successfully";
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

		public async Task<List<CustomerTypeModel>> GetAllCustomerType()
		{
			try
			{
				string connectionString = GetLOSConnectionString();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					await connection.OpenAsync();

					var results = connection.Query<CustomerTypeModel>("spGetAllCustomerType", commandType: CommandType.StoredProcedure);

					List<CustomerTypeModel> lstCusTyp = new List<CustomerTypeModel>();

					foreach (CustomerTypeModel row in results)
					{
						var CusTyp = new CustomerTypeModel();

						CusTyp.CustomerTypeId = row.CustomerTypeId;
						CusTyp.CustomerType = row.CustomerType;
						CusTyp.Status = row.Status;
						CusTyp.Remark = row.Remark;

						lstCusTyp.Add(CusTyp);
					}

					return lstCusTyp;
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
