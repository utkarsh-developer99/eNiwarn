using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal.RaiseQuery;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Domain.Entities.User;
using static eNiwarn.Domain.Base.Comman;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormEAC : IFormEAC
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormEAC(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }


        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> SP_IN_EAC_CountUpgrade(long AppCode, string AppNo)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@ApplicationNumber", AppNo, DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync("SP_IN_EAC_CountUpgrade", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = item.ApplicationNumber;
                            applicationBasicDetails.ProjectName = item.ProjectName;

                            dataList.Add(applicationBasicDetails);
                        }
                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");

                    //var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message);
            }

        }


        async Task<(ApplicationBasicDetails, int, string)> IFormEAC.SP_IN_EAC_CountUpgrade(ApplicationBasicDetails app, long ApplicationCode, int EACCount)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";

            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);

                    parameters.Add("@EAC_Count", EACCount, DbType.Int32);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "Save", DbType.String);

                    var data = await connection.ExecuteAsync(sql: "SP_IN_EAC_CountUpgrade", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (app, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (app, 0, ex.Message);
            }

        }


     

        public async Task<(IEnumerable<dynamic>, int, string)> SP_IN_Rebate_All(string ApplicationCode, string FromDate, string ToDate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var dataList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@FromDate", FromDate, DbType.DateTime);
                    parameters.Add("@ToDate", ToDate, DbType.DateTime);
                    //parameters.Add("@Query", "BYSEARCH", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    dynamic data = await connection.QueryAsync("GetAll_NOCAP_Available_Rebate", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    dataList = data;
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (dataList, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<dynamic>, int, string)> SP_IN_RecommendedChangeQuantum_All(string ApplicationCode, string FromDate, string ToDate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var dataList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@FromDate", FromDate, DbType.DateTime);
                    parameters.Add("@ToDate", ToDate, DbType.DateTime);
                    //parameters.Add("@Query", "BYSEARCH", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    dynamic data = await connection.QueryAsync("GetAll_RecommendedChangeQuantum", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    dataList = data;
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (dataList, 0, ex.Message);
            }
        }
    }
}
