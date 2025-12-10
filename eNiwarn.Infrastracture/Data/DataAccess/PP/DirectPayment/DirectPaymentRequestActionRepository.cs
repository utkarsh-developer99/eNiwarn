using Dapper;
using eNiwarn.Infrastructure.Interface.PP.DirectPayment;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP.DirectPayment
{
    public class DirectPaymentRequestActionRepository:IDirectPaymentRequestAction
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;
        public DirectPaymentRequestActionRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<Domain.Entities.Payment.DirectPaymentRequestAction>, int, string)> GetList()
        {
            List<Domain.Entities.Payment.DirectPaymentRequestAction> list_Grievance = new List<Domain.Entities.Payment.DirectPaymentRequestAction>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();                    
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_DirectPaymentRequestStatus", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Payment.DirectPaymentRequestAction obj_DirectPayment = new Domain.Entities.Payment.DirectPaymentRequestAction();
                            obj_DirectPayment.ActionID =Convert.ToInt32(item.ActionID.ToString());
                            obj_DirectPayment.ActionDesc = item.ActionDesc.ToString();                        
                            list_Grievance.Add(obj_DirectPayment);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_Grievance, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_Grievance, 0, ex.Message);
            }
        }
    }
}
