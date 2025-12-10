using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Domain.ViewModel;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;
using static eNiwarn.Domain.Base.Comman;
using static eNiwarn.Infrastructure.Utility.Utility;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;
        private readonly string _connectionString;

        string connectionString = ConnectionString.CName;

        public UserRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultDatabase");
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(int, string)> UpdateUsers(Users users)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@ID", users.UserID, DbType.Int64);
                    parameters.Add("@Filter1", users.Email, DbType.String);
                    parameters.Add("@Filter2", users.Mobile, DbType.String);
                    parameters.Add("@Filter3", users.PANCardNo, DbType.String);                  
                    parameters.Add("@Filter5", Convert.ToString(users.SMSOTP), DbType.String);
                    parameters.Add("@Filter6", Convert.ToString(users.EmailOTP), DbType.String);
                    parameters.Add("@Filter7", Convert.ToString(users.ModifiedBy), DbType.String);                  
                    parameters.Add("@Filter9", Convert.ToString(users.RoleID), DbType.String);
                    //parameters.Add("@Filter10", users.PasswordHash, DbType.String);
                    //parameters.Add("@Filter11", users.EmailValid, DbType.Boolean);

                    parameters.Add("@Option", "Update_User", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    CommandType? commandType = CommandType.StoredProcedure;
                    var data = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@Output_ID");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (ReturnValue, ex.Message);
            }
        }

        //public void DeleteUsers(int? id)
        //{
        //    using (SqlConnection con = new SqlConnection(_connectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("sp_GetDataAllRegistrationFromDB", con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@ID", id);
        //        con.Open();
        //        cmd.ExecuteNonQuery();
        //        con.Close();
        //    }
        //}


        public async Task<(IEnumerable<Users>, int, string)> GetAllUser()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var lstUsers = new List<Users>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Option", "List_User", DbType.String);
                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.QueryAsync<Users>("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);
                    lstUsers = Datas.ToList();
                    ReturnValue = parameters.Get<Int32>("@Output_ID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (lstUsers, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (lstUsers, ReturnValue, ex.Message);
            }
        }

        public async Task<(Users, int, string)> GetUsersById(long? id)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var vMUsers = new Users();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@ID", id, DbType.String);

                    parameters.Add("@Option", "GetById_User", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.QueryAsync<Users>("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);
                    vMUsers = Datas.FirstOrDefault() as Users;
                    ReturnValue = parameters.Get<Int32>("@Output_ID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (vMUsers, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (vMUsers, 0, ex.Message);
            }
        }

        public async Task<(long, int, string)> InsertUsers(Users users)
        {
            long NewUserCode = 0;
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@ID", users.UserID, DbType.Int64);
                    parameters.Add("@Filter1", users.FirstName, DbType.String);
                    parameters.Add("@Filter2", users.LastName, DbType.String);
                    parameters.Add("@Filter3", users.Email, DbType.String);
                    parameters.Add("@Filter4", users.Mobile, DbType.String);
                    parameters.Add("@Filter5", users.PANCardNo, DbType.String);

                    parameters.Add("@Filter6", users.AddressLine1, DbType.String);
                    parameters.Add("@Filter7", users.AddressLine2, DbType.String);
                    parameters.Add("@Filter8", users.AddressLine3, DbType.String);
                    parameters.Add("@Filter9", users.StateCode.ToString(), DbType.String);
                    parameters.Add("@Filter10", users.DistrictCode.ToString(), DbType.String);

                    parameters.Add("@Filter11", users.PinCode.ToString(), DbType.String);
                    parameters.Add("@Filter12", users.Gender, DbType.String);
                    parameters.Add("@Filter13", users.SMSOTP, DbType.String);
                    parameters.Add("@Filter14", users.EmailOTP, DbType.String);
                    parameters.Add("@Filter15", users.CreatedBy.ToString());

                    parameters.Add("@Filter19", users.RoleID.ToString(), DbType.String);
                    parameters.Add("@Filter20", users.PasswordHash, DbType.String);

                    parameters.Add("@Filter21", users.EmailValid, DbType.Boolean);
                    parameters.Add("@Filter22", users.isActive, DbType.Boolean);

                    parameters.Add("@Option", "Insert_User", DbType.String);


                    parameters.Add("@NewUser_ID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);


                    CommandType? commandType = CommandType.StoredProcedure;
                    await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    NewUserCode = parameters.Get<Int64>("@NewUser_ID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@Output_ID");
                  
                    connection.Close();
                    return (NewUserCode, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (NewUserCode, 0, ex.Message);
            }
        }

        public async Task<(Users, int, string)> GetUsersById(string email, string mobile, string panCardNo, char flag)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var obj_Users = new Users();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@Filter1", email, DbType.String);
                    parameters.Add("@Filter2", mobile, DbType.String);
                    parameters.Add("@Filter3", panCardNo, DbType.String);
                    parameters.Add("@Filter4", flag, DbType.String);
                    parameters.Add("@Option", "GetByEmailAndMobile_User", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.QueryAsync<Users>("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@Output_ID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas.FirstOrDefault(), ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (obj_Users, 0, ex.Message);
                //Users.strMessage = ex.Message;
                //  throw;
            }
        }
        public async Task<(Users, int, string)> checkLogin(string userName, string password, char flag)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var Users = new Users();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Filter1", userName, DbType.String);
                    parameters.Add("@Filter2", password, DbType.String);
                    parameters.Add("@Filter3", flag.ToString(), DbType.String);
                    parameters.Add("@Option", "Login_User", DbType.String);
                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.QueryAsync<Users>("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);                   
					Users = Datas.FirstOrDefault();	
                    switch(Users.RoleID)
                    {
                        case 0:
                            Users.Role = RoleID.PPUser;
                            break;
                        case 1:
                            Users.Role = RoleID.SuperAdmin                                ;
                            break;
                        case 2:
                            Users.Role = RoleID.Admin;
                            break;
                    }
                    ReturnValue = parameters.Get<Int32>("@Output_ID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Users, ReturnValue,ReturnMessage);
                }             
            }
            catch (Exception ex)
            {
                return (Users, ReturnValue, ex.Message);
            }

        }
        public static string ReplaceNull(string value)
        {
            if (value == null)
            {
                return "";
            }
            else
            {
                return value;
            }
        }
        public static int ReplaceZero(int value)
        {
            if (value == 0)
            {
                return 0;
            }
            else
            {
                return value;
            }
        }

        public DateTime ReplaceNull(DateTime value)
        {
            if (value == null)
            {
                return DateTime.Now;
            }
            else
            {
                return value;
            }
        }

        public async Task<(long, int, string)> FullDetalsUpdateUsers(Users users)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@ID", users.UserID, DbType.String);
                    parameters.Add("@Filter1", users.FirstName, DbType.String);
                    parameters.Add("@Filter2", users.LastName, DbType.String);
                    parameters.Add("@Filter3", users.Email, DbType.String);
                    parameters.Add("@Filter4", users.Mobile, DbType.String);
                    parameters.Add("@Filter13", users.PANCardNo, DbType.String);

                    parameters.Add("@Filter5", Convert.ToString(users.ApplicantTypeCode), DbType.String);
                    parameters.Add("@Filter6", users.AddressLine1, DbType.String);
                    parameters.Add("@Filter7", users.AddressLine2, DbType.String);
                    parameters.Add("@Filter8", users.AddressLine3, DbType.String);
                    parameters.Add("@Filter9", Convert.ToString(users.StateCode), DbType.String);
                    parameters.Add("@Filter10", Convert.ToString(users.DistrictCode), DbType.String);
                    parameters.Add("@Filter11", Convert.ToString(users.PinCode), DbType.String);
                    parameters.Add("@Filter12", users.Gender, DbType.String);
                    parameters.Add("@Filter17", Convert.ToString(users.ModifiedBy), DbType.String);

                    parameters.Add("@Filter22", true, DbType.Boolean);
                    parameters.Add("@Option", "FullDetailsUpdate_User", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@Output_ID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (users.UserID, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception Ex)
            {
                return (0, 0, Ex.Message);
            }
        }

        public async Task<(Users_Internal, string)> checkInternalUserLogin(string userName, string password, char flag, string SystemIP)
        {
            List<string> Roles = new List<string>();
            Users_Internal ObjUsers_Internal = new Users_Internal();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@Email", userName, DbType.String);
                    parameters.Add("@PasswordHash", password, DbType.String);
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);

                    //var Datas = connection.QueryMultiple("SP_Internal_User_Login", parameters, commandType: CommandType.StoredProcedure);

                    var Datas = await connection.QueryMultipleAsync("SP_Internal_User_Login", parameters, commandType: CommandType.StoredProcedure);
                    while (!Datas.IsConsumed)
                    {
                        if (!Datas.IsConsumed)
                        {
                            ObjUsers_Internal = await Datas.ReadFirstOrDefaultAsync<Users_Internal>();
                        }
                        if (!Datas.IsConsumed)
                        {
                            ObjUsers_Internal.RoleID = (await Datas.ReadAsync<int>()).ToList();
                        }
                        if (!Datas.IsConsumed)
                        {
                            ObjUsers_Internal.Roles = (await Datas.ReadAsync<UserRole>()).ToList();
                        }
                    }
                    Datas.Dispose();

                    //ObjUsers_Internal = Datas.Read<Users_Internal>().FirstOrDefault();
                    //ObjUsers_Internal.RoleID = Datas.Read<Int32>().ToList();
                    //ObjUsers_Internal.Roles = Datas.Read<UserRole>().ToList();

                    //ObjUsers_Internal.RoleID = roleIds.ToList();
                    //ObjUsers_Internal.Roles = userRoles.ToList();
                    ObjUsers_Internal.ErrorMessage = parameters.Get<string>("@Message");
                    ObjUsers_Internal.OutputID = parameters.Get<Int64>("@OutputID");

                    connection.Close();
                    return (ObjUsers_Internal, "Success");
                }
            }
            catch (Exception ex)
            {
                return (ObjUsers_Internal, ex.Message); ;
            }
        }

        public async Task<(int, string)> UpdateByOTPEmail(Users customer)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ID", customer.UserID, DbType.String);
                    parameters.Add("@Filter3", customer.Email, DbType.String);
                    parameters.Add("@Filter14", Convert.ToString(customer.EmailOTP), DbType.String);

                    parameters.Add("@Filter17", Convert.ToString(customer.ModifiedBy), DbType.String);
                    parameters.Add("@Filter22", customer.isActive, DbType.Boolean);

                    parameters.Add("@Option", "Update_User_By_EMAIL_OTP", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@Output_ID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }


            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(int, string)> UpdateByOTPSMS(Users customer)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ID", customer.UserID, DbType.String);
                    parameters.Add("@Filter4", customer.Mobile, DbType.String);
                    parameters.Add("@Filter13", Convert.ToString(customer.SMSOTP), DbType.String);

                    parameters.Add("@Filter17", Convert.ToString(customer.ModifiedBy), DbType.String);
                    parameters.Add("@Filter22", customer.isActive, DbType.Boolean);

                    parameters.Add("@Option", "Update_User_By_SMS_OTP", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@Output_ID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(int, string)> UpdateBycreatePassword(Users customer)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Filter3", customer.Email, DbType.String);
                    parameters.Add("@Filter4", customer.Mobile, DbType.String);
                    parameters.Add("@Filter5", customer.PANCardNo, DbType.String);

                    parameters.Add("@Filter17", Convert.ToString(customer.ModifiedBy), DbType.String);
                    parameters.Add("@Filter20", customer.PasswordHash, DbType.String);
                    parameters.Add("@Filter22", true, DbType.Boolean);

                    parameters.Add("@Option", "Update_User_Create_PassWord", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@Output_ID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

		public async Task<(int, string)> UpdateExternalUserPassword(Users customer)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@UserID", customer.UserID, DbType.Int32);
					parameters.Add("@Email", customer.Email, DbType.String);
					parameters.Add("@Mobile", customer.Mobile, DbType.String);
					parameters.Add("@PANCardNo", customer.PANCardNo, DbType.String);

					parameters.Add("@CreatedBy", Convert.ToString(customer.ModifiedBy));
					parameters.Add("@PasswordHash", customer.PasswordHash, DbType.String);

					parameters.Add("@OldPassword", customer.OldPassword, DbType.String);

					parameters.Add("@Query", "EXTERNAL", DbType.String);

					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

					var data = await connection.ExecuteAsync("SP_Changed_Users_Password", parameters, commandType:CommandType.StoredProcedure);

					ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					return (ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (0, ex.Message);
			}
		}

        public async Task<(Users, int, string)> GetUsersByBothEMP(Users customer)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Users users = new Users();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Filter3", customer.Email, DbType.String);
                    parameters.Add("@Filter4", customer.Mobile, DbType.String);
                    parameters.Add("@Filter5", customer.PANCardNo, DbType.String);
                    parameters.Add("@Option", "FIND_DATA_FOR_USERS_EMP", DbType.String);

                    parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Users>("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@Output_ID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    users = data.FirstOrDefault();
                    connection.Close();
                    return (users, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (users, 0, ex.Message);
            }
        }

		public async Task<(int, string)> UpdateEmailAndMobileByUser(string Email, string OldEmail, string Mobile, string OldMobile, string SystemIP, char flag, string EMAILOTP)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			var obj_Users = new Users();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();

					parameters.Add("@Filter1", Email, DbType.String);
					parameters.Add("@Filter2", OldEmail, DbType.String);
					parameters.Add("@Filter3", Mobile, DbType.String);
					parameters.Add("@Filter4", OldMobile, DbType.String);
					parameters.Add("@Filter5", SystemIP, DbType.String);
					parameters.Add("@Filter6", flag.ToString(), DbType.String);
					parameters.Add("@Filter7", Convert.ToString(EMAILOTP), DbType.String);
					parameters.Add("@Option", "Update_Email_Mobile_OTP_By_User", DbType.String);

					parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

					var Datas = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);
					ReturnValue = parameters.Get<Int32>("@Output_ID");
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					return (ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (0, ex.Message);
				//Users.strMessage = ex.Message;
				//  throw;
			}
		}

		public async Task<(int, string)> UpdateEmailAndMobileByUser1(string Email, string OldEmail, string Mobile, string OldMobile, string SystemIP, char flag, long UserID)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			var obj_Users = new Users();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();

					parameters.Add("@Filter1", Email);
					parameters.Add("@Filter2", OldEmail);
					parameters.Add("@Filter3", Mobile);
					parameters.Add("@Filter4", OldMobile);
					parameters.Add("@Filter5", SystemIP);
					parameters.Add("@Filter6", flag.ToString());
					parameters.Add("@Filter7", UserID);
					parameters.Add("@Option", "Update_Email_Mobile_By_User");

					parameters.Add("@Output_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

					var Datas = await connection.ExecuteAsync("sp_GetDataAllRegistrationFromDB", parameters, commandType: CommandType.StoredProcedure);

					ReturnValue = parameters.Get<Int32>("@Output_ID");
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					return (ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (0, ex.Message);
				//Users.strMessage = ex.Message;
				//  throw;
			}
		}
        public async Task<(int, string)> FeedBackCreate(UserFeedback userFeedback,string UserMessage,string capture)
        {
            int returnValue = 0;
            string returnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@FirstName", userFeedback.FirstName);
                    parameters.Add("@LastName", userFeedback.LastName );
                    parameters.Add("@Email", userFeedback.Email);
                    parameters.Add("@PhoneNumber", userFeedback.PhoneNumber);
                    parameters.Add("@@UserMessage", UserMessage);
                    parameters.Add("@Captcha", userFeedback.Captcha); 
                    parameters.Add("@Bhunir_rating", userFeedback.Bhunir_rating);
                    parameters.Add("@Query", "FeedbackInsert");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    await connection.ExecuteAsync("UPSERT_UserFeedback", parameters, commandType: CommandType.StoredProcedure);

                    returnValue = parameters.Get<int>("@OutputID");
                    returnMessage = parameters.Get<string>("@Message");

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }

            return (returnValue, returnMessage);
        }
    }
}
