using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ConstructionCompletionDetailsDAL : IConstructionCompletionDetails
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public ConstructionCompletionDetailsDAL(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(ConstructionCompletionM,int,string)> constructionCompletionDetails(long ApplicationCode, String ConstructionYes, String NOCTakenYes, String NOCNo, DateTime DateConstructionValid, Int32 ConstructionQuantum, DateTime StartDateConstruction, DateTime DateOfCompletion, long OutputID)
        {
            ConstructionCompletionM obk_aa = new ConstructionCompletionM();
            try
            {
                
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@strGWCONSTRUCTION", ConstructionYes, DbType.String);
                    parameters.Add("@strNOCTAKEN", NOCTakenYes, DbType.String);
                    parameters.Add("@strNOCNO", NOCNo, DbType.String);
                    parameters.Add("@dtVALIDUPTO", DateConstructionValid, DbType.Date);
                    parameters.Add("@intQUANTUM", ConstructionQuantum, DbType.Int32);
                    parameters.Add("@dtSTARTDCONSTRUCTION", StartDateConstruction, DbType.Date);
                    parameters.Add("@dtDATEOFCOMPLETION", DateOfCompletion, DbType.Date);
                    //parameters.Add("@COMPLETIONCERTIFICATE", "", DbType.String);
                    //parameters.Add("@NOCCERTIFICATE", "", DbType.String); 
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.ExecuteAsync("sp_ConstructionCompletionDetails", param: parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    return (obk_aa, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (obk_aa, 0, ex.Message);
            }
             
        }

        public async Task<(IEnumerable<ConstructionCompletionM>,int,string)> GetConstructionCompletionDetails(long appCode)
        {
            List<ConstructionCompletionM> dataList = new List<ConstructionCompletionM>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync("sp_ConstructionCompletionDetails", parameters, commandType: CommandType.StoredProcedure); 
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ConstructionCompletionM consObj = new ConstructionCompletionM();
                            consObj.ApplicationCode = item.ApplicationCode;
                            consObj.GWCONSTRUCTION = item.GWCONSTRUCTION;
                            consObj.NOCTAKEN = item.NOCTAKEN;
                            consObj.NOCNO = item.NOCNO;
                            consObj.VALIDUPTO = item.VALIDUPTO;
                            consObj.QUANTUM = item.QUANTUM;
                            consObj.STARTDCONSTRUCTION = item.STARTDCONSTRUCTION;
                            consObj.DATEOFCOMPLETION = item.DATEOFCOMPLETION;
                            dataList.Add(consObj);
                        } 
                    }
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (dataList.ToList(),0,ex.Message);
            } 
        }

        public async Task<(ConstructionCompletionM,int,string)> updateConstructionCompletionDetails(long ApplicationCode, String ConstructionYes, String NOCTakenYes, String NOCNo, DateTime DateConstructionValid, Int32 ConstructionQuantum, DateTime StartDateConstruction, DateTime DateOfCompletion, long OutputID)
        {
            ConstructionCompletionM obk_aa = new ConstructionCompletionM();
            try
            {
               
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@strGWCONSTRUCTION", ConstructionYes, DbType.String);
                    parameters.Add("@strNOCTAKEN", NOCTakenYes, DbType.String);
                    parameters.Add("@strNOCNO", NOCNo, DbType.String);
                    parameters.Add("@dtVALIDUPTO", DateConstructionValid, DbType.Date);
                    parameters.Add("@intQUANTUM", ConstructionQuantum, DbType.Int32);
                    parameters.Add("@dtSTARTDCONSTRUCTION", StartDateConstruction, DbType.Date);
                    parameters.Add("@dtDATEOFCOMPLETION", DateOfCompletion, DbType.Date);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);
                    var data = await connection.ExecuteAsync("sp_ConstructionCompletionDetails", param: parameters, commandType: CommandType.StoredProcedure);

                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (obk_aa, ReturnValue,ReturnMessage);

                }
            }
            catch (Exception ex)
            {
                return (obk_aa, 0, ex.Message);
            }
        }

    }
}
