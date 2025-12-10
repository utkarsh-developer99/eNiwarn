using Dapper;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.PP.DirectPayment;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Infrastructure.Interface.PP.DirectPayment;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
namespace eNiwarn.Infrastructure.Data.DataAccess.PP.DirectPayment
{
    public class DirectPaymentRepository : IDirectPayment
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;
        public DirectPaymentRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(int, string)> Add(Domain.Entities.Payment.DirectPayment obj_DirectPayment)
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

                        bintApplicationCode = obj_DirectPayment.ApplicationCode,
                        strTransactionRefNo = obj_DirectPayment.TransactionRefNo,
                        decChargeAmount = obj_DirectPayment.ChargeAmount,
                        decPenaltyAmount = obj_DirectPayment.PenaltyAmount,
                        decECAmount = obj_DirectPayment.ECAmount,
                        dtTransactionDate = obj_DirectPayment.TransactionDate,
                        strExUserRemark = obj_DirectPayment.ExUserRemark,
                        strExternalFileName = obj_DirectPayment.ExternalFile.FileName,
                        strInternalFileName = obj_DirectPayment.InternalFileName,
                        bintCreatedBy = obj_DirectPayment.CreatedBy,

                    });

                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "INSERT_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_DirectPayment", param: parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<(int, string)> Update(Domain.Entities.Payment.DirectPaymentExt obj_DirectPayment)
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

                        bintApplicationCode = obj_DirectPayment.ApplicationCode,
                        strTransactionRefNo = obj_DirectPayment.TransactionRefNo,
                        strInUserRemark = obj_DirectPayment.InUserRemark,
                        intModifiedBy = obj_DirectPayment.ModifiedBy,
                        intActionID = obj_DirectPayment.ActionID,

                    });

                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "UPDATE_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_DirectPayment", param: parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<(List<Domain.Entities.Payment.DirectPaymentExt>, int, string)> GetListForToUserID(long ToUserID)
        {
            List<Domain.Entities.Payment.DirectPaymentExt> list_Grievance = new List<Domain.Entities.Payment.DirectPaymentExt>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintCreatedBy", ToUserID, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_ToUserID", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_DirectPayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Payment.DirectPaymentExt obj_DirectPayment = new Domain.Entities.Payment.DirectPaymentExt();
                            obj_DirectPayment.TransactionRefNo = item.TransactionRefNo.ToString();
                            obj_DirectPayment.ApplicationCode = Convert.ToInt64(item.ApplicationCode.ToString());
                            if (item.ChargeAmount != null)
                                obj_DirectPayment.ChargeAmount = Convert.ToDecimal(item.ChargeAmount.ToString());
                            if (item.PenaltyAmount != null)
                                obj_DirectPayment.PenaltyAmount = Convert.ToDecimal(item.PenaltyAmount.ToString());
                            if (item.ECAmount != null)
                                obj_DirectPayment.ECAmount = Convert.ToDecimal(item.ECAmount.ToString());
                            obj_DirectPayment.TransactionDate = Convert.ToDateTime(item.TransactionDate);
                            if (item.OfficeID != null)
                                obj_DirectPayment.OfficeID = Convert.ToInt32(item.OfficeID);
                            obj_DirectPayment.ToUserID = Convert.ToInt32(item.ToUserID);
                            obj_DirectPayment.ExUserRemark = item.ExUserRemark.ToString();
                            obj_DirectPayment.InUserRemark = item.InUserRemark.ToString();
                            if (item.ActionID != null)
                                obj_DirectPayment.ActionID = Convert.ToInt32(item.ActionID);

                            switch (item.Status)
                            {
                                case true:
                                    obj_DirectPayment.Status = true;
                                    break;
                                case false:
                                    obj_DirectPayment.Status = false;
                                    break;
                            }
                            obj_DirectPayment.InternalFileName = item.InternalFileName.ToString();
                            obj_DirectPayment.ExternalFileName = item.ExternalFileName.ToString();
                            obj_DirectPayment.ToUserName = item.UserName.ToString();
                            obj_DirectPayment.OfficeName = item.OfficeName.ToString();
                            obj_DirectPayment.ApplicationNumber = item.ApplicationNumber.ToString();
                            obj_DirectPayment.ActionDesc = item.ActionDesc.ToString();




                            obj_DirectPayment.CreatedBy = Convert.ToInt32(item.CreatedBy);

                            obj_DirectPayment.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            if (item.ModifiedBy != null)
                                obj_DirectPayment.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                            if (item.ModifiedOn != null)
                                obj_DirectPayment.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);


                            list_Grievance.Add(obj_DirectPayment);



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
        public async Task<(List<Domain.Entities.Payment.DirectPaymentExt>, int, string)> GetListForToInternalUser(Int32 ToInternalUserID)
        {
            List<Domain.Entities.Payment.DirectPaymentExt> list_Grievance = new List<Domain.Entities.Payment.DirectPaymentExt>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intInternalUserID", ToInternalUserID, DbType.Int32);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_ToInternalUser", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_DirectPayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Payment.DirectPaymentExt obj_DirectPayment = new Domain.Entities.Payment.DirectPaymentExt();
                            obj_DirectPayment.TransactionRefNo = item.TransactionRefNo.ToString();
                            obj_DirectPayment.ApplicationCode = Convert.ToInt64(item.ApplicationCode.ToString());
                            if (item.ChargeAmount != null)
                                obj_DirectPayment.ChargeAmount = Convert.ToDecimal(item.ChargeAmount.ToString());
                            if (item.PenaltyAmount != null)
                                obj_DirectPayment.PenaltyAmount = Convert.ToDecimal(item.PenaltyAmount.ToString());
                            if (item.ECAmount != null)
                                obj_DirectPayment.ECAmount = Convert.ToDecimal(item.ECAmount.ToString());
                            obj_DirectPayment.TransactionDate = Convert.ToDateTime(item.TransactionDate);
                            if (item.OfficeID != null)
                                obj_DirectPayment.OfficeID = Convert.ToInt32(item.OfficeID);
                            obj_DirectPayment.ToUserID = Convert.ToInt32(item.ToUserID);
                            obj_DirectPayment.ExUserRemark = item.ExUserRemark.ToString();
                            obj_DirectPayment.InUserRemark = item.InUserRemark.ToString();
                            if (item.ActionID != null)
                                obj_DirectPayment.ActionID = Convert.ToInt32(item.ActionID);

                            switch (item.Status)
                            {
                                case true:
                                    obj_DirectPayment.Status = true;
                                    break;
                                case false:
                                    obj_DirectPayment.Status = false;
                                    break;
                            }
                            obj_DirectPayment.InternalFileName = item.InternalFileName.ToString();
                            obj_DirectPayment.ExternalFileName = item.ExternalFileName.ToString();
                            obj_DirectPayment.ToUserName = item.UserName.ToString();
                            obj_DirectPayment.OfficeName = item.OfficeName.ToString();
                            obj_DirectPayment.ApplicationNumber = item.ApplicationNumber.ToString();
                            obj_DirectPayment.ActionDesc = item.ActionDesc.ToString();




                            obj_DirectPayment.CreatedBy = Convert.ToInt32(item.CreatedBy);

                            obj_DirectPayment.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            if (item.ModifiedBy != null)
                                obj_DirectPayment.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                            if (item.ModifiedOn != null)
                                obj_DirectPayment.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);


                            list_Grievance.Add(obj_DirectPayment);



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
        public async Task<(Domain.Entities.Payment.DirectPaymentExt, int, string)> PopulateByTransStausUserID(string TransactionNumber,
            bool status, Int32 ToInternalUserID)
        {
            Domain.Entities.Payment.DirectPaymentExt obj_DirectPayment = null;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strTransactionRefNo", TransactionNumber, DbType.String);
                    parameters.Add("@chStatus", status, DbType.Boolean);
                    parameters.Add("@intInternalUserID", ToInternalUserID, DbType.Int32);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_Trans_Status_ToUserID", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_DirectPayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            obj_DirectPayment = new Domain.Entities.Payment.DirectPaymentExt();
                            obj_DirectPayment.TransactionRefNo = item.TransactionRefNo.ToString();
                            obj_DirectPayment.ApplicationCode = Convert.ToInt64(item.ApplicationCode.ToString());
                            if (item.ChargeAmount != null)
                                obj_DirectPayment.ChargeAmount = Convert.ToDecimal(item.ChargeAmount.ToString());
                            if (item.PenaltyAmount != null)
                                obj_DirectPayment.PenaltyAmount = Convert.ToDecimal(item.PenaltyAmount.ToString());
                            if (item.ECAmount != null)
                                obj_DirectPayment.ECAmount = Convert.ToDecimal(item.ECAmount.ToString());
                            obj_DirectPayment.TransactionDate = Convert.ToDateTime(item.TransactionDate);
                            if (item.OfficeID != null)
                                obj_DirectPayment.OfficeID = Convert.ToInt32(item.OfficeID);
                            obj_DirectPayment.ToUserID = Convert.ToInt32(item.ToUserID);
                            obj_DirectPayment.ExUserRemark = item.ExUserRemark.ToString();
                            obj_DirectPayment.InUserRemark = item.InUserRemark.ToString();
                            if (item.ActionID != null)
                                obj_DirectPayment.ActionID = Convert.ToInt32(item.ActionID);

                            switch (item.Status)
                            {
                                case true:
                                    obj_DirectPayment.Status = true;
                                    break;
                                case false:
                                    obj_DirectPayment.Status = false;
                                    break;
                            }
                            obj_DirectPayment.InternalFileName = item.InternalFileName.ToString();
                            obj_DirectPayment.ExternalFileName = item.ExternalFileName.ToString();
                            obj_DirectPayment.ToUserName = item.UserName.ToString();
                            obj_DirectPayment.OfficeName = item.OfficeName.ToString();
                            obj_DirectPayment.ApplicationNumber = item.ApplicationNumber.ToString();
                            obj_DirectPayment.ActionDesc = item.ActionDesc.ToString();




                            obj_DirectPayment.CreatedBy = Convert.ToInt32(item.CreatedBy);

                            obj_DirectPayment.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            if (item.ModifiedBy != null)
                                obj_DirectPayment.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                            if (item.ModifiedOn != null)
                                obj_DirectPayment.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);




                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (obj_DirectPayment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (obj_DirectPayment, 0, ex.Message);
            }
        }

    }
}
