using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class FinalSubmission : IFinalSubmission
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FinalSubmission(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(FinalSubmissionViewModel, int, string)> GetAllListByApplicationCode(long AppCode, int userID)
        {
            FinalSubmissionViewModel finalSubmissionView = new FinalSubmissionViewModel();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@bigintUserCode", userID, DbType.Int32);
                    var Datas = await connection.QueryMultipleAsync("sp_Pp_ApplicationFinalSubmissionDetailForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

                    // finalSubmissionView.applicationBasicDetails = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.RevivalOrignalAppCode = AppBasicDetailsData.RevivalOrignalAppCode;
                        applicationBasicDetails.RevivalRefAppCode = AppBasicDetailsData.RevivalRefAppCode;
                        applicationBasicDetails.RenewalSerialNo = AppBasicDetailsData.RenewalSerialNo;
                        applicationBasicDetails.RenewalQuantum_KLD = AppBasicDetailsData.RenewalQuantum_KLD;
                        applicationBasicDetails.RenewalQuantum_KLY = Convert.ToDecimal(AppBasicDetailsData.RenewalQuantum_KLY);
                        applicationBasicDetails.Previous_Noc_Quantum_KLD = AppBasicDetailsData.Previous_Noc_Quantum_KLD;
                        applicationBasicDetails.Previous_Noc_Quantum_KLY = AppBasicDetailsData.Previous_Noc_Quantum_KLY;
                        applicationBasicDetails.RenewalQuantumCondition = AppBasicDetailsData.RenewalQuantumCondition;
                        applicationBasicDetails.RefNOCNumber = AppBasicDetailsData.RefNOCNumber;

                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.ApplicationNumber = AppBasicDetailsData.ApplicationNumber;
                        applicationBasicDetails.UserID = AppBasicDetailsData.UserID;
                        applicationBasicDetails.WetlandName = AppBasicDetailsData.WetlandName;

                        applicationBasicDetails.OtherCGWA_NOC = AppBasicDetailsData.OtherCGWA_NOC;
                        applicationBasicDetails.OtherCGWADepartmentName = AppBasicDetailsData.OtherCGWADepartmentName;
                        applicationBasicDetails.OtherCGWAFromDate = AppBasicDetailsData.OtherCGWAFromDate;
                        applicationBasicDetails.OtherCGWAToDate = AppBasicDetailsData.OtherCGWAToDate;
                        applicationBasicDetails.OtherCGWATotalAmount = AppBasicDetailsData.OtherCGWATotalAmount;
                        applicationBasicDetails.OtherCGWAAttachmentFilePath = AppBasicDetailsData.OtherCGWAAttachmentFilePath;

                        applicationBasicDetails.ConstructionUse = Convert.ToBoolean(AppBasicDetailsData.ConstructionUse);
                        applicationBasicDetails.CommercialUse = Convert.ToBoolean(AppBasicDetailsData.CommercialUse);
                        applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(AppBasicDetailsData.DrinkingDomesticUse);
                        applicationBasicDetails.DewateringUse = Convert.ToBoolean(AppBasicDetailsData.DewateringUse);

                        applicationBasicDetails.constructionCompletionM.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.constructionCompletionM.GWCONSTRUCTION = AppBasicDetailsData.GWCONSTRUCTION;
                        applicationBasicDetails.constructionCompletionM.NOCTAKEN = AppBasicDetailsData.NOCTAKEN;
                        applicationBasicDetails.constructionCompletionM.NOCNO = AppBasicDetailsData.NOCNO;
                        if (AppBasicDetailsData.VALIDUPTO != null)
                        {
                            applicationBasicDetails.constructionCompletionM.VALIDUPTO = AppBasicDetailsData.VALIDUPTO;
                            applicationBasicDetails.constructionCompletionM.STARTDCONSTRUCTION = AppBasicDetailsData.STARTDCONSTRUCTION;
                            applicationBasicDetails.constructionCompletionM.DATEOFCOMPLETION = AppBasicDetailsData.DATEOFCOMPLETION;
                        }

                        applicationBasicDetails.constructionCompletionM.QUANTUM = (AppBasicDetailsData.QUANTUM != null ? AppBasicDetailsData.QUANTUM : 0);

                        applicationBasicDetails.constructionCompletionM.COMPLETIONCERTIFICATE = AppBasicDetailsData.COMPLETIONCERTIFICATE;
                        //applicationBasicDetails.constructionCompletionM.NOCCERTIFICATE = AppBasicDetailsData.NOCCERTIFICATE;
                        applicationBasicDetails.constructionCompletionM.CompletionCertificateFilePath = AppBasicDetailsData.CompletionCertificateFilePath;


                        applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(AppBasicDetailsData.CompanyNameCode);
                        applicationBasicDetails.companyProfile.CompanyName = AppBasicDetailsData.CompanyName;
                        applicationBasicDetails.companyProfile.CompanyMobileNo = AppBasicDetailsData.CompanyMobileNo;
                        applicationBasicDetails.companyProfile.CompanyGSTNo = AppBasicDetailsData.CompanyGSTNo;
                        applicationBasicDetails.companyProfile.CompanyPANCardNo = AppBasicDetailsData.CompanyPANCardNo;
                        applicationBasicDetails.companyProfile.CompanyEmail = AppBasicDetailsData.CompanyEmail;
                        applicationBasicDetails.companyProfile.PostalAddress = AppBasicDetailsData.PostalAddress;
                        applicationBasicDetails.companyProfile.StateName = AppBasicDetailsData.CompanyStateName;
                        applicationBasicDetails.companyProfile.PinCode = Convert.ToInt32(AppBasicDetailsData.PinCode);
                        applicationBasicDetails.companyProfile.DistrictName = AppBasicDetailsData.CompanyDistrictName;

                        applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationPurposeCode);
                        applicationBasicDetails.applicationPurpose.AppPurposeDesc = AppBasicDetailsData.AppPurposeDesc;

                        applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(AppBasicDetailsData.QuantumCode);
                        applicationBasicDetails.quantum.QuantumName = Convert.ToString(AppBasicDetailsData.QuantumName);

                        applicationBasicDetails.ProjectName = Convert.ToString(AppBasicDetailsData.ProjectName);


                        applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCode);
                        applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(AppBasicDetailsData.AppTypeDesc);

                        applicationBasicDetails.applicationTypeCategory.AppTypeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCatCode);
                        applicationBasicDetails.applicationTypeCategory.AppTypeCatDesc = Convert.ToString(AppBasicDetailsData.AppTypeCatDesc);

                        applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(AppBasicDetailsData.AppSubTypeCode);
                        applicationBasicDetails.applicationSubType.AppSubTypeName = Convert.ToString(AppBasicDetailsData.AppSubTypeName);

                        applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(AppBasicDetailsData.WaterQualityTypeCode);
                        applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(AppBasicDetailsData.WaterQualityDesc);

                        applicationBasicDetails.EC = Convert.ToString(AppBasicDetailsData.EC);
                        applicationBasicDetails.Address = Convert.ToString(AppBasicDetailsData.Address);

                        applicationBasicDetails.states.StateCode = Convert.ToInt32(AppBasicDetailsData.StateCode);
                        applicationBasicDetails.states.StateName = Convert.ToString(AppBasicDetailsData.StateName);

                        applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(AppBasicDetailsData.DistrictCode);
                        applicationBasicDetails.districts.DistrictName = Convert.ToString(AppBasicDetailsData.DistrictName);

                        applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(AppBasicDetailsData.SubDistrict);
                        applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(AppBasicDetailsData.BlockName);

                        applicationBasicDetails.Pincode = Convert.ToInt32(AppBasicDetailsData.Pincode);
                        applicationBasicDetails.Latitude = Convert.ToDecimal(AppBasicDetailsData.Latitude);
                        applicationBasicDetails.Longitude = Convert.ToDecimal(AppBasicDetailsData.Longitude);


                        applicationBasicDetails.ExistingApplicationCharge = Convert.ToDecimal(AppBasicDetailsData.ExistingApplicationCharge);
                        applicationBasicDetails.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);



                        applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(AppBasicDetailsData.DateOfCommencementExistingNOC);
                        applicationBasicDetails.ExistingNOCNumber = Convert.ToString(AppBasicDetailsData.ExistingNOCNumber);
                        applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(AppBasicDetailsData.ExistingNOCFilePath);
                        applicationBasicDetails.isExistingNOC = Convert.ToChar(AppBasicDetailsData.isExistingNOC);
                        applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(AppBasicDetailsData.IsExistingNOCVerified);
                        applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(AppBasicDetailsData.GWRECategoryCode);
                        applicationBasicDetails.isWetLandArea = Convert.ToChar(AppBasicDetailsData.isWetLandArea);
                        applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(AppBasicDetailsData.WhetherIndustryIsMSME);
                        if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                        {
                            applicationBasicDetails.MSMETypeCode = AppBasicDetailsData.MSMETypeCode;
                            applicationBasicDetails.MSMETypeDesc = AppBasicDetailsData.MSMETypeDesc;
                        }
                        applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(AppBasicDetailsData.GWUtilizationPurposeCode);
                        applicationBasicDetails.WeatherGWUtilizationDesc = AppBasicDetailsData.WeatherGWUtilizationDesc;
                        applicationBasicDetails.GreenBeltCheck = Convert.ToBoolean(AppBasicDetailsData.GreenBeltCheck);
                        applicationBasicDetails.SwimmingPoolCheck = Convert.ToBoolean(AppBasicDetailsData.SwimmingPoolCheck);
                        applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(AppBasicDetailsData.GreenBeltArea);
                        applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(AppBasicDetailsData.NoOfExistingGWAbstractionStructures);
                        applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(AppBasicDetailsData.NoOfProposedGWAbstractionStructures);
                        applicationBasicDetails.Submitted = Convert.ToByte(AppBasicDetailsData.Submitted);
                        applicationBasicDetails.SubmittedDate = Convert.ToDateTime(AppBasicDetailsData.SubmittedDate);
                        applicationBasicDetails.isActive = Convert.ToBoolean(AppBasicDetailsData.isActive);
                        applicationBasicDetails.CreatedBy = Convert.ToInt32(AppBasicDetailsData.CreatedBy);
                        applicationBasicDetails.CreatedOn = Convert.ToDateTime(AppBasicDetailsData.CreatedOn);
                        applicationBasicDetails.ModifiedBy = Convert.ToInt32(AppBasicDetailsData.ModifiedBy);
                        applicationBasicDetails.ApplicationRemarks = Convert.ToString(AppBasicDetailsData.ApplicationRemarks);
                        applicationBasicDetails.ActionDate = Convert.ToDateTime(AppBasicDetailsData.ActionDate);
                        applicationBasicDetails.GeologyName_PP = Convert.ToString(AppBasicDetailsData.GeologyName_PP);
                        applicationBasicDetails.IntegratedTypeId= Convert.ToInt32(AppBasicDetailsData.IntegratedTypeId);
                        applicationBasicDetails.IntegratedTypeName = Convert.ToString(AppBasicDetailsData.IntegratedTypeName);
                    }

                    if (applicationBasicDetails.applicationPurpose.AppPurposeCode == 2)
                    {
                        var rData = await PreviousApplicationDetails(applicationBasicDetails.ApplicationCode);
                        applicationBasicDetails.previousApplicationDetails = rData.Item1;
                    }
                    applicationBasicDetails.ApplicationStatus = Convert.ToString(AppBasicDetailsData.ApplicationStatus);

                    finalSubmissionView.applicationBasicDetails = applicationBasicDetails;
                    finalSubmissionView.applicationWaterRequirements = Datas.Read<ApplicationWaterRequirement>().ToList();
                    finalSubmissionView.applicationExistingGWStructures = Datas.Read<ApplicationExistingGWStructure>().ToList();
                    finalSubmissionView.applicationProposedGWStructures = Datas.Read<ApplicationProposedGWStructure>().ToList();
                    finalSubmissionView.attachments = Datas.Read<Attachments>().ToList();
                    finalSubmissionView.nBCDataDetails = Datas.Read<NBCDataDetail>().ToList();
                    finalSubmissionView.nonNBCDataDetails = Datas.Read<NonNBCDataDetail>().ToList();
                    finalSubmissionView.dewateringExistingDetails = Datas.Read<ApplicationDewateringExistingDetails>().FirstOrDefault();
                    finalSubmissionView.dewateringExistingStructures = Datas.Read<ApplicationDewateringExistingStructure>().ToList();
                    finalSubmissionView.dewateringProposedStructures = Datas.Read<ApplicationDewateringProposedStructure>().ToList();
                    finalSubmissionView.applicationBasicDetails.applicationIndivisualHouseHold = Datas.Read<ApplicationIndivisualHouseHold>().FirstOrDefault();
                    finalSubmissionView.applicationBasicDetails.applicationAgricultureActivities = Datas.Read<ApplicationAgricultureActivities>().FirstOrDefault();


                    connection.Close();
                    return (finalSubmissionView, 1, "");
                }
            }
            catch (Exception ex)
            {
                return (finalSubmissionView, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string, decimal, decimal)> FinalSubmit(long AppCode, long userID, string SystemIP)
        {
            decimal PFMS_FinalPaidAmount = 1;
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@bigintUserId", userID, DbType.Int64);
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    parameters.Add("@NOCNUMBER", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    parameters.Add("@OutInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@RtnTotalAmount", dbType: DbType.Decimal, direction: ParameterDirection.Output);
                    parameters.Add("@PFMS_FinalPaidAmount", dbType: DbType.Decimal, direction: ParameterDirection.Output);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationBasicDetails>("sp_Pp_ApplicationFinalSubmissionForm", parameters, commandType: CommandType.StoredProcedure);
                    applicationBasicDetails.ErrorMessage = parameters.Get<string>("@Message");
                    applicationBasicDetails.NocNumber = parameters.Get<string>("@NOCNUMBER");
                    applicationBasicDetails.OutputID = parameters.Get<long>("@OutputID");
                    applicationBasicDetails.InvoiceId = parameters.Get<long>("@OutInvoiceId");
                    applicationBasicDetails.TotalAmount = parameters.Get<decimal>("@RtnTotalAmount");
                    PFMS_FinalPaidAmount = parameters.Get<decimal>("@PFMS_FinalPaidAmount");
                    return (applicationBasicDetails, Convert.ToInt32(applicationBasicDetails.OutputID), applicationBasicDetails.ErrorMessage, applicationBasicDetails.TotalAmount, PFMS_FinalPaidAmount);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message, 0, 100);
            }
        }

        public async Task<(int, string)> SP_PP_ApplicationMovementHistoryValidate(long ApplicationCode)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);

                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationBasicDetails>("SP_PP_ApplicationMovementHistoryValidate", parameters, commandType: CommandType.StoredProcedure);

                    string ErrorMessage = parameters.Get<string>("@Message");

                    int OutputID = parameters.Get<int>("@OutputID");

                    return (OutputID, ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(int, string)> sp_Pp_ApplicationFinalSubmission_For_Exemption(long ApplicationCode, long userID)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@bigintUserId", userID, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    parameters.Add("@NOCNUMBER", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);

                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationBasicDetails>("sp_Pp_ApplicationFinalSubmission_For_Exemption", parameters, commandType: CommandType.StoredProcedure);
                    string ErrorMessage = parameters.Get<string>("@Message");
                    string NocNumber = parameters.Get<string>("@NOCNUMBER");
                    int OutputID = parameters.Get<int>("@OutputID");

                    return (OutputID, ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(PreviousApplicationDetails, int, string)> PreviousApplicationDetails(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            PreviousApplicationDetails ObjApplicationInvoiceDetail = new PreviousApplicationDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync<PreviousApplicationDetails>("GetPreviousApplicationDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

        public async Task<(ECAndPenaltyRemoval, int, string)> GetECPenaltyRemoval(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ECAndPenaltyRemoval> ListOfData = new List<ECAndPenaltyRemoval>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@Query", "GET_BY_APP_CODE");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync("UpsertECPenaltyRemoval", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    if (Datas != null && ReturnValue == 1)
                    {
                        ListOfData = Datas.AsEnumerable()
                            .Select(row => new ECAndPenaltyRemoval
                            {
                                Id = row.Id,
                                ApplicationCode = row.ApplicationCode,
                                IsECRemoved = row.IsECRemoved,
                                IsLatePenaltyRemoved = row.IsLatePenaltyRemoved,
                                Remarks = row.Remarks,
                                FilePath = row.FilePath,
                                PP_AppliedBy = row.PP_AppliedBy,
                                PP_AppliedBy_Email = row.PP_AppliedBy_Email,
                                PP_AppliedBy_Mobile = row.PP_AppliedBy_Mobile,
                                PP_AppliedBy_StateCode = row.PP_AppliedBy_StateCode,
                                PP_AppliedDate = row.PP_AppliedDate,
                                ApprovalUserId = row.ApprovalUserId,
                                ApprovalUser_Email = row.ApprovalUser_Email,
                                ApprovalUser_Mobile = row.ApprovalUser_Mobile,
                                IsECRemoved_Approved = row.IsECRemoved_Approved,
                                IsLatePanaltyRemoved_Approved = row.IsLatePanaltyRemoved_Approved,
                                ApprovalRemarks = row.ApprovalRemarks,
                                ApprovalFilePath = row.ApprovalFilePath,
                                ApprovalDate = row.ApprovalDate,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn,
                            }).ToList();
                    }
                    return (ListOfData.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, ex.Message);
            }
        }

        public async Task<(int, string)> UpsertECPenaltyRemoval(ECAndPenaltyRemoval objData, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", objData.Id);
                    parameters.Add("@ApplicationCode", objData.ApplicationCode);
                    parameters.Add("@IsECRemoved", objData.IsECRemoved);
                    parameters.Add("@IsLatePenaltyRemoved", objData.IsLatePenaltyRemoved);
                    parameters.Add("@Remarks", objData.Remarks);
                    parameters.Add("@FilePath", objData.FilePath);
                    parameters.Add("@PP_AppliedBy", objData.PP_AppliedBy);
                    parameters.Add("@IsECRemoved_Approved", objData.IsECRemoved_Approved);
                    parameters.Add("@IsLatePanaltyRemoved_Approved", objData.IsLatePanaltyRemoved_Approved);
                    parameters.Add("@ApprovalRemarks", objData.ApprovalRemarks);
                    parameters.Add("@ApprovalFilePath", objData.ApprovalFilePath);
                    parameters.Add("@IsApprove", objData.IsApprove);
                    parameters.Add("@CreatedBy", objData.CreatedBy);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync("UpsertECPenaltyRemoval", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(List<ApplicationBasicDetails>, int, string)> GetECPenaltyByInternalUser(long userID)
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApprovalUserId", userID);
                    parameters.Add("@Query", "GET_BY_INTERNAL_USER_ID", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("UpsertECPenaltyRemoval", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.NocFilePath = item.NocFilePath;
                            applicationBasicDetails.FullPath = item.FullPath;
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.NocNumber = item.NOCNumber;

                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;

                            applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(item.AppSubTypeCode);
                            applicationBasicDetails.applicationSubType.AppSubTypeName = item.AppSubTypeName;

                            applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(item.ApplicationPurposeCode);
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;

                            applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(item.QuantumCode);
                            applicationBasicDetails.quantum.QuantumName = Convert.ToString(item.QuantumName);

                            applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);

                            applicationBasicDetails.applicationTypeCategory.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCatCode);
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
                            applicationBasicDetails.InvoiceId = Convert.ToInt64(item.InvoiceId);
                            applicationBasicDetails.IsPaymentStatus = Convert.ToInt32(item.IsPaymentStatus);

                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC);
                            applicationBasicDetails.OtherCGWADepartmentName = Convert.ToString(item.OtherCGWADepartmentName);
                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.OtherCGWAFromDate = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.OtherCGWAFromDate = item.OtherCGWAFromDate;
                            }
                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.OtherCGWAToDate = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.OtherCGWAToDate = item.OtherCGWAToDate;
                            }
                            applicationBasicDetails.OtherCGWATotalAmount = item.OtherCGWATotalAmount;
                            applicationBasicDetails.OtherCGWAFilePath = Convert.ToString(item.OtherCGWAFilePath);

                            if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(DateTime.UtcNow);
                            }
                            else
                            {
                                applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            }
                            applicationBasicDetails.WeatherGWUtilizationDesc = Convert.ToString(item.WeatherGWUtilizationDesc);
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);

                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);

                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToInt32(item.QuantumKLY);

                            applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(item.DrinkingDomesticUse);
                            applicationBasicDetails.DewateringUse = Convert.ToBoolean(item.DewateringUse);
                            applicationBasicDetails.CommercialUse = Convert.ToBoolean(item.CommercialUse);
                            applicationBasicDetails.ConstructionUse = Convert.ToBoolean(item.ConstructionUse);

                            applicationBasicDetails.Submitted = Convert.ToByte(item.Submitted);
                            applicationBasicDetails.SubmittedDate = Convert.ToDateTime(item.SubmittedDate);
                            applicationBasicDetails.isActive = Convert.ToBoolean(item.isActive);
                            applicationBasicDetails.CreatedBy = Convert.ToInt32(item.CreatedBy);
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);
                            applicationBasicDetails.ApplicationStatus = Convert.ToString(item.ApplicationStatus);
                            applicationBasicDetails.NocFilePath = item.NocFilePath;
                            applicationBasicDetails.PaymentReceiptFilePath = item.PaymentReceiptFilePath;
                            applicationBasicDetails.ActionId = item.ActionId;
                            applicationBasicDetails.ActionStageId = item.ActionStageId;
                            applicationBasicDetails.RefAppCode = item.RefAppCode;
                            applicationBasicDetails.RefNOCNumber = item.RefNOCNumber;
                            applicationBasicDetails.RenewalAppCode = item.RenewalAppCode;
                            applicationBasicDetails.ApplicationStage = item.ApplicationStage;
                            applicationBasicDetails.IsInspectionDone = item.IsInspectionDone;
                            applicationBasicDetails.InspectionDate = item.InspectionDate;
                            applicationBasicDetails.RejectMovement = item.RejectMovement;
                            applicationBasicDetails.Comman_ActionId = item.Comman_ActionId;
                            applicationBasicDetails.IsRevivedApplication = Convert.ToInt32(item.IsRevivedApplication);
                            applicationBasicDetails.RevivalRefAppCode = Convert.ToInt64(item.RevivalRefAppCode);
                            applicationBasicDetails.RenewalQuantumConditionId = Convert.ToInt32(item.RenewalQuantumConditionId);
                            applicationBasicDetails.PenaltiesWaveOffRequest_EO = item.IsApproved; // Use PenaltiesWaveOffRequest_EO For The Approved or not value
                            applicationBasicDetails.ApplicationRemarks = item.ApplicationRemarks;
                            dataList.Add(applicationBasicDetails);
                        }

                    }
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList, ReturnValue, error);
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }

        public async Task<(int, string)> IsApplicableForECPenaltyRemoveRequest(long ApplicationCode)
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
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync("IsApplicableForECPenaltyRemoveRequest", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(int, string)> SP_PP_ApplicationMovementHistory_After_Zero_Payment(long AppCode, long InvoiceId)
        {
            Int32 OutputID = 0;
            string ErrorMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@InvoiceId", InvoiceId, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationBasicDetails>("SP_PP_ApplicationMovementHistory_After_Zero_Payment", parameters, commandType: CommandType.StoredProcedure);
                    ErrorMessage = parameters.Get<string>("@Message");
                    OutputID = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    return (OutputID, ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(eNiwarn.Domain.Entities.Payment.DateDetailsForInvoice,int, string)> GetDateDetailsForInvoice(long ApplicationCode)
        {
            Int32 OutputID = 0;
            string ErrorMessage = "";
            List<eNiwarn.Domain.Entities.Payment.DateDetailsForInvoice> ListOfData = new List<Domain.Entities.Payment.DateDetailsForInvoice>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64); 
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var Datas = await connection.QueryAsync("GetDateDetailsForInvoice", parameters, commandType: CommandType.StoredProcedure);
                    ErrorMessage = parameters.Get<string>("@Message");
                    OutputID = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (Datas != null)
                    {
                        ListOfData = Datas.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Payment.DateDetailsForInvoice
                            {
                                ApplicationCode = row.ApplicationCode,
                                RevivalRefAppCode = row.RevivalRefAppCode,
                                RevivalOrignalAppCode = row.RevivalOrignalAppCode,
                                DateOfSubmission_Import = row.DateOfSubmission_Import,
                                DateOfSubmission = row.DateOfSubmission,
                                RefAppCode = row.RefAppCode,
                                RefNOCNumber = row.RefNOCNumber,
                                NOC_StartDate = row.NOC_StartDate,
                                NOC_EndDate = row.NOC_EndDate,
                                DateofRevival = row.DateofRevival,
                                DateofSubmission_O = row.DateofSubmission_O,
                                DateOfRejection = row.DateOfRejection,
                                IsNocapRevival = row.IsNocapRevival,
                                DateOfSubmission_SI_O = row.DateOfSubmission_SI_O,
                                RefAppCode_O = row.RefAppCode_O,
                                RefNOCNumber_O = row.RefNOCNumber_O,
                                NOC_EndDate_O = row.NOC_EndDate_O,
                                FixedRejectionDate = row.FixedRejectionDate,
                                DateOfApproval_PendingCharges = row.DateOfApproval_PendingCharges,
                                DateOfApproval_SiteInspection = row.DateOfApproval_SiteInspection,
                                DateOfCommencement=row.DateOfCommencement,
                                IsApplicableForEC = row.IsApplicableForEC,
                                EC_EndDate = row.EC_EndDate,
								NOCDateOfIssuance=row.NOCDateOfIssuance,
                                ApplicationSubmitByPP = row.ApplicationSubmitByPP
							}).ToList();
                    }
                    return (ListOfData.FirstOrDefault(), OutputID, ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, ex.Message);
            }
        }
    }
}
