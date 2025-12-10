using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal.HOD_RD_Approval;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.HOD_RD_Approval
{
    public class HOD_RD_Approval : IHOD_RD_Approval
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public HOD_RD_Approval(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }


        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId)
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
                    parameters.Add("Query", "APPROVALSTAGE", DbType.String);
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
                            applicationBasicDetails.FullPath = Convert.ToString(item.FullPath);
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


        public async Task<FinalSubmissionViewModel> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId)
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
                        applicationBasicDetails.ProjectName = AppBasicDetailsData.ProjectName;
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
                    finalSubmissionView.applicationBasicDetails.evaluationStageDetail = await Get_IN_GetEvaluationStageDetailByAppCode(ApplicationCode, UserId, RoleId);//Procedure Name :-SP_IN_EvaluationStageDetail
                    finalSubmissionView.applicationBasicDetails.m_EvaluationStageValidate = await SP_M_GetEvaluationStageDetailValidate(ApplicationCode, UserId, RoleId);
                    finalSubmissionView.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = await SP_IN_EvaluationOfficerActionDetails(ApplicationCode, UserId, RoleId);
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

        public async Task<EvaluationStageDetail> Get_IN_GetEvaluationStageDetailByAppCode(long ApplicationCode, int UserId, int RoleId)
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



        //public async Task<ApplicationBasicDetails> SP_IN_EvaluationStageDetail(ApplicationBasicDetails entity)
        //{
        //    try
        //    {
        //        //DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable<EO_AttachmentRemarks>(entity.EOAttachment);
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();



        //            var parameters = new DynamicParameters(new
        //            {
        //                //@EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
        //            });
        //            parameters.Add("@IN_EvaluationStageDetails_ID", entity.evaluationStageDetail.IN_EvaluationStageDetails_ID, DbType.Int64);
        //            parameters.Add("@ApplicationCode", entity.evaluationStageDetail.ApplicationCode, DbType.Int64);
        //            parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
        //            parameters.Add("@RechargeProposed", entity.evaluationStageDetail.RechargeProposed, DbType.Decimal);
        //            parameters.Add("@isSiteFallsInSpecialArea", entity.evaluationStageDetail.isSiteFallsInSpecialArea, DbType.String);
        //            parameters.Add("@Geology", entity.evaluationStageDetail.Geology, DbType.String);
        //            parameters.Add("@ChemicalQualityGW", entity.evaluationStageDetail.ChemicalQualityGW, DbType.String);
        //            parameters.Add("@Hydrogeology", entity.evaluationStageDetail.Hydrogeology, DbType.String);
        //            parameters.Add("@isSiteFallsInSensitiveArea", entity.evaluationStageDetail.isSiteFallsInSensitiveArea, DbType.String);


        //            parameters.Add("@isMeasureToRechargeProposed", entity.evaluationStageDetail.isMeasureToRechargeProposed, DbType.String);
        //            parameters.Add("@MeasureToRechargeProposedRemarks", entity.evaluationStageDetail.MeasureToRechargeProposedRemarks, DbType.String);
        //            parameters.Add("@isExploitationOfAquifersRecommended", entity.evaluationStageDetail.isExploitationOfAquifersRecommended, DbType.String);
        //            parameters.Add("@ExploitationOfAquifersRecommendedRemarks", entity.evaluationStageDetail.ExploitationOfAquifersRecommendedRemarks, DbType.String);
        //            parameters.Add("@isProposedAbstractionHasNegativeImpact", entity.evaluationStageDetail.isProposedAbstractionHasNegativeImpact, DbType.String);
        //            parameters.Add("@ProposedAbstractionHasNegativeImpactRemarks", entity.evaluationStageDetail.ProposedAbstractionHasNegativeImpactRemarks, DbType.String);
        //            parameters.Add("@isActive", true, DbType.Byte);
        //            parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
        //            parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
        //            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //            parameters.Add("@Query", "DATA_UPSERT", DbType.String);

        //            await connection.ExecuteAsync(sql: "SP_IN_EvaluationStageDetail", param: parameters, commandType: CommandType.StoredProcedure);
        //            entity.evaluationStageDetail.ErrorMessage = parameters.Get<string>("@Message");
        //            entity.evaluationStageDetail.OutputID = parameters.Get<long>("@OutputID");
        //            connection.Close();
        //        }

        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //    return entity;

        //}

        public async Task<IN_EvaluationOfficerActionDetails> SP_IN_EvaluationOfficerActionDetails(IN_EvaluationOfficerActionDetails entity)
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

        public async Task<M_EvaluationStageValidate> SP_M_GetEvaluationStageDetailValidate(long ApplicationCode, int UserId, int RoleId)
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

        public async Task<List<IN_EvaluationOfficerActionDetails>> SP_IN_EvaluationOfficerActionDetails(long ApplicationCode, int UserId, int RoleId)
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





        public async Task<ApplicationBasicDetails> SP_IN_RaiseQuery(ApplicationBasicDetails entity)
        {
            try
            {
                DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable<EO_AttachmentRemarks>(entity.EOAttachment);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();



                    var parameters = new DynamicParameters(new
                    {
                        @EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
                    });
                    parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@ActionComment", entity.iN_EvaluationOfficerActionDetails.ActionComment, DbType.String);
                    parameters.Add("@NotingOfficer", entity.iN_EvaluationOfficerActionDetails.NotingOfficer, DbType.String);
                    parameters.Add("@StageID", entity.iN_EvaluationOfficerActionDetails.StageID, DbType.Int32);
                    parameters.Add("@IsActive", entity.isActive, DbType.String);
                    parameters.Add("@QueryRaiseType", "EO", DbType.String);
                    parameters.Add("@CreatedBy", entity.iN_EvaluationOfficerActionDetails.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_RaiseQuery", param: parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(ApplicationBasicDetails, int, string)> I_sp_Pp_ApplicationBasicDetailsForm(Int64 ApplicationCode, Int64 UserId)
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
                    var data = await connection.QueryMultipleAsync("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure); 
                    if (data != null)
                    {
                        var item = data.ReadFirst();
                        applicationBasicDetails.StringList = data.Read<string>().ToList();
                        //foreach (var item in AppBasicDetailsData)
                        //{

                        applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                        applicationBasicDetails.RefAppCode = item.RefAppCode;
                        applicationBasicDetails.RenewalAppCode = item.RenewalAppCode;
                          applicationBasicDetails.RevivalRefAppCode = item.RevivalRefAppCode;
                        applicationBasicDetails.RevivalOrignalAppCode = item.RevivalOrignalAppCode;
                        applicationBasicDetails.IsNocapDataOnRevival = item.IsNocapDataOnRevival;
                        applicationBasicDetails.RefNOCNumber = item.RefNOCNumber;
                        applicationBasicDetails.IsAvailRebate = item.IsAvailRebate;
                        applicationBasicDetails.NocNumber = item.NOCNumber;
                        applicationBasicDetails.UserID = item.UserID;
                        applicationBasicDetails.NOCDateOfIssuance = item.NOCDateOfIssuance;

                        applicationBasicDetails.SwimmingPoolCheck = Convert.ToBoolean(item.SwimmingPoolCheck);
                        applicationBasicDetails.SwimmingPool_QuantumKLD = Convert.ToDecimal(item.SwimmingPool_QuantumKLD);
                        applicationBasicDetails.SwimmingPool_QuantumKLY = Convert.ToDecimal(item.SwimmingPool_QuantumKLY);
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
                        applicationBasicDetails.applicationProposedGWStructure.StrModifiedOn =item?.StrModifiedOn?.ToString("dd/MM/yyyy") ?? string.Empty;



                        applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                        applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                        applicationBasicDetails.companyProfile.PostalAddress = item.PostalAddress;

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

                        applicationBasicDetails.AreaTypeCatDesc = Convert.ToString(item.AreaTypeCatDesc);

                        applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(item.WaterQualityTypeCode);
                        applicationBasicDetails.waterQualityType.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);

                        applicationBasicDetails.EC = Convert.ToString(item.EC);
                        applicationBasicDetails.OldApplicationNumber = Convert.ToString(item.OldApplicationNumber);
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                        applicationBasicDetails.Address = Convert.ToString(item.Address);
                        applicationBasicDetails.RegionalOfficeAddress = Convert.ToString(item.RegionalOfficeAddress);
                        applicationBasicDetails.WaterQualityDesc = Convert.ToString(item.WaterQualityDesc);

                        if (applicationBasicDetails.applicationType.AppTypeCode == 4)
                        {
                            applicationBasicDetails.NoOfMinePitsExisting = item.NoOfMinePitsExisting;
                            applicationBasicDetails.NoOfMinePitsProposed = item.NoOfMinePitsProposed;
                        }
                        applicationBasicDetails.GWREYears = item.GWREYears;

                        applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                        applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);

                        applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                        applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                        applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                        applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);
                        applicationBasicDetails.nbcDataDetail.TotalRequirementKLD = Convert.ToString(item.TotalReqKLD);

                        applicationBasicDetails.nonNBCDataDetail.TotalRequirementKLD = Convert.ToString(item.TotalRequirementKLD);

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

                        applicationBasicDetails.WeatherGWUtilizationDesc = Convert.ToString(item.WeatherGWUtilizationDesc);


                        // applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                        applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                        applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                        applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                        applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                        applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                        applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);

                        applicationBasicDetails.ExistingNOCAttachmentFilePath = item.ExistingNOCAttachmentFilePath;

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

                        applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructures);
                        applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NoOfProposedGWAbstractionStructures);

                        applicationBasicDetails.QuantumKLD = Convert.ToDecimal(item.QuantumKLD);
                        applicationBasicDetails.QuantumKLY = Convert.ToDecimal(item.QuantumKLY);

                        applicationBasicDetails.applicationInvoiceMaster.TotalApplicationCharge = Convert.ToDecimal(item.TotalAmount);

                        applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(item.DrinkingDomesticUse);
                        applicationBasicDetails.DewateringUse = Convert.ToBoolean(item.DewateringUse);
                        applicationBasicDetails.CommercialUse = Convert.ToBoolean(item.CommercialUse);
                        applicationBasicDetails.ConstructionUse = Convert.ToBoolean(item.ConstructionUse);
                        applicationBasicDetails.QuantumKLD_dewatering = Convert.ToDecimal(item.QuantumKLD_dewatering);
                        applicationBasicDetails.QuantumKLY_dewatering = Convert.ToDecimal(item.QuantumKLY_dewatering);

                        applicationBasicDetails.Submitted = Convert.ToByte(item.Submitted);
                        applicationBasicDetails.SubmittedDate = Convert.ToDateTime(item.SubmittedDate);
                        applicationBasicDetails.NOC_ValidUpto = Convert.ToDateTime(item.NOC_ValidUpto);
                        applicationBasicDetails.isActive = Convert.ToBoolean(item.isActive);
                        applicationBasicDetails.CreatedBy = Convert.ToInt32(item.CreatedBy);
                        applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                        applicationBasicDetails.ModifiedBy = Convert.ToInt32(item.ModifiedBy);
                        applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);

                        // App_ConstructionCompletionDetails 
                        applicationBasicDetails.constructionCompletionM.ApplicationCode = item.ApplicationCode;
                        applicationBasicDetails.constructionCompletionM.GWCONSTRUCTION = item.GWCONSTRUCTION;
                        applicationBasicDetails.constructionCompletionM.NOCTAKEN = item.NOCTAKEN;
                        applicationBasicDetails.constructionCompletionM.NOCNO = item.NOCNO;
                        applicationBasicDetails.constructionCompletionM.VALIDUPTO = item.VALIDUPTO;
                        applicationBasicDetails.constructionCompletionM.QUANTUM = item.QUANTUM;
                        applicationBasicDetails.constructionCompletionM.STARTDCONSTRUCTION = item.STARTDCONSTRUCTION;
                        applicationBasicDetails.constructionCompletionM.DATEOFCOMPLETION = item.DATEOFCOMPLETION;
                        applicationBasicDetails.constructionCompletionM.COMPLETIONCERTIFICATE = item.COMPLETIONCERTIFICATE;
                        applicationBasicDetails.constructionCompletionM.NOCCERTIFICATE = item.NOCCERTIFICATE;
                        applicationBasicDetails.constructionCompletionM.CompletionCertificateFilePath = item.CompletionCertificateFilePath;

                        //NOC CONDITIONS
                        applicationBasicDetails.NOC_Condition = item.NOC_Condition;
                        applicationBasicDetails.NOC_Condition5 = item.NOC_Condition5;
                        applicationBasicDetails.SubmittedDate_NOCValidFrom = Convert.ToDateTime(item.SubmittedDate_NOCValidFrom);
                        applicationBasicDetails.GWREYears = item.GWREYears;
                        applicationBasicDetails.IsExtendedNOC=item.IsExtendedNOC;
                        applicationBasicDetails.ApplicationStatus1=item.ApplicationStatus1;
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
                        //var item = data.ReadFirst();
                        //applicationBasicDetails.StringList = data.Read<string>().ToList();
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
                            applicationBasicDetails.SwimmingPool_QuantumKLD = Convert.ToDecimal(item.SwimmingPool_QuantumKLD);
                            applicationBasicDetails.SwimmingPool_QuantumKLY = Convert.ToDecimal(item.SwimmingPool_QuantumKLY);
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

        public async Task<(ApplicationBasicDetails, int, string)> sp_Pp_ApplicationBasicDetailsForm_GenrateNOC(Int64 ApplicationCode, string QrCodeUri, Int64 UserId)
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
                    parameters.Add("@QrCodeUri", QrCodeUri);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "GENERATE_NOC_PDF", DbType.String);
                    //var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm_GenrateNOC", parameters, commandType: CommandType.StoredProcedure);

                    if (data != null)
                    {
                        //var item = data.ReadFirst();
                        //applicationBasicDetails.StringList = data.Read<string>().ToList();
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
                            applicationBasicDetails.SwimmingPool_QuantumKLD = Convert.ToDecimal(item.SwimmingPool_QuantumKLD);
                            applicationBasicDetails.SwimmingPool_QuantumKLY = Convert.ToDecimal(item.SwimmingPool_QuantumKLY);
                            applicationBasicDetails.IsExtendedNOC = Convert.ToBoolean(item.IsExtendedNOC);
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

        public async Task<(Attachments, int, string)> sp_HODAttachment(Attachments attachments)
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
                    parameters.Add("@intCreatedBy", attachments.CreatedBy, DbType.String);
                    parameters.Add("@Query", "HOD_RD_APPROVAL_ATTACHMENT_INSERT", DbType.String);
                    parameters.Add("@UploadFileId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_EvaluationAttachment", parameters, commandType: CommandType.StoredProcedure);
                    attachments.AttachmentID = parameters.Get<Int64>("@UploadFileId");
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

        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails entity, Int32 InternalUser_Id,string SystemIP)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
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
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@RetIsEAC", dbType: DbType.Boolean, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_ApplicationMovementHistory_NEW", param: parameters, commandType: CommandType.StoredProcedure);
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
                return (entity, 0, ex.Message);
            }

        }

        public async Task<(int, string)> Insert_Record_IN_NOC_Pdf_Detail(long ApplicationCode, string QrCodeURL, int NocType)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@QrCodeURL", QrCodeURL, DbType.String);
                    parameters.Add("@NocType", NocType, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "INSERT_DATA_NOC_PDF", DbType.String);
                    await connection.ExecuteAsync(sql: "sp_IN_INSERT_DATA_NOC_PDF", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
            return (ReturnValue, ReturnMessage);

        }
    }
}
