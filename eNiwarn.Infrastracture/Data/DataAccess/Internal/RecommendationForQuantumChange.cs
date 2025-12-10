using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class RecommendationForQuantumChange : IRecommendationForQuantumChange
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public RecommendationForQuantumChange(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }



        public async Task<(ApplicationBasicDetails, int, string)> I_SP_IN_ApplicationMovementHistory(long ApplicationCode, long InternalUser_Id,string SystemIp)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            var applicationBasicDetails = new ApplicationBasicDetails();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "Recommended_For_ChangeQuantumList", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    //  var Datas = await connection.QueryAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var Datas = await connection.QueryAsync<ApplicationBasicDetails>("SP_IN_Movement_Recommended_Quantum_HOD_Approved", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    applicationBasicDetails = Datas.FirstOrDefault();
                    connection.Close();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedChangeQuantumListReport(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            var applicationBasicDetails = new List<RecommendedQuantumKLD>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "Recommended_For_ChangeQuantumList", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    //  var Datas = await connection.QueryAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var Datas = await connection.QueryAsync<RecommendedQuantumKLD>("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    applicationBasicDetails = Datas.ToList();
                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        

        public async Task<(int, string)> I_sp_RecommendedQuantumKLDPost(long ApplicationCode, string Remarks, int ActionByHOD, long UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@ActionByHOD", ActionByHOD, DbType.Int64);
                    parameters.Add("@Remarks", Remarks, DbType.String);
                    parameters.Add("@Query", "HOD_QuantumApproved", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.ExecuteAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (ReturnValue, ReturnMessage);

                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
    }
}
