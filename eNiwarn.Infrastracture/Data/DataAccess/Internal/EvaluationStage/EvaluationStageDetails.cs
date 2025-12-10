using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static eNiwarn.Domain.Base.Comman;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.EvaluationProcess
{
    public class EvaluationStageDetails : IEvaluationStageDetails
    {
        private readonly DapperApplicationContext _dapperApplicationContext;

        public EvaluationStageDetails(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(IEnumerable<Domain.Entities.Internal.InternalDashBoardCount>, int, string)> SP_IN_Get_InternalDashBoardData(int UserId, int RoleId, long ApplicationCode, int StateCode, String Query)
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
                    var data = await connection.QueryAsync("SP_IN_Get_InternalDashBoardData", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> sp_IN_ApplicationBasicDetailsForm(Int32 UserId, Int32 RoleId, Int32 ActionId, string Query)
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
                    parameters.Add("@bintUserID", UserId, DbType.Int32);
                    parameters.Add("@bintRoleId", RoleId, DbType.Int32);
                    parameters.Add("@ActionId", ActionId, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("sp_IN_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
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
                            applicationBasicDetails.InternalTOUserName = Convert.ToString(item.ToUserName);
                            applicationBasicDetails.InternalFromUserName = Convert.ToString(item.FromUserName);
                            applicationBasicDetails.PPUserName = Convert.ToString(item.PPUserName);
                            applicationBasicDetails.ActionDate = Convert.ToDateTime(item.ActionDate);
                            applicationBasicDetails.ApplicationStage = Convert.ToString(item.ActionName);
                            applicationBasicDetails.FullPath = Convert.ToString(item.FullPath);
                            dataList.Add(applicationBasicDetails);
                        }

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

        public async Task<(FinalSubmissionViewModel, int, string, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            string EvaluationFilePath = "";
            FinalSubmissionViewModel finalSubmissionView = new FinalSubmissionViewModel();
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
                        applicationBasicDetails.ProjectName = AppBasicDetailsData.ProjectName;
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
                        applicationBasicDetails.GeologyName_PP = Convert.ToString(AppBasicDetailsData.GeologyName);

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
                        applicationBasicDetails.EAC_Action = Convert.ToInt32(AppBasicDetailsData.EAC_Action);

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

                    var result_ESDBA = await Get_IN_GetEvaluationStageDetailByAppCode(ApplicationCode, UserId, RoleId);//Procedure Name :-SP_IN_EvaluationStageDetail
                    if (result_ESDBA.Item2 == 1)
                    {
                        finalSubmissionView.applicationBasicDetails.evaluationStageDetail = result_ESDBA.Item1 as EvaluationStageDetail;
                    }

                    var result_ESDV = await SP_M_GetEvaluationStageDetailValidate(ApplicationCode, UserId, RoleId);
                    if (result_ESDV.Item2 == 1)
                    {
                        finalSubmissionView.applicationBasicDetails.m_EvaluationStageValidate = result_ESDV.Item1 as M_EvaluationStageValidate;
                    }

                    var result_EOAD = await SP_IN_EvaluationOfficerActionDetails(ApplicationCode, UserId, RoleId);
                    if (result_EOAD.Item2 == 1)
                    {
                        finalSubmissionView.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = result_EOAD.Item1 as List<IN_EvaluationOfficerActionDetails>;
                    }

                    var result = await SP_IN_ApplicationMovementHistory1(ApplicationCode, UserId, RoleId);
                    if (result.Item2 == 1)
                    {
                        finalSubmissionView.applicationBasicDetails.applicationMovementHistory = result.Item1 as ApplicationMovementHistory;
                    }
                    var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(ApplicationCode, "Query");
                    if (result_ApplicationChargeCalculate.Item2 == 1)
                    {
                        finalSubmissionView.applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                    }
                    //var RaiseQueryonSelfInspection = await SP_M_SelfInspectionHead(ApplicationCode, 0, "", "", "", "", true, "All");
                    //if (RaiseQueryonSelfInspection.Item2 == 1)
                    //{
                    //    applicationBasicDetails.RaiseQuerySelfInspection = RaiseQueryonSelfInspection.Item1;
                    //}
                    connection.Close();

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    EvaluationFilePath = parameters.Get<string>("@EvaluationFilePath");
                    return (finalSubmissionView, ReturnValue, ReturnMessage, EvaluationFilePath);

                }
            }
            catch (Exception ex)
            {
                return (finalSubmissionView, 0, ex.Message, "");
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
                    //  var Datas = await connection.QueryMultipleAsync("SP_IN_ApplicationMovementHistory", parameters, commandType: CommandType.StoredProcedure);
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
                return (ObjApplicationMovementHistory, 0, ex.Message);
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

        public async Task<(EvaluationStageDetail, int, string)> Get_IN_GetEvaluationStageDetailByAppCode(long ApplicationCode, int UserId, int RoleId)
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
                return (ObjUsers_Internal, 0, ex.Message);
            }
        }

        public async Task<(EvaluationStageDetail, int, string)> SP_IN_ValidateApplication_EvaluationStage(long ApplicationCode, int UserId, int RoleId)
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
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    //    var Datas = await connection.QueryMultipleAsync("SP_IN_EvaluationStageDetail", parameters, commandType: CommandType.StoredProcedure);

                    var Datas = await connection.QueryAsync<EvaluationStageDetail>("SP_IN_ValidateApplication_EvaluationStage", parameters, commandType: CommandType.StoredProcedure);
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
                return (ObjUsers_Internal, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> d(ApplicationBasicDetails entity)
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
                return (entity, 0, ex.Message);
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
                return (entity, 0, ex.Message);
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
                    // var Datas = await connection.QueryMultipleAsync("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);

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
                return (ObjUsers_Internal, 0, ex.Message);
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
                return (ObjEvaluationOfficerActionDetails, 0, ex.Message);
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
                    parameters.Add("@Geology", entity.evaluationStageDetail.Geology, DbType.Int32);
                    parameters.Add("@CreatedBy", entity.iN_EvaluationOfficerActionDetails.CreatedBy, DbType.Int32);
                    parameters.Add("@DoubleTaxationStatus", entity.DoubleTaxationStatus, DbType.Int32);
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
                return (entity, 0, ex.Message);
            }

        }

        public async Task<(ApplicationBasicDetails, int, string)> SP_IN_RaiseQuery(ApplicationBasicDetails entity)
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
                        @EO_Attachment = DtEOAttachmentDetails.AsTableValuedParameter(),
                    });
                    parameters.Add("@ActionId", entity.iN_EvaluationOfficerActionDetails.ActionStatus, DbType.Int32);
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

        public async Task<(CountApplicationMovementHistory, int, string)> SP_IN_Get_Count_Application_MovementHistory(int UserId, int RoleId, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            CountApplicationMovementHistory ObjCountApplicationMovementHistory = new CountApplicationMovementHistory();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    // var Datas = await connection.QueryMultipleAsync("SP_IN_Get_Count_Application_MovementHistory", parameters, commandType: CommandType.StoredProcedure);
                    var Datas = await connection.QueryAsync<CountApplicationMovementHistory>("SP_IN_Get_Count_Application_MovementHistory", parameters, commandType: CommandType.StoredProcedure);
                    ObjCountApplicationMovementHistory = Datas.FirstOrDefault(); //Datas.Read<CountApplicationMovementHistory>().FirstOrDefault();
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ObjCountApplicationMovementHistory, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjCountApplicationMovementHistory, 0, ex.Message);
            }
        }

        public async Task<(EAC_Details, int, string)> SP_IN_EAC_Initialize(long ApplicationCode, int InternalUser_Id, int ActionId, int CreatedBy)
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
                return (entity, 0, ex.Message);
            }

        }

        public async Task<(EAC_Details, int, string)> sp_SubmitEACDecision(long ApplicationCode, String ObservationEAC, String Revisedreport, Int64 CreatedBy)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            EAC_Details eAC_Details = new EAC_Details();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@CreatedBy", CreatedBy, DbType.Int64);
                    parameters.Add("@strObservationEAC", ObservationEAC, DbType.String);
                    parameters.Add("@strRevisedreport", Revisedreport, DbType.String);

                    parameters.Add("@Query", "UPSERT", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<EAC_Details>("SP_Ex_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure);

                    eAC_Details.ErrorMessage = parameters.Get<string>("@Message");
                    eAC_Details.OutputID = parameters.Get<long>("@OutputID");

                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (eAC_Details, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (eAC_Details, 0, ex.Message);
            }

        }

        public async Task<(Holidays, int, string)> sp_Submit(long ApplicationCode, DateTime datePikById, string TimeslotList, string EmailID, string WebexLink)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Holidays raiseQueryDetail = new Holidays();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@strRemark", WebexLink, DbType.String);
                    parameters.Add("@Query", "UPSERT", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<RaiseQueryDetail>("SP_Ex_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure);

                    //raiseQueryDetail.ErrorMessage = parameters.Get<string>("@Message");
                    //raiseQueryDetail.OutputID = parameters.Get<long>("@OutputID");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (raiseQueryDetail, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (raiseQueryDetail, 0, ex.Message);
            }

        }

        public async Task<IEnumerable<Holidays>> sp_EACTimeSlot()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {

                try
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_TimeSlot", DbType.String);
                    var data = await connection.QueryAsync<Holidays>("sp_EACTimeSlot", parameters, commandType: CommandType.StoredProcedure);

                    List<Holidays> dataList = new List<Holidays>();

                    if (!data.IsNullOrEmpty())
                    {

                        foreach (var item in data)
                        {
                            Holidays rs_rs = new Holidays();
                            rs_rs.TimeSlotID = Convert.ToInt32(item.TimeSlotID);
                            rs_rs.TimeSlot = Convert.ToString(item.TimeSlot);
                            dataList.Add(rs_rs);
                        }

                    }
                    //var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return data.ToList();
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        public async Task<(Attachments, int, string)> sp_EvaluationAttachment(Attachments attachments)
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
                    parameters.Add("@Query", "EVALUATION_ATTACHMENT_INSERT", DbType.String);
                    parameters.Add("@UploadFileId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_EvaluationAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    attachments.AttachmentID = parameters.Get<Int64>("@UploadFileId");
                    connection.Close();
                    return (attachments, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (attachments, 0, ex.Message);
            }
        }

        Task<(Domain.Entities.Internal.EvaluationProcess.EvaluationStageDetail, int, string)> IEvaluationStageDetails.SP_IN_ValidateApplication_EvaluationStage(long ApplicationCode, int UserId, int RoleId)
        {
            throw new NotImplementedException();
        }

        //public Task<(ApplicationBasicDetails, int, string)> SP_IN_EvaluationStageDetail(ApplicationBasicDetails ObjEvaluationStageDetail)
        //{
        //    throw new NotImplementedException();
        //}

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
                return (entity, 0, ex.Message);
            }
        }

        public async Task<(int, string)> CheckApplicationExistsInEAC(long ApplicationCode)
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
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "CheckApplicationExistsInEAC", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + "" + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string)> CheckRestrictionEO_ForceEACProcess(long ApplicationCode)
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
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "CheckRestrictionEO_ForceEACProcess", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + "" + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> CheckDoubleTaxationIsApplicable(long ApplicationCode)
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
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "CheckDoubleTaxationIsApplicable", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + "" + ex.InnerException?.ToString());
            }
        }
       

    }
}
