using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Infrastructure.Interface.Internal.ApplicationLife;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.ApplicationLife
{
    public class ApplicationLife : IApplicationLife
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public ApplicationLife(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }



		public async Task<(IEnumerable<Domain.Entities.Internal.ApplicationLife.ApplicationLife>, int, string)> Sp_ApplicationLife(int UserId, string? ApplicationCode, DateTime FromDate, DateTime ToDate, string QueryName,int? WorkingDaysCount)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
			//string FDate = FromDate.ToString("dd/MM/yyyy 00:00:00");
			//string TDate = ToDate.ToString("dd/MM/yyyy 23:59:59");	
            List<Domain.Entities.Internal.ApplicationLife.ApplicationLife> objModel = new List<Domain.Entities.Internal.ApplicationLife.ApplicationLife>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", UserId, DbType.Int32);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
					parameters.Add("@FromDate", FromDate, DbType.DateTime);
					parameters.Add("@ToDate", ToDate, DbType.DateTime);
                    	parameters.Add("@WorkingDaysCount", WorkingDaysCount, DbType.Int32);		
                    parameters.Add("@Query", QueryName, DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("sp_IN_ApplicationLife", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
					ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
					if (data.Any())
                    {
                        objModel = data.AsEnumerable()
                       .Select(row => new Domain.Entities.Internal.ApplicationLife.ApplicationLife
                       {
                           ApplicationCode = row.ApplicationCode,
                           ApplicationNumber = row.ApplicationNumber,
						   StartDate =row.StartDate,
                           TotalDaysCount=row.Total_No_Of_DaysCount,
                           HolidayCount=row.HolidayCount,
                           WorkingDaysCount=row.WorkingDaysCount,
                           RaiseQueryDaysCount = row.RaiseQueryDays,
                       }).ToList();
                    }

                    return (objModel, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objModel, 0, ex.Message);
            }
        }

    }
}
