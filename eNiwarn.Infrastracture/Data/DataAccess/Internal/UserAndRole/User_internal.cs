using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Internal.UaerAndRole;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;
using static Dapper.SqlMapper;
using static eNiwarn.Infrastructure.Utility.Utility;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.UserAndRole
{
    public class User_internal :  IUser_internal
    {

        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public User_internal(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public  async Task<Users_Internal> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBY_ID_All_DATA", DbType.String);
                    //var data = await connection.QueryAsync<Users_Internal>("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryMultipleAsync("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);
                    var usersInternal = data.Read<Users_Internal>().FirstOrDefault();
                    if (usersInternal != null)
                    {
                        // Read RoleID values if needed
                        usersInternal.RoleID = data.Read<int>().ToList();
                    }
                    connection.Close();
                    return usersInternal;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public  async Task<(IEnumerable<Users_Internal>,int,string)> GetAllAsync(int OfficeID)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var ObjUsers_Internal = new List<Users_Internal>();
                try
                {
                    using (var connection = _dapperApplicationContext.CreateConnection())
                    {
                        connection.Open();
                        var parameters = new DynamicParameters();
                        parameters.Add("@OfficeID", OfficeID, DbType.Int32);
                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                        parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Users_Internal>("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);
                        connection.Close();
                    return (data.ToList() ,ReturnValue, ReturnMessage);
                    }
                }
                catch (Exception ex)
                {
                return (ObjUsers_Internal, 0, ex.Message);
            }

        }

        public async  void InsertAsync(Users_Internal entity)
        {
            try
            {
                DataTable DtRole = new DataTable();
                DtRole.Columns.Add("RoleId", typeof(Int32));
                foreach (var item in entity.RoleID)
                {
                    DtRole.Rows.Add(item);
                }

                if (entity.UserID != 0)
                {
                    if (entity.Action != "Delete")
                    {
                        entity.isActive = true;
                        entity.isDeleted = false;
                        entity.Query = "UPDATE_DATA";
                    }
                    else
                    {
                        entity.isActive = true;
                        entity.isDeleted = true;
                        entity.Query = "DELETE_BYID";
                    }
                }
                else
                {
                    entity.isActive = true;
                    entity.isDeleted = false;
                    entity.Query = "INSERT_DATA";
                }
                using IDbConnection connection = _dapperApplicationContext.CreateConnection();
                string Message;
                int OutputID;
                connection.Open();
                DynamicParameters parameters = new DynamicParameters(new
                {
                    InternalUserRoles = DtRole.AsTableValuedParameter(),
                    Query = entity.Query,
                    IsActive = entity.isActive,
                    IsDeleted = entity.isDeleted,
                    UserID = entity.UserID,
                    OfficeID = entity.OfficeID,
                    UserName = entity.UserName,
                    Designation = entity.Designation,
                    Email = entity.Email,
                    PasswordHash = entity.PasswordHash,
                    SystemIP = entity.SystemIP,
                    Mobile = entity.Mobile,
                    CreatedBy = entity.CreatedBy,
                    //Message =  ParameterDirection.Output,
                    //OutputID = ParameterDirection.Output 
                });
                parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                CommandType? commandType = CommandType.StoredProcedure;
                connection.Execute("SP_In_Users_Internal", parameters, null, null, commandType);

                entity.ErrorMessage = parameters.Get<string>("@Message");
                entity.OutputID = parameters.Get<long>("@OutputID");


                connection.Close();



            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async  void UpdateAsync(Users_Internal entity)
        {
            try
            {
                entity.isActive = true;
                entity.isDeleted = false;
                entity.Query = "CHANGE_PASSWORD";
                using IDbConnection connection = _dapperApplicationContext.CreateConnection();
                string Message;
                int OutputID;
                connection.Open();
                DynamicParameters parameters = new DynamicParameters(new
                {
                    Query = entity.Query,
                    IsActive = entity.isActive,
                    IsDeleted = entity.isDeleted,
                    UserID = entity.UserID,
                    PasswordHash = entity.PasswordHash,
                    SystemIP = entity.SystemIP,
                    CreatedBy = entity.CreatedBy
                });
                parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                CommandType? commandType = CommandType.StoredProcedure;
                connection.Execute("SP_In_Users_Internal", parameters, null, null, commandType);
                entity.ErrorMessage = parameters.Get<string>("@Message");
                entity.OutputID = parameters.Get<long>("@OutputID");
                connection.Close();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(Users_Internal, int, string)> GetInternalUsersById(string email, string mobile, char flag)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Users_Internal ObjUsers_Internal = new Users_Internal();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Email", email, DbType.String);
                    parameters.Add("@Mobile", mobile, DbType.String);
                    parameters.Add("@chFlag", flag, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBY_EMAIL_MOB_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<Users_Internal>("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (ObjUsers_Internal, 0, ex.Message);
            }
        }

        public async Task<(int, string)> UpdateForUserPassword(Users_Internal users_Internal)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Users_Internal ObjUsers_Internal = new Users_Internal();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", users_Internal.UserID, DbType.Int32);

                    parameters.Add("@Email", users_Internal.Email, DbType.String);
                    parameters.Add("@Mobile", users_Internal.Mobile, DbType.String);

                    parameters.Add("@PasswordHash", users_Internal.PasswordHash, DbType.String);
                    parameters.Add("@CreatedBy", users_Internal.CreatedBy);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_BY_PASSWORD_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<Users_Internal>("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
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

        public async Task<(int, string)> UpdateInternalUserPassword(Users_Internal users_Internal)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Users_Internal ObjUsers_Internal = new Users_Internal();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", users_Internal.UserID, DbType.Int32);

                    parameters.Add("@Email", users_Internal.Email, DbType.String);
                    parameters.Add("@Mobile", users_Internal.Mobile, DbType.String);
                    parameters.Add("@OldPassword", users_Internal.OldPassword, DbType.String);
                    parameters.Add("@PasswordHash", users_Internal.PasswordHash, DbType.String);
                    parameters.Add("@PANCardNo", "", DbType.String);
                    parameters.Add("@CreatedBy", users_Internal.CreatedBy);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "INTERNAL", DbType.String);
                    var Datas = await connection.QueryAsync<Users_Internal>("SP_Changed_Users_Password", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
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

        public async Task<(int, string)> UpdateForUserBySMS(Users_Internal users_Internal)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Users_Internal ObjUsers_Internal = new Users_Internal();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", users_Internal.UserID, DbType.Int32);

                    parameters.Add("@Email", users_Internal.Email, DbType.String);
                    parameters.Add("@Mobile", users_Internal.Mobile, DbType.String);
                    parameters.Add("@SMSOTP", users_Internal.SMSOTP, DbType.String);
                    parameters.Add("@CreatedBy", users_Internal.CreatedBy);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_BY_SMS_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<Users_Internal>("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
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

        public async Task<(int, string)> UpdateForUserByEmail(Users_Internal users_Internal)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Users_Internal ObjUsers_Internal = new Users_Internal();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", users_Internal.UserID, DbType.Int32);

                    parameters.Add("@Email", users_Internal.Email, DbType.String);
                    parameters.Add("@Mobile", users_Internal.Mobile, DbType.String);
                    parameters.Add("@EmailOTP", users_Internal.EmailOTP, DbType.String);
                    parameters.Add("@CreatedBy", users_Internal.CreatedBy);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_BY_EMAIL_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<Users_Internal>("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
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

        public async Task<(IEnumerable<Users_Internal>, int, string)> GetAllUserDetails(int OfficeID, int StateCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Users_Internal> ListUI = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@OfficeID", OfficeID, DbType.Int32);
                    parameters.Add("@StateCode", StateCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SELECT_LIST_DATA_USER_DETAILS", DbType.String);
                    var data = await connection.QueryAsync("SP_In_Users_Internal", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListUI = data.AsEnumerable()
                       .Select(row => new eNiwarn.Domain.Entities.Internal.UsersAndRole.Users_Internal
                       {
                           OfficeID = row.OfficeID,
                           OfficeName = row.OfficeName,
                           UserName = row.UserName,
                           Designation = row.Designation,
                           Email = row.Email,
                           Mobile = row.Mobile,
                           UserID = row.UserID,
                       }).ToList();
                    }
                    return (ListUI, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListUI, 0, ex.Message);
            }
        }

		public async Task<(IEnumerable<Users_Internal>, int, string)> GetAllUserInternal(int OfficeID, int RoleID)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<Users_Internal> ListUI = new List<Users_Internal>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@OfficeID", OfficeID,DbType.Int32);					
					parameters.Add("@RoleID", RoleID,DbType.Int32);					
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@Query", "GET_ROLEWISE_USER_FROM", DbType.String);
					var data = await connection.QueryAsync("SP_GetProjectNamebyUser", parameters, commandType: CommandType.StoredProcedure);
					//ReturnMessage = parameters.Get<string>("@Message");
					//ReturnValue = parameters.Get<Int32>("@OutputID");UserID
					connection.Close();
					if (!data.IsNullOrEmpty())
					{
						ListUI = data.AsEnumerable()
					   .Select(row => new eNiwarn.Domain.Entities.Internal.UsersAndRole.Users_Internal
					   {			   
						   //RoleID=row.RoleID,
						   UserName = row.UserName,
						   Designation = row.Designation,
						   Email = row.Email,						 
						   UserID = row.UserID,
					   }).ToList();
					}
					return (ListUI, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (ListUI, 0, ex.Message);
			}
		}

        public async Task<(IEnumerable<Users_Internal>, int, string)> GetAllUserInternalForToUser(int OfficeID, int RoleID)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Users_Internal> ListUI = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OfficeID", OfficeID, DbType.Int32);
                    parameters.Add("@RoleID", RoleID, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_ROLEWISE_USER_TO", DbType.String);
                    var data = await connection.QueryAsync("SP_GetProjectNamebyUser", parameters, commandType: CommandType.StoredProcedure);
                    //ReturnMessage = parameters.Get<string>("@Message");
                    //ReturnValue = parameters.Get<Int32>("@OutputID");UserID
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListUI = data.AsEnumerable()
                       .Select(row => new eNiwarn.Domain.Entities.Internal.UsersAndRole.Users_Internal
                       {
                           //RoleID=row.RoleID,
                           UserName = row.UserName,
                           Designation = row.Designation,
                           Email = row.Email,
                           UserID = row.UserID,
                       }).ToList();
                    }
                    return (ListUI, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListUI, 0, ex.Message);
            }
        }
    }
}
