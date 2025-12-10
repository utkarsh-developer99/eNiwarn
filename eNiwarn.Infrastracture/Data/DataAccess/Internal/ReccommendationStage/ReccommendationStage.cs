using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal.HOD_RD_Approval;
using eNiwarn.Infrastructure.Interface.Internal.ReccommendationStage;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using static eNiwarn.Domain.Base.Comman;
using System.Net.Mail;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.User;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.ReccommendationStage
{
    public class ReccommendationStage : IReccommendationStage
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public ReccommendationStage(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }


        public async Task<IEnumerable<ApplicationBasicDetails>> I_sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", UserId, DbType.Int32);
                    parameters.Add("@bintRoleId", RoleId, DbType.Int32);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", "Recommendation", DbType.String);
                    var data = await connection.QueryAsync("sp_IN_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            applicationBasicDetails.ProjectName = item.ProjectName;
                            applicationBasicDetails.AreaTypeCode = item.AreaTypeCode;
                            applicationBasicDetails.AreaTypeDesc = item.AreaTypeDesc;
                            applicationBasicDetails.AreaTypeCatCode = item.AreaTypeCatCode;
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;

                            applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(item.ApplicationPurposeCode);
                            applicationBasicDetails.applicationPurpose.AppPurposeDesc = item.AppPurposeDesc;

                            applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(item.QuantumCode);
                            applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                            applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);
                            applicationBasicDetails.quantum.QuantumName = Convert.ToString(item.QuantumName);

                            applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCode);
                            applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(item.AppTypeDesc);

                            applicationBasicDetails.applicationTypeCategory.AppTypeCode = Convert.ToInt32(item.ApplicationTypeCatCode);
                            applicationBasicDetails.applicationTypeCategory.AppTypeCatDesc = Convert.ToString(item.AppTypeCatDesc);

                            applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(item.WaterQualityTypeCode);
                            applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);

                            applicationBasicDetails.EC = Convert.ToString(item.EC);
                            applicationBasicDetails.Address = Convert.ToString(item.Address);

                            applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);
                            applicationBasicDetails.ExistingApplicationCharge = Convert.ToDecimal(item.ExistingApplicationCharge);
                            applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                            applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                            applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);

                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.Latitude = Convert.ToDecimal(item.Latitude);
                            applicationBasicDetails.Longitude = Convert.ToDecimal(item.Longitude);

                            applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);

                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);
                            applicationBasicDetails.Submitted = Convert.ToByte(item.Submitted);
                            applicationBasicDetails.SubmittedDate = Convert.ToDateTime(item.SubmittedDate);
                            applicationBasicDetails.isActive = Convert.ToBoolean(item.isActive);
                            applicationBasicDetails.CreatedBy = Convert.ToInt32(item.CreatedBy);
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);

                            applicationBasicDetails.ActionId = Convert.ToInt32(item.ActionId);
                            applicationBasicDetails.ActionStageId = Convert.ToInt32(item.ActionStageId);
                            applicationBasicDetails.ActionDate = Convert.ToDateTime(item.ActionDate);
                            applicationBasicDetails.AppMovementHistoryID = Convert.ToInt32(item.AppMovementHistoryID);
                            applicationBasicDetails.IsEAC = Convert.ToBoolean(item.IsEAC);
                            applicationBasicDetails.ApplicationStage = Convert.ToString(item.ActionName);

                            dataList.Add(applicationBasicDetails);
                        }

                    }



                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public async Task<FinalSubmissionViewModel> I_sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    var Datas = await connection.QueryMultipleAsync("sp_IN_ApplicationFinalSubmissionDetailForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    FinalSubmissionViewModel finalSubmissionView = new FinalSubmissionViewModel();

                    // finalSubmissionView.applicationBasicDetails = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();


                    if (AppBasicDetailsData != null)
                    {

                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.UserID = AppBasicDetailsData.UserID;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(AppBasicDetailsData.ApplicationNumber);
                        applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(AppBasicDetailsData.CompanyNameCode);
                        applicationBasicDetails.companyProfile.CompanyName = AppBasicDetailsData.CompanyName;

                        applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationPurposeCode);
                        applicationBasicDetails.applicationPurpose.AppPurposeDesc = AppBasicDetailsData.AppPurposeDesc;

                        applicationBasicDetails.QuantumKLD = Convert.ToDecimal(AppBasicDetailsData.QuantumKLD);
                        applicationBasicDetails.QuantumKLY = Convert.ToDecimal(AppBasicDetailsData.QuantumKLY);
                        applicationBasicDetails.quantum.QuantumCode = Convert.ToInt32(AppBasicDetailsData.QuantumCode);
                        applicationBasicDetails.quantum.QuantumName = Convert.ToString(AppBasicDetailsData.QuantumName);

                        applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCode);
                        applicationBasicDetails.applicationType.AppTypeDesc = Convert.ToString(AppBasicDetailsData.AppTypeDesc);

                        applicationBasicDetails.applicationTypeCategory.AppTypeCatCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCatCode);
                        applicationBasicDetails.applicationTypeCategory.AppTypeCatDesc = Convert.ToString(AppBasicDetailsData.AppTypeCatDesc);

                        ///Add Sub Type By Narendra Start
                        applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(AppBasicDetailsData.AppSubTypeCode);
                        applicationBasicDetails.applicationSubType.AppSubTypeName = Convert.ToString(AppBasicDetailsData.AppSubTypeName);
                        applicationBasicDetails.AreaTypeCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCode);
                        applicationBasicDetails.AreaTypeDesc = AppBasicDetailsData.AreaTypeDesc;
                        applicationBasicDetails.AreaTypeCatCode = Convert.ToInt32(AppBasicDetailsData.AreaTypeCatCode);
                        applicationBasicDetails.AreaTypeCatDesc = AppBasicDetailsData.AreaTypeCatDesc;
                        ///Add Sub Type By Narendra End
                        ///
                        /// 
                        ///Add Sub Type By Narendra End


                        applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(AppBasicDetailsData.WaterQualityTypeCode);
                        applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(AppBasicDetailsData.WaterQualityDesc);

                        applicationBasicDetails.EC = Convert.ToString(AppBasicDetailsData.EC);
                        applicationBasicDetails.Address = Convert.ToString(AppBasicDetailsData.Address);

                        applicationBasicDetails.ProjectName = Convert.ToString(AppBasicDetailsData.ProjectName);

                        applicationBasicDetails.states.StateCode = Convert.ToInt32(AppBasicDetailsData.StateCode);
                        applicationBasicDetails.states.StateName = Convert.ToString(AppBasicDetailsData.StateName);

                        applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(AppBasicDetailsData.DistrictCode);
                        applicationBasicDetails.districts.DistrictName = Convert.ToString(AppBasicDetailsData.DistrictName);

                        applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(AppBasicDetailsData.SubDistrict);
                        applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(AppBasicDetailsData.BlockName);

                        applicationBasicDetails.Pincode = Convert.ToInt32(AppBasicDetailsData.Pincode);
                        applicationBasicDetails.Latitude = Convert.ToDecimal(AppBasicDetailsData.Latitude);
                        applicationBasicDetails.Longitude = Convert.ToDecimal(AppBasicDetailsData.Longitude);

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


                        applicationBasicDetails.ActionId = Convert.ToInt32(AppBasicDetailsData.ActionId);
                        applicationBasicDetails.ActionStageId = Convert.ToInt32(AppBasicDetailsData.ActionStageId);
                        applicationBasicDetails.ActionDate = Convert.ToDateTime(AppBasicDetailsData.ActionDate);
                        applicationBasicDetails.AppMovementHistoryID = Convert.ToInt32(AppBasicDetailsData.AppMovementHistoryID);
                        applicationBasicDetails.IsEAC = Convert.ToBoolean(AppBasicDetailsData.IsEAC);

                    }

                    finalSubmissionView.applicationBasicDetails = applicationBasicDetails;

                    finalSubmissionView.applicationWaterRequirements = Datas.Read<ApplicationWaterRequirement>().ToList();

                    finalSubmissionView.applicationExistingGWStructures = Datas.Read<ApplicationExistingGWStructure>().ToList();
                    finalSubmissionView.applicationProposedGWStructures = Datas.Read<ApplicationProposedGWStructure>().ToList();

                    finalSubmissionView.applicationBasicDetails.EOAttachment = Datas.Read<EO_AttachmentRemarks>().ToList();

                    finalSubmissionView.nBCDataDetails = Datas.Read<NBCDataDetail>().ToList();
                    finalSubmissionView.nonNBCDataDetails = Datas.Read<NonNBCDataDetail>().ToList();

                    finalSubmissionView.dewateringExistingDetails = Datas.Read<ApplicationDewateringExistingDetails>().FirstOrDefault();

                    finalSubmissionView.dewateringExistingStructures = Datas.Read<ApplicationDewateringExistingStructure>().ToList();

                    finalSubmissionView.dewateringProposedStructures = Datas.Read<ApplicationDewateringProposedStructure>().ToList();
                    finalSubmissionView.applicationBasicDetails.evaluationStageDetail = await I_Get_IN_GetEvaluationStageDetailByAppCode(ApplicationCode, UserId, RoleId);//Procedure Name :-SP_IN_EvaluationStageDetail
                    finalSubmissionView.applicationBasicDetails.m_EvaluationStageValidate = await I_SP_M_GetEvaluationStageDetailValidate(ApplicationCode, UserId, RoleId);
                    finalSubmissionView.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = await I_SP_IN_EvaluationOfficerActionDetails(ApplicationCode, UserId, RoleId);
                    var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(ApplicationCode, "Query");
                    if (result_ApplicationChargeCalculate.Item2 == 1)
                    {
                        finalSubmissionView.applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                    }
                    connection.Close();
                    return finalSubmissionView;
                }
            }
            catch (Exception ex)
            {

                throw;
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


        public async Task<EvaluationStageDetail> I_Get_IN_GetEvaluationStageDetailByAppCode(long ApplicationCode, int UserId, int RoleId)
        {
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
                    var Datas = await connection.QueryMultipleAsync("SP_IN_EvaluationStageDetail", parameters, commandType: CommandType.StoredProcedure);
                    EvaluationStageDetail ObjUsers_Internal = new EvaluationStageDetail();
                    ObjUsers_Internal = Datas.Read<EvaluationStageDetail>().FirstOrDefault();
                    connection.Close();
                    return ObjUsers_Internal;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<ApplicationBasicDetails> I_SP_IN_ApplicationMovementHistory(ApplicationBasicDetails entity, Int32 InternalUser_Id)
        {
            try
            {
                DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable<EO_AttachmentRemarks>(entity.EOAttachment);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open(); 

                    var parameters = new DynamicParameters(new
                    {
                        // @EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
                    });
                    parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
                    parameters.Add("@ActionComment", entity.iN_EvaluationOfficerActionDetails.ActionComment, DbType.String);
                    parameters.Add("@ApplicationCode", entity.iN_EvaluationOfficerActionDetails.ApplicationCode, DbType.String);
                    // parameters.Add("@InternalUserID", InternalUser_Id, DbType.Int32);
                    parameters.Add("@StageID", entity.iN_EvaluationOfficerActionDetails.StageID, DbType.Int32);
                    parameters.Add("@NotingOfficer", entity.iN_EvaluationOfficerActionDetails.NotingOfficer, DbType.String);
                    parameters.Add("@CreatedBy", entity.iN_EvaluationOfficerActionDetails.CreatedBy, DbType.Int32);
                    parameters.Add("@ToUserID", InternalUser_Id, DbType.Int32);
                    parameters.Add("@UploadFileId", entity.UploadFileId, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_ApplicationMovementHistory", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return entity;
        }


        public async Task<IN_EvaluationOfficerActionDetails> I_SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails entity)
        {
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


                    connection.Close();

                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return entity;
            return entity;
        }



         
        public async Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm(long ApplicationCode, long UserId)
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

                    parameters.Add("@Query", "GenerateNoc", DbType.String);
                    //var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                  
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.NocNumber = item.NOCNUMBER;
                            applicationBasicDetails.UserID = item.UserID;

                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;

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


                        }

                    }

                    var newDataGet = applicationBasicDetails;

                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    //return newDataGet;
                    return (newDataGet, Convert.ToInt32(applicationBasicDetails.OutputID), applicationBasicDetails.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }

        }




        public async Task<M_EvaluationStageValidate> I_SP_M_GetEvaluationStageDetailValidate(long ApplicationCode, int UserId, int RoleId)
        {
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
                    var Datas = await connection.QueryMultipleAsync("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    M_EvaluationStageValidate ObjUsers_Internal = new M_EvaluationStageValidate();
                    ObjUsers_Internal = Datas.Read<M_EvaluationStageValidate>().FirstOrDefault();
                    connection.Close();
                    return ObjUsers_Internal;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<List<IN_EvaluationOfficerActionDetails>> I_SP_IN_EvaluationOfficerActionDetails(long ApplicationCode, int UserId, int RoleId)
        {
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
                    var Datas = await connection.QueryMultipleAsync("SP_IN_EvaluationOfficerActionDetails", parameters, commandType: CommandType.StoredProcedure);

                    ObjEvaluationOfficerActionDetails = Datas.Read<IN_EvaluationOfficerActionDetails>().ToList();
                    connection.Close();

                }
            }
            catch (Exception)
            {

                throw;
            }
            return ObjEvaluationOfficerActionDetails;
        }

        public async Task<(Attachments, int, string)> sp_ReccommendationStageAttachment(Attachments attachments)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", attachments.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileDrive", attachments.uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", attachments.uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", attachments.uploadFile.FileType, DbType.String);
                    parameters.Add("@intCreatedBy", attachments.CreatedBy);
                    parameters.Add("@Query", "RECCOMMENDATION_STAGE_ATTACHMENT_INSERT", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_EvaluationAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (attachments, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (attachments, 0, ex.Message);
            }
        }

        Task<(ApplicationBasicDetails, int, string)> IReccommendationStage.I_sp_Pp_ApplicationBasicDetailsForm(long ApplicationCode, long UserId)
        {
            throw new NotImplementedException();
        }

        public async Task<(RecommendedQuantumKLD, int, string)> I_sp_RecommendedQuantumKLD(long ApplicationCode, long UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            var applicationBasicDetails = new RecommendedQuantumKLD();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@Query", "HOD_QuantumByAppCode", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.QueryAsync<RecommendedQuantumKLD>("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure);
                    applicationBasicDetails = Datas.FirstOrDefault();
                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");                  
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);

                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedQuantumKLDList(long UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
           var applicationBasicDetails = new List<RecommendedQuantumKLD>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@Query", "HOD_QuantumList", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                  //  var Datas = await connection.QueryAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var Datas = await connection.QueryAsync<RecommendedQuantumKLD>("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

                    applicationBasicDetails = Datas.ToList();

                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string)> I_sp_RecommendedQuantumKLDPost(RecommendedQuantumKLD recommendedQuantumKLD)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";         
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", recommendedQuantumKLD.ApplicationCode, DbType.Int64);
                    parameters.Add("@UserId", recommendedQuantumKLD.ToHOD_ID, DbType.Int64);
                    parameters.Add("@ActionByHOD", recommendedQuantumKLD.ActionByHOD, DbType.Int64);
                    parameters.Add("@Remarks", recommendedQuantumKLD.Remarks, DbType.String);
                    parameters.Add("@Query", "HOD_QuantumApproved", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var Datas = await connection.ExecuteAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure);                  
                    connection.Close();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (ReturnValue, ReturnMessage);

                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedChangeQuantumListReport(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            var applicationBasicDetails = new List<RecommendedQuantumKLD>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "Recommended_For_ChangeQuantumList", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200); 
                    //  var Datas = await connection.QueryAsync("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    var Datas = await connection.QueryAsync<RecommendedQuantumKLD>("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false); 
                    applicationBasicDetails = Datas.ToList(); 
                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }   
        public async Task<(string, int, string)> FormEvaluvationDetails(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string ReturnJsonData = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var jsonResult = await connection.QuerySingleAsync<string>("Sp_FormEvaluation",parameters,commandType: CommandType.StoredProcedure);

                    if (!string.IsNullOrEmpty(jsonResult) && jsonResult != "{}")
                    {
                        ReturnJsonData = jsonResult;
                    }

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (ReturnJsonData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ReturnJsonData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<RecommendedQuantumKLD>, int, string)> I_sp_RecommendedQuantumKLDOutbox(long UserId, string ActionType,int AppTypeCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            var applicationBasicDetails = new List<RecommendedQuantumKLD>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@Query", "HOD_QuantumList", DbType.String);
                    parameters.Add("@Apptypecode", AppTypeCode);
                    parameters.Add("@ActionType", ActionType);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync<RecommendedQuantumKLD>("sp_IN_RecommendedQuantumKLD", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

                    applicationBasicDetails = Datas.ToList();

                    connection.Close();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (applicationBasicDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
    }
}
