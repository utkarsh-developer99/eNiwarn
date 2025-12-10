using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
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
    public class ApplicationChargeCalculations : IApplicationChargeCalculation
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationChargeCalculations(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(ApplicationInvoiceMaster, int, string)> GetApplicationChargePayment(ApplicationInvoiceMaster entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var RetAppPurposeCode = await Get_ApplicationPurposeCode_By_AppCode(entity.ApplicationCode, "");
            ApplicationInvoiceMaster chargeCalculations = new ApplicationInvoiceMaster();
            try
            {
                if (RetAppPurposeCode.Item1 == 1)
                {
                    var RetData = await GetApplicationChargePayment1(entity);
                    return (RetData.Item1, RetData.Item2, RetData.Item3);
                }
                else if (RetAppPurposeCode.Item1 == 2)
                {
                    var RetData = await sp_ChargeCalculation_Renewal1(entity);
                    return (RetData.Item1, RetData.Item2, RetData.Item3);
                }
                return (chargeCalculations, 0, "");
            }
            catch (Exception ex)
            {
                return (chargeCalculations, 0, ex.Message);
            }

        }

        public async Task<(ApplicationInvoiceMaster, int, string)> GetApplicationChargePayment1(ApplicationInvoiceMaster entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@AppPurposeCode", 0, DbType.Int32);
                    parameters.Add("@AppTypeCode", 0, DbType.Int32);
                    parameters.Add("@AppSubTypeCode", 0, DbType.Int32);
                    parameters.Add("@GWUtilizationFor", 0, DbType.Int32);
                    parameters.Add("@QuantumKLD", 0, DbType.Decimal);
                    parameters.Add("@QuantumKLY", 0, DbType.Decimal);
                    parameters.Add("@isMSME", 0, DbType.String);
                    parameters.Add("@MSMETypeCode", 0, DbType.Int32);
                    parameters.Add("@StateCode", 0, DbType.Int32);
                    parameters.Add("@DistrictCode", 0, DbType.Int32);
                    parameters.Add("@SubDistrictCode", 0, DbType.Int32);
                    parameters.Add("@ConstructionUse", 0, DbType.Boolean);
                    parameters.Add("@DewateringUse", 0, DbType.Boolean);
                    parameters.Add("@DrinkingDomesticUse", 0, DbType.Boolean);
                    parameters.Add("@DateOfCommencement", null, DbType.Date);
                    parameters.Add("@DateOfSubmission", null, DbType.DateTime);

                    parameters.Add("@WaterQualityTypeCode", 0, DbType.Int32);
                    parameters.Add("@isGWConstructionUse", 0, DbType.Boolean);
                    parameters.Add("@isNOCConstructionUse", 0, DbType.Boolean);
                    parameters.Add("@ConstructionStartDate", null, DbType.Date);
                    parameters.Add("@ConstructionEndDate", null, DbType.Date);
                    parameters.Add("@QuantumKLD_Construction", 0, DbType.Decimal);

                    parameters.Add("@SystemIP", entity.SystemIP, DbType.String);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@IsFinalPaymentSubmit", entity.IsFinalPaymentSubmit, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
					var data = await connection.QueryAsync<ChargeCalculation>("sp_CalculateCharges", parameters, commandType: CommandType.StoredProcedure);

                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<int>("@OutputID");
                    connection.Close();

                }
                return (entity, Convert.ToInt32(entity.OutputID), entity.ErrorMessage);

            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message);
            }

        }

        public async Task<(ApplicationInvoiceMaster, int, string)> sp_ChargeCalculation_Renewal1(ApplicationInvoiceMaster entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@SystemIP", entity.SystemIP, DbType.String);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@IsFinalPaymentSubmit", entity.IsFinalPaymentSubmit, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
					var data = await connection.QueryAsync<ChargeCalculation>("sp_ChargeCalculation_Renewal", parameters, commandType: CommandType.StoredProcedure);

                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<int>("@OutputID");
                    connection.Close();

                }
                return (entity, Convert.ToInt32(entity.OutputID), entity.ErrorMessage);

            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message);
            }

        }


        public async Task<(int, int, string)> Get_ApplicationPurposeCode_By_AppCode(long ApplicationCode, string Query)
        {
            int ReturnValue = 0;
            int ApplicationPurposeCode = 0;
            string ReturnMessage = "";
            List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@ApplicationPurposeCode", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<ChargeCalculation>("Get_ApplicationPurposeCode_By_AppCode", parameters, commandType: CommandType.StoredProcedure);

                    if (data != null)
                    {
                        ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                        ApplicationPurposeCode = Convert.ToInt32(parameters.Get<Int32>("@ApplicationPurposeCode"));
                        ReturnMessage = parameters.Get<string>("@Message");
                    }
                    connection.Close();

                    return (ApplicationPurposeCode, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, 0, ex.Message);
            }
        }


        public async Task<(ApplicationInvoiceMaster, int, string)> ApplicationPaymentBeforeFinalSubmission(ApplicationInvoiceMaster entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var RetAppPurposeCode = await Get_ApplicationPurposeCode_By_AppCode(entity.ApplicationCode, "");
            ApplicationInvoiceMaster chargeCalculations = new ApplicationInvoiceMaster();
            try
            {
                if (RetAppPurposeCode.Item1 == 1)
                {
                    var RetData = await ApplicationPaymentBeforeFinalSubmission1(entity);
                    return (RetData.Item1, RetData.Item2, RetData.Item3);
                }
                else if (RetAppPurposeCode.Item1 == 2)
                {
                    var RetData = await sp_ChargeCalculation_Renewal(entity);
                    return (RetData.Item1, RetData.Item2, RetData.Item3);
                }
                return (chargeCalculations, 0, "");
            }
            catch (Exception ex)
            {
                return (chargeCalculations, 0, ex.Message);
            }
        }

        public async Task<(ApplicationInvoiceMaster, int, string)> ApplicationPaymentBeforeFinalSubmission1(ApplicationInvoiceMaster entity)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@AppPurposeCode", 0, DbType.Int32);
                    parameters.Add("@AppTypeCode", 0, DbType.Int32);
                    parameters.Add("@AppSubTypeCode", 0, DbType.Int32);
                    parameters.Add("@GWUtilizationFor", 0, DbType.Int32);
                    parameters.Add("@QuantumKLD", 0, DbType.Decimal);
                    parameters.Add("@QuantumKLY", 0, DbType.Decimal);
                    parameters.Add("@isMSME", 0, DbType.String);
                    parameters.Add("@MSMETypeCode", 0, DbType.Int32);
                    parameters.Add("@StateCode", 0, DbType.Int32);
                    parameters.Add("@DistrictCode", 0, DbType.Int32);
                    parameters.Add("@SubDistrictCode", 0, DbType.Int32);
                    parameters.Add("@ConstructionUse", 0, DbType.Boolean);
                    parameters.Add("@DewateringUse", 0, DbType.Boolean);
                    parameters.Add("@DrinkingDomesticUse", 0, DbType.Boolean);
                    parameters.Add("@DateOfCommencement", null, DbType.Date);
                    parameters.Add("@DateOfSubmission", null, DbType.DateTime);

                    parameters.Add("@WaterQualityTypeCode", 0, DbType.Int32);
                    parameters.Add("@isGWConstructionUse", 0, DbType.Boolean);
                    parameters.Add("@isNOCConstructionUse", 0, DbType.Boolean);
                    parameters.Add("@ConstructionStartDate", null, DbType.Date);
                    parameters.Add("@ConstructionEndDate", null, DbType.Date);
                    parameters.Add("@QuantumKLD_Construction", 0, DbType.Decimal);

                    parameters.Add("@SystemIP", entity.SystemIP, DbType.String);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@IsFinalPaymentSubmit", entity.IsFinalPaymentSubmit, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
					var data = await connection.QueryAsync("sp_CalculateCharges", parameters, commandType: CommandType.StoredProcedure);

                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<int>("@OutputID");
                    connection.Close();

                }
                return (entity, Convert.ToInt32(entity.OutputID), entity.ErrorMessage);

            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message);
            }

        }


        public async Task<(ApplicationInvoiceMaster, int, string)> sp_ChargeCalculation_Renewal(ApplicationInvoiceMaster entity)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@SystemIP", entity.SystemIP, DbType.String);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@IsFinalPaymentSubmit", entity.IsFinalPaymentSubmit, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
					var data = await connection.QueryAsync("sp_ChargeCalculation_Renewal", parameters, commandType: CommandType.StoredProcedure);

                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<int>("@OutputID");
                    connection.Close();

                }
                return (entity, Convert.ToInt32(entity.OutputID), entity.ErrorMessage);

            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message);
            }

        }



        public async Task<(Domain.Entities.PP.ApplicationChargeCalculation, int, string)> RateCalculate(long appCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            ApplicationChargeCalculation objApplicationChargeCalculation = new ApplicationChargeCalculation();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", appCode, DbType.Int64);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("ApplicationRateCalculated", parameters, commandType: CommandType.StoredProcedure);

                    foreach (var item in data)
                    {
                        objApplicationChargeCalculation.ExistingApplicationCharge = Convert.ToString(item.ExistingApplicationCharge);
                        objApplicationChargeCalculation.QuantumKLD = Convert.ToString(item.QuantumKLD);
                        objApplicationChargeCalculation.QuantumKLDY = Convert.ToString(item.QuantumKLDY);
                        objApplicationChargeCalculation.GWAbstractionRates = Convert.ToString(item.GWAbstractionRates);
                        objApplicationChargeCalculation.GWAbstractionCharge = Convert.ToString(item.GWAbstractionCharge);
                        objApplicationChargeCalculation.DateOfCommencement = Convert.ToString(item.DateOfCommencement);
                        objApplicationChargeCalculation.SubmittedDate = Convert.ToString(item.SubmittedDate);
                        objApplicationChargeCalculation.ECYear = Convert.ToString(item.ECYear);
                        objApplicationChargeCalculation.TotalDays = Convert.ToString(item.TotalDays);
                        objApplicationChargeCalculation.AreaTypeCode = Convert.ToString(item.AreaTypeCode);
                        objApplicationChargeCalculation.AreaTypeCatCode = Convert.ToString(item.AreaTypeCatCode);
                        objApplicationChargeCalculation.ApplicationTypeCode = Convert.ToString(item.ApplicationTypeCode);
                        objApplicationChargeCalculation.ApplicationPurposeCode = Convert.ToString(item.ApplicationPurposeCode);
                        objApplicationChargeCalculation.RateECKLD = Convert.ToString(item.RateECKLD);
                        objApplicationChargeCalculation.DeterrenceFactor = Convert.ToString(item.DeterrenceFactor);
                        objApplicationChargeCalculation.ApplicationCode = Convert.ToInt64(item.ApplicationCode);
                        objApplicationChargeCalculation.ProcessingFees = Convert.ToInt64(item.ProcessingFees);
                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (objApplicationChargeCalculation, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (objApplicationChargeCalculation, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<ChargeCalculation>, int, string, string)> SP_IsPaymentDone_Update(ApplicationInvoiceMaster entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ChargeCalculation> objApplicationChargeCalculation = new List<ChargeCalculation>();
            DataTable DtTblPartialPayment = GenericListToDataTableConverter.ConvertToDataTable<PartialPayment>(entity.PartialPayments);
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(
                        new
                        {
                            @PartialPayments = DtTblPartialPayment.AsTableValuedParameter(),
                        });
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@InvoiceId", entity.InvoiceId, DbType.Int64);
                    parameters.Add("@UserId", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@IsPaymentDone", entity.IsPaymentDone, DbType.Boolean);
                    parameters.Add("@Query", entity.Query, DbType.String);
                    parameters.Add("@MerchantBatchCode", new Guid());
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ReceiptId", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                    var Datas = await connection.QueryAsync<ChargeCalculation>("SP_IsPaymentDone_Update", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    var ReceiptId = parameters.Get<string>("@ReceiptId");

                    connection.Close();

                    return (Datas, ReturnValue, ReturnMessage, ReceiptId);
                }
            }
            catch (Exception ex)
            {
                return (objApplicationChargeCalculation, 0, ex.Message, "");
            }
        }

        public async Task<(IEnumerable<ChargeCalculation>, int, string, string)> SP_IsPaymentDone_UpdateForDemo(ApplicationInvoiceMaster entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ChargeCalculation> objApplicationChargeCalculation = new List<ChargeCalculation>();
            DataTable DtTblPartialPayment = GenericListToDataTableConverter.ConvertToDataTable<PartialPayment>(entity.PartialPayments);
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(
                        new
                        {
                            @PartialPayments = DtTblPartialPayment.AsTableValuedParameter(),
                        });
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@InvoiceId", entity.InvoiceId, DbType.Int64);
                    parameters.Add("@UserId", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@IsPaymentDone", entity.IsPaymentDone, DbType.Boolean);
                    parameters.Add("@Query", entity.Query, DbType.String);
                    parameters.Add("@MerchantBatchCode", new Guid());
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ReceiptId", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                    var Datas = await connection.QueryAsync<ChargeCalculation>("SP_IsPaymentDone_UpdateForDemo", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    var ReceiptId = parameters.Get<string>("@ReceiptId");

                    connection.Close();

                    return (Datas, ReturnValue, ReturnMessage, ReceiptId);
                }
            }
            catch (Exception ex)
            {
                return (objApplicationChargeCalculation, 0, ex.Message, "");
            }
        }


        public async Task<(IEnumerable<ChargeCalculation>, int, string)> sp_IN_ApplicationChargeDetail(long ApplicationCode, string Query, string ReceiptId)
        {

            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ChargeCalculation> ObjApplicationInvoiceDetail = new List<ChargeCalculation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@ReceiptId", ReceiptId);
                    parameters.Add("@InvoiceId", 0);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query);
                    var Datas = await connection.QueryMultipleAsync("sp_IN_ApplicationChargeDetail", parameters, commandType: CommandType.StoredProcedure);
                    ObjApplicationInvoiceDetail = Datas.Read<ChargeCalculation>().ToList();
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ObjApplicationInvoiceDetail, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

     
        public async Task<(IEnumerable<ChargeCalculation>, int, string, IEnumerable<ApplicationInvoiceAdjustAmount>)> sp_IN_ApplicationChargeDetail_ForPayment(long ApplicationCode, string Query, string ReceiptId, long InvoiceId)
        {

            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ChargeCalculation> ObjApplicationInvoiceDetail = new List<ChargeCalculation>();
            List<ApplicationInvoiceAdjustAmount> ObjApplicationInvoiceAdjustAmount = new List<ApplicationInvoiceAdjustAmount>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@ReceiptId", ReceiptId, DbType.String);
                    parameters.Add("@InvoiceId", InvoiceId, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    // var Datas = await connection.QueryMultiple("sp_IN_ApplicationChargeDetail", parameters, commandType: CommandType.StoredProcedure);
                    var Datas = await connection.QueryMultipleAsync("sp_IN_ApplicationChargeDetail", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    ObjApplicationInvoiceDetail = Datas.Read<ChargeCalculation>().ToList();
                    //ObjApplicationInvoiceAdjustAmount = Datas.Read<ApplicationInvoiceAdjustAmount>().ToList();
                    connection.Close();
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ObjApplicationInvoiceDetail, ReturnValue, ReturnMessage, ObjApplicationInvoiceAdjustAmount);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message, ObjApplicationInvoiceAdjustAmount);
            }
        }
    }
}
