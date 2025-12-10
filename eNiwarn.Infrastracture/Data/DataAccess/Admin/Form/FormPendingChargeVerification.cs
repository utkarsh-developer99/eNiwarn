using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormPendingChargeVerification : IPendingChargeVerification
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormPendingChargeVerification(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<Domain.Entities.Common.PendingChargeVerification>, int, string)> GetPendingChargeVerification(string ApplicationCode, string FromDate, string ToDate,string Mode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendingChargeVerification> ListSubError = new List<PendingChargeVerification>();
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
                    var data = await connection.QueryAsync("GETNOCAP_Charge_Verification", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListSubError = data.AsEnumerable()
                            .Select(row => new PendingChargeVerification
                            {
                                ApplicationCode = row.ApplicationCode, 
                                 ApplicationNumber = row.ApplicationNumber,
                                PaymentHeadCode = row.PaymentHeadCode,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_Email = row.EO_Email,
                                EO_UserName = row.EO_UserName,
                                Hod_Email = row.Hod_Email,  
                                Hod_UserName = row.Hod_UserName,
                                ActionName = row.ActionName,
                                IsSelfComplinesVerified = row.IsSelfComplinesVerified,
                                InvoiceRefId = row.InvoiceRefId,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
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

        public async Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewListOnEOSide(string Query)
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
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);   
                    var data = await connection.QueryAsync("SP_Admin_Block_Realignment", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(ApplicationBasicDetails, int, string, string)> NOCapRenewSubmissionDetailForm(long ApplicationCode)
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


        public async Task<(int, string)> InsertBlockcode(int UserID, long ApplicationCode, int BlockCode, int DistrictCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@BlockCode", BlockCode);
                    parameters.Add("@NewDistrictCode", DistrictCode);
                    parameters.Add("@UserId", UserID);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_Admin_Block_Realignment", parameters, commandType: CommandType.StoredProcedure);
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


    }
}


