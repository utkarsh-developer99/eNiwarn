using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using eNiwarn.Domain.Entities.ChargeRevision;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.ChargeRevision;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace eNiwarn.Infrastructure.Data.DataAccess.ChargeRevision
{
    public class ChargeRevisionRequest : IChargeRevisionRequest
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public ChargeRevisionRequest(DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(int, string)> UpsertChargeRevision(Domain.Entities.ChargeRevision.ChargeRevisionRequest objData,string Query)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    DataTable DtChargeRR = GenericListToDataTableConverter.ConvertToDataTable<Domain.Entities.ChargeRevision.ChargeRevisionDetails>(objData.ChargeRevisionDetails);
                    DtChargeRR.Columns.Remove("PaymentHead");
                    DtChargeRR.Columns.Remove("CreatedBy");
                    DtChargeRR.Columns.Remove("CreatedOn");
                    DtChargeRR.Columns.Remove("ModifiedBy");
                    DtChargeRR.Columns.Remove("ModifiedOn");
                    var parameters = new DynamicParameters(new
                    {
                        @UT_ChargeRevisionDetails = DtChargeRR.AsTableValuedParameter(),
                    });
                    parameters.Add("@ChargeRevisionId", objData.ChargeRevisionId);
                    parameters.Add("@ApplicationCode", objData.ApplicationCode);
                    parameters.Add("@InvoiceId", objData.InvoiceId);
                    parameters.Add("@RequestedRemarks", objData.RequestedRemarks);
                    parameters.Add("@CreatedBy", objData.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string,long)> CheckOnPPChargeRevisionRequest(long ApplicationCode, long InvoiceId, string Query)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            long ChargeRevisionId = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(); 
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@InvoiceId", InvoiceId);
                    parameters.Add("@Query", Query);
                    parameters.Add("@ReturnChargeRevisionId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryAsync("CheckOnPPChargeRevisionRequest", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message"); 
                    ChargeRevisionId = parameters.Get<long>("@ReturnChargeRevisionId");
                    return (ReturnValue, ReturnMessage, ChargeRevisionId);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), ChargeRevisionId);
            }
        }
        public async Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetRequestedList(long UserId)
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", UserId);
                    parameters.Add("@Query", "Requested_List_By_UserId");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
                        ListOfData = table1.ToList();
                        if (table1.Count() > 0)
                        {
                            var table2 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionDetails>();
                            ListOfData.ForEach(x => x.ChargeRevisionDetails = table2.Where(y => y.ChargeRevisionId == x.ChargeRevisionId).ToList());
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetListByAssignedUser(long UserId)
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", UserId);
                    parameters.Add("@Query", "Get_List_By_Assigned_UserId");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
                        ListOfData = table1.ToList();
                        if (table1.Count() > 0)
                        {
                            var table2 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionDetails>();
                            ListOfData.ForEach(x => x.ChargeRevisionDetails = table2.Where(y => y.ChargeRevisionId == x.ChargeRevisionId).ToList());
                        }
                    }
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> ChargeRevisionReport()
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "Report");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
                        ListOfData = table1.ToList();
                        if (table1.Count() > 0)
                        {
                            var table2 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionDetails>();
                            ListOfData.ForEach(x => x.ChargeRevisionDetails = table2.Where(y => y.ChargeRevisionId == x.ChargeRevisionId).ToList());
                        }
                    }
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(Domain.Entities.ChargeRevision.ChargeRevisionRequest, int, string)> GetChargeRevisionRequestById(long ChargeRevisionId)
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ChargeRevisionId", ChargeRevisionId);
                    parameters.Add("@Query", "GetChargeRevisionRequestById");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
                        ListOfData = table1.ToList();
                        if (table1.Count() > 0)
                        {
                            var table2 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionDetails>();
                            ListOfData.ForEach(x => x.ChargeRevisionDetails = table2.Where(y => y.ChargeRevisionId == x.ChargeRevisionId).ToList());
                        }
                    }
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetCRCListForSchedule(long UserId)
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", UserId);
                    parameters.Add("@Query", "GetListForCRCSchedule");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
                        ListOfData = table1.ToList(); 
                    }
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(IEnumerable<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> GetChargeRevisionRequests()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 400);
                    var data = await connection.QueryAsync("SP_GetChargeRevisionRequest", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        var NData = data.ToList();
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.ChargeRevision.ChargeRevisionRequest
                            {
                                RowNo = NData.IndexOf(row) + 1,
                                OfficeName = row.OfficeName,
                                BulkWaterSupply = row.BulkWaterSupply,
                                Industry = row.Industry,
                                Infrastructure = row.Infrastructure,
                                Mining = row.Mining,
                                ColumnTotal = row.ColumnTotal,
                                OfficeId = row.OfficeId
                            }).ToList();
                    }
                    connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }

        public async Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>, int, string)> ChargeRevisionReportByAppTypeCode(long ApplicationTypeCode, int OfficeID,string Query)
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionRequest> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppTypeCode", ApplicationTypeCode);
                    parameters.Add("@OfficeID", OfficeID);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertChargeRevision", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionRequest>();
                        ListOfData = table1.ToList();
                        if (table1.Count() > 0)
                        {
                            var table2 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionDetails>();
                            ListOfData.ForEach(x => x.ChargeRevisionDetails = table2.Where(y => y.ChargeRevisionId == x.ChargeRevisionId).ToList());
                        }
                    }
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }


        public async Task<(int, string)> UpsertCRCSchedule(Domain.Entities.ChargeRevision.CRCSchedule objSchedule,string Query)
        { 
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                objSchedule.MeetingId = objSchedule.MeetingId +  objSchedule.MeetingIdType;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ScheduleDate", objSchedule.ScheduleDate);
                    parameters.Add("@ScheduleTime", objSchedule.ScheduleTime);
                    parameters.Add("@MeetingId", objSchedule.MeetingId);
                    parameters.Add("@MeetingLink", objSchedule.MeetingLink);
                    parameters.Add("@MeetingPassword", objSchedule.MeetingPassword);
                    parameters.Add("@CCMail", objSchedule.CCMail);
                    parameters.Add("@Remarks", objSchedule.Remarks);
                    parameters.Add("@CreatedBy", objSchedule.CreatedBy);
                    parameters.Add("@CommitteeJsonData", objSchedule.hdnCommitteeJsonData);
                    parameters.Add("@hdnJsonData", objSchedule.hdnJsonData);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertCRCSchedule", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.ChargeRevision.ChargeRevisionForReport>, int, string)> GetChargeRevisionForReport(string JsonData, string Query)
        {
            List<Domain.Entities.ChargeRevision.ChargeRevisionForReport> ListOfData = new List<Domain.Entities.ChargeRevision.ChargeRevisionForReport>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@hdnJsonData", JsonData); 
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertCRCSchedule", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.ChargeRevisionForReport>();
                        ListOfData = table1.ToList();
                    } 
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(Domain.Entities.ChargeRevision.CRCSchedule, int, string)> GetCRCScheduleByChargeRevisionId(long ChargeRevisionId)
        {
            List<Domain.Entities.ChargeRevision.CRCSchedule> ListOfData = new List<Domain.Entities.ChargeRevision.CRCSchedule>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@CRId", ChargeRevisionId);
                    parameters.Add("@Query", "GET_CRC_SCHEDULE_BY_CHARGE_REVISION_ID");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertCRCSchedule", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var table1 = await data.ReadAsync<Domain.Entities.ChargeRevision.CRCSchedule>();
                        ListOfData = table1.ToList();
                        if (table1.Count() > 0)
                        {
                            var table2 = await data.ReadAsync<Domain.Entities.ChargeRevision.CRCScheduleCommittee>();
                            ListOfData.ForEach(x => x.ListCRCCommittee = table2.Where(y => y.CRCScheduleId == x.CRCScheduleId).ToList());
                        }
                    }
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfData.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> CancelMeeting(long UserId, long ChargeRevisionId, string ReasonForCancel)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@CreatedBy", UserId);
                    parameters.Add("@CRId", ChargeRevisionId);
                    parameters.Add("@ReasonForCancel", ReasonForCancel);
                    parameters.Add("@Query", "CRC_CANCEL");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryMultipleAsync("UpsertCRCSchedule", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                     ReturnValue = parameters.Get<int>("@OutputID");
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> UpsertCommitteeDecision(Domain.Entities.ChargeRevision.CRCCommitteeDecision objData, string Query)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters(); 
                    parameters.Add("@ChargeRevisionId", objData.ChargeRevisionId);
                    parameters.Add("@ApplicationCode", objData.ApplicationCode); 
                    parameters.Add("@CRCScheduleId", objData.CRCScheduleId); 
                    parameters.Add("@CommitteeDeliberations", objData.CommitteeDeliberations);
                    parameters.Add("@CommitteeFilePath", objData.CommitteeFilePath);
                    parameters.Add("@CommitteeRecommendation", objData.CommitteeRecommendation);
                    parameters.Add("@CreatedBy", objData.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryAsync("UpsertCommitteeDecision", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(Domain.Entities.ChargeRevision.CRCCommitteeDecision, int, string)> GetCommitteeDecisionByChargeRevisionId(long ChargeRevisionId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.ChargeRevision.CRCCommitteeDecision> ListOfData = new List<Domain.Entities.ChargeRevision.CRCCommitteeDecision>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 400);
                    var data = await connection.QueryAsync("SP_GetChargeRevisionRequest", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        var NData = data.ToList();
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.ChargeRevision.CRCCommitteeDecision
                            {
                                ChargeRevisionId = NData.IndexOf(row) + 1,
                                
                            }).ToList();
                    }
                    connection.Close();
                    return (ListOfData.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, ex.Message);
            }
        }
    }
}
