using Dapper;
using eNiwarn.Infrastructure.Interface.Grievance;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static eNiwarn.Domain.Entities.Common.EnumComman;
using Microsoft.IdentityModel.Tokens;
namespace eNiwarn.Infrastructure.Data.DataAccess.Grievance
{
    public class GrievanceBusinessLogic : IGrievance
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public GrievanceBusinessLogic(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<Domain.Entities.Grievance.Grievance>, int, string)> GetListForMobile(string Mobile, string GrievRefNumber)
        {
            List<Domain.Entities.Grievance.Grievance> list_Grievance = new List<Domain.Entities.Grievance.Grievance>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strMobile", Mobile, DbType.String);
                    parameters.Add("@strGrievanceRefNumber", GrievRefNumber, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_Mobile", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_Grievance", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Grievance.Grievance obj_Grievance = new Domain.Entities.Grievance.Grievance();
                            if (item.ApplicationCode != null)
                                obj_Grievance.ApplicationCode = item.ApplicationCode;
                            obj_Grievance.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_Grievance.ApplicantName = item.ApplicantName.ToString();
                            obj_Grievance.Email = item.Email.ToString();
                            obj_Grievance.Mobile = item.Mobile.ToString();
                            // obj_Grievance.Address = item.Address.ToString();
                            obj_Grievance.GrievanceCatCode = item.GrievanceCatCode;
                            obj_Grievance.GrievanceCatName = item.GrievanceCatName.ToString();
                            obj_Grievance.GrievanceSubCatCode = item.GrievanceSubCatCode;
                            obj_Grievance.GrievanceSubCatName = item.GrievanceSubCatName.ToString();

                            obj_Grievance.StateCode = item.StateCode;
                            obj_Grievance.StateName = item.StateName.ToString();
                            obj_Grievance.GrievanceDetails = item.GrievanceDetails.ToString();
                            obj_Grievance.InternalFileName = item.InternalFileName.ToString();
                            obj_Grievance.ExternalFileName = item.ExternalFileName.ToString();

                            switch (item.Status)
                            {
                                case "1":
                                    obj_Grievance.Status = GrievanceStatus.Submitted;
                                    break;
                                case "2":
                                    obj_Grievance.Status = GrievanceStatus.Inprocess;
                                    break;
                                case "3":
                                    obj_Grievance.Status = GrievanceStatus.Closed;
                                    break;

                                default:

                                    obj_Grievance.Status = GrievanceStatus.NotDefined;
                                    break;


                            }

                            obj_Grievance.DistrictCode = item.DistrictCode;
                            obj_Grievance.DistrictName = item.DistrictName.ToString();
                            obj_Grievance.BlockCode = item.BlockCode;
                            obj_Grievance.BlockName = item.BlockName.ToString();
                            obj_Grievance.GrievanceOfficerUserID = item.GrievanceOfficerUserID;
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
        public async Task<(Domain.Entities.Grievance.Grievance, int, string)> GetGrievanceForGrievRefNumber(string? GrievRefNumber, eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus enm_GrievanceStatus = eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined)
        {
            Domain.Entities.Grievance.Grievance obj_Grievance = new Domain.Entities.Grievance.Grievance();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@strGrievanceRefNumber", GrievRefNumber, DbType.String, direction: ParameterDirection.Input);
                    switch (enm_GrievanceStatus)
                    {
                        case eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus.Submitted:
                            parameters.Add("@intGrievanceStatus", 1, DbType.String);
                            break;
                        case eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus.Inprocess:
                            parameters.Add("@intGrievanceStatus", 2, DbType.String);
                            break;
                        case eNiwarn.Domain.Entities.Common.EnumComman.GrievanceStatus.Closed:
                            parameters.Add("@intGrievanceStatus", 3, DbType.String);
                            break;


                    }

                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_GrievRefNumber", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_Grievance", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            if (item.ApplicationCode != null)
                                obj_Grievance.ApplicationCode = item.ApplicationCode;
                            obj_Grievance.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_Grievance.ApplicantName = item.ApplicantName.ToString();
                            obj_Grievance.Email = item.Email.ToString();
                            obj_Grievance.Mobile = item.Mobile.ToString();
                            obj_Grievance.GrievanceCatCode = item.GrievanceCatCode;
                            obj_Grievance.GrievanceCatName = item.GrievanceCatName.ToString();
                            obj_Grievance.GrievanceSubCatCode = item.GrievanceSubCatCode;
                            obj_Grievance.GrievanceSubCatName = item.GrievanceSubCatName.ToString();
                            obj_Grievance.StateCode = item.StateCode;
                            obj_Grievance.StateName = item.StateName.ToString();
                            obj_Grievance.GrievanceDetails = item.GrievanceDetails.ToString();
                            obj_Grievance.InternalFileName = item.InternalFileName.ToString();
                            obj_Grievance.ExternalFileName = item.ExternalFileName.ToString();

                            switch (item.Status)
                            {
                                case 1:
                                    obj_Grievance.Status = GrievanceStatus.Submitted;
                                    break;
                                case 2:
                                    obj_Grievance.Status = GrievanceStatus.Inprocess;
                                    break;
                                case 3:
                                    obj_Grievance.Status = GrievanceStatus.Closed;
                                    break;

                                default:

                                    obj_Grievance.Status = GrievanceStatus.NotDefined;
                                    break;


                            }

                            obj_Grievance.DistrictCode = item.DistrictCode;
                            obj_Grievance.DistrictName = item.DistrictName.ToString();
                            obj_Grievance.BlockCode = item.BlockCode;
                            obj_Grievance.BlockName = item.BlockName.ToString();
                            obj_Grievance.CreatedBy = item.CreatedBy;
                            obj_Grievance.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            obj_Grievance.GrievanceOfficerUserID = item.GrievanceOfficerUserID;

                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (obj_Grievance, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (obj_Grievance, 0, ex.Message);
            }
        }

        public async Task<(List<Domain.Entities.Grievance.Grievance>, int, string)> GetListForToUserID(long? ToUserID=null, int? intGrievanceOfficerID=null, Domain.Entities.Common.EnumComman.GrievanceStatus enu_GrievanceStatus = Domain.Entities.Common.EnumComman.GrievanceStatus.NotDefined)
        {
            List<Domain.Entities.Grievance.Grievance> list_Grievance = new List<Domain.Entities.Grievance.Grievance>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    if (ToUserID != null)
                        parameters.Add("@bintCreatedBy", ToUserID, DbType.String);
                    if (intGrievanceOfficerID != null)
                        parameters.Add("@intGrievanceOfficerUserID", intGrievanceOfficerID, DbType.String);
                    switch (enu_GrievanceStatus)
                    {
                        case GrievanceStatus.Submitted:
                            parameters.Add("@intStatus", 1, DbType.String);
                            break;
                        case GrievanceStatus.Inprocess:
                            parameters.Add("@intStatus", 2, DbType.String);
                            break;
                        case GrievanceStatus.Closed:
                            parameters.Add("@intStatus", 3, DbType.String);
                            break;
                        case GrievanceStatus.Escalated:
                            parameters.Add("@intStatus", 4, DbType.String);
                            break;

                    }
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_List", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_Grievance", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Grievance.Grievance obj_Grievance = new Domain.Entities.Grievance.Grievance();
                            if (item.ApplicationCode != null)
                                obj_Grievance.ApplicationCode = item.ApplicationCode;
                            obj_Grievance.GrievanceRefNumber = item.GrievanceRefNumber.ToString();
                            obj_Grievance.ApplicantName = item.ApplicantName.ToString();
                            obj_Grievance.Email = item.Email.ToString();
                            obj_Grievance.Mobile = item.Mobile.ToString();
                            // obj_Grievance.Address = item.Address.ToString();
                            obj_Grievance.GrievanceCatCode = item.GrievanceCatCode;
                            obj_Grievance.GrievanceCatName = item.GrievanceCatName.ToString();
                            obj_Grievance.GrievanceSubCatCode = item.GrievanceSubCatCode;
                            obj_Grievance.GrievanceSubCatName = item.GrievanceSubCatName.ToString();

                            obj_Grievance.StateCode = item.StateCode;
                            obj_Grievance.StateName = item.StateName.ToString();
                            obj_Grievance.GrievanceDetails = item.GrievanceDetails.ToString();
                            obj_Grievance.InternalFileName = item.InternalFileName.ToString();
                            obj_Grievance.ExternalFileName = item.ExternalFileName.ToString();

                            switch (item.Status)
                            {
                                case 1:
                                    obj_Grievance.Status = GrievanceStatus.Submitted;
                                    break;
                                case 2:
                                    obj_Grievance.Status = GrievanceStatus.Inprocess;
                                    break;
                                case 3:
                                    obj_Grievance.Status = GrievanceStatus.Closed;
                                    break;
                                default:
                                    obj_Grievance.Status = GrievanceStatus.NotDefined;
                                    break;

                            }
                            obj_Grievance.DistrictCode = item.DistrictCode;
                            obj_Grievance.DistrictName = item.DistrictName.ToString();
                            obj_Grievance.BlockCode = item.BlockCode;
                            obj_Grievance.BlockName = item.BlockName.ToString();
                            obj_Grievance.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            obj_Grievance.GrievanceOfficerUserID = item.GrievanceOfficerUserID;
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

        public async Task<(int, string, string)> Add(Domain.Entities.Grievance.Grievance obj_Grievance)
        {
            try
            {
                string ReturnMessage = "", GrievanceRefNumber = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {


                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        bintApplicationCode = obj_Grievance.ApplicationCode,
                        strApplicantName = obj_Grievance.ApplicantName,
                        strEmail = obj_Grievance.Email,
                        strMobile = obj_Grievance.Mobile,
                        // strAddress = obj_Grievance.Address,
                        intGrievanceCatCode = obj_Grievance.GrievanceCatCode,
                        intGrievanceSubCatCode = obj_Grievance.GrievanceSubCatCode,
                        intStateCode = obj_Grievance.StateCode,
                        intDistrictCode = obj_Grievance.DistrictCode,
                        intBlockCode = obj_Grievance.BlockCode,
                        strGrievanceDetails = obj_Grievance.GrievanceDetails,
                        bintCreatedBy = obj_Grievance.CreatedBy,
                    });
                    parameters.Add("@strGrievanceRefNumber", dbType: DbType.String, direction: ParameterDirection.InputOutput, size: 50);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "INSERT_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_Grievance", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    GrievanceRefNumber = parameters.Get<string>("@strGrievanceRefNumber");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, GrievanceRefNumber, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
        public async Task<(int, string, string)> Update(Domain.Entities.Grievance.Grievance obj_Grievance, string Query)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {


                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {

                        bintApplicationCode = obj_Grievance.ApplicationCode,
                        strApplicantName = obj_Grievance.ApplicantName,
                        strEmail = obj_Grievance.Email,
                        strMobile = obj_Grievance.Mobile,
                        //strAddress = obj_Grievance.Address,
                        intStateCode = obj_Grievance.StateCode,
                        intDistrictCode = obj_Grievance.DistrictCode,
                        intBlockCode = obj_Grievance.BlockCode,
                        strGrievanceRefNumber = obj_Grievance.GrievanceRefNumber,
                        intGrievanceCatCode = obj_Grievance.GrievanceCatCode,
                        intGrievanceSubCatCode = obj_Grievance.GrievanceSubCatCode,
                        strGrievanceDetails = obj_Grievance.GrievanceDetails,
                    });
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", Query, DbType.String);
                    await connection.QueryAsync(sql: "sp_Grievance", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");

                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
        public async Task<(int, string)> Submit(Domain.Entities.Grievance.Grievance obj_Grievance)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        bintApplicationCode = obj_Grievance.ApplicationCode,
                        strGrievanceRefNumber = obj_Grievance.GrievanceRefNumber,
                        intGrievanceCatCode = obj_Grievance.GrievanceCatCode,
                        intGrievanceSubCatCode = obj_Grievance.GrievanceSubCatCode,
                        strGrievanceDetails = obj_Grievance.GrievanceDetails,
                        intStateCode = obj_Grievance.StateCode,
                        bintCreatedBy = obj_Grievance.CreatedBy,



                    });
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "Submit_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_Grievance", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message);
            }
        }
        public async Task<(int, string, string)> UploadAtt(Domain.Entities.Grievance.Grievance obj_Grievance)
        {
            try
            {
                string ReturnMessage = "", GrievanceRefNumber = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {

                        strGrievanceRefNumber = obj_Grievance.GrievanceRefNumber,
                        strExternalFileName = obj_Grievance.ExternalFile.FileName,
                        strInternalFileName = obj_Grievance.InternalFileName,
                    });
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "Upload_Att", DbType.String);
                    await connection.QueryAsync(sql: "sp_Grievance", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, GrievanceRefNumber, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
        public async Task<(int, string)> DeleteAttachmentFile(string GrievanceRefNo)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        strGrievanceRefNumber = GrievanceRefNo,

                    });
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "Delete_Att", DbType.String);
                    await connection.QueryAsync(sql: "sp_Grievance", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message);
            }
        }

        public async Task<(Domain.Entities.Grievance.Grievance, int, string)> GetAttachmentByRef(string strGrievanceRefNumber)
        {
            Domain.Entities.Grievance.Grievance obj_Grievance = new Domain.Entities.Grievance.Grievance();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@strGrievanceRefNumber", strGrievanceRefNumber, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "Get_Att", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_Grievance", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            obj_Grievance.InternalFileName = item.InternalFileName.ToString();
                            obj_Grievance.ExternalFileName = item.ExternalFileName.ToString();
                            obj_Grievance.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (obj_Grievance, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (obj_Grievance, 0, ex.Message);
            }
        }
        public async Task<(int Resolved, int InProcess)> GetGrievanceDashboardAsync(int officerUserId)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@bintCreatedBy", officerUserId);
                parameters.Add("@strQuery", "GET_GRIEVANCE_DASHBOARD");

                var data = await connection.QueryFirstOrDefaultAsync<dynamic>("sp_Grievance", parameters, commandType: CommandType.StoredProcedure);

                return ((int)data.ResolvedGrievances, (int)data.InProcessGrievances);
            }
        }


    }
}
