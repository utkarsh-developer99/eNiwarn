using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.Report;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static eNiwarn.Domain.Base.Comman;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using eNiwarn.Domain.Entities.Internal.Report;

namespace eNiwarn.Infrastructure.Data.DataAccess.Report
{
    public class NOCAPPendingChargeVerify : INOCAPPendingCharge
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public NOCAPPendingChargeVerify(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<OrgDashBoardAllData>, int, string)> SP_IN_PendingCharge_AllData(int ApplicationTypeCode,
            int actionId, string firstDay, string lastDay, int officeId)
        {
            List<OrgDashBoardAllData> list_datas = new List<OrgDashBoardAllData>();
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int32);
                    parameters.Add("@ActionID", actionId, DbType.Int32);
                    parameters.Add("@OfficeId", officeId, DbType.Int32);
                    parameters.Add("@FromDate", firstDay);
                    parameters.Add("@ToDate", lastDay);
                    var data = await connection.QueryAsync<OrgDashBoardAllData>("SP_RPT_Get_ApplicationDetail_PendingCharge_Verify", parameters, commandType: CommandType.StoredProcedure);
                    list_datas = data.ToList();
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (list_datas, 1, error);
                }
            }
            catch (Exception ex)
            {
                return (list_datas, 0, ex.Message);
            }
        }

        public async Task<(List<NOCAPPendingCharge>, int, string)> SP_RPT_IN_PENDINGCHARGE_Count(int ApplicationPurposeCode, string firstDay, string lastDay, int officeid, int ApplicationTypeCode)
        {
            List<NOCAPPendingCharge> datas = new List<NOCAPPendingCharge>();
            try
            {
                DateTime FDate = Convert.ToDateTime(firstDay);
                DateTime TDate = Convert.ToDateTime(lastDay);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int64);
                    parameters.Add("@OfficeId", officeid, DbType.Int32);
                    parameters.Add("@FromDate", firstDay);
                    parameters.Add("@ToDate", lastDay);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync<NOCAPPendingCharge>("SP_RPT_IN_PENDINGCHARGE_Count", parameters, commandType: CommandType.StoredProcedure);
                    datas = data.ToList();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (datas, ReturnValue, error);
                }
            }
            catch (Exception ex)
            {
                return (datas, 0, ex.Message);
            }
        }
    }
}
