using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Xml;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class EvaluationStageDetailNew : IEvaluationStageDetailNew
    {
        private readonly DapperApplicationContext _dapperApplicationContext;

        public EvaluationStageDetailNew(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<ApplicationBasicDetails>, int, string)> SP_IN_Internal_EO_RE_APP_GridDetail(long ApplicationCode, int UserId, int RoleId, int ActionId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int32);
                    parameters.Add("@RoleId", RoleId, DbType.Int32);
                    parameters.Add("@UserID", UserId, DbType.Int64);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_Internal_EO_RE_APP_GridDetail", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.ApplicationBasicDetails
                            {
                                ApplicationCode = row.ApplicationCode,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                ApplicationTypeCode = row.ApplicationTypeCode,
                                AppTypeDesc = row.AppTypeDesc,
                                PPUserName = row.PPUserName,
                                InternalTOUserName = row.InternalToUserName,
                                InternalToUserID = row.InternalToUserID,
                                InternalFromUserName = row.InternalFromUserName,
                                InternalFromUserId = row.InternalFromUserId,
                                DistrictName = row.DistrictName,
                                BlockName = row.BlockName,
                                AreaTypeCatDesc = row.AreaCategory,
                                WeatherGWUtilizationDesc = row.WeatherGWUtilizationDesc,
                                ApplicationPurposeCode = row.ApplicationPurposeCode,
                                AppPurposeDesc = row.AppPurposeDesc,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                SubmittedDate = row.SubmittedDate,
                                QuantumKLD = row.QuantumKLD,
                                ModifiedOn = row.ModifiedOn,
                                ApplicationStage = row.ActionName,
                                ActionDate = row.ActionDate,
                                ActionId = row.ActionId,
                                Comman_ActionId = row.Comman_ActionId,
                                ApplicationStatus1 = row.ApplicationStatus
                            }).ToList();
                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), ReturnValue, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(EvaluationStageDetail, int, string)> SP_IN_ValidateApplication_EvaluationStage(long ApplicationCode, string Query, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<EvaluationStageDetail> dataList = new List<EvaluationStageDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int32);
                    //parameters.Add("@RoleId", RoleId, DbType.Int32);
                    parameters.Add("@UserID", UserId, DbType.Int64);

                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@RetEvaluationValidate", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_ValidateApplication_EvaluationStage", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@RetEvaluationValidate"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new EvaluationStageDetail
                            {
                                ApplicationCode = row.ApplicationCode,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedOn = row.ModifiedOn
                            }).ToList();
                    }
                    connection.Close();

                    return (dataList.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.FirstOrDefault(), ReturnValue, ex.Message + " " + ex.InnerException?.ToString());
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
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@EvaluationFilePath", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    var Datas = await connection.QueryMultipleAsync("sp_IN_ApplicationFinalSubmissionDetailForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    if (AppBasicDetailsData != null)
                    {
                        applicationBasicDetails.SwimmingPoolCheck = AppBasicDetailsData.SwimmingPoolCheck;
                        applicationBasicDetails.RefAppCode = AppBasicDetailsData.RefAppCode;
                        applicationBasicDetails.RefNOCNumber = AppBasicDetailsData.RefNOCNumber;
                        applicationBasicDetails.RevivalRefAppCode = AppBasicDetailsData.RevivalRefAppCode;
                        applicationBasicDetails.RevivalOrignalAppCode = AppBasicDetailsData.RevivalOrignalAppCode;

                        applicationBasicDetails.previousApplicationDetails.Previous_NocValidFrom = AppBasicDetailsData.Previous_NocValidFrom;
                        applicationBasicDetails.previousApplicationDetails.Previous_NocValidTo = AppBasicDetailsData.Previous_NocValidTo;
                        applicationBasicDetails.previousApplicationDetails.Previous_NocNumber = AppBasicDetailsData.Previous_NocNumber;
                        applicationBasicDetails.previousApplicationDetails.Previous_QuantumKLD = AppBasicDetailsData.Previous_QuantumKLD;
                        applicationBasicDetails.previousApplicationDetails.Previous_QuantumKLY = AppBasicDetailsData.Previous_QuantumKLY;
                        applicationBasicDetails.RenewalQuantumCondition = AppBasicDetailsData.RenewalQuantumCondition;
                        applicationBasicDetails.RenewalQuantumConditionId = AppBasicDetailsData.RenewalQuantumConditionId;
                        applicationBasicDetails.RenewalSerialNo = AppBasicDetailsData.RenewalSerialNo;
                        applicationBasicDetails.RenewalQuantum_KLD = AppBasicDetailsData.RenewalQuantum_KLD;
                        applicationBasicDetails.RenewalQuantum_KLY = AppBasicDetailsData.RenewalQuantum_KLY;
                        applicationBasicDetails.IsAvailRebate = AppBasicDetailsData.IsAvailRebate;
                        applicationBasicDetails.RenewalAppCode = AppBasicDetailsData.RenewalAppCode;
                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.UserID = AppBasicDetailsData.UserID;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(AppBasicDetailsData.ApplicationNumber);
                        applicationBasicDetails.CompanyNameCode = Convert.ToInt32(AppBasicDetailsData.CompanyNameCode);
                        applicationBasicDetails.CompanyName = AppBasicDetailsData.CompanyName;

                        applicationBasicDetails.ApplicationPurposeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationPurposeCode);
                        applicationBasicDetails.AppPurposeDesc = AppBasicDetailsData.AppPurposeDesc;
                        applicationBasicDetails.ProjectName = AppBasicDetailsData.ProjectName;
                        applicationBasicDetails.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);

                        // anil add this items

                        applicationBasicDetails.Applied_QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.Applied_QuantumKLD);
                        applicationBasicDetails.Applied_QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.Applied_QuantumKLY);




                        applicationBasicDetails.IsEACQuantumChange = AppBasicDetailsData.IsEACQuantumChange ?? false;
                        applicationBasicDetails.IsEOQuantumChange = AppBasicDetailsData.IsEOQuantumChange ?? false;
                        applicationBasicDetails.EAC_Details.IsQuantumChange = AppBasicDetailsData.IsEACQuantumChange ?? false;



                        applicationBasicDetails.EAC_Details.QuantumChangeRemarks = Convert.ToString(AppBasicDetailsData.QuantumChangeRemarks);
                        applicationBasicDetails.EAC_Details.QuantumChangeHODRemarks = Convert.ToString(AppBasicDetailsData.QuantumChangeHODRemarks);
                        applicationBasicDetails.EAC_Details.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.EAC_Details.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);
                        applicationBasicDetails.EAC_Details.DeWateringQuantumKLD = Convert.ToDecimal(AppBasicDetailsData.DeWateringQuantumKLD);
                        applicationBasicDetails.EAC_Details.DeWateringQuantumKLY = Convert.ToDecimal(AppBasicDetailsData.DeWateringQuantumKLY);
                        applicationBasicDetails.EAC_Details.SwimmingPoolQuantumKLD = Convert.ToDecimal(AppBasicDetailsData.SwimmingPoolQuantumKLD);
                        applicationBasicDetails.EAC_Details.SwimmingPoolQuantumKLY = Convert.ToDecimal(AppBasicDetailsData.SwimmingPoolQuantumKLY);

                        //end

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
                        applicationBasicDetails.ApplicationStatus1 = Convert.ToInt32(AppBasicDetailsData.ApplicationStatus1);


                        applicationBasicDetails.ApplicationTypeCatCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCatCode);
                        applicationBasicDetails.AppTypeCatDesc = Convert.ToString(AppBasicDetailsData.AppTypeCatDesc);


                        applicationBasicDetails.AppSubTypeCode = Convert.ToInt32(AppBasicDetailsData.AppSubTypeCode);
                        applicationBasicDetails.AppSubTypeName = Convert.ToString(AppBasicDetailsData.AppSubTypeName);
                        applicationBasicDetails.AreaTypeCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCode);
                        applicationBasicDetails.AreaTypeDesc = AppBasicDetailsData.AreaTypeDesc;
                        applicationBasicDetails.AreaTypeCatCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCatCode);
                        applicationBasicDetails.AreaTypeCatDesc = AppBasicDetailsData.AreaTypeCatDesc;
                        applicationBasicDetails.DoubleTaxationStatus = AppBasicDetailsData.DoubleTaxationStatus;
                        applicationBasicDetails.DoubleTaxationDescription = AppBasicDetailsData.DoubleTaxationDescription;
                        applicationBasicDetails.DoubleTaxationEOFromDate = AppBasicDetailsData.DoubleTaxationEOFromDate;
                        applicationBasicDetails.DoubleTaxationEOToDate = AppBasicDetailsData.DoubleTaxationEOToDate;

                        applicationBasicDetails.OtherCGWATotalAmount_EO = AppBasicDetailsData.OtherCGWATotalAmount_EO;

                        applicationBasicDetails.OtherCGWA_NOC = AppBasicDetailsData.OtherCGWA_NOC;
                        applicationBasicDetails.OtherCGWADepartmentName = AppBasicDetailsData.OtherCGWADepartmentName;
                        applicationBasicDetails.OtherCGWAFromDate = AppBasicDetailsData.OtherCGWAFromDate;
                        applicationBasicDetails.OtherCGWAToDate = AppBasicDetailsData.OtherCGWAToDate;
                        applicationBasicDetails.OtherCGWATotalAmount = AppBasicDetailsData.OtherCGWATotalAmount;
                        applicationBasicDetails.OtherCGWAAttachmentFilePath = AppBasicDetailsData.OtherCGWAAttachmentFilePath;


                        applicationBasicDetails.WaterQualityTypeCode = Convert.ToInt32(AppBasicDetailsData.WaterQualityTypeCode);
                        applicationBasicDetails.WaterQualityDesc = Convert.ToString(AppBasicDetailsData.WaterQualityDesc);

                        applicationBasicDetails.EC = Convert.ToString(AppBasicDetailsData.EC);
                        applicationBasicDetails.Address = Convert.ToString(AppBasicDetailsData.Address);

                        applicationBasicDetails.StateCode = Convert.ToInt32(AppBasicDetailsData.StateCode);
                        applicationBasicDetails.StateName = Convert.ToString(AppBasicDetailsData.StateName);



                        applicationBasicDetails.DistrictCode = Convert.ToInt32(AppBasicDetailsData.DistrictCode);
                        applicationBasicDetails.DistrictName = Convert.ToString(AppBasicDetailsData.DistrictName);

                        applicationBasicDetails.BlockCode = Convert.ToInt32(AppBasicDetailsData.SubDistrict);
                        applicationBasicDetails.BlockName = Convert.ToString(AppBasicDetailsData.BlockName);

                        applicationBasicDetails.Pincode = Convert.ToInt32(AppBasicDetailsData.Pincode);
                        applicationBasicDetails.Latitude = Convert.ToDecimal(AppBasicDetailsData.Latitude);
                        applicationBasicDetails.Longitude = Convert.ToDecimal(AppBasicDetailsData.Longitude);

                        applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(AppBasicDetailsData.DateOfCommencementExistingNOC);
                        applicationBasicDetails.ExistingNOCNumber = Convert.ToString(AppBasicDetailsData.ExistingNOCNumber);
                        applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(AppBasicDetailsData.ExistingNOCFilePath);
                        applicationBasicDetails.isExistingNOC = Convert.ToChar(AppBasicDetailsData.isExistingNOC);
                        applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(AppBasicDetailsData.IsExistingNOCVerified);
                        applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(AppBasicDetailsData.GWRECategoryCode);
                        applicationBasicDetails.IntegratedTypeId = Convert.ToInt32(AppBasicDetailsData.IntegratedTypeId);
                        applicationBasicDetails.IntegratedTypeName = Convert.ToString(AppBasicDetailsData.IntegratedTypeName);
                        if (applicationBasicDetails.isWetLandArea != null)
                        {
                            applicationBasicDetails.isWetLandArea = Convert.ToChar(AppBasicDetailsData.isWetLandArea);
                        }
                        else
                        {
                            applicationBasicDetails.isWetLandArea = 'N';
                        }
                        applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(AppBasicDetailsData.WhetherIndustryIsMSME);
                        if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                        {
                            applicationBasicDetails.MSMETypeCode = AppBasicDetailsData.MSMETypeCode;
                            applicationBasicDetails.MSMETypeDesc = AppBasicDetailsData.MSMETypeDesc;
                        }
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


                        applicationBasicDetails.ActionId = Convert.ToInt32(AppBasicDetailsData.ActionID);
                        applicationBasicDetails.ActionStageId = Convert.ToInt32(AppBasicDetailsData.ActionStageId);
                        applicationBasicDetails.ActionDate = Convert.ToDateTime(AppBasicDetailsData.ActionDate);
                        applicationBasicDetails.AppMovementHistoryID = Convert.ToInt32(AppBasicDetailsData.AppMovementHistoryID);
                        applicationBasicDetails.IsEAC = Convert.ToBoolean(AppBasicDetailsData.IsEAC);
                        applicationBasicDetails.EAC_Action = Convert.ToInt32(AppBasicDetailsData.EAC_Action);
                        applicationBasicDetails.EAC_Type = AppBasicDetailsData.EAC_Type;

                        if (applicationBasicDetails.ApplicationTypeCode == 4)
                        {
                            applicationBasicDetails.NoOfMinePitsExisting = Convert.ToInt32(AppBasicDetailsData.NoOfMinePitsExisting);
                            applicationBasicDetails.NoOfMinePitsProposed = Convert.ToInt32(AppBasicDetailsData.NoOfMinePitsProposed);
                        }

                        if (applicationBasicDetails.ApplicationTypeCode == 5)
                        {
                            applicationBasicDetails.applicationIndivisualHouseHold.NoOfFamilyMember = Convert.ToInt32(AppBasicDetailsData.NoOfFamilyMember);
                            applicationBasicDetails.applicationIndivisualHouseHold.WaterRequirementInLtr = Convert.ToInt32(AppBasicDetailsData.WaterRequirementInLtr);
                            applicationBasicDetails.applicationIndivisualHouseHold.WaterRequirementInKltr = Convert.ToInt32(AppBasicDetailsData.WaterRequirementInKltr);
                        }

                        if (applicationBasicDetails.ApplicationTypeCode == 6)
                        {
                            applicationBasicDetails.applicationAgricultureActivities.LandDetailsKhasraNo = AppBasicDetailsData.LandDetailsKhasraNo;
                            applicationBasicDetails.applicationAgricultureActivities.LandHoldingArea = Convert.ToDecimal(AppBasicDetailsData.LandHoldingArea);
                            applicationBasicDetails.applicationAgricultureActivities.GramPanchayatName = AppBasicDetailsData.GramPanchayatName;
                            applicationBasicDetails.applicationAgricultureActivities.WaterRequirementKltr = Convert.ToDecimal(AppBasicDetailsData.WaterRequirementKltr);
                        }

                        ///Company Profile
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

                        applicationBasicDetails.WetlandName = AppBasicDetailsData.WetlandName;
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

                        applicationBasicDetails.PP_Applied_QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.PP_Applied_QuantumKLD);
                        applicationBasicDetails.PP_Applied_QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.PP_Applied_QuantumKLY);
                        applicationBasicDetails.GWREYearDesc = AppBasicDetailsData.GWREYearDesc;
                        applicationBasicDetails.WorkflowID = AppBasicDetailsData.WorkflowID;
                        applicationBasicDetails.WFStageSNo = AppBasicDetailsData.WFStageSNo;
                        applicationBasicDetails.WFStageID = AppBasicDetailsData.WFStageID;
                        applicationBasicDetails.InternalToUserID = AppBasicDetailsData.ToUserID;
                        applicationBasicDetails.InternalFromUserId = UserId;

                    }

                    applicationBasicDetails = applicationBasicDetails;

                    applicationBasicDetails.applicationWaterRequirements = Datas.Read<ApplicationWaterRequirement>().ToList();

                    applicationBasicDetails.applicationExistingGWStructures = Datas.Read<ApplicationExistingGWStructure>().ToList();
                    applicationBasicDetails.applicationProposedGWStructures = Datas.Read<ApplicationProposedGWStructure>().ToList();

                    //applicationBasicDetails.Attachment = Datas.Read<Attachments>().ToList();
                    applicationBasicDetails.EOAttachment = Datas.Read<EO_AttachmentRemarks>().ToList();
                    applicationBasicDetails.nBCDataDetails = Datas.Read<NBCDataDetail>().ToList();
                    applicationBasicDetails.nonNBCDataDetails = Datas.Read<NonNBCDataDetail>().ToList();

                    applicationBasicDetails.dewateringExistingDetails = Datas.Read<ApplicationDewateringExistingDetails>().FirstOrDefault();

                    applicationBasicDetails.dewateringExistingStructures = Datas.Read<ApplicationDewateringExistingStructure>().ToList();

                    applicationBasicDetails.dewateringProposedStructures = Datas.Read<ApplicationDewateringProposedStructure>().ToList();

                    var result_ESDBA = await Get_IN_GetEvaluationStageDetailByAppCode(ApplicationCode, UserId, RoleId);//Procedure Name :-SP_IN_EvaluationStageDetail
                    if (result_ESDBA.Item2 == 1)
                    {
                        applicationBasicDetails.evaluationStageDetail = result_ESDBA.Item1 as EvaluationStageDetail;
                    }

                    var result_ESDV = await SP_M_GetEvaluationStageDetailValidate(ApplicationCode, UserId, RoleId);
                    if (result_ESDV.Item2 == 1)
                    {
                        applicationBasicDetails.m_EvaluationStageValidate = result_ESDV.Item1 as M_EvaluationStageValidate;
                    }

                    var result_EOAD = await SP_IN_EvaluationOfficerActionDetails(ApplicationCode, UserId, RoleId);
                    if (result_EOAD.Item2 == 1)
                    {
                        applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = result_EOAD.Item1 as List<IN_EvaluationOfficerActionDetails>;
                    }

                    var result = await SP_IN_ApplicationMovementHistory1(ApplicationCode, UserId, RoleId);
                    if (result.Item2 == 1)
                    {
                        applicationBasicDetails.applicationMovementHistory = result.Item1 as ApplicationMovementHistory;
                    }
                    var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(ApplicationCode, "Query");
                    if (result_ApplicationChargeCalculate.Item2 == 1)
                    {
                        applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                    }
                    var minisitry_Details = await GetMinistryDetails();
                    if (minisitry_Details.Item2 == 1)
                    {
                        //applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1 as Comman_HeaderDetail;
                        applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1.FirstOrDefault();
                    }
                    var RaiseQueryonSelfInspection = await SP_M_SelfInspectionHead(ApplicationCode, 0, "", "", "", "", true, "All");
                    if (RaiseQueryonSelfInspection.Item2 == 1)
                    {
                        applicationBasicDetails.RaiseQuerySelfInspection = RaiseQueryonSelfInspection.Item1;
                    }

                    var ImposeECONillegalQuantum = await sp_SelfInsp_ExcessQuantum_WD(ApplicationCode, "EO");
                    if (ImposeECONillegalQuantum.Item2 == 1)
                    {
                        applicationBasicDetails.ExcessQuantumWDByAppCodes = ImposeECONillegalQuantum.Item1;
                    }

                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    EvaluationFilePath = parameters.Get<string>("@EvaluationFilePath");
                    var rData = await GetEoVerifiedStructures(ApplicationCode);
                    applicationBasicDetails.eoVerifiedStructures = rData.Item1;
                    return (applicationBasicDetails, ReturnValue, ReturnMessage, EvaluationFilePath);

                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

        public async Task<(eNiwarn.Domain.Entities.Internal.EOVerifiedStructures, int, string)> GetEoVerifiedStructures(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            eNiwarn.Domain.Entities.Internal.EOVerifiedStructures objData = new EOVerifiedStructures();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@Type", "GET_BY_CODE", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync<EOVerifiedStructures>("UpsertEoVerifiedStructures", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    objData = Datas.FirstOrDefault();
                    connection.Close();
                    return (objData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> UpdateEoVerifiedStructures(long ApplicationCode, EOVerifiedStructures objData)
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
                    parameters.Add("@EO_Existing_BWCount", objData.Existing_BWCount);
                    parameters.Add("@EO_Existing_TWCount", objData.Existing_TWCount);
                    parameters.Add("@EO_Existing_DWCount", objData.Existing_DWCount);
                    parameters.Add("@EO_Existing_DCBCount", objData.Existing_DCBCount);
                    parameters.Add("@EO_Existing_MPCount", objData.Existing_MPCount);
                    parameters.Add("@EO_Existing_MPuCount", objData.Existing_MPuCount);
                    parameters.Add("@EO_Proposed_BWCount", objData.Proposed_BWCount);
                    parameters.Add("@EO_Proposed_TWCount", objData.Proposed_TWCount);
                    parameters.Add("@EO_Proposed_DWCount", objData.Proposed_DWCount);
                    parameters.Add("@EO_Proposed_DCBCount", objData.Proposed_DCBCount);
                    parameters.Add("@EO_Proposed_MPCount", objData.Proposed_MPCount);
                    parameters.Add("@EO_Proposed_MPuCount", objData.Proposed_MPuCount);
                    parameters.Add("@Type", "ON_EO_VERIFIED", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync<EOVerifiedStructures>("UpsertEoVerifiedStructures", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    objData = Datas.FirstOrDefault();
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(EvaluationStageDetail, int, string)> Get_IN_GetEvaluationStageDetailByAppCode(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<EvaluationStageDetail> dataList = new List<EvaluationStageDetail>();
            EvaluationStageDetail ObjUsers_Internal = new EvaluationStageDetail();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@isActive", 1, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var Datas = await connection.QueryAsync("SP_IN_EvaluationStageDetail", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    if (!Datas.IsNullOrEmpty())
                    {
                        dataList = Datas.AsEnumerable()
                            .Select(row => new EvaluationStageDetail
                            {
                                IN_EvaluationStageDetails_ID = row.IN_EvaluationStageDetails_ID,
                                ApplicationCode = row.ApplicationCode,
                                RechargeProposed = Convert.ToDecimal(row.RechargeProposed),
                                isSiteFallsInSpecialArea = Convert.ToChar(row.isSiteFallsInSpecialArea),
                                Geology = Convert.ToInt32(row.Geology),
                                GeologyName = row.GeologyName,
                                ChemicalQualityGW = row.ChemicalQualityGW,
                                Hydrogeology = row.Hydrogeology,
                                isSiteFallsInSensitiveArea = Convert.ToChar(row.isSiteFallsInSensitiveArea),
                                isMeasureToRechargeProposed = Convert.ToChar(row.isMeasureToRechargeProposed),
                                MeasureToRechargeProposedRemarks = row.MeasureToRechargeProposedRemarks,
                                isExploitationOfAquifersRecommended = Convert.ToChar(row.isExploitationOfAquifersRecommended),
                                ExploitationOfAquifersRecommendedRemarks = row.ExploitationOfAquifersRecommendedRemarks,
                                isProposedAbstractionHasNegativeImpact = Convert.ToChar(row.isProposedAbstractionHasNegativeImpact),
                                ProposedAbstractionHasNegativeImpactRemarks = row.ProposedAbstractionHasNegativeImpactRemarks,
                                isActive = row.IsActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn,
                                IsQuantumChange = Convert.ToBoolean(row.IsQuantumChange),
                                QuantumChangeRemarks = row.QuantumChangeRemarks,
                                EAC_DecisionCode = Convert.ToInt32(row.EAC_DecisionCode),
                                MovementHistryCount = Convert.ToInt32(row.MovementHistryCount)
                            }).ToList();
                    }
                    ObjUsers_Internal = dataList.FirstOrDefault();


                    return (ObjUsers_Internal, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjUsers_Internal, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(M_EvaluationStageValidate, int, string)> SP_M_GetEvaluationStageDetailValidate(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            M_EvaluationStageValidate ObjUsers_Internal = new M_EvaluationStageValidate();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@isActive", 1, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var Datas = await connection.QueryAsync<M_EvaluationStageValidate>("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    ObjUsers_Internal = Datas.FirstOrDefault(); //Datas.Read<M_EvaluationStageValidate>().FirstOrDefault();
                    connection.Close();
                    return (ObjUsers_Internal, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjUsers_Internal, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(IN_EvaluationOfficerActionDetails, int, string)> SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@IN_EvaluationOfficerActionDetails_ID", entity.IN_EvaluationOfficerActionDetails_ID, DbType.Int64);
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@ActionComment", entity.ActionComment, DbType.String);
                    parameters.Add("@NotingOfficer", entity.NotingOfficer, DbType.String);
                    parameters.Add("@ActionStatus", entity.ActionStatus, DbType.Int32);
                    parameters.Add("@InternalUser_Id", entity.InternalUser_Id, DbType.Int32);
                    parameters.Add("@isActive", true, DbType.Byte);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    var data = connection.Execute("SP_IN_EvaluationOfficerActionDetails", parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");

                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (entity, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message + " " + ex.InnerException?.ToString());
            }


        }

        public async Task<(List<IN_EvaluationOfficerActionDetails>, int, string)> SP_IN_EvaluationOfficerActionDetails(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<IN_EvaluationOfficerActionDetails> ObjEvaluationOfficerActionDetails = new List<IN_EvaluationOfficerActionDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@isActive", 1, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETDATA_BYAPPCODE", DbType.String);
                    // var Datas = await connection.QueryMultipleAsync("SP_IN_EvaluationOfficerActionDetails", parameters, commandType: CommandType.StoredProcedure);
                    var Datas = await connection.QueryAsync<IN_EvaluationOfficerActionDetails>("SP_IN_EvaluationOfficerActionDetails", parameters, commandType: CommandType.StoredProcedure);
                    ObjEvaluationOfficerActionDetails = Datas.ToList(); //Datas.Read<IN_EvaluationOfficerActionDetails>().ToList();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ObjEvaluationOfficerActionDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjEvaluationOfficerActionDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }

        }

        public async Task<(ApplicationMovementHistory, int, string)> SP_IN_ApplicationMovementHistory1(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            ApplicationMovementHistory ObjApplicationMovementHistory = new ApplicationMovementHistory();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYAPPCODE", DbType.String);
                    var Datas = await connection.QueryAsync<ApplicationMovementHistory>("SP_IN_ApplicationMovementHistory", parameters, commandType: CommandType.StoredProcedure);
                    ObjApplicationMovementHistory = Datas.FirstOrDefault();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ObjApplicationMovementHistory, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationMovementHistory, 0, ex.Message + " " + ex.InnerException?.ToString());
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
                return (ObjApplicationInvoiceDetail, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(IEnumerable<Users_Internal>, int, string, string)> SP_IN_GetUserAssignDetailFromEO(long ApplicationCode, string Query, int InternalActionStatus, int Geology)
        {
            List<Users_Internal> dataList = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InternalActionStatus", InternalActionStatus, DbType.Int32);
                    parameters.Add("@Geology", Geology, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@EACStatus", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_GetUserAssignDetailFromEO", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Users_Internal objUsers_Internal = new Users_Internal();

                            objUsers_Internal.UserID = item.UserID;
                            objUsers_Internal.UserName = Convert.ToString(item.UserName);
                            dataList.Add(objUsers_Internal);
                        }

                    }
                    Int32 ReturnValue = parameters.Get<Int32>("@OutputID");
                    string EACStatus = parameters.Get<string>("@EACStatus");
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage, EACStatus);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message + " " + ex.InnerException?.ToString(), "");
            }
        }

        public async Task<(EvaluationStageDetail, int, string)> SP_IN_EvaluationStageDetail(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            EvaluationStageDetail ObjUsers_Internal = new EvaluationStageDetail();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@isActive", 1, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    //    var Datas = await connection.QueryMultipleAsync("SP_IN_EvaluationStageDetail", parameters, commandType: CommandType.StoredProcedure);

                    var Datas = await connection.QueryAsync<EvaluationStageDetail>("SP_IN_EvaluationStageDetail", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    //  ObjUsers_Internal = Datas.Read<EvaluationStageDetail>().FirstOrDefault();
                    ObjUsers_Internal = Datas.FirstOrDefault();
                    connection.Close();
                    return (ObjUsers_Internal, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjUsers_Internal, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_RaiseQuery(ApplicationBasicDetails entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable<EO_AttachmentRemarks>(entity.EOAttachment);
                DtEOAttachmentDetails.Columns.Remove("JsonData");
                DtEOAttachmentDetails.Columns.Remove("FileAttName");
                DtEOAttachmentDetails.Columns.Remove("StateCode");
                DataTable DtEORaiseQuerySelfInspection = GenericListToDataTableConverter.ConvertToDataTable<RaiseQuerySelfInspection>(entity.RaiseQuerySelfInspection);
                DtEORaiseQuerySelfInspection.Columns.Remove("Name");
                DtEORaiseQuerySelfInspection.Columns.Remove("ActionName");
                DtEORaiseQuerySelfInspection.Columns.Remove("SelfInspectionAction");
                DtEORaiseQuerySelfInspection.Columns.Remove("ControllerName");
                DtEORaiseQuerySelfInspection.Columns.Remove("Description");
                DtEORaiseQuerySelfInspection.Columns.Remove("ModifiedBy");
                DtEORaiseQuerySelfInspection.Columns.Remove("ModifiedOn");
                DtEORaiseQuerySelfInspection.Columns.Remove("QueryRaiseDate");
                DtEORaiseQuerySelfInspection.Columns.Remove("IsActive");
                DtEORaiseQuerySelfInspection.Columns.Remove("CreatedBy");
                DtEORaiseQuerySelfInspection.Columns.Remove("CreatedOn");
                DtEORaiseQuerySelfInspection.Columns.Remove("ResponseDate");
                DtEORaiseQuerySelfInspection.Columns.Remove("ResponseStatus");
                DtEORaiseQuerySelfInspection.Columns.Remove("DecodeId");
                DtEORaiseQuerySelfInspection.Columns.Remove("RefAppCode");
                DtEORaiseQuerySelfInspection.Columns.Remove("RefNOCNumber");
                DtEORaiseQuerySelfInspection.Columns.Remove("QueryRaisedByEmail");
                DtEORaiseQuerySelfInspection.Columns.Remove("QueryRaisedByName");
                DtEORaiseQuerySelfInspection.Columns.Remove("QueryResponseByPPEmail");
                DtEORaiseQuerySelfInspection.Columns.Remove("QueryResponseByPPName");
                DtEORaiseQuerySelfInspection.Columns.Remove("EO_VerifiedRemarks");
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
                        @SelfInspection_RaiseQuery = DtEORaiseQuerySelfInspection.AsTableValuedParameter(),
                    });
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
                    parameters.Add("@ActionComment", entity.iN_EvaluationOfficerActionDetails.ActionComment, DbType.String);
                    parameters.Add("@NotingOfficer", entity.iN_EvaluationOfficerActionDetails.NotingOfficer, DbType.String);
                    parameters.Add("@StageID", entity.iN_EvaluationOfficerActionDetails.StageID, DbType.Int32);
                    parameters.Add("@IsActive", entity.isActive, DbType.String);
                    parameters.Add("@QueryRaiseType", "EO", DbType.String);
                    parameters.Add("@SelfInspJsonData", "");
                    parameters.Add("@CreatedBy", entity.iN_EvaluationOfficerActionDetails.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_RaiseQuery", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (entity, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message + " " + ex.InnerException?.ToString());
            }

        }

        public async Task<(EAC_Details, int, string)> SP_IN_EAC_Initialize(long ApplicationCode, int InternalUser_Id, int ActionId, int CreatedBy, int EAC_Count)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            EAC_Details entity = new EAC_Details();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InternalUser_Id", InternalUser_Id, DbType.Int32);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@isActive", true, DbType.Byte);
                    parameters.Add("@CreatedBy", CreatedBy, DbType.Int32);
                    parameters.Add("@EAC_Count", EAC_Count, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    var data = connection.Execute("SP_IN_EAC_Initialize", parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (entity, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message + " " + ex.InnerException?.ToString());
            }

        }

        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_EvaluationStageDetail(ApplicationBasicDetails entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                //DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable<EO_AttachmentRemarks>(entity.EOAttachment);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        //@EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
                    });
                    parameters.Add("@IN_EvaluationStageDetails_ID", entity.evaluationStageDetail.IN_EvaluationStageDetails_ID, DbType.Int64);
                    parameters.Add("@ApplicationCode", entity.evaluationStageDetail.ApplicationCode, DbType.Int64);
                    parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
                    parameters.Add("@RechargeProposed", entity.evaluationStageDetail.RechargeProposed, DbType.Decimal);
                    parameters.Add("@isSiteFallsInSpecialArea", entity.evaluationStageDetail.isSiteFallsInSpecialArea, DbType.String);
                    parameters.Add("@Geology", entity.evaluationStageDetail.Geology, DbType.Int32);
                    parameters.Add("@ChemicalQualityGW", entity.evaluationStageDetail.ChemicalQualityGW, DbType.String);
                    parameters.Add("@Hydrogeology", entity.evaluationStageDetail.Hydrogeology, DbType.String);
                    parameters.Add("@isSiteFallsInSensitiveArea", entity.evaluationStageDetail.isSiteFallsInSensitiveArea, DbType.String);


                    parameters.Add("@isMeasureToRechargeProposed", entity.evaluationStageDetail.isMeasureToRechargeProposed, DbType.String);
                    parameters.Add("@MeasureToRechargeProposedRemarks", entity.evaluationStageDetail.MeasureToRechargeProposedRemarks, DbType.String);
                    parameters.Add("@isExploitationOfAquifersRecommended", entity.evaluationStageDetail.isExploitationOfAquifersRecommended, DbType.String);
                    parameters.Add("@ExploitationOfAquifersRecommendedRemarks", entity.evaluationStageDetail.ExploitationOfAquifersRecommendedRemarks, DbType.String);
                    parameters.Add("@isProposedAbstractionHasNegativeImpact", entity.evaluationStageDetail.isProposedAbstractionHasNegativeImpact, DbType.String);
                    parameters.Add("@ProposedAbstractionHasNegativeImpactRemarks", entity.evaluationStageDetail.ProposedAbstractionHasNegativeImpactRemarks, DbType.String);
                    // Quantum KDL add EO  by anil
                    parameters.Add("@IsQuantumChange", entity.evaluationStageDetail.IsQuantumChange, DbType.Boolean);

                    parameters.Add("@QuantumChangeRemarks", entity.EAC_Details.QuantumChangeRemarks, DbType.String);
                    parameters.Add("@Quantum_KLD", entity.EAC_Details.QuantumKLD, DbType.Decimal);
                    parameters.Add("@Quantum_KLY", entity.EAC_Details.QuantumKLY, DbType.Decimal);
                    parameters.Add("@DeWateringQuantum_KLD", entity.EAC_Details.DeWateringQuantumKLD, DbType.Decimal);
                    parameters.Add("@DeWateringQuantum_KLY", entity.EAC_Details.DeWateringQuantumKLY, DbType.Decimal);
                    // end 
                    parameters.Add("@isActive", true, DbType.Byte);

                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);

                    await connection.ExecuteAsync(sql: "SP_IN_EvaluationStageDetail", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.evaluationStageDetail.ErrorMessage = parameters.Get<string>("@Message");
                    entity.evaluationStageDetail.OutputID = parameters.Get<long>("@OutputID");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (entity, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails entity, Int32 InternalUser_Id, string SystemIP)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable<EO_AttachmentRemarks>(entity.EOAttachment);
                DtEOAttachmentDetails.Columns.Remove("StateCode");
                DtEOAttachmentDetails.Columns.Remove("JsonData");
                DtEOAttachmentDetails.Columns.Remove("FileAttName");
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                         @EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
                    });
                    parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
                    parameters.Add("@ActionComment", entity.iN_EvaluationOfficerActionDetails.ActionComment, DbType.String);
                    parameters.Add("@ApplicationCode", entity.iN_EvaluationOfficerActionDetails.ApplicationCode, DbType.String);
                    parameters.Add("@Geology", entity.evaluationStageDetail.Geology, DbType.Int32);
                    parameters.Add("@StageID", entity.iN_EvaluationOfficerActionDetails.StageID, DbType.Int32);
                    parameters.Add("@NotingOfficer", entity.iN_EvaluationOfficerActionDetails.NotingOfficer, DbType.String);
                    parameters.Add("@CreatedBy", entity.iN_EvaluationOfficerActionDetails.CreatedBy, DbType.Int32);
                    parameters.Add("@DoubleTaxationStatus", entity.DoubleTaxationStatus, DbType.Int32);
                    parameters.Add("@OtherCGWATotalAmount_EO", entity.OtherCGWATotalAmount_EO, DbType.Decimal);
                    parameters.Add("@ToUserID", InternalUser_Id, DbType.Int32);
                    parameters.Add("@UploadFileId", entity.UploadFileId, DbType.Int64);
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@RetIsEAC", dbType: DbType.Boolean, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_ApplicationMovementHistory_New", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    entity.IsEAC = parameters.Get<Boolean>("@RetIsEAC");

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (entity, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message + " " + ex.InnerException?.ToString());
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
                return (ObjApplicationInvoiceDetail, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string)> SP_IN_UpdateNocValidaty(DateTime NOC_ValidUpto, Int32 UserId, long ApplicationCode)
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
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", UserId, DbType.Int32);
                    parameters.Add("@NOC_ValidUpto", NOC_ValidUpto, DbType.DateTime);
                    parameters.Add("@Query", "", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "SP_IN_UpdateNocValidaty", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_GetEMailAndSMSData(long id)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);

                    var data = await connection.QueryAsync<ApplicationBasicDetails>("SP_IN_GetEMailAndSMSData", parameters, commandType: CommandType.StoredProcedure);



                    var error = parameters.Get<string>("@Message");
                    var Output = parameters.Get<Int32>("@OutputID");

                    connection.Close();
                    return (data.FirstOrDefault(), Output, error);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());

            }
        }

        public async Task<(IEnumerable<StagewiseActions>, int, string)> GetActionStatus(long ApplicationCode, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("ApplicationCode", ApplicationCode, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<StagewiseActions>("SP_M_ActionStatus", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (null, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<ApplicationBasicDetails>, int, string)> SP_IN_FILTER_RECORD(int UserId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", UserId, DbType.Int64);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_FILTER_RECORD", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.ApplicationBasicDetails
                            {
                                ApplicationCode = row.ApplicationCode,
                                ApplicationNumber = row.ApplicationNumber,
                                ApplicationTypeCode = row.ApplicationTypeCode,
                                AppTypeDesc = row.AppTypeDesc,
                                ApplicationPurposeCode = row.ApplicationPurposeCode,
                                AppPurposeDesc = row.AppPurposeDesc,
                                ProjectName = row.ProjectName,
                                PPUserName = row.PPUserName,
                                ActionDate = row.ActionDate
                            }).ToList();
                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), ReturnValue, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<DoubleTaxation>, int, string)> Get_M_DoubleTaxation(Int64 ApplicationCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<DoubleTaxation> dataList = new List<DoubleTaxation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@DoubleTaxationId", 0, DbType.Int32);
                    parameters.Add("@DoubleTaxationDescription", "", DbType.String);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("Get_M_DoubleTaxation", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new Domain.Entities.Common.DoubleTaxation
                            {
                                DoubleTaxationId = row.DoubleTaxationId,
                                DoubleTaxationDescription = row.DoubleTaxationDescription,
                                isActive = row.IsActive,
                                CreatedBy = row.CreatedBy,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn
                            }).ToList();
                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), ReturnValue, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string)> SP_IN_Create_Partial_Payment_For_DoubleTaxation(long ApplicationCode, int DoubleTaxationStatus, int UserId, string SystemIP, bool IsFinalPaymentSubmit, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<DoubleTaxation> ObjApplicationInvoiceDetail = new List<DoubleTaxation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@DoubleTaxationStatus", DoubleTaxationStatus, DbType.Int32);
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@CreatedBy", UserId, DbType.Int32);
                    parameters.Add("@IsFinalPaymentSubmit", IsFinalPaymentSubmit, DbType.Boolean);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "SP_IN_Create_Partial_Payment_For_DoubleTaxation", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<RaiseQuerySelfInspection>, int, string)> SP_M_SelfInspectionHead(long ApplicationCode, int SelfInspectionHeadId, string Name, string ActionName, string ControllerName, string Description, bool isActive, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<RaiseQuerySelfInspection> dataList = new List<RaiseQuerySelfInspection>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfInspectionHeadId", SelfInspectionHeadId, DbType.Int32);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Name", Name, DbType.String);
                    parameters.Add("@ActionName", ActionName, DbType.String);
                    parameters.Add("@ControllerName", ControllerName, DbType.String);
                    parameters.Add("@Description", Description, DbType.String);
                    parameters.Add("@isActive", isActive, DbType.Boolean);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_M_SelfInspectionHead", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new Domain.Entities.Common.SelfCompliance.RaiseQuerySelfInspection
                            {
                                SelfInspectionHeadId = row.SelfInspectionHeadId,
                                ApplicationCode = row.ApplicationCode,
                                Name = row.Name,
                                ActionName = row.ActionName,
                                SelfInspectionAction = row.SelfInspectionAction,
                                ControllerName = row.ControllerName,
                                Description = row.Description
                                //isActive = row.IsActive,
                                //CreatedBy = row.CreatedBy 
                            }).ToList();
                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), ReturnValue, ex.Message + " " + ex.InnerException?.ToString());
            }
        }


        public async Task<(List<ExcessQuantumWDByAppCode>, int, string)> sp_SelfInsp_ExcessQuantum_WD(long AppCode, string Query)
        {
            List<ExcessQuantumWDByAppCode> ListOfData = new List<ExcessQuantumWDByAppCode>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("sp_SelfInsp_ExcessQuantum_WD", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(item => new ExcessQuantumWDByAppCode
                            {
                                StartDate = item.StartDate,
                                EndDate = item.EndDate,
                                NoOfDays = item.NoOfDays,
                                ExcessQuantumKLD = item.ExcessQuantum_KLD,
                                ApplyedValidDays = item.ApplyedValidDays

                            }).ToList();
                        connection.Close();
                        ReturnValue = parameters.Get<int>("@OutputID");
                        ReturnMessage = parameters.Get<string>("@Message");
                        return (ListOfData, ReturnValue, ReturnMessage);
                    }
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }


        public async Task<(int, string)> SP_IN_Create_Partial_Payment_For_ImposeNonCompliancePenalty(Int64 ApplicationCode, string JsonDataForPenalty, long UserId, string SystemIP, string Query, bool IsImposeNCPenalty)
        {
            List<ApplicationNonCompliancePenalty> ObjPenalty = new List<ApplicationNonCompliancePenalty>();
            ObjPenalty = JsonConvert.DeserializeObject<List<ApplicationNonCompliancePenalty>>(JsonDataForPenalty);

            DataTable UT_AppInvoicePendingCharges = GenericListToDataTableConverter.ConvertToDataTable<ApplicationNonCompliancePenalty>(ObjPenalty);
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UT_AppInvoicePendingCharges", UT_AppInvoicePendingCharges.AsTableValuedParameter());
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@IsImposeNCPenalty", IsImposeNCPenalty);
                    parameters.Add("@CreateBy", UserId);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_Create_Partial_Payment_For_ImposeNonCompliancePenalty", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(int, string)> DeletePenalityIfNotImpose(long ApplicationCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, dbType: DbType.Int64);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("DeletePenalityIfNotImpose", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }



        public async Task<(int, string)> sp_SelfInsp_ExcessQuantum_WD(Int64 ApplicationCode, List<ExcessQuantumWDByAppCode> listOfExcessQuantum, long UserId, string Query, bool IsImposeEQW)
        {
            try
            {
                DataTable UTECONillegalQuantum = GenericListToDataTableConverter.ConvertToDataTable<ExcessQuantumWDByAppCode>(listOfExcessQuantum);
                int ReturnValue = 0;
                string ReturnMessage = "";
                UTECONillegalQuantum.Columns.Remove("ApplyedValidDays");
                //foreach (ExcessQuantumWDByAppCode item in UTECONillegalQuantum)
                //{
                //    item.StartDate = DateTime.Parse(item.StartDate, new CultureInfo("en-GB"));
                //    item.EndDate = DateTime.Parse(item.EndDate, new CultureInfo("en-GB"));
                //}
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UT_SelfInsp_ExcessQuantum_WDDetails", UTECONillegalQuantum.AsTableValuedParameter());
                    parameters.Add("@ApplicationCode", ApplicationCode, dbType: DbType.Int64);
                    parameters.Add("@Query", Query);
                    parameters.Add("@IsImposeEQW", IsImposeEQW);
                    parameters.Add("@CreatedBy", UserId, dbType: DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("sp_SelfInsp_ExcessQuantum_WD", parameters, commandType: CommandType.StoredProcedure);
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



        public async Task<(List<Domain.Entities.Common.M_ApplicationCharge>, int, string, bool)> PenaltiesOnInspectionForRenew(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            bool Is1_Or_2_RenewalNoCap = false;
            List<Domain.Entities.Common.M_ApplicationCharge> ListOfData = new List<M_ApplicationCharge>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, DbType.Int64);
                    parameters.Add("@Query", "EO", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Is1_Or_2_RenewalNoCap", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                    var data = await connection.QueryAsync<dynamic>("PenaltiesOnInspectionForRenew", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(item => new M_ApplicationCharge
                            {
                                ChargeHeadID = item.PaymentHeadCode,
                                ChargeDesc = (item.SortName + " -- " + item.PaymentHead),
                                Fees = item.Fees,
                                SortName = item.SortName,
                                NoOfPenaltyCharged = item.NoOfPenaltyCharged,
                                IsDefault = item.IsDefault,
                                isMultiplePenalty = item.isMultiplePenalty,
                                UserId = item.UserId
                            }).ToList();
                        connection.Close();
                        ReturnValue = parameters.Get<int>("@OutputID");
                        ReturnMessage = parameters.Get<string>("@Message");
                        Is1_Or_2_RenewalNoCap = parameters.Get<bool>("@Is1_Or_2_RenewalNoCap");
                    }
                }
                return (ListOfData, ReturnValue, ReturnMessage, Is1_Or_2_RenewalNoCap);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message, Is1_Or_2_RenewalNoCap);
            }
        }


        public async Task<(IEnumerable<InternalDashBoardCount>, int, string)> SP_IN_Get_SiteInspectionInternalDashBoardData(int UserId, int RoleId, long ApplicationCode, int StateCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.InternalDashBoardCount> dataList = new List<Domain.Entities.Internal.InternalDashBoardCount>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int32);
                    parameters.Add("@RoleId", RoleId, DbType.Int64);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@StateCode", StateCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_IN_Get_SiteInspectionInternalDashBoardData", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {

                        dataList = data.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Internal.InternalDashBoardCount
                            {
                                TotalApplicationCount = row.TotalApplicationCount,
                                StageID = row.StageID,
                                ApplicationStage = row.ApplicationStage
                            }).ToList();

                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), ReturnValue, ex.Message);
            }
        }

        public async Task<(int, string, int, int, int, int)> NOCAP_Charge_Verification_Count_For_DashBoard(int UserId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            int EOChargeVerificationCount = 0;
            int HODChargeVerificationCount = 0;
            int EACTypeModificationCount = 0;
            int EAC_CountModificationCount = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@EOChargeVerificationCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@HODChargeVerificationCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@EACTypeModificationCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@EAC_CountModificationCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    var data = await connection.QueryAsync("NOCAP_Charge_Verification_Count_For_DashBoard", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    EOChargeVerificationCount = parameters.Get<int>("@EOChargeVerificationCount");
                    HODChargeVerificationCount = parameters.Get<int>("@HODChargeVerificationCount");
                    EACTypeModificationCount = parameters.Get<int>("@EACTypeModificationCount");
                    EAC_CountModificationCount = parameters.Get<int>("@EAC_CountModificationCount");
                    connection.Close();

                    return (ReturnValue, ReturnMessage, EOChargeVerificationCount, HODChargeVerificationCount, EACTypeModificationCount, EAC_CountModificationCount);
                }
            }
            catch (Exception ex)
            {
                return (ReturnValue, ex.Message, EOChargeVerificationCount, HODChargeVerificationCount, EACTypeModificationCount, EAC_CountModificationCount);
            }
        }

        public async Task<(int, string)> sp_EligibilityCheckGeology(long appCode, int geologyCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@Geology", geologyCode, DbType.Int32);

                    // parameters.Add("@EACTypeCode", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync("sp_EligibilityCheckGeology", parameters, commandType: CommandType.StoredProcedure);
                    //ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@EACTypeCode"));
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();

                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ReturnValue, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string, int)> sp_RecommendedQuantumKLD(long appCode, decimal quantum_KLD, decimal quantum_KLY, decimal deWateringQuantum_KLD, decimal deWateringQuantum_KLY, decimal SwimmingPoolQuantum_KLD, decimal SwimmingPoolQuantum_KLY, string quantumChangeRemarks, long InternalUser_Id, string SpecialConditionforNOC, string @Query)
        {
            int ReturnValue = 0;
            int IsChange = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@Quantum_KLD", quantum_KLD, DbType.Decimal);
                    parameters.Add("@Quantum_KLY", quantum_KLY, DbType.Decimal);
                    parameters.Add("@DeWateringQuantum_KLD", deWateringQuantum_KLD, DbType.Decimal);
                    parameters.Add("@DeWateringQuantum_KLY", deWateringQuantum_KLY, DbType.Decimal);
                    parameters.Add("@SwimmingPoolQuantum_KLD", SwimmingPoolQuantum_KLD, DbType.Decimal);
                    parameters.Add("@SwimmingPoolQuantum_KLY", SwimmingPoolQuantum_KLY, DbType.Decimal);
                    parameters.Add("@QuantumChangeRemarks", quantumChangeRemarks, DbType.String);
                    parameters.Add("@SpecialConditionforNOC", SpecialConditionforNOC, DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@IsQuantumChange", true, DbType.Byte);
                    parameters.Add("@OutputUserId", InternalUser_Id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@IsChange", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("sp_IN_Recommended_For_QuantumKLD_Change", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    IsChange = parameters.Get<Int32>("@IsChange");
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();

                    return (ReturnValue, ReturnMessage, IsChange);
                }
            }
            catch (Exception ex)
            {
                return (ReturnValue, ex.Message + " " + ex.InnerException?.ToString(), 0);
            }
        }

        public async Task<(IEnumerable<Users_Internal>, int, string, string, int, string)> SP_IN_GetUserAssignRecommendedChargeQuantumFromEO(long ApplicationCode, decimal QuantumKLD, int InternalActionStatus, int Geology)
        {
            var dataList = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InternalActionStatus", InternalActionStatus, DbType.Int32);
                    parameters.Add("@QuantumKLD", QuantumKLD, DbType.Decimal);
                    parameters.Add("@Geology", Geology, DbType.Int32);
                    //parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OfficeIDstatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@EACStatus", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@OfficeChangeMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var data = await connection.QueryAsync("SP_IN_GetUserAssignRecommendedChargeQuantumFromEO", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Users_Internal objUsers_Internal = new Users_Internal();

                            objUsers_Internal.UserID = item.UserID;
                            objUsers_Internal.UserName = Convert.ToString(item.UserName);
                            dataList.Add(objUsers_Internal);
                        }

                    }
                    int officeIDstatus = parameters.Get<Int32>("@OfficeIDstatus");
                    int ReturnValue = parameters.Get<Int32>("@OutputID");
                    string EACStatus = parameters.Get<string>("@EACStatus");
                    string ReturnMessage = parameters.Get<string>("@Message");
                    string OfficeChangeMessage = parameters.Get<string>("OfficeChangeMessage");
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage, EACStatus, officeIDstatus, OfficeChangeMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message + " " + ex.InnerException?.ToString(), "", 0, "");
            }
        }
        public async Task<(IEnumerable<Users_Internal>, int, string)> SP_IN_GetUserAssignHOD_NameForEO_RecommendedChangeQuantum(long ApplicationCode)
        {
            var dataList = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);

                    parameters.Add("@Query", "HOD_NameForEO_RecommendedChangeQuantum", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Users_Internal objUsers_Internal = new Users_Internal();

                            objUsers_Internal.UserID = item.UserID;
                            objUsers_Internal.UserName = Convert.ToString(item.UserName);
                            dataList.Add(objUsers_Internal);
                        }
                    }
                    int ReturnValue = parameters.Get<Int32>("@OutputID");
                    string ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }


        public async Task<(int, string)> EODoubleTaxation(long ApplicationCode, DateTime? DoubleTaxationEOFromDate, DateTime? DoubleTaxationEOToDate, decimal? OtherCGWATotalAmount_EO, int DoubleTaxationStatus, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@FromDate", DoubleTaxationEOFromDate, DbType.DateTime);
                    parameters.Add("@Todate", DoubleTaxationEOToDate, DbType.DateTime);
                    parameters.Add("@TotalAmountEO", OtherCGWATotalAmount_EO, DbType.Decimal);
                    parameters.Add("@TaxationStatus", DoubleTaxationStatus, DbType.Int32);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.QueryAsync(sql: "UpdateDoubleTaxationByEO", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(IList<dynamic>, int, string)> GetCheckPendingPaymentDetails(string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var objList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    dynamic data = await connection.QueryAsync("SP_Admin_CheckPaymentDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objList, 0, ex.Message);
            }
        }
        public async Task<(int, string, int)> UpdateEoGeology(long ApplicationCode, int GeologyId, long UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            int ReturnGeology = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@GeologyId", GeologyId);
                    parameters.Add("@CreatedBy", UserId);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@ReturnGeology", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync("UpsertEoGeology", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnGeology = parameters.Get<Int32>("@ReturnGeology");
                    connection.Close();
                    return (ReturnValue, ReturnMessage, ReturnGeology);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), ReturnGeology);
            }
        }
        public async Task<(int, string)> UpdateEoRemarksForAttachment(long AttachmentID,long ApplicationCode, string EoRemarks, bool EoAcceptOrRaise)
        {
            int ReturnValue = 0;
            string ReturnMessage = ""; 
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AttachmentID", AttachmentID);
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@EoRemarks", EoRemarks);
                    parameters.Add("@IdDopDown", EoAcceptOrRaise);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output); 
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync("UpdateEoRemarksForAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message"); 
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
		public async Task<(int, string)> UpsertSelfInspectionEoRemarks(ApplicationBasicDetails entity)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			try
			{
				DataTable DtEORaiseQuerySelfInspection = GenericListToDataTableConverter.ConvertToDataTable<RaiseQuerySelfInspection>(entity.RaiseQuerySelfInspection);
				DtEORaiseQuerySelfInspection.Columns.Remove("Name");
				DtEORaiseQuerySelfInspection.Columns.Remove("ActionName");
				DtEORaiseQuerySelfInspection.Columns.Remove("SelfInspectionAction");
				DtEORaiseQuerySelfInspection.Columns.Remove("ControllerName");
				DtEORaiseQuerySelfInspection.Columns.Remove("Description");
				DtEORaiseQuerySelfInspection.Columns.Remove("ModifiedBy");
				DtEORaiseQuerySelfInspection.Columns.Remove("ModifiedOn");
				DtEORaiseQuerySelfInspection.Columns.Remove("QueryRaiseDate");
				DtEORaiseQuerySelfInspection.Columns.Remove("IsActive");
				DtEORaiseQuerySelfInspection.Columns.Remove("CreatedBy");
				DtEORaiseQuerySelfInspection.Columns.Remove("CreatedOn");
				DtEORaiseQuerySelfInspection.Columns.Remove("ResponseDate");
				DtEORaiseQuerySelfInspection.Columns.Remove("ResponseStatus");
				DtEORaiseQuerySelfInspection.Columns.Remove("DecodeId");
				DtEORaiseQuerySelfInspection.Columns.Remove("RefAppCode");
				DtEORaiseQuerySelfInspection.Columns.Remove("RefNOCNumber");
				DtEORaiseQuerySelfInspection.Columns.Remove("QueryRaisedByEmail");
				DtEORaiseQuerySelfInspection.Columns.Remove("QueryRaisedByName");
				DtEORaiseQuerySelfInspection.Columns.Remove("QueryResponseByPPEmail");
				DtEORaiseQuerySelfInspection.Columns.Remove("QueryResponseByPPName");
				DtEORaiseQuerySelfInspection.Columns.Remove("EO_VerifiedRemarks");
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters(new
					{
						@SelfInspection_RaiseQuery = DtEORaiseQuerySelfInspection.AsTableValuedParameter(),
					});
                    bool IsImposeNCPenalty = entity.IsImposePenality.ToUpper() == "YES" ? true : false;
                    bool IsImposeEQW = entity.IsImposePenality.ToUpper() == "YES" ? true : false;
					parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@IsImposeNCPenalty", IsImposeNCPenalty);
                    parameters.Add("@IsImposeEQW", IsImposeEQW);
					parameters.Add("@CreatedBy", entity.CreatedBy);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					await connection.ExecuteAsync(sql: "UpsertSelfInspectionEoRemarks", param: parameters, commandType: CommandType.StoredProcedure);
					entity.ErrorMessage = parameters.Get<string>("@Message");
					entity.OutputID = parameters.Get<long>("@OutputID");
					ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					return (ReturnValue, ReturnMessage);
				}

			}
			catch (Exception ex)
			{
				return (0, ex.Message + " " + ex.InnerException?.ToString());
			}
		}

        public async Task<(List<SelfInspectionHead>, int, string)> GetSelfInspectionEoRemarks(long AppCode)
        {
            List<SelfInspectionHead> ListOfData = new List<SelfInspectionHead>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode); 
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("GetSelfInspectionEoRemarks", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(item => new SelfInspectionHead
                            {
                                Id = item.Id,
                                ApplicationCode = item.ApplicationCode,
                                SelfInspectionHeadId =Convert.ToInt32( item.SelfInspectionHeadId),
                                SelfInspectionHeadDesc = item.SelfInspectionHeadDesc,
                                EoRemarks = item.EoRemarks,
                                IsRaisedQuery=Convert.ToBoolean(item.IsRaisedQuery),
                                CreatedBy=Convert.ToInt32(item.CreatedBy),
                                CreatedOn=item.CreatedOn,
                            }).ToList();
                        connection.Close();
                        ReturnValue = parameters.Get<int>("@OutputID");
                        ReturnMessage = parameters.Get<string>("@Message");
                        return (ListOfData, ReturnValue, ReturnMessage);
                    }
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
		}

        public async Task<(List<Domain.Entities.Common.M_ApplicationCharge>, int, string)> GetSystemPenaltyByAppCode(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Common.M_ApplicationCharge> ListOfData = new List<M_ApplicationCharge>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetSystemPenaltyByAppCode", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(item => new M_ApplicationCharge
                            {
                                ChargeHeadID = item.PaymentHeadCode,
                                ChargeDesc = (item.SortName + " -- " + item.PaymentHead),
                                Fees = item.Fees,
                                SortName = item.SortName,
                                NoOfPenaltyCharged = item.NoOfPenaltyCharged,  
                                UserId = item.UserId
                            }).ToList();
                        connection.Close();
                        ReturnValue = parameters.Get<int>("@OutputID");
                        ReturnMessage = parameters.Get<string>("@Message");
                    }
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }
    }
}
