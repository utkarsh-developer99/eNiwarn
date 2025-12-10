using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Infrastructure.Interface.Grievance;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static eNiwarn.Domain.Entities.Common.EnumComman;

namespace eNiwarn.Infrastructure.Data.DataAccess.Grievance
{
    public class GrievanceActionHistoryBLL : IGrievanceAction
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public GrievanceActionHistoryBLL(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetListForToUserID(long ToUserID, 
            Domain.Entities.Common.EnumComman.GrievanceAction enm_GrievanceAction = Domain.Entities.Common.EnumComman.GrievanceAction.NotDefined)
        {
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceActionHistory = new List<Domain.Entities.Grievance.GrievanceAction>();
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceActionHistoryTemp = null;
            List<Domain.Entities.Grievance.Grievance> list_Grievance = new List<Domain.Entities.Grievance.Grievance>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intToUserID", ToUserID, DbType.String);
                   
                    switch (enm_GrievanceAction)
                    {
                        case GrievanceAction.ForwardToConcerningOfficer:
                            parameters.Add("@intActionID", 1, DbType.String);
                            break;
                        case GrievanceAction.ForwardToNICTeam:
                            parameters.Add("@intActionID", 2, DbType.String);
                            break;
                        case GrievanceAction.ReplyToApplicant:
                            parameters.Add("@intActionID", 3, DbType.String);
                            break;
                        case GrievanceAction.Escalated:
                            parameters.Add("@intActionID", 4, DbType.String);
                            break;



                    }
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_ToUserID", DbType.String);
                    var Datas = await connection.QueryMultipleAsync("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);
                    while (!Datas.IsConsumed)
                    {
                        if (!Datas.IsConsumed)
                        {
                            list_GrievanceActionHistoryTemp = (List<Domain.Entities.Grievance.GrievanceAction>)await Datas.ReadAsync<Domain.Entities.Grievance.GrievanceAction>();
                            list_Grievance = (List<Domain.Entities.Grievance.Grievance>)await Datas.ReadAsync<Domain.Entities.Grievance.Grievance>();
                            foreach (Domain.Entities.Grievance.GrievanceAction obj in list_GrievanceActionHistoryTemp)
                            {
                                var a = list_Grievance.Where(x => x.GrievanceRefNumber == obj.GrievanceRefNumber).First();
                                obj.Grievance = (Domain.Entities.Grievance.Grievance)a;
                                list_GrievanceActionHistory.Add(obj);
                            }

                        }
                    }
                    Datas.Dispose();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceActionHistory, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceActionHistory, 0, ex.Message);
            }
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetPendingList(int ToUserID)
        {
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceAction = new List<Domain.Entities.Grievance.GrievanceAction>();
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceGrievanceAction = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intToUserID", ToUserID, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetPendingList", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceGrievanceAction = new Domain.Entities.Grievance.GrievanceAction();
                            obj_GrievanceGrievanceAction.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceGrievanceAction.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceGrievanceAction.ParentID = item.ParentID;
                            obj_GrievanceGrievanceAction.FromUserID = item.FromUserID;
                            obj_GrievanceGrievanceAction.ToUserID = item.ToUserID;
                            obj_GrievanceGrievanceAction.ForwardTo = item.ForwardTo;
                            obj_GrievanceGrievanceAction.Remarks = item.Remarks.ToString();
                            obj_GrievanceGrievanceAction.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ActionFinish = item.ActionFinish;
                            obj_GrievanceGrievanceAction.Action = item.Action;
                            obj_GrievanceGrievanceAction.CreatedOnEx = Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceGrievanceAction.CreatedOn = Convert.ToDateTime(item.CreatedOn);


                            obj_GrievanceGrievanceAction.CreatedBy = item.CreatedBy;
                            obj_GrievanceGrievanceAction.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceGrievanceAction.ModifiedBy = item.ModifiedBy;
                            list_GrievanceAction.Add(obj_GrievanceGrievanceAction);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceAction, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceAction, 0, ex.Message);
            }
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetActionTakenList(int ToUserID)
        {
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceAction = new List<Domain.Entities.Grievance.GrievanceAction>();
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceGrievanceAction = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intToUserID", ToUserID, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetActionTakenList", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceGrievanceAction = new Domain.Entities.Grievance.GrievanceAction();
                            obj_GrievanceGrievanceAction.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceGrievanceAction.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceGrievanceAction.ParentID = item.ParentID;
                            obj_GrievanceGrievanceAction.FromUserID = item.FromUserID;
                            obj_GrievanceGrievanceAction.ToUserID = item.ToUserID;
                            obj_GrievanceGrievanceAction.ForwardTo = item.ForwardTo;
                            obj_GrievanceGrievanceAction.Remarks = item.Remarks.ToString();
                            obj_GrievanceGrievanceAction.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ActionFinish = item.ActionFinish;
                            obj_GrievanceGrievanceAction.Action = item.Action;
                            obj_GrievanceGrievanceAction.CreatedOnEx = Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceGrievanceAction.CreatedOn = Convert.ToDateTime(item.CreatedOn);


                            obj_GrievanceGrievanceAction.CreatedBy = item.CreatedBy;
                            obj_GrievanceGrievanceAction.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceGrievanceAction.ModifiedBy = item.ModifiedBy;
                            obj_GrievanceGrievanceAction.FromUserName = item.FromUserName.ToString();
                            obj_GrievanceGrievanceAction.ToUserName = item.ToUserName.ToString();
                            obj_GrievanceGrievanceAction.ForwardUserName = item.ForwardUserName.ToString();
                            list_GrievanceAction.Add(obj_GrievanceGrievanceAction);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceAction, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceAction, 0, ex.Message);
            }
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetTrack(string GrievanceRefNumber)
        {
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceAction = new List<Domain.Entities.Grievance.GrievanceAction>();
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceGrievanceAction = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strGrievanceRefNumber", GrievanceRefNumber, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetTrack", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceGrievanceAction = new Domain.Entities.Grievance.GrievanceAction();
                            obj_GrievanceGrievanceAction.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceGrievanceAction.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceGrievanceAction.ParentID = item.ParentID;
                            obj_GrievanceGrievanceAction.FromUserID = item.FromUserID;
                            obj_GrievanceGrievanceAction.ToUserID = item.ToUserID;
                            obj_GrievanceGrievanceAction.ForwardTo = item.ForwardTo;
                            obj_GrievanceGrievanceAction.Remarks = item.Remarks.ToString();
                            obj_GrievanceGrievanceAction.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ActionFinish = item.ActionFinish;
                            obj_GrievanceGrievanceAction.Action = item.Action;
                            obj_GrievanceGrievanceAction.CreatedOnEx = Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceGrievanceAction.CreatedOn = Convert.ToDateTime(item.CreatedOn);


                            obj_GrievanceGrievanceAction.CreatedBy = item.CreatedBy;
                            obj_GrievanceGrievanceAction.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceGrievanceAction.ModifiedBy = item.ModifiedBy;
                            obj_GrievanceGrievanceAction.FromUserName = item.FromUserName.ToString();
                            obj_GrievanceGrievanceAction.ToUserName = item.ToUserName.ToString();
                            obj_GrievanceGrievanceAction.ForwardUserName = item.ForwardUserName.ToString();
                            list_GrievanceAction.Add(obj_GrievanceGrievanceAction);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceAction, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceAction, 0, ex.Message);
            }
        }
        public async Task<(Domain.Entities.Grievance.GrievanceAction, int, string)> PopulateGrievanceActionHistory(string GrievanceRefNumber, long ToUserID)
        {
       

            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceActionHistory = new List<Domain.Entities.Grievance.GrievanceAction>();
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceActionHistoryTemp = null;
            List<Domain.Entities.Grievance.Grievance> list_Grievance = new List<Domain.Entities.Grievance.Grievance>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intToUserID", ToUserID, DbType.String);
                   
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_ToUserID_ActionStatus", DbType.String);
                    var Datas = await connection.QueryMultipleAsync("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);
                    while (!Datas.IsConsumed)
                    {
                        if (!Datas.IsConsumed)
                        {
                            list_GrievanceActionHistoryTemp = (List<Domain.Entities.Grievance.GrievanceAction>)await Datas.ReadAsync<Domain.Entities.Grievance.GrievanceAction>();
                            list_Grievance = (List<Domain.Entities.Grievance.Grievance>)await Datas.ReadAsync<Domain.Entities.Grievance.Grievance>();
                            foreach (Domain.Entities.Grievance.GrievanceAction obj in list_GrievanceActionHistoryTemp)
                            {
                                var a = list_Grievance.Where(x => x.GrievanceRefNumber == obj.GrievanceRefNumber).First();
                                obj.Grievance = (Domain.Entities.Grievance.Grievance)a;
                                list_GrievanceActionHistory.Add(obj);
                            }

                        }
                    }
                    Datas.Dispose();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceActionHistory.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceActionHistory.FirstOrDefault(), 0, ex.Message);
            }
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceActionStatus>, int, string)> GetAllActionStatus(eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo enm_GrievanceStatus = eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo.NotDefined)
        {
            List<Domain.Entities.Grievance.GrievanceActionStatus> list_Grievance = new List<Domain.Entities.Grievance.GrievanceActionStatus>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                   // parameters.Add("@bIsActive", 1, DbType.String, direction: ParameterDirection.Input);
                    switch (enm_GrievanceStatus)
                    {
                        case eNiwarn.Domain.Entities.Common.EnumComman.FlagYesNo.Yes:
                            parameters.Add("@bIsActive", 1, DbType.String, direction: ParameterDirection.Input);
                            break;
                        case FlagYesNo.No:
                            parameters.Add("@bIsActive", 0, DbType.String, direction: ParameterDirection.Input);
                            break;
                    }

                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "Get_Data", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_GrievanceActionStatus", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Grievance.GrievanceActionStatus obj_Grievance = new Domain.Entities.Grievance.GrievanceActionStatus();
                            obj_Grievance.ActionID = Convert.ToInt16(item.ActionID.ToString());
                            obj_Grievance.ActionDesc = item.ActionDesc.ToString();
                            switch (item.IsActive)
                            {
                                case true:
                                    obj_Grievance.IsActive = FlagYesNo.Yes;
                                    break;
                                case false:
                                    obj_Grievance.IsActive = FlagYesNo.No;
                                    break;
                                default:
                                    obj_Grievance.IsActive = FlagYesNo.Yes;
                                    break;
                            }


                            obj_Grievance.CreatedBy = Convert.ToInt64(item.CreatedBy);
                            obj_Grievance.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            list_Grievance.Add(obj_Grievance);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_Grievance, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_Grievance, 0, ex.Message);
            }
        }

        public async Task<(int, string)> Submit(Domain.Entities.Grievance.GrievanceAction obj_GrievanceActionHistory,string strQuery)
        {
            try
            {
                string ReturnMessage = "";
                long bintResponseCode = 0;
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    int? int_ActionID=null;
                    connection.Open();
                    switch (obj_GrievanceActionHistory.Action)
                    {
                        case GrievanceAction.ForwardToConcerningOfficer:
                            int_ActionID = 1;
                            break;
                        case GrievanceAction.ForwardToNICTeam:
                            int_ActionID = 2;
                            break;
                        case GrievanceAction.ReplyToApplicant:
                            int_ActionID = 3;
                            break;
                        case GrievanceAction.Escalated:
                            int_ActionID = 4;
                            break;
                        case GrievanceAction.ReplyQuery:
                            int_ActionID = 5;
                            break;
                        default:
                            int_ActionID = null;
                            break;

                    }
                    var parameters = new DynamicParameters(new
                    {
                        strGrievanceRefNumber = obj_GrievanceActionHistory.GrievanceRefNumber,
                        intActionHistoryID = obj_GrievanceActionHistory.ActionHistoryID,
                        intCreatedBy = obj_GrievanceActionHistory.CreatedBy,
                        strRemarks = obj_GrievanceActionHistory.Remarks,
                        strExternalFileName = obj_GrievanceActionHistory.ExternalFileName,
                        strInternalFileName = obj_GrievanceActionHistory.InternalFileName,
                        intActionID = int_ActionID,

                    });
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", strQuery, DbType.String);
                    await connection.QueryAsync(sql: "sp_GrievanceAction", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message);
            }
        }
        public async Task<(int QueriesResponseReceived, int QueriesResponseNotReceived, int QueriesResponseSend, int QueriesResponseNotSend)> GetQueryDashboardAsync(int officerUserId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@intCreatedBy", officerUserId);
                    parameters.Add("@strQuery", "GET_QUERY_DASHBOARD");

                    var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "sp_GrievanceAction",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return (

                        QueriesResponseReceived: result?.QueriesResponseReceived ?? 0,
                        QueriesResponseNotReceived: result?.QueriesResponseNotReceived ?? 0,
                          QueriesResponseSend: result?.QueriesResponseSend ?? 0,
                            QueriesResponseNotSend: result?.QueriesResponseNotSend ?? 0
                    );

                }
            }
            catch (Exception ex)
            {
                return (0, 0, 0, 0);
            }
        }
        public async Task<int> GetPendingCount(int officerUserId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@intCreatedBy", officerUserId);
                    parameters.Add("@strQuery", "GetPendingCount");

                    var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "sp_GrievanceAction",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return (

                         result?.PendingCount ?? 0
                    );

                }
            }
            catch (Exception ex)
            {
                return ( -1);
            }
        }

        
        public async Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetGrievanceQueryList(int intUserID)
        {
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceQueryViewModel = null;
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceQueryViewModel = new List<Domain.Entities.Grievance.GrievanceAction>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@intCreatedBy", intUserID, DbType.String, direction: ParameterDirection.Input);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GET_QUERY_LIST", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceQueryViewModel = new Domain.Entities.Grievance.GrievanceAction();                            
                            obj_GrievanceQueryViewModel.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceQueryViewModel.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceQueryViewModel.ParentID = item.ParentID;
                            obj_GrievanceQueryViewModel.FromUserID = item.FromUserID;
                            obj_GrievanceQueryViewModel.ToUserID = item.ToUserID;
                            obj_GrievanceQueryViewModel.ForwardTo = item.ForwardTo;
                            obj_GrievanceQueryViewModel.Remarks = item.Remarks.ToString();
                            obj_GrievanceQueryViewModel.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceQueryViewModel.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceQueryViewModel.ActionFinish = item.ActionFinish;
                            obj_GrievanceQueryViewModel.Action = item.Action;
                            obj_GrievanceQueryViewModel.CreatedOnEx =Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceQueryViewModel.CreatedOn = Convert.ToDateTime(item.CreatedOn);

                            
                            obj_GrievanceQueryViewModel.CreatedBy = item.CreatedBy;
                            obj_GrievanceQueryViewModel.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceQueryViewModel.ModifiedBy = item.ModifiedBy;
                            list_GrievanceQueryViewModel.Add(obj_GrievanceQueryViewModel);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceQueryViewModel, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceQueryViewModel, 0, ex.Message);
            }
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceAction>, int, string)> GetResponseReceivedList(int intUserID)
        {
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceGrievanceAction = null;
            List<Domain.Entities.Grievance.GrievanceAction> list_GrievanceAction = new List<Domain.Entities.Grievance.GrievanceAction>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@intCreatedBy", intUserID, DbType.String, direction: ParameterDirection.Input);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetResponseReceivedList", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceGrievanceAction = new Domain.Entities.Grievance.GrievanceAction();
                            obj_GrievanceGrievanceAction.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceGrievanceAction.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceGrievanceAction.ParentID = item.ParentID;
                            obj_GrievanceGrievanceAction.FromUserID = item.FromUserID;
                            obj_GrievanceGrievanceAction.ToUserID = item.ToUserID;
                            obj_GrievanceGrievanceAction.ForwardTo = item.ForwardTo;
                            obj_GrievanceGrievanceAction.Remarks = item.Remarks.ToString();
                            obj_GrievanceGrievanceAction.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceGrievanceAction.ActionFinish = item.ActionFinish;
                            obj_GrievanceGrievanceAction.Action = item.Action;
                            obj_GrievanceGrievanceAction.CreatedOnEx = Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceGrievanceAction.CreatedOn = Convert.ToDateTime(item.CreatedOn);


                            obj_GrievanceGrievanceAction.CreatedBy = item.CreatedBy;
                            obj_GrievanceGrievanceAction.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceGrievanceAction.ModifiedBy = item.ModifiedBy;
                            list_GrievanceAction.Add(obj_GrievanceGrievanceAction);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceAction, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceAction, 0, ex.Message);
            }
        }
        public async Task<(Domain.Entities.Grievance.GrievanceAction, int, string)> GetResponseDetails(string GrievanceRefNumber,int ActionID)
        {
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceAction = null;           
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@strGrievanceRefNumber", GrievanceRefNumber, DbType.String, direction: ParameterDirection.Input);
                    parameters.Add("@intActionHistoryID", ActionID, DbType.String, direction: ParameterDirection.Input);
                  
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetResponseDetails", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceAction = new Domain.Entities.Grievance.GrievanceAction();
                            obj_GrievanceAction.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceAction.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceAction.ParentID = item.ParentID;
                            obj_GrievanceAction.FromUserID = item.FromUserID;
                            obj_GrievanceAction.ToUserID = item.ToUserID;
                            obj_GrievanceAction.ForwardTo = item.ForwardTo;
                            obj_GrievanceAction.Remarks = item.Remarks.ToString();
                            obj_GrievanceAction.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceAction.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceAction.ActionFinish = item.ActionFinish;
                            obj_GrievanceAction.Action = item.Action;
                            obj_GrievanceAction.CreatedOnEx = Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceAction.CreatedOn = Convert.ToDateTime(item.CreatedOn);


                            obj_GrievanceAction.CreatedBy = item.CreatedBy;
                            obj_GrievanceAction.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceAction.ModifiedBy = item.ModifiedBy;
                           // list_GrievanceQueryViewModel.Add(obj_GrievanceQueryViewModel);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (obj_GrievanceAction, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (obj_GrievanceAction, 0, ex.Message);
            }
        }
        public async Task<(Domain.Entities.Grievance.GrievanceAction, int, string)> GetClosedGrievance(string GrievanceRefNumber)
        {
            Domain.Entities.Grievance.GrievanceAction obj_GrievanceAction = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@strGrievanceRefNumber", GrievanceRefNumber, DbType.String, direction: ParameterDirection.Input);        
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetClosedGrievance", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceAction>("sp_GrievanceAction", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceAction = new Domain.Entities.Grievance.GrievanceAction();
                            obj_GrievanceAction.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceAction.ActionHistoryID = item.ActionHistoryID;
                            obj_GrievanceAction.ParentID = item.ParentID;
                            obj_GrievanceAction.FromUserID = item.FromUserID;
                            obj_GrievanceAction.ToUserID = item.ToUserID;
                            obj_GrievanceAction.ForwardTo = item.ForwardTo;
                            obj_GrievanceAction.Remarks = item.Remarks.ToString();
                            obj_GrievanceAction.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceAction.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceAction.ActionFinish = item.ActionFinish;
                            obj_GrievanceAction.Action = item.Action;
                            obj_GrievanceAction.CreatedOnEx = Convert.ToDateTime(item.CreatedOnEx);
                            obj_GrievanceAction.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            obj_GrievanceAction.CreatedBy = item.CreatedBy;
                            obj_GrievanceAction.ModifiedOn = item.ModifiedOn;
                            obj_GrievanceAction.ModifiedBy = item.ModifiedBy;
                          
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (obj_GrievanceAction, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (obj_GrievanceAction, 0, ex.Message);
            }
        }

        
    }
}
