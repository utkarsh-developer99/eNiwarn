using Dapper;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal.EACDetails;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.EAC
{
    public class EACDecision  
    {

        private readonly DapperApplicationContext _dapperApplicationContext;
        public EACDecision(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }

        
        //public async Task<IEnumerable<EAC_Details>> sp_EACDecision()
        //{
        //    using (var connection = _dapperApplicationContext.CreateConnection())
        //    {

        //        try
        //        {
        //            connection.Open();
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@Query", "SELECT_LIST_DATA_BY_EACDecision", DbType.String);
        //            var data = await connection.QueryAsync<EAC_Details>("sp_EACDecision", parameters, commandType: CommandType.StoredProcedure);

        //            List<EAC_Details> dataList = new List<EAC_Details>();

        //            if (!data.IsNullOrEmpty())
        //            {
        //                foreach (var item in data)
        //                {
        //                    EAC_Details rs_rs = new EAC_Details();
        //                    rs_rs.EAC_DecisionCode = Convert.ToInt32(item.EAC_DecisionCode);
        //                    rs_rs.EAC_Decision = Convert.ToString(item.EAC_Decision);
        //                    dataList.Add(rs_rs);
        //                }

        //            }
        //            connection.Close();
        //            return data.ToList();
        //        }
        //        catch (Exception ex)
        //        {

        //            throw;
        //        }
        //    }
        //}


    }
}
