using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
	public class FormApplicationAssign : IApplicationAssign
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormApplicationAssign(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
		{
			_configuration = configuration;
			_dapperApplicationContext = dapperApplicationContext;
		}

		public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetProjectNamebyUserID(int UserID,int RoleId,string ApplicationMove)
		{
			List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
			int ReturnValue = 0;
			string ReturnMessage = "";
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@UserID", UserID);
					parameters.Add("@RoleID", RoleId);
					parameters.Add("@ApplicationMove", ApplicationMove);
                    parameters.Add("@Query", "GET_PROJECT_NAME_BY_USER", DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var data = await connection.QueryAsync("SP_GetProjectNamebyUser", parameters, commandType: CommandType.StoredProcedure);
					if (data != null)
					{
						ListOfData = data.AsEnumerable()
	                     .Select(row => new ApplicationBasicDetails
	                       {
		                    AppMovementHistoryID = (int)Convert.ToInt64(row.Field<object>("AppMovementHistoryID")),
							ApplicationCode = row.ApplicationCode,
							ProjectName = row.ProjectName
	                 }).ToList();

					}
					//ReturnValue = parameters.Get<Int32>("@OutputID");
					//ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
				}
				return (ListOfData, ReturnValue, ReturnMessage);
			}
			catch (Exception ex)
			{
				return (ListOfData, 0, ex.Message);
			}
		}

		public async Task<(int, string)> UpdateTouserID(List<string> applicationCodes, int FromUserID, int ToUserID, int RoleID,string ApplicationMove)
		{
			
			DataTable Update_ApplicationCode = new DataTable();
			Update_ApplicationCode.Columns.Add("ApplicationCode", typeof(long)); 

			foreach (var code in applicationCodes)
			{
				Update_ApplicationCode.Rows.Add(Convert.ToInt64(code)); 
			}

			int ReturnValue = 0;
			string ReturnMessage = "";
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();

					
					var parameters = new DynamicParameters();
					parameters.Add("@Update_ApplicationCode", Update_ApplicationCode.AsTableValuedParameter());
					parameters.Add("@ApplicationMove", ApplicationMove, DbType.String);
					parameters.Add("@FromUserID", FromUserID, DbType.Int32);
					parameters.Add("@ToUserID", ToUserID, DbType.Int32);
					parameters.Add("@RoleID", RoleID, DbType.Int32);
                    parameters.Add("@Query", "UPDATED_TO_USER_ID", DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, size: 100, direction: ParameterDirection.Output);
					var data = await connection.QueryAsync("SP_GetProjectNamebyUser", parameters, commandType: CommandType.StoredProcedure);					
					ReturnValue = parameters.Get<int>("@OutputID");
					ReturnMessage = parameters.Get<string>("@Message");

					connection.Close();
				}
				return (ReturnValue, ReturnMessage);
			}
			catch (Exception ex)
			{
				return (0, ex.Message); 
			}
		}

	}
}
