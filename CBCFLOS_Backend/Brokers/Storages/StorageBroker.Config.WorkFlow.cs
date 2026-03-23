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
        public async Task<Response> AddWorkFlow(List<WorkFlowConfigModel> workflow)
        {
            int rowsAffected = 0;
            Response response = new Response();

            try
            {
                DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

                WorkFlowConfigModel saveWorkFlow = new WorkFlowConfigModel();

                saveWorkFlow = workflow[0];

                var workFlowTable = new DataTable();
                workFlowTable.Columns.Add("strDAGroup", typeof(string));
                workFlowTable.Columns.Add("intDAGroupId", typeof(int));
                workFlowTable.Columns.Add("intWorkFlowId", typeof(int));
                workFlowTable.Columns.Add("intWorkFlowSeq", typeof(int));

                foreach (var flowSeq in saveWorkFlow.FlowSequence)
                {
                    workFlowTable.Rows.Add(flowSeq.DAGroup, flowSeq.DAGroupId, flowSeq.WorkFlowId, flowSeq.WorkFlowSeq);
                }

                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var command = new SqlCommand("spSaveWorkFlow", connection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    command.Parameters.AddWithValue("@strWorkFlowName", saveWorkFlow.WorkFlowName);
                    command.Parameters.AddWithValue("@intStatus", saveWorkFlow.Status);
                    command.Parameters.AddWithValue("@strRemark", saveWorkFlow.Remark);
                    command.Parameters.AddWithValue("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    command.Parameters.AddWithValue("@dtmEnteredDate", CurrentDateTime);

                    var workflowParam = command.Parameters.AddWithValue("@dtWorkflowSeq", workFlowTable);
                    workflowParam.SqlDbType = SqlDbType.Structured;
                    workflowParam.TypeName = "dbo.tblWorkFlowSeq";

                    await command.ExecuteNonQueryAsync();

                    response.CustomerMessage = "Workflow saved successfully";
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
        public async Task<Response> UpdateWorkFlow(List<WorkFlowConfigModel> workflow)
        {
			int rowsAffected = 0;
			Response response = new Response();

			try
			{
				DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

				WorkFlowConfigModel saveWorkFlow = new WorkFlowConfigModel();

				saveWorkFlow = workflow[0];

				var workFlowTable = new DataTable();
				workFlowTable.Columns.Add("strDAGroup", typeof(string));
				workFlowTable.Columns.Add("intDAGroupId", typeof(int));
				workFlowTable.Columns.Add("intWorkFlowId", typeof(int));
				workFlowTable.Columns.Add("intWorkFlowSeq", typeof(int));

				foreach (var flowSeq in saveWorkFlow.FlowSequence)
				{
					workFlowTable.Rows.Add(flowSeq.DAGroup, flowSeq.DAGroupId, flowSeq.WorkFlowId, flowSeq.WorkFlowSeq);
				}

				string connectionString = GetLOSConnectionString();

				using (SqlConnection connection = new SqlConnection(connectionString))
				{
					await connection.OpenAsync();

					var command = new SqlCommand("spUpdateWorkFlow", connection)
					{
						CommandType = CommandType.StoredProcedure
					};

					command.Parameters.AddWithValue("@intWorkFlowId", saveWorkFlow.WorkFlowId);
					command.Parameters.AddWithValue("@strWorkFlowName", saveWorkFlow.WorkFlowName);
					command.Parameters.AddWithValue("@intStatus", saveWorkFlow.Status);
					command.Parameters.AddWithValue("@strRemark", saveWorkFlow.Remark);
					command.Parameters.AddWithValue("@strEnteredBy", _userContextService.CurrentUser.UserName);
					command.Parameters.AddWithValue("@dtmEnteredDate", CurrentDateTime);

					var workflowParam = command.Parameters.AddWithValue("@dtWorkflowSeq", workFlowTable);
					workflowParam.SqlDbType = SqlDbType.Structured;
					workflowParam.TypeName = "dbo.tblWorkFlowSeq";

					await command.ExecuteNonQueryAsync();

					response.CustomerMessage = "Workflow updated successfully";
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
        //public async Task<Response> DeleteValuer(List<ValuerModel> valuers)
        //{
        //    int rowsAffected = 0;
        //    Response response = new Response();

        //    try
        //    {
        //        DateTimeOffset CurrentDateTime = DateTimeOffset.Now;

        //        ValuerModel saveValuers = new ValuerModel();

        //        saveValuers = valuers[0];

        //        string connectionString = GetLOSConnectionString();

        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            await connection.OpenAsync();

        //            var parameters = new DynamicParameters();
        //            parameters.Add("@intValuerId", saveValuers.ValuerId);
        //            parameters.Add("@strRemark", saveValuers.Remark);
        //            parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
        //            parameters.Add("@dtmEnteredDate", CurrentDateTime);


        //            var results = connection.Query<ProductTypeModel>("spDeleteValuers", parameters, commandType: CommandType.StoredProcedure);

        //            response.CustomerMessage = "Valuer deleted successfully";
        //            response.Code = 200;
        //            response.Responce = null;

        //            return response;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.CustomerMessage = ex.Message;
        //        response.Code = 500;
        //        response.Responce = null;
        //        return response;
        //    }
        //}
        public async Task<List<WorkFlowConfigModel>> GetAllWorkFlow()
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var results = connection.Query<WorkFlowConfigModel>("spGetAllWorkFlow", commandType: CommandType.StoredProcedure);

                    List<WorkFlowConfigModel> lstWorkFlow = new List<WorkFlowConfigModel>();

                    foreach (WorkFlowConfigModel row in results)
                    {
                        var workFlows = new WorkFlowConfigModel();

						workFlows.WorkFlowId = row.WorkFlowId;
                        workFlows.WorkFlowName = row.WorkFlowName;
                        workFlows.CurrentStage = row.CurrentStage;
                        workFlows.CurrentStageDesc = row.CurrentStageDesc;
                        workFlows.Status = row.Status;
                        workFlows.Remark = row.Remark;

						lstWorkFlow.Add(workFlows);
                    }

                    return lstWorkFlow;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<WorkFlowSequence>> GetWorkFlowSequence(dynamic _params)
        {
            try
            {
                string connectionString = GetLOSConnectionString();

                dynamic _param = JsonSerializer.Deserialize<JsonElement>(_params);

                JsonElement element = (JsonElement)_params;
                int WorkFlowId = element.GetProperty("WorkFlowId").GetInt32();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    var parameters = new DynamicParameters();
                    parameters.Add("@intWorkFlowId", WorkFlowId);

                    var results = connection.Query<WorkFlowSequence>("spGetWorkFlowSequence", parameters, commandType: CommandType.StoredProcedure);

                    List<WorkFlowSequence> lstWorkFlowSeq = new List<WorkFlowSequence>();

                    foreach (WorkFlowSequence row in results)
                    {
                        var flowSeq = new WorkFlowSequence();

						flowSeq.DAGroupId = row.DAGroupId;
                        flowSeq.DAGroup = row.DAGroup;
						flowSeq.WorkFlowSeq = row.WorkFlowSeq;

						lstWorkFlowSeq.Add(flowSeq);
                    }

                    return lstWorkFlowSeq;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Response> WorkFlowConfigurationApprovals(WorkFlowApproval workflowapproval)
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
                    parameters.Add("@intId", workflowapproval.WorkFlowId);
                    parameters.Add("@strStatus", workflowapproval.Status);
                    parameters.Add("@strRemark", workflowapproval.Remark);
                    parameters.Add("@strEnteredBy", _userContextService.CurrentUser.UserName);
                    parameters.Add("@dtmEnteredDate", CurrentDateTime);
                    parameters.Add("@intOutput", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    int results = await connection.ExecuteAsync("spSaveWorkFlowApproval", parameters, commandType: CommandType.StoredProcedure);

                    int output = parameters.Get<int>("@intOutput");

                    if (output == 1)
                    {
                        response.CustomerMessage = "Work flow approved successfully";
                        response.Code = 200;
                        response.Responce = null;
                    }

                    if (output == 2)
                    {
                        response.CustomerMessage = "Work flow rejected successfully";
                        response.Code = 200;
                        response.Responce = null;
                    }

                    if (output == 3)
                    {
                        response.CustomerMessage = "Work flow returned successfully";
                        response.Code = 200;
                        response.Responce = null;
                    }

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
