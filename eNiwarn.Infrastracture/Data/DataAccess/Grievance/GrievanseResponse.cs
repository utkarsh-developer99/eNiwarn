using Dapper;
using eNiwarn.Infrastructure.Interface.Grievance;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
namespace eNiwarn.Infrastructure.Data.DataAccess.Grievance
{
    public class GrievanseResponse:IGrievanseResponse
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public GrievanseResponse(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<eNiwarn.Domain.Entities.Grievance.GrievanceResponse>,int,string)> GetListForResponseCode(long ResponseCode)
        {
            List<eNiwarn.Domain.Entities.Grievance.GrievanceResponse> list_Grievance = new List<Domain.Entities.Grievance.GrievanceResponse>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintResponseCode", ResponseCode, DbType.Int64);                   
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_ResponseCode", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_GrievanceResponse", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Grievance.GrievanceResponse obj_Grievance = new Domain.Entities.Grievance.GrievanceResponse();
                            obj_Grievance.GrievanceRefNumber = item.GrievanceRefNumber.ToString();                            
                            obj_Grievance.GrievanceResponseDetails = item.GrievanceResDetails.ToString();
                            obj_Grievance.InternalFileName = item.InternalFileName.ToString();
                            obj_Grievance.ExternalFileName = item.ExternalFileName.ToString();

                            
                            obj_Grievance.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            list_Grievance.Add(obj_Grievance);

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
        public async Task<(List<eNiwarn.Domain.Entities.Grievance.GrievanceResponse>, int, string)> GetListForGrievanceRefNumber(string str_srievanceRefNumber)
        {
            List<eNiwarn.Domain.Entities.Grievance.GrievanceResponse> list_Grievance = new List<Domain.Entities.Grievance.GrievanceResponse>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strGrievanceRefNumber", str_srievanceRefNumber, DbType.String);
                  //  parameters.Add("@intCreatedBy", int_createdBy, DbType.Int32);                    
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_GrievanceRefNumber", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_GrievanceResponse", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Grievance.GrievanceResponse obj_Grievance = new Domain.Entities.Grievance.GrievanceResponse();
                            obj_Grievance.GrievanceResponseCode =item.GrievanceResCode.ToString();
                            obj_Grievance.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_Grievance.GrievanceResponseDetails = item.GrievanceResDetails.ToString();
                            obj_Grievance.InternalFileName = item.InternalFileName.ToString();
                            obj_Grievance.ExternalFileName = item.ExternalFileName.ToString();


                            obj_Grievance.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            list_Grievance.Add(obj_Grievance);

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
        public async Task<(int, long, string)> Add(Domain.Entities.Grievance.GrievanceResponse obj_GrievanceResponse)
        {
            try
            {
                string ReturnMessage = "";
                long bintResponseCode = 0;
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {


                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        intCreatedBy = obj_GrievanceResponse.CreatedBy,
                        strGrievanceDetails = obj_GrievanceResponse.GrievanceResponseDetails,
                        strGrievanceRefNumber= obj_GrievanceResponse.GrievanceRefNumber,
                    });
                    parameters.Add("@bintResponseCode", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "INSERT_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_GrievanceResponse", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    bintResponseCode = parameters.Get<long>("@bintResponseCode");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, bintResponseCode, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, 0, ex.Message);
            }
        }
        public async Task<(Domain.Entities.Grievance.GrievanceResponse, int, string)> GetClosedGrievance(string GrievanceRefNumber)
        {
            Domain.Entities.Grievance.GrievanceResponse obj_GrievanceResponse = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@strGrievanceRefNumber", GrievanceRefNumber, DbType.String, direction: ParameterDirection.Input);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GetClosedGrievance", DbType.String);
                    var data = await connection.QueryAsync<Domain.Entities.Grievance.GrievanceResponse>("sp_GrievanceResponse", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            obj_GrievanceResponse = new Domain.Entities.Grievance.GrievanceResponse();
                            obj_GrievanceResponse.GrievanceResponseCode = item.GrievanceResponseCode.ToString();
                            obj_GrievanceResponse.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_GrievanceResponse.InternalFileName = item.InternalFileName.ToString();
                            obj_GrievanceResponse.ExternalFileName = item.ExternalFileName.ToString();
                            obj_GrievanceResponse.GrievanceResponseDetails = item.GrievanceResponseDetails.ToString();                       
                            obj_GrievanceResponse.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            obj_GrievanceResponse.CreatedBy = item.CreatedBy;                           
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (obj_GrievanceResponse, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (obj_GrievanceResponse, 0, ex.Message);
            }
        }
    }
}
