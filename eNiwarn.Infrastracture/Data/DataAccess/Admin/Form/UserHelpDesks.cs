using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.ViewModel;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class UserHelpDesks : IUserHelpDesk
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public UserHelpDesks(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(IEnumerable<UserHelpDesk>, int, string, int, int, string, string)> IssueCreate(UserHelpDesk userHelpDesk, string ApplicationCode, string Query)
        {
            int helpDeskId = 0;
            int ReturnDetailID = 0;
            int returnValue = 0;
            string returnMessage = "";
            string touseremail = string.Empty;
            string ticketid = string.Empty;
            List<UserHelpDesk> userHelpDesks = new List<UserHelpDesk>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", userHelpDesk.Id);
                    parameters.Add("@IssueName", userHelpDesk.IssueName);
                    parameters.Add("@Module", userHelpDesk.Module);
                    parameters.Add("@QueryDate", userHelpDesk.QueryDate);
                    parameters.Add("@ResponseDate", DateTime.Now);
                    parameters.Add("@CreatedBy", userHelpDesk.CreatedBy);
                    parameters.Add("@CreatedOn", userHelpDesk.CreatedOn);
                    parameters.Add("@ModifiedDate", userHelpDesk.ModifiedDate);
                    parameters.Add("@IsActive", userHelpDesk.IsActive);
                    parameters.Add("@Status", userHelpDesk.Status);
                    parameters.Add("@Remarks", userHelpDesk.Remark);
                    parameters.Add("@IssueLink", userHelpDesk.IssueLink);
                    parameters.Add("@FilePath", userHelpDesk.FilePath);
                    parameters.Add("@ReadDate", userHelpDesk.ReadDate);
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@From_UserType", userHelpDesk.UserTypeId);
                    parameters.Add("@ReadBy", userHelpDesk.ReadBy);
                    parameters.Add("@CategoryId", userHelpDesk.CategoryId);
                    parameters.Add("@EmailID", userHelpDesk.EmailID);
                    parameters.Add("@Query", Query);

                    parameters.Add("@ReurnDeskID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@ReturnDetailID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    //parameters.Add("@OutputReturnPage", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@ToUser", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@IssueTicketId", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);  //@IssueTicketId

                    helpDeskId = parameters.Get<int>("@ReurnDeskID");
                    ReturnDetailID = parameters.Get<int>("@ReturnDetailID");
                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");
                    touseremail = parameters.Get<string>("@ToUser");
                    ticketid = parameters.Get<string>("@IssueTicketId");
                    if (helpDeskId > 0)
                    {
                        var (userHelpDeskResult, _, _) = await GetFilePathsAndRemarks(helpDeskId);
                        if (userHelpDeskResult != null)
                        {
                            userHelpDesks.Add(userHelpDeskResult);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                returnMessage = $"Error: {ex.Message}";
            }

            return (userHelpDesks, returnValue, returnMessage, helpDeskId, ReturnDetailID, touseremail, ticketid);
        }




        public async Task<(List<UserHelpDesk>, int, string)> GetAllIssueDetailInternal(string Query, string UserID)
        {
            List<UserHelpDesk> ListOfData = new List<UserHelpDesk>();
            int ReturnValue = 0;
            string ReturnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserID);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    ListOfData = (await connection.QueryAsync<UserHelpDesk>("Get_HelpDesk_Issue", parameters, commandType: CommandType.StoredProcedure)).ToList();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + (ex.InnerException?.ToString() ?? ""));
            }
        }

        public async Task<(UserHelpDesk, int, string)> ViewIssueDetailsNIC(int Id, int To_UserId, string Query,int CategoryId)
        {
            IEnumerable<dynamic> listOfData = new List<dynamic>();
            UserHelpDesk Listda = new UserHelpDesk();
            int returnValue = 0;
            string returnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@HelpDeskId", Id);
                    parameters.Add("@UserId", To_UserId);
					parameters.Add("@CategoryId", CategoryId);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var result = await connection.QueryMultipleAsync("Get_HelpDesk_Issue_View", parameters, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        Listda = result.Read<UserHelpDesk>().FirstOrDefault();
                        Listda.UserHelpDeskDetails = result.Read<UserHelpDesk_Detail>().ToList();
                    }


                    connection.Close();
                    return (Listda, 1, "");
                }
            }
            catch (Exception ex)
            {
                return (Listda, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> UpdateIssue(int id, UserHelpDesk updatedIssue)
        {
            int returnValue = 0;
            string returnMessage = string.Empty;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", id, DbType.Int32);
                    parameters.Add("@IssueName", updatedIssue.IssueName, DbType.String);
                    parameters.Add("@Module", updatedIssue.Module, DbType.String);
                    parameters.Add("@QueryDate", updatedIssue.QueryDate, DbType.DateTime);
                    parameters.Add("@ResponseDate", updatedIssue.ResponseDate, DbType.DateTime);
                    parameters.Add("@IsActive", updatedIssue.IsActive, DbType.Boolean);
                    parameters.Add("@Status", updatedIssue.Status, DbType.String);
                    parameters.Add("@Remarks", updatedIssue.Remark, DbType.String);
                    parameters.Add("@ApplicationCode", updatedIssue.ApplicationCode, DbType.Int64);
                    parameters.Add("@ApplicationNumber", updatedIssue.ApplicationNumber, DbType.String);
                    parameters.Add("@IssueLink", updatedIssue.IssueLink, DbType.String);
                    parameters.Add("@FilePath", updatedIssue.FilePath, DbType.String);
                    parameters.Add("@ModifiedDate", DateTime.Now, DbType.DateTime);
                    parameters.Add("@Query", "Edit_Issue", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);

                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");
                }
            }
            catch (Exception ex)
            {
                returnValue = 0;
                returnMessage = $"Error: {ex.Message}";
            }

            return (returnValue, returnMessage);
        }

        public async Task<(UserHelpDesk, int, string)> GetFilePathsAndRemarks(int id)
        {
            UserHelpDesk userHelpDesk = new UserHelpDesk();
            int returnValue = 0;
            string returnMessage = string.Empty;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", id, DbType.Int32);
                    parameters.Add("@Query", "GET_ISSUESBYID", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var result = await connection.QueryMultipleAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);

                    if (result != null)
                    {
                        userHelpDesk = result.Read<UserHelpDesk>().FirstOrDefault();
                        //userHelpDesk.UserHelpDeskDetails = result.Read<UserHelpDesk_Detail>().ToList();
                    }
                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");

                }

                return (userHelpDesk, returnValue, returnMessage);
            }
            catch (Exception ex)
            {
                return (userHelpDesk, 0, ex.Message);
            }
        }



        //public async Task<(UserHelpDesk, int, string)> ProcessByNIC(int id, int UserId)
        //{
        //	UserHelpDesk userHelpDesk = new UserHelpDesk();
        //	int returnValue = 0;
        //	string returnMessage = string.Empty;

        //	try
        //	{
        //		using (var connection = _dapperApplicationContext.CreateConnection())
        //		{
        //			var parameters = new DynamicParameters();
        //			parameters.Add("@Id", id);
        //			parameters.Add("@@To_UserId", UserId);
        //			parameters.Add("@Query", "NICProcessByID");
        //			parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
        //			parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

        //			var result = await connection.QueryAsync<UserHelpDesk>("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);

        //			returnValue = parameters.Get<int>("@OutputID");
        //			returnMessage = parameters.Get<string>("@Message");
        //			userHelpDesk = result.FirstOrDefault() ?? new UserHelpDesk();
        //		}

        //		return (userHelpDesk, returnValue, returnMessage);
        //	}
        //	catch (Exception ex)
        //	{
        //		return (userHelpDesk, 0, ex.Message);
        //	}
        //}

        public async Task<(IEnumerable<UserFeedback>, int, string)> GetAllFeedback(DateTime? FromDate, DateTime? ToDate)
        {
            List<UserFeedback> feedData = new List<UserFeedback>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            //get data default current to one month
            DateTime currentDate = DateTime.Now;
            DateTime defaultFromDate = currentDate.AddMonths(-1);
            DateTime defaultToDate = currentDate;
            DateTime effectiveFromDate = FromDate ?? defaultFromDate;
            DateTime effectiveToDate = ToDate ?? defaultToDate;
            //string FDate = effectiveFromDate.ToString("yyyy-MM-dd");
            //string TDate = effectiveToDate.ToString("yyyy-MM-dd");
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@FromDate", effectiveFromDate, DbType.DateTime);
                    parameters.Add("@ToDate", effectiveToDate, DbType.DateTime);
                    parameters.Add("@Query", "GetFeedBack", DbType.String);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<UserFeedback>("UPSERT_UserFeedback", parameters, commandType: CommandType.StoredProcedure);

                    if (data != null && data.Any())
                    {
                        return (data, ReturnValue, ReturnMessage);
                    }
                    else
                    {
                        ReturnMessage = "No issues found.";
                    }
                    var ErrorMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (feedData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (feedData, 0, ex.Message);
            }
        }

        public async Task<(int, string)> UpdateAttachment(int detailid, string filePath)
        {
            int returnValue = 0;
            string returnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", detailid);
                    parameters.Add("@FilePath", filePath);
                    parameters.Add("@Query", "Update_Attachment");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);
                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating attachment: {ex.Message}", ex);
            }

            return (returnValue, returnMessage);
        }

        //public async Task<(int, string)> submitreply(UserHelpDesk userHelpDesk)
        //{
        //	int helpDeskId = 0;
        //	int ReturnDetailID = 0;
        //	int returnValue = 0;
        //	string returnMessage = "";			

        //	try
        //	{
        //		using (var connection = _dapperApplicationContext.CreateConnection())
        //		{
        //			connection.Open();
        //			var parameters = new DynamicParameters();
        //			parameters.Add("@Id", userHelpDesk.Id);
        //			parameters.Add("@ResponseDate", userHelpDesk.ResponseDate);
        //			parameters.Add("@ModifiedDate", userHelpDesk.ModifiedDate);
        //			parameters.Add("@Remarks", userHelpDesk.Remark);
        //			parameters.Add("@FilePath", userHelpDesk.FilePath);
        //			parameters.Add("@ActionId", userHelpDesk.ActionId);
        //                  parameters.Add("@CreatedBy", userHelpDesk.CreatedBy);

        //			parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
        //			parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //			await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);					
        //			returnValue = parameters.Get<int>("@OutputID");
        //			returnMessage = parameters.Get<string>("@Message");
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		returnMessage = $"Error: {ex.Message}";
        //	}

        //	return (returnValue, returnMessage);
        //}



        //public async Task<(int, string)> submitreplyPPToInt(UserHelpDesk userHelpDesk)
        //{
        //	int helpDeskId = 0;
        //	int ReturnDetailID = 0;
        //	int returnValue = 0;
        //	string returnMessage = "";

        //	try
        //	{
        //		using (var connection = _dapperApplicationContext.CreateConnection())
        //		{
        //			connection.Open();
        //			var parameters = new DynamicParameters();
        //			parameters.Add("@Id", userHelpDesk.Id);
        //			parameters.Add("@ResponseDate", userHelpDesk.ResponseDate);
        //			parameters.Add("@ModifiedDate", userHelpDesk.ModifiedDate);
        //			parameters.Add("@Remarks", userHelpDesk.Remark);
        //			parameters.Add("@FilePath", userHelpDesk.FilePath);
        //			parameters.Add("@ActionId", userHelpDesk.ActionId);
        //			//parameters.Add("@From_UserType", 0);				
        //			parameters.Add("@CreatedBy", userHelpDesk.CreatedBy);
        //			parameters.Add("@Query", "SendintToPP");
        //			parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
        //			parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //			await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);
        //			returnValue = parameters.Get<int>("@OutputID");
        //			returnMessage = parameters.Get<string>("@Message");
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		returnMessage = $"Error: {ex.Message}";
        //	}

        //	return (returnValue, returnMessage);
        //}


        public async Task<(int, string)> submitreplyToNIC(UserHelpDesk userHelpDesk, string Query)
        {
            int helpDeskId = 0;
            int ReturnDetailID = 0;
            int returnValue = 0;
            string returnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", userHelpDesk.Id);
                    parameters.Add("@ApplicationCode", userHelpDesk.ApplicationCode);
                    parameters.Add("@Remarks", userHelpDesk.Remark);
                    parameters.Add("@FilePath", userHelpDesk.FilePath);
                    parameters.Add("@ResponseDate", userHelpDesk.ResponseDate);
                    parameters.Add("@ModifiedDate", userHelpDesk.ModifiedDate);
                    parameters.Add("@From_UserType", userHelpDesk.UserTypeId);
                    parameters.Add("@CreatedBy", userHelpDesk.CreatedBy);
                    parameters.Add("@ActionId", userHelpDesk.ActionId);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);
                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");
                }
            }
            catch (Exception ex)
            {
                returnMessage = $"Error: {ex.Message}";
            }

            return (returnValue, returnMessage);
        }
        //public async Task<(int, string)> submitreplyNICToPP(UserHelpDesk userHelpDesk)
        //{
        //	int helpDeskId = 0;
        //	int ReturnDetailID = 0;
        //	int returnValue = 0;
        //	string returnMessage = "";

        //	try
        //	{
        //		using (var connection = _dapperApplicationContext.CreateConnection())
        //		{
        //			connection.Open();
        //			var parameters = new DynamicParameters();
        //			parameters.Add("@Id", userHelpDesk.Id);
        //			parameters.Add("@ResponseDate", userHelpDesk.ResponseDate);
        //			parameters.Add("@ModifiedDate", userHelpDesk.ModifiedDate);
        //			parameters.Add("@Remarks", userHelpDesk.Remark);
        //			parameters.Add("@FilePath", userHelpDesk.FilePath);
        //			parameters.Add("@From_UserType", 0);
        //			parameters.Add("@CreatedBy", userHelpDesk.CreatedBy);
        //			parameters.Add("@Query", "SendNicToPP");
        //			parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
        //			parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //			await connection.ExecuteAsync("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);
        //			returnValue = parameters.Get<int>("@OutputID");
        //			returnMessage = parameters.Get<string>("@Message");
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		returnMessage = $"Error: {ex.Message}";
        //	}

        //	return (returnValue, returnMessage);
        //}


        public async Task<(IEnumerable<Comman_Action>, int, string)> GetCommonAction(string Query)
        {
            try
            {
                int ReturnValue = 0;
                string ReturnMessage = "";
                List<Comman_Action> dataList = new List<Comman_Action>();

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Common_Action>("Sp_Common_Action", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");

                    if (result != null && result.Any())
                    {
                        dataList = result.Select(row => new Comman_Action
                        {
                            Id = row.Id,
                            ActionId = row.ActionId,
                            Name = row.Name,
                            UseFor = row.UseFor,
                            ActionType = row.ActionType
                        }).ToList();
                    }

                    connection.Close();
                    return (dataList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(IEnumerable<IssuesApplication>, int, string)> GetIssueApplication(string Query, long UserId)
        {
            try
            {
                int returnValue = 0;
                string returnMessage = "";

                List<IssuesApplication> dataList = new List<IssuesApplication>();

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var result = await connection.QueryAsync<IssuesApplication>("Sp_Get_Issue_DropDown_List", parameters, commandType: CommandType.StoredProcedure);

                    returnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    returnMessage = parameters.Get<string>("@Message");

                    if (result != null && result.Any())
                    {
                        dataList = result.Select(row => new IssuesApplication
                        {
                            Id = row.Id,
                            ApplicationCode = row.ApplicationCode,
                            ApplicationNumber = row.ApplicationNumber,
                            AppCode = row.AppCode
                        }).ToList();
                    }

                    connection.Close();

                    return (dataList, returnValue, returnMessage);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(UserHelpDesk, int, string)> ViewIssueDetailsMovementHistory(int Id, int To_UserId, string Query)
        {
            IEnumerable<dynamic> listOfData = new List<dynamic>();
            UserHelpDesk Listda = new UserHelpDesk();
            int returnValue = 0;
            string returnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@HelpDeskId", Id);
                    parameters.Add("@UserId", To_UserId);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var result = await connection.QueryMultipleAsync("SP_Issue_Movement_History_View", parameters, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        Listda = result.Read<UserHelpDesk>().FirstOrDefault();
                        Listda.UserHelpDeskDetails = result.Read<UserHelpDesk_Detail>().ToList();
                    }
                    connection.Close();
                    return (Listda, 1, "");
                }
            }
            catch (Exception ex)
            {
                return (Listda, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<ApplicationBasicDetails> GetHelpDetailsByApp(long id, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.PPUserEmail = item.Email;
                            applicationBasicDetails.PPUserMobile = item.Mobile;
                            applicationBasicDetails.PPUserName = item.FirstName + " " + item.LastName;
                            applicationBasicDetails.OfficeEmail = item.OfficeEmail;

                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;

                            applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(item.ApplicationPurposeCode);
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;

                            applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(item.AppSubTypeCode);
                            applicationBasicDetails.applicationSubType.AppSubTypeName = item.AppSubTypeName;

                            applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(item.QuantumCode);
                            applicationBasicDetails.quantum.QuantumName = Convert.ToString(item.QuantumName);

                            applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);

                            applicationBasicDetails.applicationTypeCategory.AppTypeCatCode = Convert.ToInt32(item.ApplicationTypeCatCode);
                            applicationBasicDetails.applicationTypeCategory.AppTypeCatDesc = Convert.ToString(item.AppTypeCatDesc);

                            applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(item.WaterQualityTypeCode);
                            applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);

                            applicationBasicDetails.EC = Convert.ToString(item.EC);
                            applicationBasicDetails.OldApplicationNumber = Convert.ToString(item.OldApplicationNumber);
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.Address = Convert.ToString(item.Address);

                            applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);

                            applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                            applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                            applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);

                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.Latitude = Convert.ToDecimal(item.Latitude);
                            applicationBasicDetails.Longitude = Convert.ToDecimal(item.Longitude);

                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC); ;
                            applicationBasicDetails.OtherCGWADepartmentName = Convert.ToString(item.OtherCGWADepartmentName);
                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.OtherCGWAFromDate = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.OtherCGWAFromDate = item.OtherCGWAFromDate;
                            }
                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.OtherCGWAToDate = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.OtherCGWAToDate = item.OtherCGWAToDate;
                            }
                            applicationBasicDetails.OtherCGWATotalAmount = item.OtherCGWATotalAmount;
                            applicationBasicDetails.OtherCGWAFilePath = Convert.ToString(item.OtherCGWAFilePath);

                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            }
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);
                            if (item.isWetLandArea != null)
                            {
                                applicationBasicDetails.isWetLandArea = Convert.ToChar(item.isWetLandArea);
                            }
                            else
                            {
                                applicationBasicDetails.isWetLandArea = '0';
                            }

                            applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(item.WhetherIndustryIsMSME);
                            if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                            {
                                applicationBasicDetails.MSMETypeCode = item.MSMETypeCode;

                            }
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);


                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToInt32(item.QuantumKLY);

                            applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(item.DrinkingDomesticUse);
                            applicationBasicDetails.DewateringUse = Convert.ToBoolean(item.DewateringUse);
                            applicationBasicDetails.CommercialUse = Convert.ToBoolean(item.CommercialUse);
                            applicationBasicDetails.ConstructionUse = Convert.ToBoolean(item.ConstructionUse);


                            applicationBasicDetails.Submitted = Convert.ToByte(item.Submitted);
                            applicationBasicDetails.SubmittedDate = Convert.ToDateTime(item.SubmittedDate);
                            applicationBasicDetails.isActive = Convert.ToBoolean(item.isActive);
                            applicationBasicDetails.CreatedBy = Convert.ToInt32(item.CreatedBy);
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);


                            applicationBasicDetails.objUserNswsM.ApprovalId = Convert.ToString(item.ApprovalId);
                            applicationBasicDetails.objUserNswsM.InvestorSwsId = Convert.ToString(item.InvestorSwsId);
                            applicationBasicDetails.objUserNswsM.InvestorReqId = Convert.ToString(item.InvestorReqId);
                            applicationBasicDetails.objUserNswsM.ProjectId = Convert.ToString(item.ProjectId);
                        }

                    }

                    var newDataGet = applicationBasicDetails;
                    var error = parameters.Get<string>("@Message");
                    var Output = parameters.Get<Int64>("@OutputID");
                    applicationBasicDetails.OutputID = Output;
                    applicationBasicDetails.ErrorMessage = error;
                    connection.Close();
                    return newDataGet;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }
}

