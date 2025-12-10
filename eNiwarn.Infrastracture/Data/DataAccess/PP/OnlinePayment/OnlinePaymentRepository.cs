using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.PP.OnlinePayment;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using Microsoft.Extensions.Configuration;
using eNiwarn.Domain.Entities.PP;
using Microsoft.IdentityModel.Tokens;
using eNiwarn.Domain.Entities.Payment;
using System.Reflection.Emit;
using System.ComponentModel.Design;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP.OnlinePayment
{
    public class OnlinePaymentRepository : IOnlinePayment
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public OnlinePaymentRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<Domain.Entities.Payment.OnlinePayment>, int, string)> GetListForUserId(int UserId)
        {
            List<Domain.Entities.Payment.OnlinePayment> listOnlinePayment = new List<Domain.Entities.Payment.OnlinePayment>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintCreatedBy", UserId, DbType.Int64);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_USERID", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_OnlinePayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Payment.OnlinePayment onlinePayment = new Domain.Entities.Payment.OnlinePayment();
                            onlinePayment.ApplicationCode = item.AppCode;
                            onlinePayment.MerchantBatchCode = item.MerchantBatchCode.ToString();
                            switch (item.PaymentMethodMode)
                            {
                                case 1:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OnLine;
                                    break;
                                case 2:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                                default:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                            }

                            onlinePayment.Transactions = item.Transactions;
                            onlinePayment.TotalAmount = item.TotalAmount;
                            onlinePayment.PaidAmount = item.PaidAmount;
                            switch (item.ReceiptStatus)
                            {
                                case 0: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.NotDefined; break;
                                case 1: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Submitted; break;
                                case 2: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Incomplete; break;
                                case 3: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Confirmed; break;
                                case 4: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.PaymentInitiated; break;
                            }
                            switch (item.PaymentStatus)
                            {
                                case 0: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NotDefined; break;
                                case 1: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.SUCCESS; break;
                                case 2: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FAIL; break;
                                case 3: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.StatusUnknownAbort; break;
                                case 4: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NoRecordsFound; break;
                                case 5: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.BOOKED; break;
                                case 6: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.PENDING; break;
                                case 7: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.EXPIRED; break;
                                case 8: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FailedOrRefundIfReceived; break;
                                case 9: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.RefundSettled; break;
                                case 10: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.OFFDSCRD; break;
                                case 11: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.TERMINATE; break;
                                case 12: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Created; break;
                                case 13: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Quited; break;
                                case 14: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Deleted; break;
                                case 15: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.ReInitiation; break;
                                case 16: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.HOLD; break;
                            }

                            onlinePayment.TransactionRefNo = item.TransactionRefNo;
                            onlinePayment.InvoiceId = item.InvoiceId;
                            onlinePayment.StatusXX = item.StatusXX;
                            switch (item.EnableSchedule)
                            {
                                case "Y":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.Yes; break;
                                case "N":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;
                                default:
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;

                            }

                            onlinePayment.FinalStatus = item.FinalStatus;
                            onlinePayment.OnlinePaymentXMLSent = item.OnlinePaymentXMLSent;
                            onlinePayment.OnlinePaymentXMLReceived = item.OnlinePaymentXMLReceived;
                            onlinePayment.CreatedBy = item.CreatedBy;
                            onlinePayment.CreatedOn = item.CreatedOn;
                            if (Convert.IsDBNull(item.ModifiedOn))
                                onlinePayment.ModifiedOn = null;
                            else
                                onlinePayment.ModifiedOn = item.ModifiedOn;



                            listOnlinePayment.Add(onlinePayment);

                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (listOnlinePayment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (listOnlinePayment, 0, ex.Message);
            }
        }
        public async Task<(List<Domain.Entities.Payment.OnlinePayment>, int, string)> GetListForAppCode(long AppCode)
        {
            List<Domain.Entities.Payment.OnlinePayment> listOnlinePayment = new List<Domain.Entities.Payment.OnlinePayment>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "GETDATA_BY_APPCODE", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_OnlinePayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Domain.Entities.Payment.OnlinePayment onlinePayment = new Domain.Entities.Payment.OnlinePayment();
                            onlinePayment.ApplicationCode = item.AppCode;
                            onlinePayment.MerchantBatchCode = item.MerchantBatchCode.ToString();
                            switch (item.PaymentMethodMode)
                            {
                                case 1:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OnLine;
                                    break;
                                case 2:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                                default:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                            }
                            onlinePayment.Transactions = item.Transactions;
                            onlinePayment.TotalAmount = item.TotalAmount;
                            onlinePayment.PaidAmount = item.PaidAmount;
                            switch (item.ReceiptStatus)
                            {
                                case 0: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.NotDefined; break;
                                case 1: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Submitted; break;
                                case 2: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Incomplete; break;
                                case 3: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Confirmed; break;
                                case 4: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.PaymentInitiated; break;
                            }
                            switch (item.PaymentStatus)
                            {
                                case 0: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NotDefined; break;
                                case 1: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.SUCCESS; break;
                                case 2: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FAIL; break;
                                case 3: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.StatusUnknownAbort; break;
                                case 4: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NoRecordsFound; break;
                                case 5: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.BOOKED; break;
                                case 6: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.PENDING; break;
                                case 7: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.EXPIRED; break;
                                case 8: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FailedOrRefundIfReceived; break;
                                case 9: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.RefundSettled; break;
                                case 10: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.OFFDSCRD; break;
                                case 11: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.TERMINATE; break;
                                case 12: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Created; break;
                                case 13: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Quited; break;
                                case 14: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Deleted; break;
                                case 15: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.ReInitiation; break;
                                case 16: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.HOLD; break;
                            }
                            onlinePayment.TransactionRefNo = item.TransactionRefNo;
                            onlinePayment.InvoiceId = item.InvoiceId;
                            onlinePayment.StatusXX = item.StatusXX;
                            switch (item.EnableSchedule)
                            {
                                case "Y":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.Yes; break;
                                case "N":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;
                                default:
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;

                            }
                            onlinePayment.FinalStatus = item.FinalStatus;
                            onlinePayment.OnlinePaymentXMLSent = item.OnlinePaymentXMLSent;
                            onlinePayment.OnlinePaymentXMLReceived = item.OnlinePaymentXMLReceived;
                            onlinePayment.CreatedBy = item.CreatedBy;
                            onlinePayment.CreatedOn = item.CreatedOn;
                            if (Convert.IsDBNull(item.ModifiedOn))
                                onlinePayment.ModifiedOn = null;
                            else
                                onlinePayment.ModifiedOn = item.ModifiedOn;
                            listOnlinePayment.Add(onlinePayment);

                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (listOnlinePayment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (listOnlinePayment, 0, ex.Message);
            }
        }
        public async Task<(Domain.Entities.Payment.OnlinePayment, int, string)> Populate(long AppCode, string MerchantBatchCode)
        {
            Domain.Entities.Payment.OnlinePayment onlinePayment = new Domain.Entities.Payment.OnlinePayment();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@strMerchantBatchCode", MerchantBatchCode, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "Populate_DATA", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_OnlinePayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            onlinePayment.ApplicationCode = item.AppCode;
                            onlinePayment.MerchantBatchCode = item.MerchantBatchCode.ToString();
                            switch (item.PaymentMethodMode)
                            {
                                case 1:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OnLine;
                                    break;
                                case 2:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                                default:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                            }
                            onlinePayment.Transactions = item.Transactions;
                            onlinePayment.TotalAmount = item.TotalAmount;
                            onlinePayment.PaidAmount = item.PaidAmount;
                            switch (item.ReceiptStatus)
                            {
                                case 0: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.NotDefined; break;
                                case 1: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Submitted; break;
                                case 2: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Incomplete; break;
                                case 3: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Confirmed; break;
                                case 4: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.PaymentInitiated; break;
                            }
                            switch (item.PaymentStatus)
                            {
                                case 0: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NotDefined; break;
                                case 1: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.SUCCESS; break;
                                case 2: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FAIL; break;
                                case 3: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.StatusUnknownAbort; break;
                                case 4: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NoRecordsFound; break;
                                case 5: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.BOOKED; break;
                                case 6: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.PENDING; break;
                                case 7: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.EXPIRED; break;
                                case 8: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FailedOrRefundIfReceived; break;
                                case 9: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.RefundSettled; break;
                                case 10: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.OFFDSCRD; break;
                                case 11: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.TERMINATE; break;
                                case 12: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Created; break;
                                case 13: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Quited; break;
                                case 14: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Deleted; break;
                                case 15: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.ReInitiation; break;
                                case 16: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.HOLD; break;
                            }
                            onlinePayment.TransactionRefNo = item.TransactionRefNo;
                            onlinePayment.InvoiceId = item.InvoiceId;
                            onlinePayment.StatusXX = item.StatusXX;
                            switch (item.EnableSchedule)
                            {
                                case "Y":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.Yes; break;
                                case "N":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;
                                default:
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;

                            }
                            onlinePayment.FinalStatus = item.FinalStatus;
                            onlinePayment.OnlinePaymentXMLSent = item.OnlinePaymentXMLSent;
                            onlinePayment.OnlinePaymentXMLReceived = item.OnlinePaymentXMLReceived;
                            onlinePayment.CreatedBy = item.CreatedBy;
                            onlinePayment.CreatedOn = item.CreatedOn;
                            if (Convert.IsDBNull(item.ModifiedOn))
                                onlinePayment.ModifiedOn = null;
                            else
                                onlinePayment.ModifiedOn = item.ModifiedOn;


                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (onlinePayment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (onlinePayment, 0, ex.Message);
            }
        }
        public async Task<(Domain.Entities.Payment.OnlinePayment, int, string)> Populate(string MerchantBatchCode)
        {
            Domain.Entities.Payment.OnlinePayment onlinePayment = new Domain.Entities.Payment.OnlinePayment();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strMerchantBatchCode", MerchantBatchCode, DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strQuery", "Populate_DATA_By_MerchantCode", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_OnlinePayment", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            onlinePayment.ApplicationCode = item.AppCode;
                            onlinePayment.MerchantBatchCode = item.MerchantBatchCode.ToString();
                            switch (item.PaymentMethodMode)
                            {
                                case 1:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OnLine;
                                    break;
                                case 2:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                                default:
                                    onlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
                                    break;
                            }
                            onlinePayment.Transactions = item.Transactions;
                            onlinePayment.TotalAmount = item.TotalAmount;
                            onlinePayment.PaidAmount = item.PaidAmount;
                            switch (item.ReceiptStatus)
                            {
                                case 0: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.NotDefined; break;
                                case 1: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Submitted; break;
                                case 2: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Incomplete; break;
                                case 3: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.Confirmed; break;
                                case 4: onlinePayment.ReceiptStatus = EnumComman.ReceiptStatus.PaymentInitiated; break;
                            }
                            switch (item.PaymentStatus)
                            {
                                case 0: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NotDefined; break;
                                case 1: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.SUCCESS; break;
                                case 2: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FAIL; break;
                                case 3: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.StatusUnknownAbort; break;
                                case 4: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.NoRecordsFound; break;
                                case 5: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.BOOKED; break;
                                case 6: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.PENDING; break;
                                case 7: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.EXPIRED; break;
                                case 8: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.FailedOrRefundIfReceived; break;
                                case 9: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.RefundSettled; break;
                                case 10: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.OFFDSCRD; break;
                                case 11: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.TERMINATE; break;
                                case 12: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Created; break;
                                case 13: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Quited; break;
                                case 14: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.Deleted; break;
                                case 15: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.ReInitiation; break;
                                case 16: onlinePayment.PaymentStatus = EnumComman.PaymentStatus.HOLD; break;
                            }
                            onlinePayment.TransactionRefNo = item.TransactionRefNo;
                            onlinePayment.InvoiceId = item.InvoiceId;
                            onlinePayment.StatusXX = item.StatusXX;
                            switch (item.EnableSchedule)
                            {
                                case "Y":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.Yes; break;
                                case "N":
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;
                                default:
                                    onlinePayment.EnableSchedule = EnumComman.FlagYesNo.No; break;

                            }
                            onlinePayment.FinalStatus = item.FinalStatus;
                            onlinePayment.OnlinePaymentXMLSent = item.OnlinePaymentXMLSent;
                            onlinePayment.OnlinePaymentXMLReceived = item.OnlinePaymentXMLReceived;
                            onlinePayment.CreatedBy = item.CreatedBy;
                            onlinePayment.CreatedOn = item.CreatedOn;
                            if (Convert.IsDBNull(item.ModifiedOn))
                                onlinePayment.ModifiedOn = null;
                            else
                                onlinePayment.ModifiedOn = item.ModifiedOn;


                        }
                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    string ReturnMessage = parameters.Get<string>("@strMessage");
                    connection.Close();
                    return (onlinePayment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (onlinePayment, 0, ex.Message);
            }
        }
        public async Task<(int, string, string)> Add(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment, List<Domain.Entities.Payment.OnlinePaymentDetails> list)
        {
            try
            {
                string ReturnMessage = "", MerchantBatchCode = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataTable DtTblOnlinePaymentDetails = GenericListToDataTableConverter.ConvertToDataTable<OnlinePaymentDetails>(list);
                    DtTblOnlinePaymentDetails.Columns.Remove("ApplicationCode");
                    DtTblOnlinePaymentDetails.Columns.Remove("MerchantBatchCode");

                    DtTblOnlinePaymentDetails.Columns.Remove("CreatedBy");
                    DtTblOnlinePaymentDetails.Columns.Remove("CreatedOn");
                    DtTblOnlinePaymentDetails.Columns.Remove("ModifiedBy");
                    DtTblOnlinePaymentDetails.Columns.Remove("ModifiedOn");
                    DtTblOnlinePaymentDetails.Columns.Remove("isActive");
                    DtTblOnlinePaymentDetails.Columns.Remove("ErrorMessage");
                    DtTblOnlinePaymentDetails.Columns.Remove("OutputID");
                    DtTblOnlinePaymentDetails.Columns.Remove("DecodeId");

                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @OnlinePaymentDetails = DtTblOnlinePaymentDetails.AsTableValuedParameter(),

                        bintApplicationCode = obj_OnlinePayment.ApplicationCode,
                        intPaymentMethodMode = obj_OnlinePayment.PaymentMethodMode,
                        intTransactions = obj_OnlinePayment.Transactions,
                        decTotalAmount = obj_OnlinePayment.TotalAmount,
                        decPaidAmount = obj_OnlinePayment.PaidAmount,
                        bintCreatedBy = obj_OnlinePayment.CreatedBy,
                        bintInvoiceId = obj_OnlinePayment.InvoiceId,
                    });
                    parameters.Add("@strMerchantBatchCode", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    parameters.Add("@strQuery", "INSERT_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_OnlinePayment", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    MerchantBatchCode = parameters.Get<string>("@strMerchantBatchCode");
                    ReturnValue = parameters.Get<Int32>("RETURN_VALUE");
                    connection.Close();
                }
                return (ReturnValue, MerchantBatchCode, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
        public async Task<(int, string, string)> SetSentXML(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment)
        {
            try
            {
                string ReturnMessage = "", MerchantBatchCode = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {

                        bintApplicationCode = obj_OnlinePayment.ApplicationCode,
                        strMerchantBatchCode = obj_OnlinePayment.MerchantBatchCode,
                        strOnlinePaymentXMLSent = obj_OnlinePayment.OnlinePaymentXMLSent

                    });
                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("@strQuery", "SET_SentXML_DATA", DbType.String);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                    await connection.QueryAsync(sql: "sp_OnlinePayment", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    connection.Close();
                }
                return (ReturnValue, MerchantBatchCode, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
        public async Task<(int, string, string)> SetResponse(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment)
        {
            try
            {
                string ReturnMessage = "", MerchantBatchCode = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {

                        bintApplicationCode = obj_OnlinePayment.ApplicationCode,
                        strMerchantBatchCode = obj_OnlinePayment.MerchantBatchCode,
                        intPaymentStatus = obj_OnlinePayment.PaymentStatus,
                        intReceiptStatus = obj_OnlinePayment.ReceiptStatus,
                        strOnlinePaymentXMLReceived = obj_OnlinePayment.OnlinePaymentXMLReceived,
                        strTransactionRefNo = obj_OnlinePayment.TransactionRefNo,
                        strStatusXX = obj_OnlinePayment.StatusXX

                    });

                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                    parameters.Add("@strQuery", "SET_Response_DATA", DbType.String);
                    await connection.QueryAsync(sql: "sp_OnlinePayment", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    connection.Close();
                }
                return (ReturnValue, MerchantBatchCode, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
        public async Task<(int, string, string)> Terminate(Domain.Entities.Payment.OnlinePayment obj_OnlinePayment)
        {
            try
            {
                string ReturnMessage = "", MerchantBatchCode = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {

                        bintApplicationCode = obj_OnlinePayment.ApplicationCode,
                        strMerchantBatchCode = obj_OnlinePayment.MerchantBatchCode,
                        intPaymentStatus = obj_OnlinePayment.PaymentStatus,
                        strStatusXX = obj_OnlinePayment.StatusXX,
                        strFinalStatus = obj_OnlinePayment.FinalStatus

                    });

                    parameters.Add("@strMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("RETURN_VALUE", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

                    parameters.Add("@strQuery", "TERMINATE", DbType.String);
                    await connection.QueryAsync(sql: "sp_OnlinePayment", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@strMessage");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("RETURN_VALUE"));
                    connection.Close();
                }
                return (ReturnValue, MerchantBatchCode, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message, ex.Message);
            }
        }
    }
}