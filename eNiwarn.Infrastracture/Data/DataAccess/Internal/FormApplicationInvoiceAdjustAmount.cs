using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Infrastructure.Interface.Internal;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class FormApplicationInvoiceAdjustAmount : IApplicationInvoiceAdjustAmount
    {
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormApplicationInvoiceAdjustAmount(IConfiguration configuration,DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<ApplicationInvoiceAdjustAmount>, int, string)> GetApplicationInvoiceAdjustAmount(string Mode)
        {
			string ReturnMessage = "";
			int ReturnValue=0;
			List<ApplicationInvoiceAdjustAmount> ListMH = new List<ApplicationInvoiceAdjustAmount>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();

					parameters.Add("@Mode", Mode, DbType.String);					
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var data = await connection.QueryAsync("SP_GetApplicationInvoiceAdjustAmount", parameters, commandType: CommandType.StoredProcedure);
					ReturnMessage = parameters.Get<string>("@Message");
					ReturnValue = parameters.Get<Int32>("@OutputID");
					connection.Close();
					if (!data.IsNullOrEmpty())
					{
						ListMH = data.AsEnumerable()
					   .Select(row => new Domain.Entities.Internal.ApplicationInvoiceAdjustAmount
					   {
						   RefApplicationCode = row.RefApplicationCode,
						   RefNocNumber = row.RefNocNumber,
						   RefInvoiceId = row.RefInvoiceId,
						   PaymentHead = row.PaymentHead,
						   AdjustableAmount = row.AdjustableAmount,
						   AdjustBy = row.AdjustBy,
						   AdjustOn = row.AdjustOn,
						   AdjustSystemIP = row.AdjustSystemIP,						  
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

        public async Task<(List<eNiwarn.Domain.Entities.Internal.ApplicationInvoiceAdjustAmount>, int, string)> GetInvoiceAdjustAmount(long? RefAppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<eNiwarn.Domain.Entities.Internal.ApplicationInvoiceAdjustAmount> ListOfData = new List<eNiwarn.Domain.Entities.Internal.ApplicationInvoiceAdjustAmount>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@RefApplicationCode", RefAppCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_GetInvoiceAdjustAmount", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (data != null)
                    {
                        ListOfData = data.AsEnumerable()
                           .Select(item => new eNiwarn.Domain.Entities.Internal.ApplicationInvoiceAdjustAmount
                           {
                               PaymentHead = item.PaymentHead,
                               AdjustableAmount = item.AdjustableAmount,
                               AdjustOn = item.AdjustOn,
                               PaidAmount = item.PaidAmount,
                               PendingAmount = item.PendingAmount,
                               PaymentDate = item.PaymentDate,
                               AdjustmentStatus = item.AdjustmentStatus,
                               RefInvoiceId = item.RefInvoiceId != null ? Convert.ToInt64(item.RefInvoiceId) : 0,
                               NewInvoiceId = item.NewInvoiceId != null ? Convert.ToInt64(item.NewInvoiceId) : 0,
                               RefApplicationCode = item.RefApplicationCode != null ? Convert.ToInt64(item.RefApplicationCode) : 0,
                               NewApplicationCode = item.NewApplicationCode != null ? Convert.ToInt64(item.NewApplicationCode) : 0,
                           }).ToList();
                    }
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                ReturnMessage = ex.Message + " " + ex.InnerException;
                ReturnValue = 0;
                return (ListOfData, ReturnValue, ReturnMessage);
            }
        }


        public async Task<(IList<dynamic>, int, string)> InvoicePaymentDetails_Import(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var objList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "", DbType.String);
                    dynamic data = await connection.QueryAsync("SP_Rejected_ImportApplication_Invoive_OP_Details", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objList, 0, ex.Message);
            }
        }
    }
}
