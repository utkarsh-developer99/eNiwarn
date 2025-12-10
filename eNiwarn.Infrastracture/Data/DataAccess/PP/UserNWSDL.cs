using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.User;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class UserNWSDL : IUserNWS
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public UserNWSDL(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<ApplicationBasicDetails> GetGet_UserNsws(string InvestorSwsId, string InvestorReqId, string ApprovalId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    //parameters.Add("@Id", Id, DbType.Int64);
                    parameters.Add("@strInvestorSwsId", InvestorSwsId, DbType.String);
                    parameters.Add("@strInvestorReqId", InvestorReqId, DbType.String);
                    parameters.Add("@strApprovalId", ApprovalId, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", "Get_All", DbType.String);
                    var data = await connection.QueryAsync("Get_UserNsws", parameters, commandType: CommandType.StoredProcedure);
                    // List<UserNswsM> dataList = new List<UserNswsM>();
                    ApplicationBasicDetails consABDObj = new ApplicationBasicDetails();

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            consABDObj.ApplicationNumber = item.ApplicationNumber;
                            consABDObj.Submitted = Convert.ToByte(item.Submitted);
                            consABDObj.NocNumber = item.NOCNumber;
                            consABDObj.objUserNswsM.Id = item.Id;
                            consABDObj.objUserNswsM.InvestorSwsId = item.InvestorSwsId;
                            consABDObj.objUserNswsM.InvestorReqId = item.InvestorReqId;
                            consABDObj.objUserNswsM.ProjectId = item.ProjectId;
                            consABDObj.objUserNswsM.ApprovalId = item.ApprovalId;
                            consABDObj.objUserNswsM.UserFirstName = item.UserFirstName;
                            consABDObj.objUserNswsM.UserLastName = item.UserLastName;
                            consABDObj.objUserNswsM.CompanyName = item.CompanyName;
                            consABDObj.objUserNswsM.CompanyEmailId = item.CompanyEmailId;
                            consABDObj.objUserNswsM.CompanyMobileNumber = item.CompanyMobileNumber;
                            consABDObj.objUserNswsM.CompanyPanNumber = item.CompanyPanNumber;
                            consABDObj.objUserNswsM.CompanyGstNumber = item.CompanyGstNumber;
                            consABDObj.objUserNswsM.CompanyAddress = item.CompanyAddress;
                            consABDObj.objUserNswsM.CompanyStateId = item.CompanyStateId;
                            consABDObj.objUserNswsM.CompanyDistrictId = item.CompanyDistrictId;
                            consABDObj.objUserNswsM.CompanyPinCode = item.CompanyPinCode;
                            consABDObj.objUserNswsM.ApplicationCode = item.ApplicationCode;

                            //  dataList.Add(consObj);
                        }

                    }

                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return consABDObj;
                }

            }
            catch (Exception ex)
            {

                throw;
            }


        }

        public async Task<(ApplicationBasicDetails, int, string)> GetUserNsws(string InvestorSwsId, string InvestorReqId, string ApprovalId, string ProjectId)
        {
            ApplicationBasicDetails consABDObj = new ApplicationBasicDetails();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();

                    parameters.Add("@strInvestorSwsId", InvestorSwsId, DbType.String);
                    parameters.Add("@strInvestorReqId", InvestorReqId, DbType.String);
                    parameters.Add("@strApprovalId", ApprovalId, DbType.String);
                    parameters.Add("@strProjectId", ProjectId, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", "GetData", DbType.String);

                    var data = await connection.QueryAsync("Get_UserNsws", parameters, commandType: CommandType.StoredProcedure);

                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = parameters.Get<Int32>("@OutputID");

                    connection.Close();

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            consABDObj.objUserNswsM.Id = Convert.ToInt32(item.UserID);
                            consABDObj.objUserNswsM.InvestorSwsId = InvestorSwsId;
                            consABDObj.objUserNswsM.InvestorReqId = InvestorReqId;
                            consABDObj.objUserNswsM.ProjectId = ProjectId;
                            consABDObj.objUserNswsM.ApprovalId = ApprovalId;
                            consABDObj.objUserNswsM.UserFirstName = item.FirstName;
                            consABDObj.objUserNswsM.UserLastName = item.LastName;
                            consABDObj.objUserNswsM.CompanyName = item.CompanyName;
                            consABDObj.objUserNswsM.CompanyEmailId = item.Email;
                            consABDObj.objUserNswsM.CompanyMobileNumber = item.Mobile;
                            consABDObj.objUserNswsM.CompanyPanNumber = item.PANCardNo;
                            consABDObj.objUserNswsM.CompanyGstNumber = item.CompanyGSTNo;
                            consABDObj.objUserNswsM.CompanyAddress = item.AddressLine1;
                            consABDObj.objUserNswsM.CompanyStateId = Convert.ToInt32(item.StateCode);
                            consABDObj.objUserNswsM.CompanyDistrictId = Convert.ToInt32(item.DistrictCode);
                            consABDObj.objUserNswsM.CompanyPinCode = Convert.ToInt32(item.PinCode);
                            consABDObj.objUserNswsM.ApplicationCode = item.ApplicationCode;
                        }
                    }
                    return (consABDObj, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (consABDObj, 0, ex.Message);
            }
        }

        public async Task<IEnumerable<UserNswsM>> GetAllUserNswsData(string InvestorSwsId, string InvestorReqId, string ApprovalId, string ProjectId)
        {
            List<UserNswsM> dataList = new List<UserNswsM>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();

                    parameters.Add("@strInvestorSwsId", InvestorSwsId, DbType.String);
                    parameters.Add("@strInvestorReqId", InvestorReqId, DbType.String);
                    parameters.Add("@strApprovalId", ApprovalId, DbType.String);
                    parameters.Add("@strProjectId", ProjectId, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", "Get_All", DbType.String);

                    var data = await connection.QueryAsync("Get_UserNsws", parameters, commandType: CommandType.StoredProcedure);

                    var ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = parameters.Get<Int32>("@OutputID");

                    connection.Close();

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            UserNswsM UserNswsM_Obj = new UserNswsM();

                            UserNswsM_Obj.UserId = Convert.ToInt32(item.UserID);
                            UserNswsM_Obj.InvestorSwsId = item.InvestorSwsId;
                            UserNswsM_Obj.InvestorReqId = item.InvestorReqId;
                            UserNswsM_Obj.ProjectId = item.ProjectId;
                            UserNswsM_Obj.ApprovalId = item.ApprovalId;
                            UserNswsM_Obj.UserFirstName = item.UserFirstName;
                            UserNswsM_Obj.UserLastName = item.UserLastName;
                            UserNswsM_Obj.CompanyName = item.CompanyName;
                            UserNswsM_Obj.CompanyEmailId = item.CompanyEmailId;
                            UserNswsM_Obj.CompanyMobileNumber = item.CompanyMobileNumber;
                            UserNswsM_Obj.CompanyPanNumber = item.CompanyPanNumber;
                            UserNswsM_Obj.CompanyGstNumber = item.CompanyGstNumber;
                            UserNswsM_Obj.CompanyAddress = item.CompanyAddress;
                            UserNswsM_Obj.CompanyStateId = Convert.ToInt32(item.CompanyStateId);
                            UserNswsM_Obj.CompanyDistrictId = Convert.ToInt32(item.CompanyDistrictId);
                            UserNswsM_Obj.CompanyPinCode = item.CompanyPinCode;
                            UserNswsM_Obj.ApplicationCode = item.UN_ApplicationCode;
                            UserNswsM_Obj.ApplicationNumber = item.ApplicationNumber;
                            UserNswsM_Obj.Submitted = Convert.ToByte(item.Submitted);
                            UserNswsM_Obj.NocNumber = item.NOCNumber;
                            UserNswsM_Obj.InvoiceId = Convert.ToInt32(item.InvoiceId);

                            dataList.Add(UserNswsM_Obj);
                        }
                    }
                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<UserNswsM> updateUserNswsDetails(string InvestorSwsId, string InvestorReqId, string ProjectId, string ApprovalId, long ApplicationCode)
        {
            try
            {
                UserNswsM obk_aa = new UserNswsM();
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();

                    parameters.Add("@strInvestorSwsId", InvestorSwsId, DbType.String);
                    parameters.Add("@strInvestorReqId", InvestorReqId, DbType.String);
                    parameters.Add("@strProjectId", ProjectId, DbType.String);
                    parameters.Add("@strApprovalId", ApprovalId, DbType.String);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("Query", "UPDATE_APP_CODE_ONLY", DbType.String);

                    var data = await connection.ExecuteAsync("ApiUserNsws", param: parameters, commandType: CommandType.StoredProcedure);

                    connection.Close();

                    return obk_aa;

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }
}