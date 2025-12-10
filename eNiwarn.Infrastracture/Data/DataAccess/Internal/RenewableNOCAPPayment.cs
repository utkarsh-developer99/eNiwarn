using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.Renew;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static eNiwarn.Infrastructure.Utility.Utility;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class RenewableNOCAPPayment : IRenewableNOCAPPayment
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public RenewableNOCAPPayment(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewList(Int64 UserId, string UserType)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NoCapRenewDetail> dataList = new List<NoCapRenewDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@UserType", UserType, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_ALL_NOCAP_RENEW_LIST", DbType.String);
                    var data = await connection.QueryAsync("SP_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new NoCapRenewDetail
                            {
                                ApplicationCode = Convert.ToInt64(row.ApplicationCode),
                                ApplicationNumber = Convert.ToString(row.ApplicationNumber),
                                NOCNumber = Convert.ToString(row.NOCNumber),
                                ProjectName = Convert.ToString(row.ProjectName),
                                AppTypeDesc = Convert.ToString(row.AppTypeDesc),
                                AppPurposeDesc = Convert.ToString(row.AppPurposeDesc),
                                TotalChargeAmount = Convert.ToDecimal(row.TotalChargeAmount),
                                TotalPaymentAmount = Convert.ToDecimal(row.TotalPaymentAmount),
                                RemainingAmount = Convert.ToDecimal(row.RemainingAmount),


                                ActionId = Convert.ToInt32(row.ActionId),
                                EO_CreateDate = Convert.ToDateTime(row.EO_CreateDate),
                                HOD_ApprovedDate = Convert.ToDateTime(row.HOD_ApprovedDate),
                                DecodeID = Convert.ToString(row.DecodeID),
                                NocapNOCFilePathName = Convert.ToString(row.NocapNOCFilePathName),
                                isSubmitted = Convert.ToBoolean(row.isSubmitted),

                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                            }).ToList();
                    }
                    connection.Close();
                    return (dataList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }

        public async Task<(int, string)> UpdatePaymentDetails(long AppCode, decimal TotalChargeAmount, decimal TotalPaymentAmount, int UserId, string SystemIP)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, dbType: DbType.Int64);
                    parameters.Add("@TotalChargeAmount", TotalChargeAmount, dbType: DbType.Decimal);
                    parameters.Add("@TotalPaymentAmount", TotalPaymentAmount, dbType: DbType.Decimal);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int32);
                    parameters.Add("@SystemIP", SystemIP, dbType: DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_NOCAP_PAYMENT_DATA", DbType.String);
                    var data = await connection.QueryAsync("SP_IN_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }


        public async Task<(int, string)> InsertPaymentHead(List<InternalPaymentHead> orders, int UserId, long ApplicationCode, decimal TotalPaymentAmount, string SystemIP, bool isSelfComplinesVerified, int ApplicationTypeCode, int AppSubTypeCode, bool IsDrinkingDomesticUse, bool isSubmitted, string remark, string eo_remark, int WaterQualityCode, bool IsDoubleTaxationApplicableVerify)
        {
            DataTable UT_AppInvoicePendingCharges = GenericListToDataTableConverter.ConvertToDataTable<InternalPaymentHead>(orders);

            UT_AppInvoicePendingCharges.Columns.Remove("PaymentHead");
            UT_AppInvoicePendingCharges.Columns.Remove("IsPaymentComplete");
            UT_AppInvoicePendingCharges.Columns.Remove("IsActive");
            UT_AppInvoicePendingCharges.Columns.Remove("JsonData");
            UT_AppInvoicePendingCharges.Columns.Remove("TotalCharge");
            UT_AppInvoicePendingCharges.Columns.Remove("TotalPaymentCharge");
            UT_AppInvoicePendingCharges.Columns.Remove("TotalPendingCharge");
            UT_AppInvoicePendingCharges.Columns.Remove("NoOfPenaltyCharged");
            UT_AppInvoicePendingCharges.Columns.Remove("isSelfComplinesVerified");
            UT_AppInvoicePendingCharges.Columns.Remove("isSubmitted");
            UT_AppInvoicePendingCharges.Columns.Remove("Remarks");
            UT_AppInvoicePendingCharges.Columns.Remove("WaterQualityCode");

            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UT_AppInvoicePendingCharges", UT_AppInvoicePendingCharges.AsTableValuedParameter());
                    parameters.Add("@SystemIP", SystemIP, dbType: DbType.String);
                    parameters.Add("@EO_Remarks", eo_remark, dbType: DbType.String);
                    parameters.Add("@Remark", remark, dbType: DbType.String);
                    parameters.Add("@TotalPaymentAmount", TotalPaymentAmount, dbType: DbType.Decimal);
                    parameters.Add("@isSelfComplinesVerified", isSelfComplinesVerified, dbType: DbType.Boolean);
                    parameters.Add("@isSubmitted", isSubmitted, dbType: DbType.Boolean);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, dbType: DbType.Int32);
                    parameters.Add("@AppSubTypeCode", AppSubTypeCode, dbType: DbType.Int32);
                    parameters.Add("@IsDrinkingDomesticUse", IsDrinkingDomesticUse, dbType: DbType.Boolean);
                    parameters.Add("@WaterQualityCode", WaterQualityCode, dbType: DbType.Int32);
                    parameters.Add("@IsDoubleTaxationApplicableVerify", IsDoubleTaxationApplicableVerify, dbType: DbType.Boolean);
                    parameters.Add("@CreateBy", UserId);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("UpsertAppRenwPendingChargeDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(List<InternalPaymentHead>, dynamic, int, string, NocapAllData, RenewNocapForApplication, bool isSubmitted)> Get_NOCAP_PendingChargeDetails(long AppCode, long UserId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            //string NocapNOCFilePathID = "";
            //string SelfComplienceFilePath = "";
            //string SelfComplianceSubmitted = "";
            //string NOC_ValidUpto = "";
            bool isSubmitted = false;
            var nocap_All_Data = new NocapAllData();
            var eenew_Nocap_ForApplication = new RenewNocapForApplication();
            List<InternalPaymentHead> ListOfData = new List<InternalPaymentHead>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, dbType: DbType.Int64);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", Query, dbType: DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    parameters.Add("@isSubmitted", dbType: DbType.Boolean, direction: ParameterDirection.Output, size: 1);

                    var data = await connection.QueryMultipleAsync("Get_NOCAP_PendingChargeDetails", parameters, commandType: CommandType.StoredProcedure);

                    nocap_All_Data = data.Read<NocapAllData>().FirstOrDefault();
                    eenew_Nocap_ForApplication = data.Read<RenewNocapForApplication>().FirstOrDefault();
                    dynamic ssss = data.Read<dynamic>().FirstOrDefault();
                    ListOfData = data.Read<InternalPaymentHead>().ToList();



                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    isSubmitted = parameters.Get<bool?>("@isSubmitted") ?? false;

                    return (ListOfData, ssss, ReturnValue, ReturnMessage, nocap_All_Data, eenew_Nocap_ForApplication, isSubmitted);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, null, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(), nocap_All_Data, eenew_Nocap_ForApplication, isSubmitted);
            }
        }

        public async Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForApproval(long UserId, string Action, string UserType)
        {
            int ReturnValue = 0;
            decimal TotalCharge, TotalPaymentCharge, TotalPendingCharge;
            string ReturnMessage = "";
            List<NOCAP_Charge_Verification> ListOfData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    // parameters.Add("@ApplicationCode", ApplicationCode, dbType: DbType.Int64);
                    parameters.Add("@UserType", UserType, DbType.String);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", Action, dbType: DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("SP_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Verification
                            {
                                NOCAP_CVID = row.NOCAP_CVID,
                                ApplicationCode = row.ApplicationCode,
                                PaymentHeadCode = row.PaymentHeadCode,
                                PaymentHeadName = row.PaymentHeadName,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                InvoiceRefId = row.InvoiceRefId,
                                // isActive = row.isActive,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                NOCNumber = row.NOCNumber,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                NocapNOCFilePathName = Convert.ToString(row.NocapNOCFilePathName),

                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),

                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");


                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string, long)> UPSERTPendingChargeVerificationForApproval(NOCAP_Charge_Verification ObjData, string SystemIP, string Query)
        {


            int ReturnValue = 0;
            string ReturnMessage = "";
            long ReturnInvoiceId = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ObjData.ApplicationCode, dbType: DbType.Int64);
                    parameters.Add("@NOCAP_CVID", ObjData.NOCAP_CVID, dbType: DbType.Guid);
                    parameters.Add("@SystemIP", SystemIP, dbType: DbType.String);
                    parameters.Add("@CreateBy", ObjData.Hod_UserId, dbType: DbType.Int64);
                    parameters.Add("@Remarks", ObjData.Remarks, dbType: DbType.String);
                    parameters.Add("@ActionId", ObjData.ActionId, dbType: DbType.Int32);
                    parameters.Add("@Query", Query, dbType: DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@InvoiceIdReturn", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("UPSERTPendingChargeVerificationForApproval", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnInvoiceId = parameters.Get<Int64>("@InvoiceIdReturn"); 

					connection.Close();
                }
                return (ReturnValue, ReturnMessage, ReturnInvoiceId);
            }
            catch (Exception ex)
            {
                return (0, ex.Message,0);
            }
        }

		public async Task<(List<NOCAP_Charge_Details>, int, string, PendingChargeVerification)> GetNOCAP_Charge_DetailssByAppCode(long ApplicationCode)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			var nocap_All_Data = new List<NOCAP_Charge_Details>();
            var pendingChargeVerification = new PendingChargeVerification();
            try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "PPViewPendingCharges", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var Datas = await connection.QueryMultipleAsync("Get_NOCAP_PendingChargeDetails", parameters, commandType: CommandType.StoredProcedure);
                    nocap_All_Data = Datas.Read<NOCAP_Charge_Details>().ToList(); // Read the first result set
                    pendingChargeVerification = Datas.Read<PendingChargeVerification>().FirstOrDefault(); // Read the second result set
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (nocap_All_Data, ReturnValue, ReturnMessage, pendingChargeVerification);
                }
			}
			catch (Exception ex)
			{
				return (nocap_All_Data, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(), pendingChargeVerification);
			}
		}

        public async Task<(NOCAP_Charge_Verification, int, string, NocapAllData, RenewNocapForApplication)> GetPendingChargeVerificationForApprovalByAppCode(long ApplicationCode, long UserId, string Query)
        {
            NOCAP_Charge_Verification ListOfData = new NOCAP_Charge_Verification();
            int ReturnValue = 0;
            string ReturnMessage = "";
            //string NocapNOCFilePathID = "";
            var nocap_All_Data = new NocapAllData();
            var eenew_Nocap_ForApplication = new RenewNocapForApplication();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    // parameters.Add("@NocapNOCFilePathID", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var Datas = await connection.QueryMultipleAsync("Get_NOCAP_PendingChargeDetails", parameters, commandType: CommandType.StoredProcedure);
                    // var data = await connection.ExecuteReaderAsync("sp_Pp_ApplicationNBCResidential", parameters, commandType: CommandType.StoredProcedure);

                    nocap_All_Data = Datas.Read<NocapAllData>().FirstOrDefault();
                    eenew_Nocap_ForApplication = Datas.Read<RenewNocapForApplication>().FirstOrDefault();
                    ListOfData = Datas.Read<NOCAP_Charge_Verification>().FirstOrDefault();
                    ListOfData.NOCAP_Charge_Detailss = Datas.Read<NOCAP_Charge_Details>().ToList();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    //NocapNOCFilePathID = parameters.Get<string>("@NocapNOCFilePathID");
                    connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage, nocap_All_Data, eenew_Nocap_ForApplication);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(), nocap_All_Data, eenew_Nocap_ForApplication);
            }
        }

        public async Task<(dynamic, IList<NOCAP_Charge_Details>, int, string, string)> NOCAPPendingChargeForApprovalReport(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string NocapNOCFilePathID = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "HODApproverListReportView", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    parameters.Add("@NocapNOCFilePathID", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                    var Datas = await connection.QueryMultipleAsync("Get_NOCAP_PendingChargeDetails", parameters, commandType: CommandType.StoredProcedure);
                    // var data = await connection.ExecuteReaderAsync("sp_Pp_ApplicationNBCResidential", parameters, commandType: CommandType.StoredProcedure);


                    dynamic dataTotalAmounts = Datas.Read<dynamic>().FirstOrDefault();
                    var dataList = Datas.Read<NOCAP_Charge_Details>().ToList();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    NocapNOCFilePathID = parameters.Get<string>("@NocapNOCFilePathID");

                    connection.Close();
                    return (dataTotalAmounts, dataList, ReturnValue, ReturnMessage, NocapNOCFilePathID);
                }
            }
            catch (Exception ex)
            {
                return (null, null, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(), NocapNOCFilePathID);
            }
        }


        public async Task<(ApplicationBasicDetails, int, string, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@EvaluationFilePath", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    var Datas = await connection.QueryMultipleAsync("sp_IN_ApplicationBasicDetailWithNOCAP", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();
                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.RefAppCode = AppBasicDetailsData.RefAppCode;
                        applicationBasicDetails.RefNOCNumber = AppBasicDetailsData.RefNOCNumber;
                        applicationBasicDetails.IsAvailRebate = AppBasicDetailsData.IsAvailRebate;
                        applicationBasicDetails.RenewalAppCode = AppBasicDetailsData.RenewalAppCode;
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.UserID = AppBasicDetailsData.UserID;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(AppBasicDetailsData.ApplicationNumber);
                        applicationBasicDetails.CompanyNameCode = Convert.ToInt32(AppBasicDetailsData.CompanyNameCode);
                        applicationBasicDetails.CompanyName = AppBasicDetailsData.CompanyName;
                        applicationBasicDetails.OfficeId = Convert.ToInt32(AppBasicDetailsData.OfficeId); 

                        applicationBasicDetails.ApplicationPurposeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationPurposeCode);
                        applicationBasicDetails.AppPurposeDesc = AppBasicDetailsData.AppPurposeDesc;
                        applicationBasicDetails.ProjectName = AppBasicDetailsData.ProjectName;
                        applicationBasicDetails.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);
                        applicationBasicDetails.NocapFinalTotalStructure = Convert.ToInt32(AppBasicDetailsData.FinalTotalStructure);

                        applicationBasicDetails.FinalTotalKLD_Abstraction = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLD_Abstraction);
                        applicationBasicDetails.FinalTotalKLD_Dewatering = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLD_Dewatering);
                        applicationBasicDetails.FinalTotalKLY_Abstraction = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLY_Abstraction);
                        applicationBasicDetails.FinalTotalKLY_Dewatering = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLY_Dewatering);
                        applicationBasicDetails.FinalTotalNumberOfPZ = Convert.ToInt32(AppBasicDetailsData.FinalTotalNumberOfPZ);
                        applicationBasicDetails.FinalTotalNumberOfDWLR = Convert.ToInt32(AppBasicDetailsData.FinalTotalNumberOfDWLR);
                        applicationBasicDetails.IsNocapQuantumVerified = Convert.ToBoolean(AppBasicDetailsData.IsNocapQuantumVerified);

                        applicationBasicDetails.IsRebateByEOVerified = Convert.ToString(AppBasicDetailsData.IsWhetherEligibleForRebate);

                        applicationBasicDetails.QuantumCode = Convert.ToInt32(AppBasicDetailsData.QuantumCode);
                        applicationBasicDetails.QuantumName = Convert.ToString(AppBasicDetailsData.QuantumName);
                        applicationBasicDetails.CommercialUse = Convert.ToBoolean(AppBasicDetailsData.CommercialUse);
                        applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(AppBasicDetailsData.DrinkingDomesticUse);
                        applicationBasicDetails.DewateringUse = Convert.ToBoolean(AppBasicDetailsData.DewateringUse);
                        applicationBasicDetails.ConstructionUse = Convert.ToBoolean(AppBasicDetailsData.ConstructionUse);

                        applicationBasicDetails.ApplicationTypeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCode);
                        applicationBasicDetails.AppTypeDesc = Convert.ToString(AppBasicDetailsData.AppTypeDesc);
                        applicationBasicDetails.Geology_PP = Convert.ToInt32(AppBasicDetailsData.Geology_PP);
                        applicationBasicDetails.GeologyName_PP = Convert.ToString(AppBasicDetailsData.GeologyName);
                        applicationBasicDetails.EAC_Status = Convert.ToString(AppBasicDetailsData.EAC_Status);


                        applicationBasicDetails.ApplicationTypeCatCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCatCode);
                        applicationBasicDetails.AppTypeCatDesc = Convert.ToString(AppBasicDetailsData.AppTypeCatDesc);


                        applicationBasicDetails.AppSubTypeCode = Convert.ToInt32(AppBasicDetailsData.AppSubTypeCode);
                        applicationBasicDetails.AppSubTypeName = Convert.ToString(AppBasicDetailsData.AppSubTypeName);
                        applicationBasicDetails.AreaTypeCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCode);
                        applicationBasicDetails.AreaTypeDesc = AppBasicDetailsData.AreaTypeDesc;
                        applicationBasicDetails.AreaTypeCatCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCatCode);
                        applicationBasicDetails.AreaTypeCatDesc = AppBasicDetailsData.AreaTypeCatDesc;
                        applicationBasicDetails.DoubleTaxationStatus = AppBasicDetailsData.DoubleTaxationStatus;

                        applicationBasicDetails.OtherCGWATotalAmount_EO = AppBasicDetailsData.OtherCGWATotalAmount_EO;

                        applicationBasicDetails.WaterQualityTypeCode = Convert.ToInt32(AppBasicDetailsData.WaterQualityTypeCode);
                        applicationBasicDetails.WaterQualityDesc = Convert.ToString(AppBasicDetailsData.WaterQualityDesc);

                        applicationBasicDetails.EC = Convert.ToString(AppBasicDetailsData.EC);
                        applicationBasicDetails.Address = Convert.ToString(AppBasicDetailsData.Address);

                        applicationBasicDetails.StateCode = Convert.ToInt32(AppBasicDetailsData.StateCode);
                        applicationBasicDetails.StateName = Convert.ToString(AppBasicDetailsData.StateName);



                        applicationBasicDetails.DistrictCode = Convert.ToInt32(AppBasicDetailsData.DistrictCode);
                        applicationBasicDetails.DistrictName = Convert.ToString(AppBasicDetailsData.DistrictName);

                        applicationBasicDetails.BlockCode = Convert.ToInt32(AppBasicDetailsData.SubDistrict);
                        applicationBasicDetails.BlockName = Convert.ToString(AppBasicDetailsData.SubDistrictName);

                        applicationBasicDetails.Pincode = Convert.ToInt32(AppBasicDetailsData.Pincode);
                        applicationBasicDetails.Latitude = Convert.ToDecimal(AppBasicDetailsData.Latitude);
                        applicationBasicDetails.Longitude = Convert.ToDecimal(AppBasicDetailsData.Longitude);

                        applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(AppBasicDetailsData.DateOfCommencementExistingNOC);
                        applicationBasicDetails.ExistingNOCNumber = Convert.ToString(AppBasicDetailsData.ExistingNOCNumber);
                        applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(AppBasicDetailsData.ExistingNOCFilePath);
                        applicationBasicDetails.isExistingNOC = Convert.ToChar(AppBasicDetailsData.isExistingNOC);
                        applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(AppBasicDetailsData.IsExistingNOCVerified);
                        applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(AppBasicDetailsData.GWRECategoryCode);

                        //applicationBasicDetails.isWetLandArea = Convert.ToChar(AppBasicDetailsData.isWetLandArea);
                        //applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(AppBasicDetailsData.WhetherIndustryIsMSME);

                        applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(AppBasicDetailsData.GWUtilizationPurposeCode);
                        applicationBasicDetails.WeatherGWUtilizationDesc = AppBasicDetailsData.WeatherGWUtilizationDesc;
                        applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(AppBasicDetailsData.GreenBeltArea);
                        applicationBasicDetails.ExistingApplicationCharge = Convert.ToDecimal(AppBasicDetailsData.ExistingApplicationCharge);
                        applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(AppBasicDetailsData.NoOfExistingGWAbstractionStructures
        );
                        applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(AppBasicDetailsData.NoOfProposedGWAbstractionStructures
        );
                        applicationBasicDetails.Submitted = Convert.ToByte(AppBasicDetailsData.Submitted);
                        applicationBasicDetails.SubmittedDate = Convert.ToDateTime(AppBasicDetailsData.SubmittedDate);
                        applicationBasicDetails.isActive = Convert.ToBoolean(AppBasicDetailsData.isActive);
                        applicationBasicDetails.CreatedBy = Convert.ToInt32(AppBasicDetailsData.CreatedBy);
                        applicationBasicDetails.CreatedOn = Convert.ToDateTime(AppBasicDetailsData.CreatedOn);
                        applicationBasicDetails.ModifiedBy = Convert.ToInt32(AppBasicDetailsData.ModifiedBy);
                        applicationBasicDetails.ModifiedOn = Convert.ToDateTime(AppBasicDetailsData.ModifiedOn);
                        applicationBasicDetails.NOC_ValidUpto = Convert.ToDateTime(AppBasicDetailsData.NOC_ValidUpto);
                        applicationBasicDetails.SubmittedDate_NOCValidFrom = Convert.ToDateTime(AppBasicDetailsData.SubmittedDate_NOCValidFrom);
                        applicationBasicDetails.NocapApplicationNumber = Convert.ToString(AppBasicDetailsData.NocapApplicationNumber);
                        applicationBasicDetails.GWREYearDesc = Convert.ToString(AppBasicDetailsData.GWREYearDesc);
                        applicationBasicDetails.FullPath = Convert.ToString(AppBasicDetailsData.FullPath);
                   }
                    applicationBasicDetails = applicationBasicDetails;
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    EvaluationFilePath = parameters.Get<string>("@EvaluationFilePath");
                }
                return (applicationBasicDetails, ReturnValue, ReturnMessage, EvaluationFilePath);

            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

        public async Task<(int, string, decimal, List<NocapPendingChargeVerificationDetails>)> SP_IN_CalculateNOCAPPendingCharges(NocapPendingChargeVerificationDetails ObjData)
        {
            int ReturnValue = 0;
            decimal Amount = 0;
            string ReturnMessage = "";
            List<NocapPendingChargeVerificationDetails> dataList = new List<NocapPendingChargeVerificationDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ObjData.ApplicationCode, DbType.Int64);
                    parameters.Add("@AppTypeCode", ObjData.ApplicationTypeCode, DbType.Int32);
                    parameters.Add("@AppSubTypeCode", ObjData.AppSubTypeCode, DbType.Int32);
                    parameters.Add("@isDrinkingDomesticOnly", ObjData.IsDrinkingDomesticUse, DbType.Boolean);
                    parameters.Add("@PaymentHeadCode", ObjData.PaymentHeadCode, DbType.Int32);
                    parameters.Add("@StartDate", ObjData.FromDate, DbType.DateTime);
                    parameters.Add("@EndDate", ObjData.ToDate, DbType.DateTime);
                    parameters.Add("@QuantumKLD", ObjData.QuantumKLD, DbType.Decimal);
                    parameters.Add("@QuantumKLY", ObjData.QuantumKLY, DbType.Decimal);
                    parameters.Add("@AppliedRebate", ObjData.AppliedRebate, DbType.Decimal);
                    parameters.Add("@WaterQualityTypeCode", ObjData.WaterQualityCode, DbType.Int32);
                    parameters.Add("@Query", "", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    parameters.Add("@Amount", dbType: DbType.Decimal, direction: ParameterDirection.Output);
                    var Datas = await connection.QueryMultipleAsync("SP_IN_CalculateNOCAPPendingCharges", parameters, commandType: CommandType.StoredProcedure);
                    dataList = Datas.Read<NocapPendingChargeVerificationDetails>().ToList();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    Amount = parameters.Get<decimal>("@Amount");
                    connection.Close();
                    return (ReturnValue, ReturnMessage, Amount, dataList);
                }
            }
            catch (Exception ex)
            {
                return (0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(), 0, dataList);
            }
        }

        public async Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewCompletedList(Int64 UserId, string UserType)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NoCapRenewDetail> dataList = new List<NoCapRenewDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@UserType", UserType, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_ALL_NOCAP_RENEW_COMPLETED_LIST", DbType.String);
                    var data = await connection.QueryAsync<NoCapRenewDetail>("SP_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new NoCapRenewDetail
                            {
                                ApplicationCode = row.ApplicationCode,
                                ApplicationNumber = row.ApplicationNumber,
                                NOCNumber = row.NOCNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                TotalChargeAmount = row.TotalChargeAmount,
                                TotalPaymentAmount = row.TotalPaymentAmount,
                                RemainingAmount = row.RemainingAmount,
                                InvoiceId = row.InvoiceId,
                                ActionId = row.ActionId,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                DecodeID = row.DecodeID,
                                NocapNOCFilePathName = row.NocapNOCFilePathName,

                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                            }).ToList();
                    }
                    connection.Close();
                    return (dataList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }


        public async Task<(int, string,int)> UpdateNocapQuantumVerification(Domain.Entities.PP.ApplicationBasicDetails obj, bool IsVerified)
        {
            int officeIDValue = 0;
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", obj.ApplicationCode);
                    parameters.Add("@AppTypeCode", obj.ApplicationTypeCode);
                    parameters.Add("@ApplicationSubTypeCode", obj.AppSubTypeCode);
                    parameters.Add("@DrinkingDomesticUse", obj.DrinkingDomesticUse);
                    parameters.Add("@NocNumber", obj.NocNumber);
                    parameters.Add("@FinalTotalKLD_Abstraction", obj.FinalTotalKLD_Abstraction);
                    parameters.Add("@FinalTotalKLY_Abstraction", obj.FinalTotalKLY_Abstraction);
                    parameters.Add("@FinalTotalKLD_Dewatering", obj.FinalTotalKLD_Dewatering);
                    parameters.Add("@FinalTotalKLY_Dewatering", obj.FinalTotalKLY_Dewatering);
                    parameters.Add("@NocapFinalTotalStructure", obj.NocapFinalTotalStructure);
                    parameters.Add("@FinalTotalNumberOfPZ", obj.FinalTotalNumberOfPZ);
                    parameters.Add("@FinalTotalNumberOfDWLR", obj.FinalTotalNumberOfDWLR);
                    parameters.Add("@IsRebateByEOVerified", obj.IsRebateByEOVerified);
                    parameters.Add("@IsRebateByEOVerifiedNextRenewal", obj.IsRebateByEOVerifiedNextRenewal);
                    parameters.Add("@Geology_EO", obj.Geology_EO);
                    parameters.Add("@PenaltiesWaveOffRequest_EO", obj.PenaltiesWaveOffRequest_EO);
                    parameters.Add("@ReasonForPenaltiesWaveOffRequest_EO", obj.ReasonForPenaltiesWaveOffRequest_EO);
                   
                    parameters.Add("@CreatedBy", obj.UserID);
                    parameters.Add("@IsVerified", IsVerified);
                    parameters.Add("@RetValue", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var Datas = await connection.QueryAsync("UpdateNocapQuantumVerification", parameters, commandType: CommandType.StoredProcedure);


                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    officeIDValue = parameters.Get<int>("@RetValue");
                    connection.Close();
                    return (ReturnValue, ReturnMessage, officeIDValue);
                }
            }
            catch (Exception ex)
            {
                return (0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(), officeIDValue);
            }
        }

        public async Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForCompletedApproved(long UserId, string Action, string UserType)
        {
            int ReturnValue = 0;
            decimal TotalCharge, TotalPaymentCharge, TotalPendingCharge;
            string ReturnMessage = "";
            List<NOCAP_Charge_Verification> ListOfData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    // parameters.Add("@ApplicationCode", ApplicationCode, dbType: DbType.Int64);
                    parameters.Add("@UserType", UserType, DbType.String);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", Action, dbType: DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("SP_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Verification
                            {
                                NOCAP_CVID = row.NOCAP_CVID,
                                ApplicationCode = row.ApplicationCode,
                                PaymentHeadCode = row.PaymentHeadCode,
                                PaymentHeadName = row.PaymentHeadName,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                InvoiceRefId = row.InvoiceRefId,
                                // isActive = row.isActive,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                NOCNumber = row.NOCNumber,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                NocapNOCFilePathName = Convert.ToString(row.NocapNOCFilePathName),

                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                                PullbackPaymentID = row.PullbackPaymentID,
                                Remarks=row.Remarks

                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");


                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string, int)> OfficeChangeForQuantunKLD(long AppCode, decimal TotalQuantumKLD, int CreateBy)
        {
            int ReturnValue = 0;
            int NewOfficeId = 0;          
            string ReturnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                  
                    parameters.Add("@AppCode", AppCode, DbType.Int64);                
                    parameters.Add("@IsAvailRebate", 0, dbType: DbType.Boolean);
                    parameters.Add("@OfficeID", 0, dbType: DbType.Int32);
                    parameters.Add("@CreatedBy", CreateBy, dbType: DbType.Int64);
                    parameters.Add("@ImportQuantumKLD", TotalQuantumKLD, dbType: DbType.Decimal);                  
                    parameters.Add("@NewOfficeId", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("SP_Charge_VerifyCheckedOfficeUpdated", parameters, commandType: CommandType.StoredProcedure);
                  
                    connection.Close();
                    NewOfficeId = parameters.Get<int>("@NewOfficeId");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");


                    return (ReturnValue, ReturnMessage, NewOfficeId);
                }
            }
            catch (Exception ex)
            {
                return ( 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString(),0);
            }
        }

        public async Task<(List<NOCAPChangeHistoryForOfficeChange>, int, string)> GetAllNOCAPChangeHistoryForOfficeChangeList(long AppCode)
        {
            int ReturnValue = 0;         
            string ReturnMessage = "";
            var newList = new List<NOCAPChangeHistoryForOfficeChange>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@AppCode", AppCode, DbType.Int64);                   
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync<NOCAPChangeHistoryForOfficeChange>("sp_GetDataReportForNOCAPChargeVarificationForOfficeChange", parameters, commandType: CommandType.StoredProcedure);
                    newList= data.ToList();
                    connection.Close();                
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (newList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (newList, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(IEnumerable<NOCAP_Charge_Verification>, int, string,long)> PullBackAction(long AppCode, string Query, string PullBackRemarks,string SystemIP,Int64 UserId,bool IsFinalPaymentSubmit)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Int64 ReturnInvoiceId = 0;
            var listData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@PullBackRemarks", PullBackRemarks, DbType.String);
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@CreatedBy", UserId, DbType.Int64);
                    parameters.Add("@IsFinalPaymentSubmit", IsFinalPaymentSubmit, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    var data = await connection.QueryAsync<NOCAP_Charge_Verification>("Sp_UpdateActionbyHod", parameters, commandType: CommandType.StoredProcedure);
                    listData = data.ToList();
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnInvoiceId = parameters.Get<Int64>("@ReturnInvoiceId");
                    return (listData, ReturnValue, ReturnMessage, ReturnInvoiceId);
                }
            }
            catch (Exception ex)
            {
                return (listData, 0, $"{ex.Message} {ex.InnerException?.Message}",0);
            }
        }

		public async Task<(IEnumerable<NOCAP_Charge_Verification>, int, string)> GetAllNOCAPChargeVerification(long AppCode, string Nocnumber)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			var newList = new List<NOCAP_Charge_Verification>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();

					parameters.Add("@AppCode", AppCode, DbType.Int64);
					parameters.Add("@NOCNumber", Nocnumber, DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
					var data = await connection.QueryAsync<NOCAP_Charge_Verification>("SP_IN_NOCAPChargeVerification", parameters, commandType: CommandType.StoredProcedure);
					newList = data.ToList();
					connection.Close();
					ReturnValue = parameters.Get<int>("@OutputID");
					ReturnMessage = parameters.Get<string>("@Message");
					return (newList, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (newList, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
			}
		}

        //public async Task<(int, string)> InsertPaymentHeadDateLessThen(int UserId, long ApplicationCode, decimal TotalPaymentCharge, string SystemIP, bool isSelfComplinesVerified, int ApplicationTypeCode, int AppSubTypeCode, bool IsDrinkingDomesticUse, bool isSubmitted, string remark, string eo_remark, int WaterQualityCode)
        //{            
        //    int ReturnValue = 0;
        //    string ReturnMessage = "";
        //    try
        //    {
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();
        //            var parameters = new DynamicParameters();                 
        //            parameters.Add("@SystemIP", SystemIP, dbType: DbType.String);
        //            parameters.Add("@EO_Remarks", eo_remark, dbType: DbType.String);
        //            parameters.Add("@Remark", remark, dbType: DbType.String);
        //            parameters.Add("@TotalPaymentAmount", TotalPaymentCharge, dbType: DbType.Decimal);
        //            parameters.Add("@isSelfComplinesVerified", isSelfComplinesVerified, dbType: DbType.Boolean);
        //            parameters.Add("@isSubmitted", isSubmitted, dbType: DbType.Boolean);
        //            parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, dbType: DbType.Int32);
        //            parameters.Add("@AppSubTypeCode", AppSubTypeCode, dbType: DbType.Int32);
        //            parameters.Add("@IsDrinkingDomesticUse", IsDrinkingDomesticUse, dbType: DbType.Boolean);
        //            parameters.Add("@WaterQualityCode", WaterQualityCode, dbType: DbType.Int32);
        //            parameters.Add("@CreateBy", UserId);
        //            parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
        //            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //            var data = await connection.QueryAsync("UpsertAppRenwPendingChargeDetails", parameters, commandType: CommandType.StoredProcedure);
        //            ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
        //            ReturnMessage = parameters.Get<string>("@Message");
        //            connection.Close();
        //        }
        //        return (ReturnValue, ReturnMessage);
        //    }
        //    catch (Exception ex)
        //    {
        //        return (0, ex.Message);
        //    }
        //}
		public async Task<(int, int, string)> UploadMasterFile(Attachments attachment)
		{
			int filePathId = 0;
			int ReturnValue = 0;
			string ReturnMessage = "";
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@longApplicationCode", attachment.ApplicationCode, DbType.Int64);
					parameters.Add("@FileType", attachment.uploadFile.FileType, DbType.String);
					parameters.Add("@FileDrive", attachment.uploadFile.FileDrive, DbType.String);
					parameters.Add("@FolderPath", attachment.uploadFile.FolderPath, DbType.String);
					parameters.Add("@bitIsActive", attachment.isActive, DbType.Boolean);
					parameters.Add("@intCreatedBy", attachment.CreatedBy, DbType.Int64);

					parameters.Add("@Query", "NOCAP_ADD_DOC", DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
					var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
					filePathId = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					return (filePathId, 1, ReturnMessage);
				};
			}
			catch (Exception ex)
			{
				return (filePathId, 0, ex.Message);
			}
		}

        public async Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForRejected(long UserId, string Action, string UserType)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NOCAP_Charge_Verification> ListOfData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserType", UserType, DbType.String);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", Action, dbType: DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("SP_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Verification
                            {
                                NOCAP_CVID = row.NOCAP_CVID,
                                ApplicationCode = row.ApplicationCode,
                                PaymentHeadCode = row.PaymentHeadCode,
                                PaymentHeadName = row.PaymentHeadName,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                InvoiceRefId = row.InvoiceRefId,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                NOCNumber = row.NOCNumber,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                NocapNOCFilePathName = Convert.ToString(row.NocapNOCFilePathName),

                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                                PullbackPaymentID = row.PullbackPaymentID,
                                Remarks = row.Remarks

                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(ApplicationBasicDetails, int, string, string)> sp_IN_ApplicationBasicDetailWithNOCAP_Rejected(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@EvaluationFilePath", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    var Datas = await connection.QueryMultipleAsync("sp_IN_ApplicationBasicDetailWithNOCAP_Rejected", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();
                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.RefAppCode = AppBasicDetailsData.RefAppCode;
                        applicationBasicDetails.RefNOCNumber = AppBasicDetailsData.RefNOCNumber;
                        applicationBasicDetails.IsAvailRebate = AppBasicDetailsData.IsAvailRebate;
                        applicationBasicDetails.RenewalAppCode = AppBasicDetailsData.RenewalAppCode;
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.UserID = AppBasicDetailsData.UserID;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(AppBasicDetailsData.ApplicationNumber);
                        applicationBasicDetails.CompanyNameCode = Convert.ToInt32(AppBasicDetailsData.CompanyNameCode);
                        applicationBasicDetails.CompanyName = AppBasicDetailsData.CompanyName;
                        applicationBasicDetails.OfficeId = Convert.ToInt32(AppBasicDetailsData.OfficeId);
                        applicationBasicDetails.ApplicationPurposeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationPurposeCode);
                        applicationBasicDetails.AppPurposeDesc = AppBasicDetailsData.AppPurposeDesc;
                        applicationBasicDetails.ProjectName = AppBasicDetailsData.ProjectName;
                        applicationBasicDetails.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);
                        applicationBasicDetails.NocapFinalTotalStructure = Convert.ToInt32(AppBasicDetailsData.FinalTotalStructure);
                        applicationBasicDetails.FinalTotalKLD_Abstraction = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLD_Abstraction);
                        applicationBasicDetails.FinalTotalKLD_Dewatering = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLD_Dewatering);
                        applicationBasicDetails.FinalTotalKLY_Abstraction = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLY_Abstraction);
                        applicationBasicDetails.FinalTotalKLY_Dewatering = Convert.ToDecimal(AppBasicDetailsData.FinalTotalKLY_Dewatering);
                        applicationBasicDetails.FinalTotalNumberOfPZ = Convert.ToInt32(AppBasicDetailsData.FinalTotalNumberOfPZ);
                        applicationBasicDetails.FinalTotalNumberOfDWLR = Convert.ToInt32(AppBasicDetailsData.FinalTotalNumberOfDWLR);
                        applicationBasicDetails.IsNocapQuantumVerified = Convert.ToBoolean(AppBasicDetailsData.IsNocapQuantumVerified);
                        applicationBasicDetails.IsRebateByEOVerified = Convert.ToString(AppBasicDetailsData.IsWhetherEligibleForRebate);
                        applicationBasicDetails.QuantumCode = Convert.ToInt32(AppBasicDetailsData.QuantumCode);
                        applicationBasicDetails.QuantumName = Convert.ToString(AppBasicDetailsData.QuantumName);
                        applicationBasicDetails.CommercialUse = Convert.ToBoolean(AppBasicDetailsData.CommercialUse);
                        applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(AppBasicDetailsData.DrinkingDomesticUse);
                        applicationBasicDetails.DewateringUse = Convert.ToBoolean(AppBasicDetailsData.DewateringUse);
                        applicationBasicDetails.ConstructionUse = Convert.ToBoolean(AppBasicDetailsData.ConstructionUse);
                        applicationBasicDetails.ApplicationTypeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCode);
                        applicationBasicDetails.AppTypeDesc = Convert.ToString(AppBasicDetailsData.AppTypeDesc);
                        applicationBasicDetails.Geology_PP = Convert.ToInt32(AppBasicDetailsData.Geology_PP);
                        applicationBasicDetails.GeologyName_PP = Convert.ToString(AppBasicDetailsData.GeologyName);
                        applicationBasicDetails.EAC_Status = Convert.ToString(AppBasicDetailsData.EAC_Status);
                        applicationBasicDetails.ApplicationTypeCatCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCatCode);
                        applicationBasicDetails.AppTypeCatDesc = Convert.ToString(AppBasicDetailsData.AppTypeCatDesc);
                        applicationBasicDetails.AppSubTypeCode = Convert.ToInt32(AppBasicDetailsData.AppSubTypeCode);
                        applicationBasicDetails.AppSubTypeName = Convert.ToString(AppBasicDetailsData.AppSubTypeName);
                        applicationBasicDetails.AreaTypeCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCode);
                        applicationBasicDetails.AreaTypeDesc = AppBasicDetailsData.AreaTypeDesc;
                        applicationBasicDetails.AreaTypeCatCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCatCode);
                        applicationBasicDetails.AreaTypeCatDesc = AppBasicDetailsData.AreaTypeCatDesc;
                        applicationBasicDetails.DoubleTaxationStatus = AppBasicDetailsData.DoubleTaxationStatus;

                        applicationBasicDetails.OtherCGWATotalAmount_EO = AppBasicDetailsData.OtherCGWATotalAmount_EO;
                        applicationBasicDetails.WaterQualityTypeCode = Convert.ToInt32(AppBasicDetailsData.WaterQualityTypeCode);
                        applicationBasicDetails.WaterQualityDesc = Convert.ToString(AppBasicDetailsData.WaterQualityDesc);
                        applicationBasicDetails.EC = Convert.ToString(AppBasicDetailsData.EC);
                        applicationBasicDetails.Address = Convert.ToString(AppBasicDetailsData.Address);
                        applicationBasicDetails.StateCode = Convert.ToInt32(AppBasicDetailsData.StateCode);
                        applicationBasicDetails.StateName = Convert.ToString(AppBasicDetailsData.StateName);
                        applicationBasicDetails.DistrictCode = Convert.ToInt32(AppBasicDetailsData.DistrictCode);
                        applicationBasicDetails.DistrictName = Convert.ToString(AppBasicDetailsData.DistrictName);
                        applicationBasicDetails.BlockCode = Convert.ToInt32(AppBasicDetailsData.SubDistrict);
                        applicationBasicDetails.BlockName = Convert.ToString(AppBasicDetailsData.SubDistrictName);
                        applicationBasicDetails.Pincode = Convert.ToInt32(AppBasicDetailsData.Pincode);
                        applicationBasicDetails.Latitude = Convert.ToDecimal(AppBasicDetailsData.Latitude);
                        applicationBasicDetails.Longitude = Convert.ToDecimal(AppBasicDetailsData.Longitude);
                        applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(AppBasicDetailsData.DateOfCommencementExistingNOC);
                        applicationBasicDetails.ExistingNOCNumber = Convert.ToString(AppBasicDetailsData.ExistingNOCNumber);
                        applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(AppBasicDetailsData.ExistingNOCFilePath);
                        applicationBasicDetails.isExistingNOC = Convert.ToChar(AppBasicDetailsData.isExistingNOC);
                        applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(AppBasicDetailsData.IsExistingNOCVerified);
                        applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(AppBasicDetailsData.GWRECategoryCode);
                        applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(AppBasicDetailsData.GWUtilizationPurposeCode);
                        applicationBasicDetails.WeatherGWUtilizationDesc = AppBasicDetailsData.WeatherGWUtilizationDesc;
                        applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(AppBasicDetailsData.GreenBeltArea);
                        applicationBasicDetails.ExistingApplicationCharge = Convert.ToDecimal(AppBasicDetailsData.ExistingApplicationCharge);
                        applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(AppBasicDetailsData.NoOfExistingGWAbstractionStructures);
                        applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(AppBasicDetailsData.NoOfProposedGWAbstractionStructures);
                        applicationBasicDetails.Submitted = Convert.ToByte(AppBasicDetailsData.Submitted);
                        applicationBasicDetails.SubmittedDate = Convert.ToDateTime(AppBasicDetailsData.SubmittedDate);
                        applicationBasicDetails.isActive = Convert.ToBoolean(AppBasicDetailsData.isActive);
                        applicationBasicDetails.CreatedBy = Convert.ToInt32(AppBasicDetailsData.CreatedBy);
                        applicationBasicDetails.CreatedOn = Convert.ToDateTime(AppBasicDetailsData.CreatedOn);
                        applicationBasicDetails.ModifiedBy = Convert.ToInt32(AppBasicDetailsData.ModifiedBy);
                        applicationBasicDetails.ModifiedOn = Convert.ToDateTime(AppBasicDetailsData.ModifiedOn);
                        applicationBasicDetails.NOC_ValidUpto = Convert.ToDateTime(AppBasicDetailsData.NOC_ValidUpto);
                        applicationBasicDetails.SubmittedDate_NOCValidFrom = Convert.ToDateTime(AppBasicDetailsData.SubmittedDate_NOCValidFrom);
                        applicationBasicDetails.NocapApplicationNumber = Convert.ToString(AppBasicDetailsData.NocapApplicationNumber);
                        applicationBasicDetails.GWREYearDesc = Convert.ToString(AppBasicDetailsData.GWREYearDesc);
                        applicationBasicDetails.FullPath = Convert.ToString(AppBasicDetailsData.FullPath);
                    }
                    applicationBasicDetails = applicationBasicDetails;
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    EvaluationFilePath = parameters.Get<string>("@EvaluationFilePath");
                }
                return (applicationBasicDetails, ReturnValue, ReturnMessage, EvaluationFilePath);

    }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

        public async Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPendingChargeVerificationForApproved(long UserId, string Action, string UserType)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NOCAP_Charge_Verification> ListOfData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserType", UserType, DbType.String);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", Action, dbType: DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = (await connection.QueryAsync("SP_Renewable_Check_Payment", parameters, commandType: CommandType.StoredProcedure)).ToList();
                    if (data.Any())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Verification
                            {
                                NOCAP_CVID = row.NOCAP_CVID,
                                ApplicationCode = row.ApplicationCode,
                                PaymentHeadCode = row.PaymentHeadCode,
                                PaymentHeadName = row.PaymentHeadName,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                InvoiceRefId = row.InvoiceRefId,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                NOCNumber = row.NOCNumber,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                NocapNOCFilePathName = Convert.ToString(row.NocapNOCFilePathName),
                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                                PullbackPaymentID = row.PullbackPaymentID,
                                Remarks = row.Remarks

                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<NOCAP_Charge_Verification>, int, string)> GetAllPullBackNCV(long UserId,string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NOCAP_Charge_Verification> ListOfData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", "", dbType: DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = (await connection.QueryAsync("SP_PullBack_NVC", parameters, commandType: CommandType.StoredProcedure)).ToList();
                    if (data.Any())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Verification
                            {
                                NOCAP_CVID = row.NOCAP_CVID,
                                ApplicationCode = row.ApplicationCode,
                                PaymentHeadCode = row.PaymentHeadCode,
                                PaymentHeadName = row.PaymentHeadName,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                InvoiceRefId = row.InvoiceRefId,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                NOCNumber = row.NOCNumber,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                NocapNOCFilePathName = Convert.ToString(row.NocapNOCFilePathName),
                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                                PullbackPaymentID = row.PullbackPaymentID,
                                Remarks = row.Remarks

                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<NOCAP_Charge_Details>, int, string)> NOCVCalculateCharge(string ChargeId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NOCAP_Charge_Details> ListOfData = new List<NOCAP_Charge_Details>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ChargeId", ChargeId);
                    parameters.Add("@Query", "", dbType: DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = (await connection.QueryAsync("SP_Nocap_Charge_Verification_Breakup", parameters, commandType: CommandType.StoredProcedure)).ToList();
                    if (data.Any())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Details
                            {
                                FromDate = row.FromDate,
                                ToDate = row.ToDate,
                                Category = row.Category,
                                GWAbstractionRate = row.GWAbstractionRate,
                                QuantumKLD = row.QuantumKLD,
                                QuantumKLY = row.QuantumKLY,
                                Amount = row.Amount,
                                AppliedRebate = row.AppliedRebate,
                                GWCharges=row.GWCharges,
                                Period_Days_Years = row.Period_Days_Years,
                                FinalGWCharges=row.FinalGWCharges
                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }
    }
}
