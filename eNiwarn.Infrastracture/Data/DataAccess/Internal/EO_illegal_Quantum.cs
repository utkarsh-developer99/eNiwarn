using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class EO_illegal_Quantum : I_EO_illegal_Quantum
    {

        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public EO_illegal_Quantum(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        //public async Task<(IEnumerable<EOImposeECONillegalQuantum>, int, string)> sp_IN_Get_EO_illegal_Quantum(long ApplicationCode)
        //{
        //    int ReturnValue = 0;
        //    string ReturnMessage = "";
        //    List<EOImposeECONillegalQuantum> dataList = new List<EOImposeECONillegalQuantum>();
        //    try
        //    {
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@ApplicationCode", ApplicationCode, dbType: DbType.Int64);
        //            parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
        //            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //            parameters.Add("@Query", "GetByAppCode", DbType.String);
        //            var data = await connection.QueryAsync<EOImposeECONillegalQuantum>("SP_IN_EO_Impose_EC_ON_illegal_Quantum", parameters, commandType: CommandType.StoredProcedure);
        //            ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
        //            ReturnMessage = parameters.Get<string>("@Message");
        //            if (!data.IsNullOrEmpty())
        //            {
        //                dataList = data.AsEnumerable()
        //                    .Select(row => new EOImposeECONillegalQuantum
        //                    {
        //                        ApplicationCode = row.ApplicationCode,
        //                        FromDate = row.FromDate,
        //                        ToDate = row.ToDate,
        //                        QuantumKLD = row.QuantumKLD,
        //                        NoOfDays = row.NoOfDays,
        //                    }).ToList();
        //            }
        //            connection.Close();
        //            return (dataList, ReturnValue, ReturnMessage);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return (dataList, 0, ex.Message);
        //    }
        //}
    }
}
