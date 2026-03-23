using CBCFLOS_Backend.Models.Common;
using CBCFLOS_Backend.Models.Configuration;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace CBCFLOS_Backend.Brokers.Storages
{
    public partial class StorageBroker:IStorageBroker
    {
        public async Task<Response> AddValuers(List<ValuerModel> valuers)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                ValuerModel saveValuers = new ValuerModel();

                saveValuers = valuers[0];

				var contactTable = new DataTable();
				contactTable.Columns.Add("strContactNo", typeof(string));
				contactTable.Columns.Add("strIsPrimary", typeof(string));

				foreach (var contact in saveValuers.Contacts)
				{
					contactTable.Rows.Add(contact.ContactNo, contact.IsPrimary);
				}

				string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

					var command = new SqlCommand("spSaveValuers", connection)
					{
						CommandType = CommandType.StoredProcedure
					};

					command.Parameters.AddWithValue("@strValuerName", saveValuers.ValuerName);
					command.Parameters.AddWithValue("@strEmail", saveValuers.ValuerEmail);
					command.Parameters.AddWithValue("@strAddress", saveValuers.ValuerAddress);
					command.Parameters.AddWithValue("@intStatus", saveValuers.Status);
					command.Parameters.AddWithValue("@strRemark", saveValuers.Remark);
					command.Parameters.AddWithValue("@strEnteredBy", _userContextService.CurrentUser.UserName);
					command.Parameters.AddWithValue("@dtmEnteredDate", CurrentDateTime);

					var contactParam = command.Parameters.AddWithValue("@dtContactNo", contactTable);
					contactParam.SqlDbType = SqlDbType.Structured;
					contactParam.TypeName = "dbo.tblValuerContacts";

					//int results = await connection.ExecuteAsync("spSaveDSCR", parameters, commandType: CommandType.StoredProcedure);

					await command.ExecuteNonQueryAsync();

					//               var parameters = new DynamicParameters();
					//               parameters.Add("@strValuerName", saveValuers.ValuerName);
					//               parameters.Add("@strEmail", saveValuers.ValuerEmail);
					//               parameters.Add("@dtContactNo", saveValuers.Contacts);
					//               parameters.Add("@strAddress", saveValuers.ValuerAddress);
					//               parameters.Add("@intStatus", saveValuers.Status);
					//               parameters.Add("@strRemark", saveValuers.Remark);
					//               parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
					//               parameters.Add("@dtmEnteredDate", CurrentDateTime);

					//var results = connection.Query<ProductTypeModel>("spSaveValuers", parameters, commandType: CommandType.StoredProcedure);

					response.CustomerMessage = "Valuer saved successfully";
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
        public async Task<Response> UpdateValuers(List<ValuerModel> valuers)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                ValuerModel saveValuers = new ValuerModel();

                saveValuers = valuers[0];

				var contactTable = new DataTable();
				contactTable.Columns.Add("strContactNo", typeof(string));
				contactTable.Columns.Add("strIsPrimary", typeof(string));

				foreach (var contact in saveValuers.Contacts)
				{
					contactTable.Rows.Add(contact.ContactNo, contact.IsPrimary);
				}

				string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

					var command = new SqlCommand("spUpdateValuers", connection)
					{
						CommandType = CommandType.StoredProcedure
					};

					command.Parameters.AddWithValue("@intValuerId", saveValuers.ValuerId);
					command.Parameters.AddWithValue("@strValuerName", saveValuers.ValuerName);
					command.Parameters.AddWithValue("@strEmail", saveValuers.ValuerEmail);
					command.Parameters.AddWithValue("@strAddress", saveValuers.ValuerAddress);
					command.Parameters.AddWithValue("@intStatus", saveValuers.Status);
					command.Parameters.AddWithValue("@strRemark", saveValuers.Remark);
					command.Parameters.AddWithValue("@strEnteredBy", _userContextService.CurrentUser.UserName);
					command.Parameters.AddWithValue("@dtmEnteredDate", CurrentDateTime);

					var contactParam = command.Parameters.AddWithValue("@dtContactNo", contactTable);
					contactParam.SqlDbType = SqlDbType.Structured;
					contactParam.TypeName = "dbo.tblValuerContacts";

					await command.ExecuteNonQueryAsync();

					//var parameters = new DynamicParameters();
					//               parameters.Add("@intValuerId", saveValuers.ValuerId);
					//               parameters.Add("@strValuerName", saveValuers.ValuerName);
					//               parameters.Add("@strEmail", saveValuers.ValuerEmail);
					//               parameters.Add("@strContactNo", saveValuers.Contacts);
					//               parameters.Add("@strAddress", saveValuers.ValuerAddress);
					//               parameters.Add("@intStatus", saveValuers.Status);
					//               parameters.Add("@strRemark", saveValuers.Remark);
					//               parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
					//               parameters.Add("@dtmEnteredDate", CurrentDateTime);


					//               var results = connection.Query<ProductTypeModel>("spUpdateValuers", parameters, commandType: CommandType.StoredProcedure);

					response.CustomerMessage = "Valuer updated successfully";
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
        public async Task<Response> DeleteValuer(List<ValuerModel> valuers)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                ValuerModel saveValuers = new ValuerModel();

                saveValuers = valuers[0];

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intValuerId", saveValuers.ValuerId);
                    parameters.Add("@strRemark", saveValuers.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);


                    var results = connection.Query<ProductTypeModel>("spDeleteValuers", parameters, commandType: CommandType.StoredProcedure);

                    response.CustomerMessage = "Valuer deleted successfully";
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
        public async Task<List<ValuerModel>> GetAllValuers()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    //using (var multi = await connection.QueryMultipleAsync("spGetAllValuers", commandType: CommandType.StoredProcedure))
                    //{
                    //    var valuers = (await multi.ReadAsync<ValuerModel>()).ToList();
                    //    var contacts = (await multi.ReadAsync<ValuerContact>()).ToList();

                    //    // Map contacts to valuers
                    //    foreach (var valuer in valuers)
                    //    {
                    //        valuer.Contacts = contacts
                    //            .Where(c => c.ValuerId == valuer.ValuerId)
                    //            .Select(c => new ValuerContact
                    //            {
                    //                ContactNo = c.ContactNo,
                    //                IsPrimary = c.IsPrimary
                    //            }).ToList();
                    //    }

                    //    return valuers;

                    var results = connection.Query<ValuerModel>("spGetAllValuers", commandType: CommandType.StoredProcedure);

                    List<ValuerModel> lstValuers = new List<ValuerModel>();

                    foreach (ValuerModel row in results)
                    {
                        var valuers = new ValuerModel();

                        valuers.ValuerId = row.ValuerId;
                        valuers.ValuerName = row.ValuerName;
                        valuers.ValuerEmail = row.ValuerEmail;
                        valuers.Contacts = row.Contacts;
                        valuers.ValuerAddress = row.ValuerAddress;
                        valuers.Status = row.Status;
                        valuers.Remark = row.Remark;

                        lstValuers.Add(valuers);
                    }

                    return lstValuers;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<ValuerContact>> GetValuersContacts(dynamic _params)
        {
            try
            {
                string connectionString = GetLOSConnectionString();

				dynamic _param = JsonSerializer.Deserialize<JsonElement>(_params);

				JsonElement element = (JsonElement)_params;
				int ValuerId = element.GetProperty("ValuerId").GetInt32();

				using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intValuerID", ValuerId);

                    var results = connection.Query<ValuerContact>("spGetValuersContacts", parameters, commandType: CommandType.StoredProcedure);

                    List<ValuerContact> lstValuerContact = new List<ValuerContact>();

                    foreach (ValuerContact row in results)
                    {
                        var valuerContact = new ValuerContact();

                        valuerContact.ContactNo = row.ContactNo;
                        valuerContact.IsPrimary = row.IsPrimary;

                        lstValuerContact.Add(valuerContact);
                    }

                    return lstValuerContact;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
