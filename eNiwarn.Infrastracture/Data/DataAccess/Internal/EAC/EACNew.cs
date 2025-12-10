using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.EAC;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal.EACDetails;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static eNiwarn.Domain.Base.Comman;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.EAC
{
    public class EACNew : IEACNew
    {

        private readonly DapperApplicationContext _dapperApplicationContext;
        public EACNew(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<ApplicationBasicDetails> SP_IN_EAC_Schedule(ApplicationBasicDetails entity)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                    });

                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@EAC_ScheduleID", entity.EAC_Schedule.EAC_ScheduleID, DbType.Int64);
                    parameters.Add("@EAC_ID", entity.EAC_Details.EAC_ID, DbType.Int64);
                    parameters.Add("@EAC_ActionHistoryID", entity.EAC_Schedule.EAC_ActionHistoryID, DbType.Int64);
                    if (entity.EAC_ActionHistory.EAC_ActionID == 0)
                    {
                        parameters.Add("@EAC_Date", entity.EAC_Schedule.EAC_Date, DbType.DateTime);
                    }

                    parameters.Add("@EAC_TimeSlotID", entity.EAC_Schedule.EAC_TimeSlotID, DbType.Int32);
                    parameters.Add("@Email_Content", entity.EAC_Schedule.Email_Content, DbType.String);
                    parameters.Add("@WebexLink", entity.EAC_Schedule.WebexLink, DbType.String);
                    parameters.Add("@EAC_No", entity.EAC_Schedule.EAC_No, DbType.String);

                    parameters.Add("@EAC_MeetingTypeModeCode", entity.EAC_Schedule.EAC_MeetingModeTypeCode, DbType.String);

                    parameters.Add("@EAC_MeetingNo", entity.EAC_Schedule.EAC_MeetingNo, DbType.String);
                    parameters.Add("@EmailBCC", entity.EAC_Schedule.EmailBCC, DbType.String);
                    parameters.Add("@EAC_MeetingPassword", entity.EAC_Schedule.EAC_MeetingPassword, DbType.String);
                    parameters.Add("@isAccepted", entity.EAC_Schedule.isAccepted, DbType.Boolean);
                    parameters.Add("@EAC_ActionHistoryID_ACC", entity.EAC_Schedule.EAC_ActionHistoryID_ACC, DbType.Int64);
                    parameters.Add("@EAC_ActionID", entity.EAC_ActionHistory.EAC_ActionID, DbType.Int64);
                    parameters.Add("@isActive", entity.EAC_Schedule.isActive, DbType.Boolean);
                    parameters.Add("@CreatedBy", entity.EAC_Schedule.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", entity.EAC_Schedule.Query, DbType.String);
                    parameters.Add("@Remarks", entity.EAC_ActionHistory.Remarks, DbType.String);
                    parameters.Add("@ByPassRescheduleCount", entity.EAC_Schedule.ByPassRescheduleCount);
                    await connection.ExecuteAsync(sql: "SP_IN_EAC_Schedule", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {

                throw;
            }
            return entity;
        }

        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_ListForm(Int64 ApplicationCode, Int32 UserId, Int32 RoleId, Int32 ActionId, string Query, DateTime? EAC_Date, Int32? EAC_TypeCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@bintUserID", UserId, DbType.Int32);
                    parameters.Add("@bintRoleId", RoleId, DbType.Int32);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@EAC_Date", EAC_Date, DbType.DateTime);
                    parameters.Add("@EAC_TypeCode", EAC_TypeCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);
                            applicationBasicDetails.IsEAC = Convert.ToBoolean(item.IsEAC);
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            applicationBasicDetails.EAC_Types.EAC_Type = item.EAC_Type;
                            applicationBasicDetails.EAC_ActionHistory.Remarks = item.Remarks;
                            applicationBasicDetails.EAC_Details.EAC_Date = Convert.ToDateTime(item.EAC_Date);
                            applicationBasicDetails.EAC_Details.EAC_ID = item.EAC_ID;
                            applicationBasicDetails.EAC_Details.EAC_Position = item.EAC_Position;
                            applicationBasicDetails.EAC_Schedule.TimeSlot = item.TimeSlot;
                            applicationBasicDetails.InternalUserId = Convert.ToString(item.InternalUserId);
                            applicationBasicDetails.EAC_Schedule.ButtionAction = Convert.ToInt32(item.ButtionAction);
                            applicationBasicDetails.EAC_Schedule.Email_Content = Convert.ToString(item.Email_Content);
                            applicationBasicDetails.EAC_Schedule.WebexLink = Convert.ToString(item.WebexLink);
                            applicationBasicDetails.EAC_Schedule.EmailSentDate = Convert.ToDateTime(item.EACEmailSentDate);
                            applicationBasicDetails.EAC_Schedule.NewScheduleDate = Convert.ToDateTime(item.NewScheduleDate);
                            applicationBasicDetails.EAC_Schedule.EAC_Date = Convert.ToDateTime(item.EAC_ScheduleDate);
                            applicationBasicDetails.EAC_Details.EAC_Count = Convert.ToInt32(item.EAC_Count);
                            applicationBasicDetails.EAC_Details.EAC_OnLine = Convert.ToInt32(item.EAC_OnLine);
                            applicationBasicDetails.EAC_Details.EAC_OffLine = Convert.ToInt32(item.EAC_OffLine);
                            applicationBasicDetails.EAC_Details.RR_DateSubmitted = Convert.ToDateTime(item.RR_DateSubmitted);
                            applicationBasicDetails.EAC_Details.Actions = Convert.ToString(item.Actions); 
                            applicationBasicDetails.EAC_Details.RR_PP_Remarks = Convert.ToString(item.RR_PP_Remarks);
                            applicationBasicDetails.EAC_Details.EAC_MoM_FilePath = Convert.ToString(item.EAC_MoM_FilePath);

                            applicationBasicDetails.EAC_ActionHistory.EAC_StageID = Convert.ToInt32(item.EAC_StageID);
                            applicationBasicDetails.EAC_ActionHistory.EAC_ActionID = Convert.ToInt32(item.EAC_ActionID);
                            applicationBasicDetails.EAC_ActionHistory.RRCount = Convert.ToInt32(item.RRCount);
                            applicationBasicDetails.EAC_ActionHistory.LastActionDate = Convert.ToDateTime(item.LastActionDate);
                            applicationBasicDetails.EAC_Details.RR_PP_RevisedReportSubmitDate = Convert.ToDateTime(item.RR_PP_RevisedReportSubmitDate);
                            applicationBasicDetails.EAC_Details.RRStatus = Convert.ToString(item.RRStatus);
                            applicationBasicDetails.InternalTOUserName = Convert.ToString(item.UserName);
                            applicationBasicDetails.EAC_Details.RR_PP_RevisedReportFilePath = Convert.ToString(item.RR_PP_RevisedReportFilePath);
                            applicationBasicDetails.EAC_Action = item.LatestEACActionID;
                            applicationBasicDetails.EAC_Schedule.EmailBCC = item.EmailBCC;
                            applicationBasicDetails.EAC_Details.RAD_IsValid = Convert.ToBoolean(item.RAD_IsValid);
                            applicationBasicDetails.EAC_Details.RAD_IsValidDate = Convert.ToDateTime(item.RAD_IsValidDate);
                            dataList.Add(applicationBasicDetails);
                        }

                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<ApplicationBasicDetails> sp_IN_EAC_ListFormDetail(Int64 ApplicationCode, Int32 UserId, Int32 RoleId, Int32 ActionId, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@bintUserID", UserId, DbType.Int32);
                    parameters.Add("@bintRoleId", RoleId, DbType.Int32);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data.AsEnumerable())
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationTypeCode = item.ApplicationTypeCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            //applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);

                            // anil add this items
                            applicationBasicDetails.EAC_Details.IsQuantumChange = item.IsQuantumChange ?? false;
                            //applicationBasicDetails.EAC_Details.IsQuantumChange =  (item.IsQuantumChange);
                            applicationBasicDetails.EAC_Details.QuantumChangeRemarks = Convert.ToString(item.QuantumChangeRemarks);
                            applicationBasicDetails.EAC_Details.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.EAC_Details.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);
                            applicationBasicDetails.EAC_Details.DeWateringQuantumKLD = Convert.ToDecimal(item.DeWateringQuantumKLD);
                            applicationBasicDetails.EAC_Details.DeWateringQuantumKLY = Convert.ToDecimal(item.DeWateringQuantumKLY);
                            applicationBasicDetails.EAC_Details.SwimmingPoolQuantumKLD = Convert.ToDecimal(item.SwimmingPoolQuantumKLD);
                            applicationBasicDetails.EAC_Details.SwimmingPoolQuantumKLY = Convert.ToDecimal(item.SwimmingPoolQuantumKLY);
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            applicationBasicDetails.EAC_Types.EAC_Type = item.EAC_Type;
                            applicationBasicDetails.IsEAC = Convert.ToBoolean(item.IsEAC);
                            applicationBasicDetails.EAC_Details.Actions = item.Actions;
                            applicationBasicDetails.EAC_Details.EAC_ID = item.EAC_ID;
                            applicationBasicDetails.EAC_Details.EAC_Position = item.EAC_Position;
                            applicationBasicDetails.EAC_Details.EAC_Date = Convert.ToDateTime(item.EAC_Date);
                            applicationBasicDetails.EAC_Details.RR_DateSubmitted = Convert.ToDateTime(item.RR_DateSubmitted);
                            applicationBasicDetails.EAC_Schedule.EmailSentDate = Convert.ToDateTime(item.EACEmailSentDate);
                            applicationBasicDetails.EAC_Schedule.EAC_Date = Convert.ToDateTime(item.EAC_ScheduleDate);
                            applicationBasicDetails.EAC_Schedule.TimeSlot = item.TimeSlot;
                            applicationBasicDetails.EAC_Schedule.EAC_MeetingModeTypeCode = Convert.ToInt32(item.EAC_MeetingTypeCode);
                            applicationBasicDetails.EAC_Schedule.ButtionAction = Convert.ToInt32(item.ButtionAction);
                            applicationBasicDetails.EAC_Schedule.Email_Content = Convert.ToString(item.Email_Content);
                            applicationBasicDetails.EAC_Schedule.WebexLink = Convert.ToString(item.WebexLink);
                            applicationBasicDetails.EAC_Schedule.EAC_No = item.EAC_No;
                            applicationBasicDetails.EAC_Schedule.EAC_MeetingNo = item.EAC_MeetingNo;
                            applicationBasicDetails.EAC_Schedule.EAC_MeetingPassword = item.EAC_MeetingPassword;
                            applicationBasicDetails.InternalTOUserName = Convert.ToString(item.UserName);
                            applicationBasicDetails.InternalUserId = Convert.ToString(item.InternalUserId);
                            applicationBasicDetails.EAC_Details.EAC_Count = Convert.ToInt32(item.EAC_Count);
                            applicationBasicDetails.EAC_ActionHistory.EAC_StageID = Convert.ToInt32(item.EAC_StageID);
                            applicationBasicDetails.EAC_ActionHistory.Remarks = item.Remarks;
                            applicationBasicDetails.states.StateCode = item.StateCode;
                            applicationBasicDetails.FullPath = item.FullPath;
                            applicationBasicDetails.PPUserEmail = item.PPUserEmail;
                            applicationBasicDetails.EAC_Schedule.OnlineEACCount = item.OnlineEACCount;
                            applicationBasicDetails.EAC_Schedule.OfflineEacCount = item.OfflineEacCount;
                            applicationBasicDetails.EAC_Schedule.EmailBCC = item.EmailBCC;
                            applicationBasicDetails.EAC_Action = item.LatestEACActionID;
                            applicationBasicDetails.EAC_Details.RR_PP_RevisedReportFilePath = Convert.ToString(item.RR_PP_RevisedReportFilePath);
                            applicationBasicDetails.EAC_Details.RR_PP_Remarks = Convert.ToString(item.RR_PP_Remarks);
                            applicationBasicDetails.EAC_Details.RAD_IsValid = Convert.ToBoolean(item.RAD_IsValid);
                            applicationBasicDetails.EAC_Details.RAD_IsValidDate = Convert.ToDateTime(item.RAD_IsValidDate);
                            applicationBasicDetails.EAC_Action = Convert.ToInt32(item.EAC_Action);
                            dataList.Add(applicationBasicDetails);
                        }

                    }



                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<ApplicationBasicDetails> SP_IN_EAC_Decision(ApplicationBasicDetails entity)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                    });

                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@EAC_ID", entity.EAC_Details.EAC_ID, DbType.Int64);

                    //EAC_Details.EAC_Observations

                    parameters.Add("@EAC_DecisionCode", entity.EAC_Details.EAC_DecisionCode, DbType.Int32);
                    parameters.Add("@EAC_Observations", entity.EAC_Details.EAC_Observations, DbType.String);
                    parameters.Add("@EAC_MoM_FilePath", entity.EAC_Details.EAC_MoM_FilePath, DbType.String);
                    parameters.Add("@RR_DaysToSubmit", entity.EAC_Details.RR_DaysToSubmit, DbType.Int32);
                    //if (entity.EAC_Details.EAC_DecisionCode == 1  || entity.EAC_Details.EAC_DecisionCode == 3 || entity.EAC_Details.EAC_DecisionCode == 2)
                    //{
                    //    parameters.Add("@RR_DateSubmitted", System.DateTime.Now);
                    //    parameters.Add("@RR_EAC_Date", entity.EAC_Details.RR_DateSubmitted, DbType.DateTime);
                    //}
                    //else
                    //{
                    //    parameters.Add("@RR_DateSubmitted", entity.EAC_Details.RR_DateSubmitted, DbType.DateTime);
                    //    parameters.Add("@RR_EAC_Date", entity.EAC_Details.RR_DateSubmitted, DbType.DateTime);
                    //}
                    parameters.Add("@RR_DateSubmitted", entity.EAC_Details.RR_DateSubmitted, DbType.DateTime);
                    parameters.Add("@RR_EAC_Date", entity.EAC_Details.RR_EAC_Date, DbType.DateTime);

                    parameters.Add("@RR_EAC_Observations", entity.EAC_Details.RR_EAC_Observations, DbType.String);
                    parameters.Add("@RR_EAC_MoM_FilePath", entity.EAC_Details.RR_EAC_MoM_FilePath, DbType.String);
                    parameters.Add("@ToUserID", entity.EAC_Details.InternalUser_Id, DbType.Int32);

                    parameters.Add("@UploadFileId", entity.UploadFileId, DbType.Int64);

                    parameters.Add("@isActive", entity.EAC_Schedule.isActive, DbType.Boolean);
                    parameters.Add("@CreatedBy", entity.EAC_Schedule.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", entity.EAC_Schedule.Query, DbType.String);
                    parameters.Add("@Remarks", entity.EAC_ActionHistory.Remarks, DbType.String);
                    parameters.Add("@EAC_Final_Remarks", entity.EAC_Details.EAC_Final_Remarks, DbType.String);

                    // anil add items
                    parameters.Add("@QuantumChangeRemarks", entity.EAC_Details.QuantumChangeRemarks, DbType.String);
                    parameters.Add("@Quantum_KLD", entity.EAC_Details.QuantumKLD, DbType.Decimal);
                    parameters.Add("@Quantum_KLY", entity.EAC_Details.QuantumKLY, DbType.Decimal);
                    parameters.Add("@DeWateringQuantum_KLD", entity.EAC_Details.DeWateringQuantumKLD, DbType.Decimal);
                    parameters.Add("@DeWateringQuantum_KLY", entity.EAC_Details.DeWateringQuantumKLY, DbType.Decimal);
                    parameters.Add("@SwimmingPoolQuantumKLD", entity.EAC_Details.SwimmingPoolQuantumKLD, DbType.Decimal);
                    parameters.Add("@SwimmingPoolQuantumKLY", entity.EAC_Details.SwimmingPoolQuantumKLY, DbType.Decimal);
                    parameters.Add("@IsQuantumChange", entity.EAC_Details.IsQuantumChange, DbType.Boolean); 
                    //end 
                    await connection.ExecuteAsync(sql: "SP_IN_EAC_Decision", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                entity.ErrorMessage = ex.Message;
                entity.OutputID = 0;
            }
            return entity;
        }

        public async Task<ApplicationBasicDetails> SP_IN_EAC_Cancel(ApplicationBasicDetails entity)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                    });

                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@EAC_ID", entity.EAC_Details.EAC_ID, DbType.Int64);
                    parameters.Add("@EAC_DecisionCode", entity.EAC_Details.EAC_DecisionCode, DbType.Int32);
                    parameters.Add("@EAC_Observations", entity.EAC_Details.EAC_Observations, DbType.String);
                    parameters.Add("@isActive", entity.EAC_Schedule.isActive, DbType.Boolean);
                    parameters.Add("@CreatedBy", entity.EAC_Schedule.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", entity.EAC_Schedule.Query, DbType.String);
                    parameters.Add("@Remarks", entity.EAC_ActionHistory.Remarks, DbType.String);
                    parameters.Add("@EAC_Final_Remarks", entity.EAC_Details.EAC_Final_Remarks, DbType.String);


                    await connection.ExecuteAsync(sql: "SP_IN_EAC_Cancel", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                entity.ErrorMessage = ex.Message;
                entity.OutputID = 0;
            }
            return entity;
        }

        public async Task<IEnumerable<EAC_Schedule>> EACDateChange(long ApplicationCode)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {

                try
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_DateChange", DbType.String);
                    var data = await connection.QueryAsync<EAC_Schedule>("sp_EACTimeSlot", parameters, commandType: CommandType.StoredProcedure);

                    List<EAC_Schedule> dataList = new List<EAC_Schedule>();

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            EAC_Schedule rs_rs = new EAC_Schedule();
                            rs_rs.EAC_Date = Convert.ToDateTime(item.EAC_Date);
                            rs_rs.EAC_TimeSlotID = Convert.ToInt32(item.EAC_TimeSlotID);
                            dataList.Add(rs_rs);
                        }

                    }
                    connection.Close();
                    return data.ToList();
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        public async Task<IEnumerable<EAC_Schedule>> I_sp_EACTimeSlot()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {

                try
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_TimeSlot", DbType.String);
                    var data = await connection.QueryAsync<EAC_Schedule>("sp_EACTimeSlot", parameters, commandType: CommandType.StoredProcedure);

                    List<EAC_Schedule> dataList = new List<EAC_Schedule>();

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            EAC_Schedule rs_rs = new EAC_Schedule();
                            rs_rs.EAC_TimeSlotID = Convert.ToInt32(item.TimeSlotID);
                            rs_rs.TimeSlot = Convert.ToString(item.TimeSlot);
                            dataList.Add(rs_rs);
                        }
                    }
                    connection.Close();
                    return data.ToList();
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EACSummary(long ApplicationCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_EACSummary", DbType.String);

                    var data = await connection.QueryAsync("SP_IN_GET_EAC_Histry_ApplicationCode_Wise", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.EAC_Details.EAC_Observations = Convert.ToString(item.EAC_Observations);
                            applicationBasicDetails.EAC_Schedule.EAC_Date = Convert.ToDateTime(item.EAC_ScheduleDate);
                            applicationBasicDetails.EAC_ActionHistory.EAC_ActionID = Convert.ToInt32(item.EAC_ActionID);
                            applicationBasicDetails.EAC_Schedule.ECA_StageName = Convert.ToString(item.ECA_StageName);
                            applicationBasicDetails.EAC_Schedule.UserName = Convert.ToString(item.UserName);
                            applicationBasicDetails.EAC_ActionHistory.Remarks = Convert.ToString(item.Remarks);
                            applicationBasicDetails.EAC_Details.FilePath = Convert.ToString(item.FilePath);

                            if (applicationBasicDetails.EAC_ActionHistory.EAC_ActionID != 0)
                            {
                                applicationBasicDetails.EAC_ActionHistory.ActionDate = Convert.ToDateTime(item.ActionDate);
                            }
                            else
                            {
                                applicationBasicDetails.EAC_ActionHistory.EAC_ActionID = 0;
                            }

                            dataList.Add(applicationBasicDetails);
                        }

                    }

                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception EX)
            {

                throw;
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> sp_IN_EACSummaryGet(long ApplicationCode, int UserId, int RoleId)

        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryMultipleAsync("SP_IN_EACSummary_ForDashBoard", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read<dynamic>().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.EAC_Details.EAC_Observations = AppBasicDetailsData.EAC_Observations;
                        applicationBasicDetails.EAC_Types.EAC_Type = Convert.ToString(AppBasicDetailsData.EAC_Type);
                        applicationBasicDetails.EAC_Details.EAC_Current_Stage = Convert.ToString(AppBasicDetailsData.EAC_Current_Stage);
                        applicationBasicDetails.EAC_Details.EAC_Date = Convert.ToDateTime(AppBasicDetailsData.EAC_Date);
                        applicationBasicDetails.EAC_Details.EAC_Decision = Convert.ToString(AppBasicDetailsData.EAC_Decision);
                        applicationBasicDetails.FilePath = Convert.ToString(AppBasicDetailsData.FilePath);
                        applicationBasicDetails.RR_FilePath = Convert.ToString(AppBasicDetailsData.RR_FilePath);
                        applicationBasicDetails.RR_EAC_FilePath = Convert.ToString(AppBasicDetailsData.RR_EAC_FilePath);
                        applicationBasicDetails.EAC_Details.RR_DaysToSubmit = Convert.ToInt32(AppBasicDetailsData.RR_DaysToSubmit);
                        applicationBasicDetails.EAC_Details.RR_DateSubmitted = Convert.ToDateTime(AppBasicDetailsData.RR_DateSubmitted);
                        applicationBasicDetails.EAC_Details.RR_PP_Remarks = Convert.ToString(AppBasicDetailsData.RR_PP_Remarks);
                        applicationBasicDetails.EAC_Details.RR_EAC_Date = Convert.ToDateTime(AppBasicDetailsData.RR_EAC_Date);
                        applicationBasicDetails.EAC_Details.RR_EAC_MoM_FilePath = Convert.ToString(AppBasicDetailsData.RR_EAC_MoM_FilePath);
                        applicationBasicDetails.EAC_Details.RR_EAC_Observations = Convert.ToString(AppBasicDetailsData.RR_EAC_Observations);
                        applicationBasicDetails.EAC_Schedule.isAccepted = Convert.ToBoolean(AppBasicDetailsData.isAccepted);
                        applicationBasicDetails.EAC_Schedule.EAC_MeetingNo = Convert.ToString(AppBasicDetailsData.EAC_MeetingNo);

                        applicationBasicDetails.eAC_Schedules = Datas.Read<EAC_Schedule>().ToList();

                    }
                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);

                }


            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<MailBodyContent>, int, string)> sp_IN_MailBodyContent(string MailType)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<MailBodyContent> dataList = new List<MailBodyContent>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@MailType", MailType, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("sp_IN_MailBodyContent", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new Domain.Entities.Common.MailBodyContent
                            {
                                Id = row.Id,
                                TemplateBody = row.TemplateBody,
                                MailType = row.MailType,
                                Description = row.Description,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn
                            }).ToList();
                    }
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.AsEnumerable(), 0, ex.Message);
            }
        }


        public async Task<(EAC_Movement_Histry, int, string)> SP_IN_Get_Count_Application_EACHistory(int UserId, int RoleId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            EAC_Movement_Histry ObjCountApplicationMovementHistory = new EAC_Movement_Histry();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync<EAC_Movement_Histry>("SP_IN_Get_Count_Application_EACHistory", parameters, commandType: CommandType.StoredProcedure);
                    ObjCountApplicationMovementHistory = Datas.FirstOrDefault();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ObjCountApplicationMovementHistory, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjCountApplicationMovementHistory, 0, ex.Message);
            }
        }

        public async Task<(Attachments, int, string)> sp_EvaluationAttachment(Attachments attachments)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", attachments.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileDrive", attachments.uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", attachments.uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", attachments.uploadFile.FileType, DbType.String);
                    parameters.Add("@intCreatedBy", attachments.CreatedBy, DbType.String);
                    parameters.Add("@Query", "DECISION_EAC_ATTACHMENT_INSERT", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_EvaluationAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (attachments, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (attachments, 0, ex.Message);
            }
        }

        public async Task<ApplicationBasicDetails> sp_IN_EAC_ListForm1(Int64 ApplicationCode, Int32 UserId, Int32 RoleId, Int32 ActionId, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@bintUserID", UserId, DbType.Int32);
                    parameters.Add("@bintRoleId", RoleId, DbType.Int32);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    ApplicationBasicDetails applicationBasicDetails = null;
                    if (!data.IsNullOrEmpty())
                    {
                        var item = data.First(); // Assuming you want to take the first item if there are multiple
                        applicationBasicDetails = new ApplicationBasicDetails();
                        applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                        applicationBasicDetails.states.StateCode = item.StateCode;
                        applicationBasicDetails.EAC_Details.RR_EAC_Observations = item.RR_EAC_Observations;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                        applicationBasicDetails.FullPath = item.FilePath;
                        applicationBasicDetails.EAC_Details.EAC_MoM_FilePath = item.EAC_MoM_FilePath;
                        applicationBasicDetails.EAC_Action = item.LatestEACActionID;
                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return applicationBasicDetails;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }



        public async Task<(UploadFile, int, string)> sp_RevisedReportAttachment(UploadFile eac_Details, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", eac_Details.ApplicationCode, DbType.String);
                    parameters.Add("@FileDrive", eac_Details.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", eac_Details.FolderPath, DbType.String);
                    parameters.Add("@FileType", eac_Details.FileType, DbType.String);
                    parameters.Add("@intCreatedBy", eac_Details.CreatedBy, DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<EAC_Details>("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (eac_Details, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (eac_Details, 0, ex.Message);
            }
        }

        public async Task<(List<EAC_Schedule>, int, string)> SP_IN_GetTimeSlotByOfficeId(int UserId, DateTime SelectedDate, long ApplicationCode, int RoleId, string Query, string Session)
        {
            List<EAC_Schedule> ObjEAC_Schedule = new List<EAC_Schedule>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", UserId, DbType.Int32);
                    parameters.Add("@SelectedDate", SelectedDate, DbType.DateTime);
                    parameters.Add("@RoleId", RoleId, DbType.Int32);
                    parameters.Add("@Session", Session, DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<EAC_Schedule>("SP_IN_GetTimeSlotByOfficeId", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {

                        ObjEAC_Schedule = data.AsEnumerable()
                            .Select(row => new EAC_Schedule
                            {
                                TimeSlotID = row.TimeSlotID,
                                TimeSlot = row.TimeSlot

                            }).ToList();

                    }
                    connection.Close();
                    return (ObjEAC_Schedule, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (ObjEAC_Schedule, 0, ex.Message);
            }
        }

        //public async Task<(ECABulkSchedule, int, string)> SP_IN_BulkEAC_Schedule(List<ECABulkSchedule> eCABulkSchedule, int CreatedBy, string Query, bool isActive, int EAC_ActionID, bool isAccepted)
        //{
        //    try
        //    {

        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {


        //            DataTable DtTblNBCDataDetails = GenericListToDataTableConverter.ConvertToDataTable<ECABulkSchedule>(eCABulkSchedule);
        //            connection.Open();
        //            var parameters = new DynamicParameters(new
        //            {
        //                @UserDefineApplicationNBCResidentialTable = DtTblNBCDataDetails.AsTableValuedParameter(),
        //                Query = "DELETE_INSERT_DATA",
        //                IsActive = isActive,
        //                CreatedBy = CreatedBy,
        //                EAC_ActionID = EAC_ActionID,
        //                isAccepted = isAccepted,
        //                parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
        //            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
        //        });
        //        await connection.QueryAsync(sql: "sp_Pp_ApplicationNBCResidential", param: parameters, commandType: CommandType.StoredProcedure);
        //        connection.Close();
        //        return (eCABulkSchedule[0], ReturnValue, ReturnMessage);
        //    }

        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        public async Task<(int, string)> SP_IN_BulkEAC_Schedule(List<ECABulkSchedule> eCABulkSchedule, int CreatedBy, string Query, bool isActive, int EAC_ActionID, bool isAccepted, string EmailBCC)
        {
            string ErrorMessage = "";
            Int64 OutputID = 0;
            try
            {
                DataTable BulkSchedule = GenericListToDataTableConverter.ConvertToDataTable<ECABulkSchedule>(eCABulkSchedule);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @BulkSchedule = BulkSchedule.AsTableValuedParameter(),
                    });

                    parameters.Add("@isAccepted", isAccepted, DbType.Boolean);
                    parameters.Add("@EAC_ActionID", EAC_ActionID, DbType.Int32);
                    parameters.Add("@CreatedBy", CreatedBy, DbType.Int32);
                    parameters.Add("@isActive", isActive, DbType.Boolean);
                    parameters.Add("@EmailBCC", EmailBCC, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_EAC_Schedule", param: parameters, commandType: CommandType.StoredProcedure);
                    ErrorMessage = parameters.Get<string>("@Message");
                    OutputID = parameters.Get<Int64>("@OutputID");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                return (0, ex.Message);


            }
            return (Convert.ToInt32(OutputID), ErrorMessage);
        }


        public async Task<(int, string)> SP_IN_UPSERT_APC(Int64 ApplicationCode, bool isActive, string RR_PP_Remarks, Int32 UserId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@EAC_ID", 0, DbType.Int64);
                    parameters.Add("@EAC_StageID", 0, DbType.Int32);
                    parameters.Add("@EAC_ActionID", 0, DbType.Int32);
                    parameters.Add("@Remarks", RR_PP_Remarks, DbType.String);
                    parameters.Add("@ActionDate", null, DbType.DateTime);
                    parameters.Add("@IsActive", isActive, DbType.Boolean);
                    parameters.Add("@CreatedBy", UserId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_IN_UPSERT_APC", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    connection.Close();

                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }

        }

        public async Task<(int, string)> SP_IN_UPSERT_RAD(Int64 ApplicationCode, bool isActive, string RR_PP_Remarks, Int32 UserId, string Query, int ActionId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@EAC_ID", 0, DbType.Int64);
                    parameters.Add("@EAC_StageID", 0, DbType.Int32);
                    parameters.Add("@EAC_ActionID", 10, DbType.Int32);
                    parameters.Add("@Remarks", RR_PP_Remarks, DbType.String);
                    parameters.Add("@ActionDate", null, DbType.DateTime);
                    parameters.Add("@IsActive", isActive, DbType.Boolean);
                    parameters.Add("@CreatedBy", UserId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_IN_UPSERT_RAD", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    connection.Close();

                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }

        }

        public async Task<(Attachments, int, string)> sp_FileUploadAttachment(Attachments attachments)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", attachments.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileDrive", attachments.uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", attachments.uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", attachments.uploadFile.FileType, DbType.String);
                    parameters.Add("@intCreatedBy", attachments.CreatedBy, DbType.String);
                    parameters.Add("@Query", "ATTACHMENT_INSERT", DbType.String);
                    parameters.Add("@UploadFileId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_EvaluationAttachment", parameters, commandType: CommandType.StoredProcedure);
                    attachments.AttachmentID = parameters.Get<Int64>("@UploadFileId");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (attachments, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (attachments, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<Users_Internal>, int, string)> SP_IN_GetUserAssignDetailFrom_EAC(long ApplicationCode, string Query, int InternalActionStatus, int Geology)
        {
            List<Users_Internal> dataList = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InternalActionStatus", InternalActionStatus, DbType.Int32);
                    parameters.Add("@Geology", Geology, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_GetUserAssignDetailFrom_EAC", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Users_Internal objUsers_Internal = new Users_Internal();

                            objUsers_Internal.UserID = item.UserID;
                            objUsers_Internal.UserName = Convert.ToString(item.UserName);
                            dataList.Add(objUsers_Internal);
                        }

                    }
                    Int32 ReturnValue = parameters.Get<Int32>("@Message");
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_EACSummary_ForDashBoard(long ApplicationCode, int UserId, int RoleId)

        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryMultipleAsync("SP_IN_EACSummary_ForDashBoard", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.EAC_Details.EAC_Observations = Convert.ToString(AppBasicDetailsData.EAC_Observations);
                        applicationBasicDetails.EAC_Types.EAC_Type = Convert.ToString(AppBasicDetailsData.EAC_Type);
                        applicationBasicDetails.EAC_Details.EAC_Current_Stage = Convert.ToString(AppBasicDetailsData.EAC_Current_Stage);
                        applicationBasicDetails.EAC_Details.EAC_Date = Convert.ToDateTime(AppBasicDetailsData.EAC_Date);
                        applicationBasicDetails.EAC_Details.EAC_Decision = Convert.ToString(AppBasicDetailsData.EAC_Decision);
                        applicationBasicDetails.FilePath = Convert.ToString(AppBasicDetailsData.FilePath);
                        applicationBasicDetails.RR_FilePath = Convert.ToString(AppBasicDetailsData.RR_FilePath);
                        applicationBasicDetails.RR_EAC_FilePath = Convert.ToString(AppBasicDetailsData.RR_EAC_FilePath);
                        applicationBasicDetails.EAC_Details.RR_DaysToSubmit = Convert.ToInt32(AppBasicDetailsData.RR_DaysToSubmit);
                        applicationBasicDetails.EAC_Details.RR_DateSubmitted = Convert.ToDateTime(AppBasicDetailsData.RR_DateSubmitted);
                        applicationBasicDetails.EAC_Details.RR_PP_Remarks = Convert.ToString(AppBasicDetailsData.RR_PP_Remarks);
                        applicationBasicDetails.EAC_Details.RR_EAC_Date = Convert.ToDateTime(AppBasicDetailsData.RR_EAC_Date);
                        applicationBasicDetails.EAC_Details.RR_EAC_MoM_FilePath = Convert.ToString(AppBasicDetailsData.RR_EAC_MoM_FilePath);
                        applicationBasicDetails.EAC_Details.RR_EAC_Observations = Convert.ToString(AppBasicDetailsData.RR_EAC_Observations);

                        applicationBasicDetails.EAC_Details.IsQuantumChange = Convert.ToBoolean(AppBasicDetailsData.IsQuantumChange);
                        applicationBasicDetails.EAC_Details.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.EAC_Details.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);
                        applicationBasicDetails.EAC_Details.DeWateringQuantumKLD = Convert.ToDecimal(AppBasicDetailsData.DeWateringQuantumKLD);
                        applicationBasicDetails.EAC_Details.DeWateringQuantumKLY = Convert.ToDecimal(AppBasicDetailsData.DeWateringQuantumKLY);

                        applicationBasicDetails.EAC_Details.Applied_QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.Applied_QuantumKLD);
                        applicationBasicDetails.EAC_Details.Applied_QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.Applied_QuantumKLY);
                        applicationBasicDetails.EAC_Details.Applied_DeWateringQuantumKLD = Convert.ToDecimal(AppBasicDetailsData.Applied_DeWateringQuantumKLD);
                        applicationBasicDetails.EAC_Details.Applied_DeWateringQuantumKLY = Convert.ToDecimal(AppBasicDetailsData.Applied_DeWateringQuantumKLY);
                        applicationBasicDetails.EAC_Details.EAC_Final_Remarks = Convert.ToString(AppBasicDetailsData.EAC_Final_Remarks);

                        applicationBasicDetails.EAC_Schedule.isAccepted = Convert.ToBoolean(AppBasicDetailsData.isAccepted);
                        applicationBasicDetails.EAC_Schedule.EAC_MeetingNo = Convert.ToString(AppBasicDetailsData.EAC_MeetingNo);
                        //var abc = Datas.Read().ToList();
                        applicationBasicDetails.eAC_Schedules = Datas.Read<EAC_Schedule>().ToList();


                        var EAC_Remark = await sp_List_EAC_Remarks(ApplicationCode);
                        if (EAC_Remark.Item2 == 1)
                        {
                            applicationBasicDetails.list_EAC_Condition_Remarks = EAC_Remark.Item1 as List<EAC_Condition_Remarks>;
                        }
                    }
                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);

                }


            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }
        }

        public async Task<(int, string)> SP_IN_EAC_ConditionRemarks(long applicationCode, long createby, List<EAC_Condition_Remarks> eAC_Condition_s)

        {
            try
            {
                DataTable DtEACRemarks = GenericListToDataTableConverter.ConvertToDataTable<EAC_Condition_Remarks>(eAC_Condition_s);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    //  var parameters = new DynamicParameters();
                    var parameters = new DynamicParameters(new
                    {
                        @UT_EAC_RemarksTable = DtEACRemarks.AsTableValuedParameter(),
                    });
                    parameters.Add("@ApplicationCode", applicationCode, DbType.Int64);
                    parameters.Add("@CreatedBy", createby, DbType.Int64);
                    parameters.Add("Query", "INSERT_EAC_REMARKS", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("sp_IN_EAC_Condition_Remarks", parameters, commandType: CommandType.StoredProcedure);


                    int ReturnValue = parameters.Get<Int32>("@OutputID");
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        private async Task<(List<EAC_Condition_Remarks>, int, string)> sp_List_EAC_Remarks(long ApplicationCode)
        {

            int ReturnValue = 0;
            string ReturnMessage = "";
            List<EAC_Condition_Remarks> ObjApplicationInvoiceDetail = new List<EAC_Condition_Remarks>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_ALL_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<EAC_Condition_Remarks>("sp_IN_EAC_Condition_Remarks", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_ModificationListForm(Int64 ApplicationCode, Int32 ActionId, string Query, DateTime? EAC_Date, Int32? EAC_TypeCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@EAC_Date", EAC_Date, DbType.DateTime);
                    parameters.Add("@EAC_TypeCode", EAC_TypeCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            applicationBasicDetails.EAC_Types.EAC_Type = item.EAC_Type;
                            applicationBasicDetails.EAC_Details.EAC_Date = Convert.ToDateTime(item.EAC_Date);
                            applicationBasicDetails.EAC_Schedule.TimeSlot = item.TimeSlot;
                            applicationBasicDetails.EAC_ActionHistory.LastActionDate = Convert.ToDateTime(item.LastActionDate);
                            applicationBasicDetails.EAC_Details.Actions = Convert.ToString(item.Actions);

                            //applicationBasicDetails.UserID = item.UserID;
                            //applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            //applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);
                            //applicationBasicDetails.IsEAC = Convert.ToBoolean(item.IsEAC);
                            //applicationBasicDetails.EAC_ActionHistory.Remarks = item.Remarks;
                            //applicationBasicDetails.EAC_Details.EAC_ID = item.EAC_ID;
                            //applicationBasicDetails.EAC_Details.EAC_Position = item.EAC_Position;
                            //applicationBasicDetails.InternalUserId = Convert.ToString(item.InternalUserId);
                            //applicationBasicDetails.EAC_Schedule.ButtionAction = Convert.ToInt32(item.ButtionAction);
                            //applicationBasicDetails.EAC_Schedule.Email_Content = Convert.ToString(item.Email_Content);
                            //applicationBasicDetails.EAC_Schedule.WebexLink = Convert.ToString(item.WebexLink);
                            //applicationBasicDetails.EAC_Schedule.EmailSentDate = Convert.ToDateTime(item.EACEmailSentDate);
                            //applicationBasicDetails.EAC_Schedule.NewScheduleDate = Convert.ToDateTime(item.NewScheduleDate);
                            //applicationBasicDetails.EAC_Schedule.EAC_Date = Convert.ToDateTime(item.EAC_ScheduleDate);
                            //applicationBasicDetails.EAC_Details.EAC_Count = Convert.ToInt32(item.EAC_Count);
                            //applicationBasicDetails.EAC_Details.RR_DateSubmitted = Convert.ToDateTime(item.RR_DateSubmitted);
                            //applicationBasicDetails.EAC_Details.RR_PP_Remarks = Convert.ToString(item.RR_PP_Remarks);
                            //applicationBasicDetails.EAC_ActionHistory.EAC_StageID = Convert.ToInt32(item.EAC_StageID);
                            //applicationBasicDetails.EAC_ActionHistory.EAC_ActionID = Convert.ToInt32(item.EAC_ActionID);
                            //applicationBasicDetails.EAC_ActionHistory.RRCount = Convert.ToInt32(item.RRCount);
                            //applicationBasicDetails.EAC_Details.RR_PP_RevisedReportSubmitDate = Convert.ToDateTime(item.RR_PP_RevisedReportSubmitDate);
                            //applicationBasicDetails.EAC_Details.RRStatus = Convert.ToString(item.RRStatus);
                            //applicationBasicDetails.InternalTOUserName = Convert.ToString(item.UserName);
                            //applicationBasicDetails.EAC_Details.RR_PP_RevisedReportFilePath = Convert.ToString(item.RR_PP_RevisedReportFilePath);
                            //applicationBasicDetails.EAC_Action = item.LatestEACActionID;
                            //applicationBasicDetails.EAC_Schedule.EmailBCC = item.EmailBCC;
                            //applicationBasicDetails.EAC_Details.RAD_IsValid = Convert.ToBoolean(item.RAD_IsValid);
                            //applicationBasicDetails.EAC_Details.RAD_IsValidDate = Convert.ToDateTime(item.RAD_IsValidDate);
                            dataList.Add(applicationBasicDetails);
                        }

                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(EAC_Details, int, string)> sp_IN_EAC_ModificationDetailsForm(Int64 ApplicationCode, string Query)
        {
            try
            {
                var parameters = new DynamicParameters();
                EAC_Details applicationBasicDetails = new EAC_Details();
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);

                    var Datas = await connection.QueryMultipleAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.EAC_ID = AppBasicDetailsData.EAC_ID;
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.ApplicationTypeCode = AppBasicDetailsData.ApplicationTypeCode;
                        applicationBasicDetails.EAC_Final_Remarks = AppBasicDetailsData.EAC_Final_Remarks;
                        applicationBasicDetails.StateCode = AppBasicDetailsData.StateCode;
                        applicationBasicDetails.EAC_Observations = AppBasicDetailsData.EAC_Observations;
                        applicationBasicDetails.EAC_MoM_FilePath = AppBasicDetailsData.EAC_MoM_FilePath;
                        applicationBasicDetails.RR_EAC_Date = Convert.ToDateTime(AppBasicDetailsData.RR_EAC_Date);
                        applicationBasicDetails.RR_EAC_Observations = AppBasicDetailsData.RR_EAC_Observations;
                        applicationBasicDetails.RR_EAC_MoM_FilePath = AppBasicDetailsData.RR_EAC_MoM_FilePath;
                        applicationBasicDetails.RR_PP_RevisedReportFilePath = AppBasicDetailsData.RR_PP_RevisedReportFilePath;
                        applicationBasicDetails.RAD_EAC_Observations = AppBasicDetailsData.RAD_EAC_Observations;
                        applicationBasicDetails.RAD_EAC_MoM_FilePath = AppBasicDetailsData.RAD_EAC_MoM_FilePath;
                        applicationBasicDetails.RAD_PP_RevisedReportFilePath = AppBasicDetailsData.RAD_PP_RevisedReportFilePath;
                        applicationBasicDetails.ActionsStage = AppBasicDetailsData.ProjectName;
                        applicationBasicDetails.RRStatus = AppBasicDetailsData.ApplicationNumber;
                        applicationBasicDetails.QuantumKLD = AppBasicDetailsData.QuantumKLD;
                        applicationBasicDetails.QuantumKLY = AppBasicDetailsData.QuantumKLY;
                        applicationBasicDetails.DeWateringQuantumKLD = AppBasicDetailsData.DeWateringQuantumKLD;
                        applicationBasicDetails.DeWateringQuantumKLY = AppBasicDetailsData.DeWateringQuantumKLY;
                        applicationBasicDetails.SwimmingPoolQuantumKLD = AppBasicDetailsData.SwimmingPoolQuantumKLD;
                        applicationBasicDetails.SwimmingPoolQuantumKLY = AppBasicDetailsData.SwimmingPoolQuantumKLY; 
                        applicationBasicDetails.IsQuantumChange = AppBasicDetailsData.IsQuantumChange; 
                        applicationBasicDetails.SpecialConditionforNOC = AppBasicDetailsData.SpecialConditionforNOC; 
                    }
                    connection.Close();
                }

                int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                string ReturnMessage = parameters.Get<string>("@Message");
                return (applicationBasicDetails, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(EAC_Details, int, string)> sp_IN_EAC_Details_Update(EAC_Details model, string Query)
        {

            DateTime minSqlDate = new DateTime(1753, 1, 1);

            DateTime rrEacDate = (DateTime)(model.RR_EAC_Date == null ? System.DateTime.Now : model.RR_EAC_Date);



            DateTime? rrEacDateParam = rrEacDate >= minSqlDate ? rrEacDate : (DateTime?)null;

            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", model.ApplicationCode);
                    parameters.Add("@EAC_Observations", model.EAC_Observations);
                    parameters.Add("@EAC_Final_Remarks", model.EAC_Final_Remarks);
                    parameters.Add("@RR_EAC_Observations", model.RR_EAC_Observations);
                    parameters.Add("@RAD_EAC_Observations", model.RAD_EAC_Observations);
                    parameters.Add("@EAC_MoM_FilePath", model.EAC_MoM_FilePath);
                    parameters.Add("@RAD_EAC_MoM_FilePath", model.RAD_EAC_MoM_FilePath);
                    parameters.Add("@RAD_PP_RevisedReportFilePath", model.RAD_PP_RevisedReportFilePath);
                    parameters.Add("@RR_EAC_MoM_FilePath", model.RR_EAC_MoM_FilePath);
                    parameters.Add("@RR_PP_RevisedReportFilePath", model.RR_PP_RevisedReportFilePath);
                    parameters.Add("@RR_EAC_Date", rrEacDateParam);
                    parameters.Add("@intCreatedBy", model.CreatedBy);
                    parameters.Add("@IsQuantumChange", model.IsQuantumChange);
                    parameters.Add("@QuantumKLD", model.QuantumKLD);
                    parameters.Add("@QuantumKLY", model.QuantumKLY);
                    parameters.Add("@DeWateringQuantumKLD", model.DeWateringQuantumKLD);
                    parameters.Add("@DeWateringQuantumKLY", model.DeWateringQuantumKLY);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_IN_EAC_Details", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (model, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (model, 0, ex.Message);
            }
        }

        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_POST_EAC_Form(string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;

                            dataList.Add(applicationBasicDetails);
                        }

                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> sp_IN_Forced_EAC_Update(ApplicationBasicDetails model, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", model.ApplicationCode);
                    parameters.Add("@EAC_TypeCode", model.EAC_Types.EAC_TypeCode);
                    parameters.Add("@Forced_EAC", model.EAC_Details.Forced_EAC);
                    parameters.Add("@FilePath", model.FilePath);
                    parameters.Add("@Remarks", model.ApplicationRemarks);
                    parameters.Add("@PreviousValue", model.EAC_Type);
                    parameters.Add("@ModifiedValue", model.EAC_Types.EAC_Type);
                    parameters.Add("@intCreatedBy", model.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_IN_EAC_Details", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (model, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (model, 0, ex.Message);
            }
        }


        public async Task<(List<ApplicationBasicDetails>, int, string)> sp_IN_EAC_ScheduleDetail(long applicationCode, int userId, int roleId, int actionId, string query)
        {
            var dataList = new List<ApplicationBasicDetails>();
            int returnValue = 0;
            string returnMessage = string.Empty;

            try
            {
                using var connection = _dapperApplicationContext.CreateConnection();
                {
                    connection.Open(); 

                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", applicationCode, DbType.Int64);
                    parameters.Add("@bintUserID", userId, DbType.Int32);
                    parameters.Add("@bintRoleId", roleId, DbType.Int32);
                    parameters.Add("@ActionId", actionId, DbType.Int32);
                    parameters.Add("@Query", query, DbType.String); 
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output); 
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync<dynamic>("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);

                    if (data?.Any() == true) 
                    {
                        dataList = data.Select(item => new ApplicationBasicDetails
                        {
                          
                            EAC_Schedule = new EAC_Schedule
                            {
                                EmailSentDate = Convert.ToDateTime(item.EACEmailSentDate),
                                EAC_Date = Convert.ToDateTime(item.EAC_ScheduleDate),
                                TimeSlot = item.TimeSlot,
                                EAC_MeetingModeTypeCode = Convert.ToInt32(item.EAC_MeetingTypeCode),
                                ButtionAction = Convert.ToInt32(item.ButtionAction),
                                Email_Content = Convert.ToString(item.Email_Content),
                                WebexLink = Convert.ToString(item.WebexLink),
                                EAC_No = item.EAC_No,
                                EAC_MeetingNo = item.EAC_MeetingNo,
                                EAC_MeetingPassword = item.EAC_MeetingPassword,
                            },
                            InternalTOUserName = Convert.ToString(item.UserName),
                            InternalUserId = Convert.ToString(item.InternalUserId),
                            EAC_Action = item.LatestEACActionID
                        }).ToList();
                    }

                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");
                } 

                return (dataList, returnValue, returnMessage);
            }
            catch (Exception ex)
            {  
                throw; 
            }
        }
        
        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_Modify_EAC_Form(int UserID, Int64 ApplicationCode, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@UserID", UserID);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            applicationBasicDetails.EAC_Types.EAC_Type = item.EAC_Type;
                            applicationBasicDetails.EAC_Types.EAC_TypeCode = item.EAC_TypeCode;
                            applicationBasicDetails.Geology_EO = Convert.ToInt32(item.Geology_EO);
                            applicationBasicDetails.InternalTOUserName = item.InternalUserName;
                            applicationBasicDetails.ApplicationStage = item.ApprovalAction;
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);
                            applicationBasicDetails.Submitted = Convert.ToByte(item.IsSubmitted);
                            dataList.Add(applicationBasicDetails);
                        }

                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


          public async Task<(ApplicationBasicDetails, int, string)> sp_IN_Modify_EAC_DetailsForm(Int64 ApplicationCode, string Query)
        {
            try
            {
                var parameters = new DynamicParameters();
                ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);

                    var Datas = await connection.QueryMultipleAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.EAC_Details.EAC_TypeCode = AppBasicDetailsData.EAC_TypeCode;
                        applicationBasicDetails.EAC_Type = AppBasicDetailsData.EAC_Type;
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.states.StateCode = AppBasicDetailsData.StateCode;
                        applicationBasicDetails.Submitted = Convert.ToByte(AppBasicDetailsData.IsSubmitted);
                        applicationBasicDetails.EAC_Types.EAC_Type = AppBasicDetailsData.ModifiedValue;
                        applicationBasicDetails.ApplicationRemarks = AppBasicDetailsData.Remarks;
                        applicationBasicDetails.FilePath = AppBasicDetailsData.FilePath;
                        applicationBasicDetails.EAC_Status = Convert.ToString(AppBasicDetailsData.ApprovalAction);
                        applicationBasicDetails.ExemptionRemarks = AppBasicDetailsData.ApprovalRemarks;
                    }
                    connection.Close();
                }

                int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                string ReturnMessage = parameters.Get<string>("@Message");
                return (applicationBasicDetails, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

 public async Task<(ApplicationBasicDetails, int, string)> sp_IN_Modify_EAC_Update(ApplicationBasicDetails model, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", model.ApplicationCode);
                    parameters.Add("@EAC_TypeCode", model.EAC_Types.EAC_TypeCode);
                    parameters.Add("@Forced_EAC", model.EAC_Details.Forced_EAC);
                    parameters.Add("@FilePath", model.FilePath);
                    parameters.Add("@Remarks", model.ApplicationRemarks);
                    parameters.Add("@PreviousValue", model.EAC_Type);
                    parameters.Add("@ModifiedValue", model.EAC_Types.EAC_Type);
                    parameters.Add("@intCreatedBy", model.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_IN_EAC_Details", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (model, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (model, 0, ex.Message);
            }
        }
public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_Modification_ListForm(Int64 ApplicationCode, int UserID, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@UserID", UserID);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_IN_EAC_CountUpgrade", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            applicationBasicDetails.InternalFromUserName = item.UserName;
                            applicationBasicDetails.CreatedOn = item.CreatedOn;
                            applicationBasicDetails.EAC_Types.EAC_TypeCode = item.ModifiedTypeID;
                            //applicationBasicDetails.EAC_Types.EAC_TypeCode = item.EAC_TypeCode;
                            //applicationBasicDetails.Geology_EO = Convert.ToInt32(item.Geology_EO);
                            dataList.Add(applicationBasicDetails);
                        }
                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> sp_IN_EAC_Modification_DetailsForm(Int64 ApplicationCode, int UserID, string Query)
        {
            try
            {
                var parameters = new DynamicParameters();
                ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@UserID", UserID);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);

                    var Datas = await connection.QueryMultipleAsync("sp_IN_EAC_ListForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.ApplicationNumber = AppBasicDetailsData.ApplicationNumber;
                        applicationBasicDetails.EAC_Type = AppBasicDetailsData.PreviousValue;
                        applicationBasicDetails.EAC_Types.EAC_Type = AppBasicDetailsData.ModifiedValue;
                        applicationBasicDetails.ApplicationRemarks = AppBasicDetailsData.Remarks;
                        applicationBasicDetails.FilePath = AppBasicDetailsData.FilePath;
                        applicationBasicDetails.EAC_Types.EAC_TypeCode = AppBasicDetailsData.ModifiedTypeID;
                    }
                    connection.Close();
                }

                int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                string ReturnMessage = parameters.Get<string>("@Message");
                return (applicationBasicDetails, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

public async Task<(ApplicationBasicDetails, int, string)> sp_IN_EAC_Modification_Update(ApplicationBasicDetails model, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", model.ApplicationCode);
                    parameters.Add("@ApprovalAction", model.ApplicationStatus1);
                    parameters.Add("@MeetingTypeMode", model.EAC_Schedule.EAC_MeetingModeTypeCode);
                    parameters.Add("@EAC_TypeCode", model.EAC_Types.EAC_TypeCode);
                    parameters.Add("@Remarks", model.ApplicationRemarks);
                    parameters.Add("@intCreatedBy", model.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_IN_EAC_Details", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (model, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (model, 0, ex.Message);
            }
        }

         public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_EAC_Count_Form(Int64 ApplicationCode, int UserID, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@UserID", UserID);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_IN_EAC_CountUpgrade", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.InternalTOUserName = item.InternalUserName;
                            applicationBasicDetails.ApplicationStage = item.ApprovalAction;
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);
                            applicationBasicDetails.Submitted = Convert.ToByte(item.IsSubmitted);
                            dataList.Add(applicationBasicDetails);
                        }

                    }
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> sp_IN_EAC_Count_DetailsForm(Int64 ApplicationCode, string Query)
        {
            try
            {
                var parameters = new DynamicParameters();
                ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);

                    var Datas = await connection.QueryMultipleAsync("SP_IN_EAC_CountUpgrade", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.ApplicationNumber = AppBasicDetailsData.ApplicationNumber;
                        applicationBasicDetails.EAC_Schedule.OnlineEACCount = AppBasicDetailsData.EAC_OnLine;
                        applicationBasicDetails.EAC_Schedule.OfflineEacCount = AppBasicDetailsData.EAC_OffLine;
                        applicationBasicDetails.states.StateCode = AppBasicDetailsData.StateCode;
                        applicationBasicDetails.ApplicationRemarks = AppBasicDetailsData.Remarks;
                        applicationBasicDetails.FilePath = AppBasicDetailsData.FilePath;
                        applicationBasicDetails.EAC_Schedule.EAC_MeetingModeTypeCode = AppBasicDetailsData.MeetingTypeMode;
                        applicationBasicDetails.EAC_Schedule.EAC_MeetingModeTypeName = AppBasicDetailsData.NameOfMode;
                        applicationBasicDetails.EAC_Status = AppBasicDetailsData.NameOfMode;
                        applicationBasicDetails.ApplicationStage = AppBasicDetailsData.ApprovalAction;
                        applicationBasicDetails.ExemptionRemarks = AppBasicDetailsData.ApprovalRemarks;
                        applicationBasicDetails.Submitted = Convert.ToByte(AppBasicDetailsData.IsSubmitted);
                    }
                    connection.Close();
                }

                int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                string ReturnMessage = parameters.Get<string>("@Message");
                return (applicationBasicDetails, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> sp_IN_Modify_EAC_Count_Update(ApplicationBasicDetails model, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", model.ApplicationCode);
                    parameters.Add("@MeetingTypeMode", model.EAC_Schedule.EAC_MeetingModeTypeCode);
                    parameters.Add("@FilePath", model.FilePath);
                    parameters.Add("@Remarks", model.ApplicationRemarks);
                    parameters.Add("@intCreatedBy", model.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_IN_EAC_Details", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (model, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (model, 0, ex.Message);
            }
        }
    }
}