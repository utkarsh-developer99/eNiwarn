using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.EntitiesConfig;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FromApplicationFinalSubmission_onError : IApplicationFinalSubmission_onError
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public FromApplicationFinalSubmission_onError(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }

		public async Task<(List<Domain.Entities.Common.ApplicationFinalSubmission_onError>, int, string)> GetSubMissionOnError(string Mode, string OfficeID, DateTime? FromDate, DateTime? ToDate, string ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Common.ApplicationFinalSubmission_onError> ListSubError = new List<Domain.Entities.Common.ApplicationFinalSubmission_onError>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.String);
                    parameters.Add("@FromDate", FromDate, DbType.DateTime);
                    parameters.Add("@ToDate", ToDate, DbType.DateTime);
                    parameters.Add("@Mode", Mode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("ApplicationFinalSubmission_onErrorREPORT", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListSubError = data.AsEnumerable()
                            .Select(row => new Domain.Entities.Common.ApplicationFinalSubmission_onError
                            {
								ApplicationCode = row.ApplicationCode != null ? (int)row.ApplicationCode : 0, 
                                OfficeID = row.OfficeID,
                                WorkflowID = row.WorkflowID,
                                ToUserId = row.ToUserId != null ? (int)row.ToUserId : 0,
                                StageID = row.StageID,
                                OfficeName = row.OfficeName,
                                QuantamKLD = row.QuantamKLD,
                                StageName = row.StageName,
                                ToUser = row.ToUser
                            }).ToList();
                    }

                }
                return (ListSubError, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListSubError, 0, ex.Message);
            }
        }
    }
}
