using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.Report
{
    public class MovementHistoryReport : IMovementHistroyReport
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public MovementHistoryReport(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(IEnumerable<Domain.Entities.Internal.ApplicationMovementHistory>, int, string)> Sp_MovementHistoryReport(string Mode, DateTime FromDate, DateTime ToDate, string ApplicationCode)
        {
            string FDate = FromDate.ToString("dd/MM/yyyy");
            string TDate = ToDate.ToString("dd/MM/yyyy 23:59:59");
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@Mode", Mode, DbType.String);
                    parameters.Add("@FromDate", FDate, DbType.DateTime);
                    parameters.Add("@ToDate", TDate, DbType.DateTime);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("Sp_MovementHistoryReport", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListMH = data.AsEnumerable()
                       .Select(row => new Domain.Entities.Internal.ApplicationMovementHistory
                       {
                           ApplicationCode = row.ApplicationCode,
                           ApplicationNumber = row.ApplicationNumber,
                           FromUserID = row.FromUserID,
                           FromUser = row.FromUser,
                           FromUserMail = row.FromUserMail,
                           ToUserID = row.ToUserID,
                           ToUser = row.ToUser,
                           ToUserMail = row.ToUserMail,
                           StageName = row.StageName,
                           ActionName = row.ActionName,
                           ReceiptDate = row.ReceiptDate,
                           Remarks = row.Remarks,
                           Noting = row.Noting,
                           FilePath = row.FilePath,
                           ProjectName = row.ProjectName,
                           HistoryType = row.HistoryType,
                           OldFromUser = row.Old_FromUser,
                           OldToUser = row.Old_ToUser
                       }).ToList();
                    }
                    return (ListMH, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListMH, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<ApplicationMovementHistory>, int, string)> Sp_Rpt_MovementHistoryView(string Mode, DateTime FromDate, DateTime ToDate, string ApplicationCode)
        {
            string TDate = ToDate.ToString("dd/MM/yyyy 23:59:59");
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.ApplicationMovementHistory> ListMH = new List<Domain.Entities.Internal.ApplicationMovementHistory>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@Mode", Mode, DbType.String);
                    parameters.Add("@FromDate", FromDate, DbType.DateTime);
                    parameters.Add("@ToDate", Convert.ToDateTime(TDate), DbType.DateTime);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("Sp_Rpt_MovementHistoryView", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListMH = data.AsEnumerable()
                       .Select(row => new Domain.Entities.Internal.ApplicationMovementHistory
                       {
                           ApplicationCode = row.ApplicationCode,
                           WorkflowID = row.WorkflowID,
                           WFStageID = row.WFStageID,

                           FromUserID = row.FromUserID,
                           ToUserID = row.ToUserID,
                           StageID = row.StageID,
                           ActionID = row.ActionID,
                           ReceiptDate = row.ReceiptDate,
                           Remarks = row.Remarks,
                           Noting = row.Noting,
                           FilePath = row.FilePath,

                       }).ToList();
                    }
                    return (ListMH, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListMH, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<Domain.Entities.PP.ApplicationBasicDetails>, int, string)> Sp_CompleteMovementHistoryReport(string Mode, long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.ApplicationBasicDetails> ListMH = new List<Domain.Entities.PP.ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Mode", Mode, DbType.String);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("Sp_CompleteMovementHistoryReport", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListMH = data.AsEnumerable()
                       .Select(row => new Domain.Entities.PP.ApplicationBasicDetails
                       {
                           applicationMovementHistory = new Domain.Entities.Internal.ApplicationMovementHistory
                           {
                               ApplicationCode = row.ApplicationCode,
                               ApplicationNumber = row.ApplicationNumber,
                               FromUser = row.FromUser,
                               ToUser = row.ToUser,
                               StageName = row.StageName,
                               ActionName = row.ActionName,
                               ReceiptDate = row.ReceiptDate,
                               Remarks = row.Remarks,
                               ProjectName = row.ProjectName
                           }
                       }).ToList();
                    }
                    return (ListMH, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListMH, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<Domain.Entities.PP.ApplicationBasicDetails>, int, string)> Sp_CompleteApplicationHistoryReport(string Mode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.ApplicationBasicDetails> ListMH = new List<Domain.Entities.PP.ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@Mode", Mode, DbType.String);
                    //parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("Sp_CompleteMovementHistoryReport", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListMH = data.AsEnumerable()
                       .Select(row => new Domain.Entities.PP.ApplicationBasicDetails
                       {
                           ApplicationCode = row.ApplicationCode,
                           ApplicationNumber = row.ApplicationNumber,
                           ProjectName = row.ProjectName,
                           QuantumKLD = row.QuantumKLD,
                           QuantumKLY = row.QuantumKLY
                       }).ToList();
                    }
                    return (ListMH, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListMH, 0, ex.Message);
            }
        }
    }
}
