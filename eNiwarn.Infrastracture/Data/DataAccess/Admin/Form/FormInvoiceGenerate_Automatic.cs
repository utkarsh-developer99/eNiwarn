using Dapper;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using eNiwarn.Domain.Entities.User;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EAC;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormInvoiceGenerate_Automatic : IInvoiceGenerate_Automatic
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormInvoiceGenerate_Automatic(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }






        public async Task<(List<ApplicationBasicDetails>, int, string, string)> SP_Invoice_GenerateNocapVerification_Auto(long ApplicationCode, long InvoiceId, string Query)
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            string ReceiptId = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@InvoiceId", InvoiceId);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ReceiptId", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("SP_Invoice_GenerateNocapVerification_Auto", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            //applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            //applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(item.AppSubTypeCode);
                            applicationBasicDetails.AppSubTypeName = item.AppTypeCatDesc;
                            applicationBasicDetails.AppTypeCatDesc = item.AppTypeCatDesc;
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);
                            applicationBasicDetails.StateName = Convert.ToString(item.StateName);
                            applicationBasicDetails.DistrictName = Convert.ToString(item.DistrictName);
                            applicationBasicDetails.BlockName = Convert.ToString(item.BlockName);
                            applicationBasicDetails.InvoiceId = Convert.ToInt64(item.InvoiceId);
                            applicationBasicDetails.InvoiceDate = Convert.ToDateTime(item.InvoiceDate);
                            applicationBasicDetails.ChargeDetailRefDate = Convert.ToDateTime(item.ChargeDetailRefDate);
                            applicationBasicDetails.NocapToDateDate = Convert.ToDateTime(item.NocapToDateDate);
                            applicationBasicDetails.NocapFromDate = Convert.ToDateTime(item.NocapFromDate);
                            applicationBasicDetails.TotalAmount = Convert.ToDecimal(item.TotalAmount);
                            applicationBasicDetails.AmountPaid = Convert.ToDecimal(item.AmountPaid);
                            applicationBasicDetails.AmountPending = Convert.ToDecimal(item.AmountPending);
                            applicationBasicDetails.RefNOCNumber = Convert.ToString(item.RefNocNumber);
                            applicationBasicDetails.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.StateCode = item.StateCode;
                            applicationBasicDetails.RegionalOfficeAddress = item.RegionalOfficeAddress;
                            applicationBasicDetails.OfficeName = item.OfficeName;
                            applicationBasicDetails.HQOfficeName = item.HQOfficeName;
                            applicationBasicDetails.HQOfficeAddress = item.HQOfficeAddress;
                            applicationBasicDetails.HQOfficeContactNumber = item.HQOfficeContactNumber;
                            applicationBasicDetails.GuideLine = item.GuideLine; 
                            ListOfData.Add(applicationBasicDetails);
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReceiptId = parameters.Get<string>("@ReceiptId");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                }
                return (ListOfData, ReturnValue, ReturnMessage, ReceiptId);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message, "");
            }
        }



        public async Task<CompanyProfile> GetUserByIDCompanyList(long UserID)
        {
            CompanyProfile CP = new CompanyProfile();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", UserID, DbType.Int64);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var result = await connection.QueryAsync<CompanyProfile>("sp_Pp_ApplicationCompanyProfile", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return CP;
            }
        }

        public async Task<(eNiwarn.Domain.Entities.PP.ApplicationBasicDetails, int, string)> GetIssueById(long ApplicationCode, long InvoiceId)
        {
            eNiwarn.Domain.Entities.PP.ApplicationBasicDetails issue = new ApplicationBasicDetails();
            int returnValue = 0;
            string returnMessage = string.Empty;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "GET_ISSUESBYID", DbType.String);
                    parameters.Add("@InvoiceId", InvoiceId, DbType.String);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryFirstOrDefaultAsync<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>("GetIssue_Details", parameters, commandType: CommandType.StoredProcedure);
                    var errorMessage = parameters.Get<string>("@Message");


                    return (issue, returnValue, returnMessage);
                }
            }
            catch (Exception ex)
            {
                return (null, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> InvoiceGenerate_Automatic(long ApplicationCode, long InvoiceId)
        {
            ApplicationBasicDetails objData = new ApplicationBasicDetails();
            string ReturnMessage = "";
            int ReturnValue = 0;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InvoiceId", InvoiceId, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("SP_InvoiceGenerate_Automatic", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                        foreach (var item in data)
                        {
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;

                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            applicationBasicDetails.companyProfile = await GetUserByIDCompanyList(Convert.ToInt32(item.UserID));
                            if (applicationBasicDetails.companyProfile.CompanyGSTNo == "")
                            {
                                applicationBasicDetails.companyProfile.CompanyGSTNo = "NA";
                            }
                            applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(item.ApplicationPurposeCode);
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;

                            applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(item.AppSubTypeCode);
                            applicationBasicDetails.applicationSubType.AppSubTypeName = item.AppSubTypeName;

                            applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(item.QuantumCode);
                            applicationBasicDetails.quantum.QuantumName = Convert.ToString(item.QuantumName);

                            applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);

                            applicationBasicDetails.applicationTypeCategory.AppTypeCatCode = Convert.ToInt32(item.ApplicationTypeCatCode);
                            applicationBasicDetails.applicationTypeCategory.AppTypeCatDesc = Convert.ToString(item.AppTypeCatDesc);

                            applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(item.WaterQualityTypeCode);
                            applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);

                            applicationBasicDetails.EC = Convert.ToString(item.EC);
                            applicationBasicDetails.OldApplicationNumber = Convert.ToString(item.OldApplicationNumber);
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.Address = Convert.ToString(item.Address);

                            applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);

                            applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                            applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                            applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);

                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.Latitude = Convert.ToDecimal(item.Latitude);
                            applicationBasicDetails.Longitude = Convert.ToDecimal(item.Longitude);

                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            }

                            // applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);

                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);


                            if (item.isWetLandArea != null)
                            {
                                applicationBasicDetails.isWetLandArea = Convert.ToChar(item.isWetLandArea);
                            }
                            else
                            {
                                applicationBasicDetails.isWetLandArea = '0';
                            }

                            applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(item.WhetherIndustryIsMSME);
                            if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                            {
                                applicationBasicDetails.MSMETypeCode = item.MSMETypeCode;

                            }
                            //applicationBasicDetails.WeatherGWUtilizationDesc = AppBasicDetailsData.WeatherGWUtilizationDesc;
                            // applicationBasicDetails.MSMETypeDesc = item.msmeTypeDesc;
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);
                            applicationBasicDetails.NocFileName = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            objData = applicationBasicDetails;
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                }
                return (objData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (objData, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string, string)> GenerateInvoice_PendingCharge(long ApplicationCode, long InvoiceId, string Query)
        {
            ApplicationBasicDetails PaymentReceiptsDetailsObj = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InvoiceId", InvoiceId, DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    var Datas = await connection.QueryMultipleAsync("SP_Invoice_GeneratePendingCharge", parameters, commandType: CommandType.StoredProcedure);
                    if (Datas != null)
                    {
                        PaymentReceiptsDetailsObj = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                        PaymentReceiptsDetailsObj.chargeCalculations = Datas.Read<ChargeCalculation>().ToList();
                        PaymentReceiptsDetailsObj.pFMS_HeadWiseFinalPayment = Datas.Read<PFMS_HeadWiseFinalPayment>().ToList();

                    }
                    connection.Close();
                    return (PaymentReceiptsDetailsObj, 1, "", "");
                }
            }
            catch (Exception ex)
            {
                return (PaymentReceiptsDetailsObj, 0, ex.Message, "");
            }
        }




        public async Task<(List<ApplicationBasicDetails>, int, string, string)> InvoiceReceipt_Automatic(long ApplicationCode, long InvoiceId, string Query)
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            string ReturnMessage = "";
            int ReturnValue = 0;
            string ReceiptId = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@InvoiceId", InvoiceId);
                    parameters.Add("@Query", Query);
                    parameters.Add("@MerchantBatchCode", null, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ReceiptId", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("SP_Invoice_ReceiptGenerate", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);

                            applicationBasicDetails.AppSubTypeName = item.AppTypeCatDesc;
                            applicationBasicDetails.AppTypeCatDesc = item.AppTypeCatDesc;
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);
                            applicationBasicDetails.InvoiceId = Convert.ToInt64(item.InvoiceId);
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.TotalAmount = Convert.ToDecimal(item.TotalAmount);

                            applicationBasicDetails.ReceiptSrNo = Convert.ToInt32(item.ReceiptSrNo);
                            applicationBasicDetails.ID_MerchantBatchCode = item.ID_MerchantBatchCode;
                            applicationBasicDetails.AppPurposeDesc = item.AppPurposeDesc;
                            applicationBasicDetails.StateCode = item.StateCode;
                            ListOfData.Add(applicationBasicDetails);
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReceiptId = parameters.Get<string>("@ReceiptId");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                }
                return (ListOfData, ReturnValue, ReturnMessage, ReceiptId);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message, "");
            }
        }



        public async Task<(ApplicationBasicDetails, int, string, string)> InvoiceReceipt_Generate(long ApplicationCode, long InvoiceId, int ReceiptSrNo, string Query, string MerchantBatchCode)
        {
            ApplicationBasicDetails PaymentReceiptsDetailsObj = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InvoiceId", InvoiceId, DbType.String);
                    parameters.Add("@ReceiptSrNo", ReceiptSrNo, DbType.Int64);
                    parameters.Add("@MerchantBatchCode", MerchantBatchCode, DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    var Datas = await connection.QueryMultipleAsync("SP_Invoice_ReceiptGenerate", parameters, commandType: CommandType.StoredProcedure);

                    PaymentReceiptsDetailsObj = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                    PaymentReceiptsDetailsObj.pFMS_HeadWiseFinalPayment = Datas.Read<PFMS_HeadWiseFinalPayment>().ToList();
                    connection.Close();
                    return (PaymentReceiptsDetailsObj, 1, "", "");
                }
            }
            catch (Exception ex)
            {
                return (PaymentReceiptsDetailsObj, 0, ex.Message, "");
            }
        }
        public async Task<(List<ApplicationBasicDetails>, int, string)> GetPendingNOCForGenerate()
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            string ReturnMessage = "";
            int ReturnValue = 0;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("GetPendingNOCForGenerate", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;

                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            applicationBasicDetails.companyProfile = await GetUserByIDCompanyList(Convert.ToInt32(item.UserID));
                            if (applicationBasicDetails.companyProfile.CompanyGSTNo == "")
                            {
                                applicationBasicDetails.companyProfile.CompanyGSTNo = "NA";
                            }
                            applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(item.ApplicationPurposeCode);
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;

                            applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(item.AppSubTypeCode);
                            applicationBasicDetails.applicationSubType.AppSubTypeName = item.AppSubTypeName;

                            applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(item.QuantumCode);
                            applicationBasicDetails.quantum.QuantumName = Convert.ToString(item.QuantumName);

                            applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);

                            applicationBasicDetails.applicationTypeCategory.AppTypeCatCode = Convert.ToInt32(item.ApplicationTypeCatCode);
                            applicationBasicDetails.applicationTypeCategory.AppTypeCatDesc = Convert.ToString(item.AppTypeCatDesc);

                            applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(item.WaterQualityTypeCode);
                            applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);

                            applicationBasicDetails.EC = Convert.ToString(item.EC);
                            applicationBasicDetails.OldApplicationNumber = Convert.ToString(item.OldApplicationNumber);
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.Address = Convert.ToString(item.Address);

                            applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);

                            applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                            applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                            applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);

                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.Latitude = Convert.ToDecimal(item.Latitude);
                            applicationBasicDetails.Longitude = Convert.ToDecimal(item.Longitude);

                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            }

                            // applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);

                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);


                            if (item.isWetLandArea != null)
                            {
                                applicationBasicDetails.isWetLandArea = Convert.ToChar(item.isWetLandArea);
                            }
                            else
                            {
                                applicationBasicDetails.isWetLandArea = '0';
                            }

                            applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(item.WhetherIndustryIsMSME);
                            if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                            {
                                applicationBasicDetails.MSMETypeCode = item.MSMETypeCode;

                            }
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);

                            applicationBasicDetails.ApplicationStatus = Convert.ToString(item.AppStatusDesc);
                            //  applicationBasicDetails.NocFileName = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            ListOfData.Add(applicationBasicDetails);
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(Int64 ApplicationCode, Int64 UserId)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@bintUserID", UserId, DbType.Int64);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "GENERATE_NOC_PDF", DbType.String);
                    //var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);

                    if (data != null)
                    {
                        foreach (var item in data)
                        {
                            applicationBasicDetails.ApplicationCode = Convert.ToInt64(item.ApplicationCode);
                            // applicationBasicDetails. = item.NOC_PDF_Final_Id;
                            applicationBasicDetails.NocNumber = Convert.ToString(item.NOCNumber);
                            applicationBasicDetails.NOCDateOfIssuance = Convert.ToDateTime(item.NOCDateOfIssuance);
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.Address = Convert.ToString(item.Address);
                            applicationBasicDetails.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.StateName = Convert.ToString(item.StateName);
                            applicationBasicDetails.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.DistrictName = Convert.ToString(item.DistrictName);
                            //applicationBasicDetails.SubDistrictCode = item.SubDistrictCode;
                            applicationBasicDetails.BlockName = Convert.ToString(item.BlockName);
                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.PostalAddress = Convert.ToString(item.PostalAddress);
                            applicationBasicDetails.RegionalOfficeAddress = Convert.ToString(item.RegionalOfficeAddress);
                            //applicationBasicDetails.WeatherGWUtilizationCode = item.WeatherGWUtilizationCode;
                            applicationBasicDetails.WeatherGWUtilizationDesc = Convert.ToString(item.WeatherGWUtilizationDesc);
                            applicationBasicDetails.ApplicationPurposeCode = Convert.ToInt32(item.ApplicationPurposeCode);
                            applicationBasicDetails.AppPurposeDesc = Convert.ToString(item.AppPurposeDesc);
                            applicationBasicDetails.ApplicationTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            applicationBasicDetails.ApplicationTypeCatCode = Convert.ToInt32(item.ApplicationTypeCatCode);
                            applicationBasicDetails.AppTypeCatDesc = Convert.ToString(item.AppTypeCatDesc);
                            applicationBasicDetails.AreaTypeCatCode = Convert.ToInt32(item.AreaTypeCatCode);
                            applicationBasicDetails.AreaTypeCatDesc = Convert.ToString(item.AreaTypeCatDesc);
                            //applicationBasicDetails.WaterQualityCode = item.WaterQualityCode;
                            applicationBasicDetails.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);
                            applicationBasicDetails.NOC_ValidUpto = Convert.ToDateTime(item.NOC_ValidUpto);
                            applicationBasicDetails.SubmittedDate_NOCValidFrom = Convert.ToDateTime(item.SubmittedDate_NOCValidFrom);
                            applicationBasicDetails.QuantumKLD_abstraction = Convert.ToDecimal(item.QuantumKLD_abstraction);
                            applicationBasicDetails.QuantumKLY_abstraction = Convert.ToDecimal(item.QuantumKLY_abstraction);
                            applicationBasicDetails.QuantumKLD_dewatering = Convert.ToDecimal(item.QuantumKLD_dewatering);
                            applicationBasicDetails.QuantumKLY_dewatering = Convert.ToDecimal(item.QuantumKLY_dewatering);
                            applicationBasicDetails.QuantumKLD_Total = Convert.ToDecimal(item.QuantumKLD_Total);
                            applicationBasicDetails.QuantumKLY_Total = Convert.ToDecimal(item.QuantumKLY_Total);
                            applicationBasicDetails.AppSubTypeCode = Convert.ToInt32(item.AppSubTypeCode);
                            applicationBasicDetails.AppSubTypeName = Convert.ToString(item.AppSubTypeName);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructures);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NoOfProposedGWAbstractionStructures);
                            applicationBasicDetails.TotalNoOfGWAbstractionStructures = Convert.ToInt32(item.TotalNoOfGWAbstractionStructures);

                            applicationBasicDetails.TotalNoOfMinePits = Convert.ToInt32(item.TotalNoOfMinePits);
                            applicationBasicDetails.NoOfMinePitsExisting = Convert.ToInt32(item.NoOfMinePitsExisting);
                            applicationBasicDetails.NoOfMinePitsProposed = Convert.ToInt32(item.NoOfMinePitsProposed);

                            applicationBasicDetails.applicationExistingGWStructure.Existing_BWCount = Convert.ToInt32(item.Existing_BWCount);
                            applicationBasicDetails.applicationExistingGWStructure.Existing_TWCount = Convert.ToInt32(item.Existing_TWCount);
                            applicationBasicDetails.applicationExistingGWStructure.Existing_DWCount = Convert.ToInt32(item.Existing_DWCount);
                            applicationBasicDetails.applicationExistingGWStructure.Existing_DCBCount = Convert.ToInt32(item.Existing_DCBCount);
                            applicationBasicDetails.applicationExistingGWStructure.Existing_MPCount = Convert.ToInt32(item.Existing_MPCount);
                            applicationBasicDetails.applicationExistingGWStructure.Existing_MPuCount = Convert.ToInt32(item.Existing_MPuCount);
                            applicationBasicDetails.applicationProposedGWStructure.Proposed_BWCount = Convert.ToInt32(item.Proposed_BWCount);
                            applicationBasicDetails.applicationProposedGWStructure.Proposed_TWCount = Convert.ToInt32(item.Proposed_TWCount);
                            applicationBasicDetails.applicationProposedGWStructure.Proposed_DWCount = Convert.ToInt32(item.Proposed_DWCount);
                            applicationBasicDetails.applicationProposedGWStructure.Proposed_DCBCount = Convert.ToInt32(item.Proposed_DCBCount);
                            applicationBasicDetails.applicationProposedGWStructure.Proposed_MPCount = Convert.ToInt32(item.Proposed_MPCount);
                            applicationBasicDetails.applicationProposedGWStructure.Proposed_MPuCount = Convert.ToInt32(item.Proposed_MPuCount);
                            // applicationBasicDetails.GWREYearsCode = item.GWREYearsCode;
                            applicationBasicDetails.GWREYears = Convert.ToInt32(item.GWREYears);
                            applicationBasicDetails.TotalAmount = Convert.ToDecimal(item.TotalAmount);
                            applicationBasicDetails.QRCodeURL = Convert.ToString(item.QRCodeURL);
                            applicationBasicDetails.IsExemption = Convert.ToBoolean(item.IsExemption);
                            applicationBasicDetails.SwimmingPoolCheck = Convert.ToBoolean(item.SwimmingPoolCheck);
                            //NOC CONDITIONS
                            applicationBasicDetails.NOC_Condition = Convert.ToString(item.NOC_Condition);
                            applicationBasicDetails.NOC_Condition1 = Convert.ToString(item.NOC_Condition1);
                            applicationBasicDetails.NOC_Condition2 = Convert.ToString(item.NOC_Condition2);
                            applicationBasicDetails.NOC_Condition3 = Convert.ToString(item.NOC_Condition3);
                            applicationBasicDetails.NOC_Condition4 = Convert.ToString(item.NOC_Condition4);
                            applicationBasicDetails.NOC_Condition5 = Convert.ToString(item.NOC_Condition5);

                        }
                        //applicationBasicDetails.EAC_ActionHistory_List = Convert.ToString(item.Remarks);

                        var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(ApplicationCode, "Query");
                        if (result_ApplicationChargeCalculate.Item2 == 1)
                        {
                            applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                        }
                        var EAC_Remark = await sp_List_EAC_Remarks(ApplicationCode);
                        if (result_ApplicationChargeCalculate.Item2 == 1)
                        {
                            applicationBasicDetails.list_EAC_Condition_Remarks = EAC_Remark.Item1 as List<EAC_Condition_Remarks>;
                        }
                        var minisitry_Details = await GetMinistryDetails();
                        if (minisitry_Details.Item2 == 1)
                        {
                            //applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1 as Comman_HeaderDetail;
                            applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1.FirstOrDefault();
                        }
                    }
                    applicationBasicDetails.OutputID = parameters.Get<Int64>("@OutputID");
                    applicationBasicDetails.ErrorMessage = parameters.Get<string>("@Message");
                    var newDataGet = applicationBasicDetails;


                    connection.Close();
                    return (newDataGet, Convert.ToInt32(applicationBasicDetails.OutputID), applicationBasicDetails.ErrorMessage);
                }
            }
            catch (Exception ex)
            {

                return (applicationBasicDetails, 0, ex.Message);
            }

        }
        public async Task<(IEnumerable<ApplicationInvoiceDetail>, int, string)> sp_IN_ApplicationChargeDetail(long ApplicationCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ApplicationInvoiceDetail> ObjApplicationInvoiceDetail = new List<ApplicationInvoiceDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "AllAppCode", DbType.String);
                    var Datas = await connection.QueryAsync<ApplicationInvoiceDetail>("sp_IN_ApplicationChargeDetail", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

        private async Task<(List<EAC_Condition_Remarks>, int, string)> sp_List_EAC_Remarks(long ApplicationCode)
        {

            int ReturnValue = 0;
            string ReturnMessage = "";
            List<EAC_Condition_Remarks> ObjApplicationInvoiceDetail = new List<EAC_Condition_Remarks>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_ALL_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<EAC_Condition_Remarks>("sp_IN_EAC_Condition_Remarks", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<Comman_HeaderDetail>, int, string)> GetMinistryDetails()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Comman_HeaderDetail> ObjApplicationInvoiceDetail = new List<Comman_HeaderDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "GET_MINISTRY_DETAILS", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync<Comman_HeaderDetail>("sp_GetMinistryDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

    }
}
