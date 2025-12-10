using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Infrastructure.Interface.Grievance;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static eNiwarn.Domain.Entities.Common.EnumComman;

namespace eNiwarn.Infrastructure.Data.DataAccess.Grievance
{
    public class GrievanceQueryBusinessLogic : IGrievanceQuery
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public GrievanceQueryBusinessLogic(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<( int QueriesResponseReceived, int QueriesResponseNotReceived,int QueriesResponseSend,int QueriesResponseNotSend)> GetQueryDashboardAsync(int officerUserId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@intCreatedBy", officerUserId);
                    parameters.Add("@strQuery", "GET_QUERY_DASHBOARD");
                   
                    var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                        "sp_GrievanceQuery",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    return (

                        QueriesResponseReceived: result?.QueriesResponseReceived ?? 0,
                        QueriesResponseNotReceived: result?.QueriesResponseNotReceived ?? 0,
                          QueriesResponseSend: result?.QueriesResponseSend ?? 0,
                            QueriesResponseNotSend: result?.QueriesResponseNotSend ?? 0
                    );
                    
                }
            }
            catch (Exception ex)
            {
                return (0, 0,0,0);
            }
        }
        public async Task<(List<Domain.Entities.Grievance.GrievanceQueryViewModel>, int, string)> GetGrievanceQueryList(int intUserID, string? GrievRefNumber="", string strQuery = "")
        {
            Domain.Entities.Grievance.GrievanceQueryViewModel obj_GrievanceQueryViewModel = null;
            List<Domain.Entities.Grievance.GrievanceQueryViewModel> list_GrievanceQueryViewModel = new List<Domain.Entities.Grievance.GrievanceQueryViewModel>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@strGrievanceRefNumber", GrievRefNumber, DbType.String, direction: ParameterDirection.Input);
                    parameters.Add("@intCreatedBy", intUserID, DbType.String, direction: ParameterDirection.Input);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", strQuery, DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceQueryViewModel>("sp_GrievanceQuery", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceQueryViewModel = new Domain.Entities.Grievance.GrievanceQueryViewModel();
                            obj_GrievanceQueryViewModel.QueryID = item.QueryID;
                            obj_GrievanceQueryViewModel.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceQueryViewModel.QueryRound = item.QueryRound;
                            obj_GrievanceQueryViewModel.RaisedByUserID = item.RaisedByUserID;
                            obj_GrievanceQueryViewModel.RaisedByUserName = item.RaisedByUserName.ToString();
                            obj_GrievanceQueryViewModel.RaisedToUserID = item.RaisedToUserID;
                            obj_GrievanceQueryViewModel.RaisedToUserName = item.RaisedToUserName.ToString();
                            obj_GrievanceQueryViewModel.RaisedOn =Convert.ToDateTime(item.RaisedOn);
                            obj_GrievanceQueryViewModel.QueryRemarks = item.QueryRemarks.ToString();
                            obj_GrievanceQueryViewModel.InternalQueryFile = item.InternalQueryFile.ToString();
                            obj_GrievanceQueryViewModel.IsResponded = item.IsResponded;
                            obj_GrievanceQueryViewModel.RespondedByUserID = item.RespondedByUserID ?? null;
                            obj_GrievanceQueryViewModel.RespondedByUserName = item.RespondedByUserName.ToString();
                            obj_GrievanceQueryViewModel.ResponseRemarks = item.ResponseRemarks.ToString();
                            obj_GrievanceQueryViewModel.ResponseOn = item.ResponseOn;
                            obj_GrievanceQueryViewModel.InternalResponseFile = item.InternalResponseFile.ToString();
                            obj_GrievanceQueryViewModel.ExternalResponseFile = item.ExternalResponseFile.ToString();
                            list_GrievanceQueryViewModel.Add(obj_GrievanceQueryViewModel);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (list_GrievanceQueryViewModel, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_GrievanceQueryViewModel, 0, ex.Message);
            }
        }
      
    }
}
