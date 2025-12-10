using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class InvoiceJournal : IInvoiceJournal
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public InvoiceJournal(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(int, string)> add_invoiceLog(long ApplicationCode, int stateCode, string receiptID, string errorMassage, string bodymsg)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@stateCode", stateCode, DbType.Int32);
                    parameters.Add("@ReciptID", receiptID, DbType.String);
                    parameters.Add("@str_ErrorMessage", errorMassage, DbType.String);
                    parameters.Add("@str_TemplateBody", bodymsg, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("sp_InvoiceLog", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(ApplicationBasicDetails, int, string)> GetApplicationBasicDetails(long ApplicationCode)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", ApplicationCode, DbType.Int64);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync<dynamic>("sp_PP_ApplicationDetailByAppCode", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.StateName = Convert.ToString(item.StateName);
                        }
                    }
                    var newDataGet = applicationBasicDetails;
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return (newDataGet, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }
        }


        public async Task<(IEnumerable<Domain.Entities.PP.InvoiceJournal>, int, string)> GetInvoiceJournalByAppCode(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<eNiwarn.Domain.Entities.PP.InvoiceJournal> listPassbook = new List<eNiwarn.Domain.Entities.PP.InvoiceJournal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@bintApplicationCode", ApplicationCode, DbType.String);
                    //parameters.Add("@Query", "Get_By_Code", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetApplicationInvoiceJournal", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        listPassbook = data.AsEnumerable()
                       .Select(row => new Domain.Entities.PP.InvoiceJournal
                       {
                           InvoiceId = row.InvoiceId,
                           ApplicationCode = row.ApplicationCode,
                           ApplicationNumber = row.ApplicationNumber,
                           TransactionDate = row.TransactionDate,
                           ReceiptNo = row.ReceiptNo,
                           DebitAmount = row.DebitAmount,
                           CreditAmount = row.CreditAmount,
                           Balance = row.Balance,
                           StateCode=row.StateCode,
                       }).ToList();
                    }
                    return (listPassbook, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (listPassbook, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<Domain.Entities.PP.InvoiceJournal>, int, string)> Get_PP_ApplicationCode(int UserID)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<eNiwarn.Domain.Entities.PP.InvoiceJournal> listPassbook = new List<eNiwarn.Domain.Entities.PP.InvoiceJournal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserID, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("Get_PP_ApplicationCode", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        listPassbook = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.InvoiceJournal
                            {
                                ApplicationCode = row.ApplicationCode,
                                ApplicationNumber=row.ApplicationNumber,
                            }).ToList();
                    }
                    connection.Close();
                    return (listPassbook, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (listPassbook, 0, ex.Message);
            }
        }

       
    }
}
