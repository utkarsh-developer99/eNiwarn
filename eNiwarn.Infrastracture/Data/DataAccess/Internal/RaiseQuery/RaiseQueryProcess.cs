using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.Internal.RaiseQuery;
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
using System.Web.Helpers;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.RaiseQuery
{
    public class RaiseQueryProcess : IRaiseQuery
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public RaiseQueryProcess(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(ApplicationBasicDetails, int, string)> sp_IN_ApplicationFinalSubmissionDetailForm(long ApplicationCode, int UserId, int RoleId)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "GET_APPROVAL_TIME", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryMultipleAsync("SP_IN_RaisedQueryResponseDetail", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);

                    //int ReturnValue = 1;// Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    //string ReturnMessage = parameters.Get<string>("@Message");

                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();



                    if (AppBasicDetailsData != null)
                    {

                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(AppBasicDetailsData.ApplicationNumber);
                        applicationBasicDetails.InternalUserId = Convert.ToString(AppBasicDetailsData.InternalUserId);
                        applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = Datas.Read<IN_EvaluationOfficerActionDetails>().ToList();


                    }



                    applicationBasicDetails.EOAttachment = Datas.Read<EO_AttachmentRemarks>().ToList();


                    var EvaluationOfficerActionDetail = await SP_IN_EvaluationOfficerActionDetails(ApplicationCode, UserId, RoleId);
                    applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = EvaluationOfficerActionDetail.Item1;
                    connection.Close();




                    return (applicationBasicDetails, 1, "");
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<IN_EvaluationOfficerActionDetails>, int, string)> SP_IN_EvaluationOfficerActionDetails(long ApplicationCode, int UserId, int RoleId)
        {
            List<IN_EvaluationOfficerActionDetails> ObjEvaluationOfficerActionDetails = new List<IN_EvaluationOfficerActionDetails>();
            int ReturnValue = 0;
            string ReturnMessage = "";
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
                    //ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    //ReturnMessage = parameters.Get<string>("@Message");
                    ObjEvaluationOfficerActionDetails = Datas.Read<IN_EvaluationOfficerActionDetails>().ToList();
                    connection.Close();

                }

            }
            catch (Exception ex)
            {
                ReturnValue = 0;
                ReturnMessage = ex.Message + " " + ex.InnerException?.ToString();
            }
            return (ObjEvaluationOfficerActionDetails, ReturnValue, ReturnMessage);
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
        public async Task<IEnumerable<ApplicationBasicDetails>> sp_IN_ApplicationBasicDetailsForm(int UserId, int RoleId, int ActionId)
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
                    parameters.Add("Query", "SELECT_LIST_RAISEQUERY", DbType.String);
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
        public async Task<ApplicationBasicDetails> SP_IN_RaiseQuery(ApplicationBasicDetails entity)
        {
            try
            {
                DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable(entity.EOAttachment);
                DtEOAttachmentDetails.Columns.Remove("JsonData");
                DtEOAttachmentDetails.Columns.Remove("FileAttName");
                DtEOAttachmentDetails.Columns.Remove("StateCode");

                string SelfInspJsonData = JsonConvert.SerializeObject(entity.RaiseQuerySelfInspection);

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
                    parameters.Add("@SelfInspJsonData", SelfInspJsonData);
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

        public async Task<ApplicationBasicDetails> SP_IN_ApplicationMovementHistory(ApplicationBasicDetails entity, int InternalUser_Id, string SystemIP)
        {
            try
            {
                DataTable DtEOAttachmentDetails = GenericListToDataTableConverter.ConvertToDataTable(entity.EOAttachment);
                DtEOAttachmentDetails.Columns.Remove("JsonData");
                DtEOAttachmentDetails.Columns.Remove("FileAttName");
                DtEOAttachmentDetails.Columns.Remove("StateCode");

                string SelfInspJsonData = JsonConvert.SerializeObject(entity.RaiseQuerySelfInspection);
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
                    // parameters.Add("@InternalUserID", InternalUser_Id, DbType.Int32);
                    parameters.Add("@StageID", entity.iN_EvaluationOfficerActionDetails.StageID, DbType.Int32);
                    parameters.Add("@NotingOfficer", entity.iN_EvaluationOfficerActionDetails.NotingOfficer, DbType.String);
                    parameters.Add("@SelfInspJsonData", SelfInspJsonData);
                    parameters.Add("@CreatedBy", entity.iN_EvaluationOfficerActionDetails.CreatedBy, DbType.Int32);
                    parameters.Add("@ToUserID", InternalUser_Id, DbType.Int32);
                    parameters.Add("@SystemIP", SystemIP, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DATA_UPSERT", DbType.String);
                    await connection.ExecuteAsync(sql: "SP_IN_ApplicationMovementHistory_New", param: parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                entity.ErrorMessage = ex.Message + " " + ex.InnerException?.ToString();
                entity.OutputID = 0;
            }
            return entity;
        }

        public async Task<ApplicationBasicDetails> SP_IN_EvaluationStageDetail(ApplicationBasicDetails entity)
        {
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
                    parameters.Add("@Geology", null, DbType.String);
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
                    connection.Close();
                }

            }
            catch (Exception ex)
            {

                throw;
            }
            return entity;

        }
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
        }

        public async Task<FinalSubmissionViewModel> sp_IN_ApplicationFinalSubmissionDetailFormForRaiseQuery(long ApplicationCode, int UserId, int RoleId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, DbType.Int64);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "GET_APPROVAL_TIME", DbType.String);
                    var Datas = await connection.QueryMultipleAsync("SP_IN_RaisedQueryResponseDetail", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    FinalSubmissionViewModel finalSubmissionView = new FinalSubmissionViewModel();

                    // finalSubmissionView.applicationBasicDetails = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                    var AppBasicDetailsData = Datas.Read().FirstOrDefault();

                    ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();


                    if (AppBasicDetailsData != null)
                    {

                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.ApplicationNumber = Convert.ToString(AppBasicDetailsData.ApplicationNumber);
                        applicationBasicDetails.InternalUserId = Convert.ToString(AppBasicDetailsData.InternalUserId);
                        applicationBasicDetails.ApplicationPurposeCode = AppBasicDetailsData.ApplicationPurposeCode;

                    }

                    finalSubmissionView.applicationBasicDetails = applicationBasicDetails;

                    finalSubmissionView.applicationBasicDetails.EOAttachment = Datas.Read<EO_AttachmentRemarks>().ToList();
                    var OfficerActionDetail = Datas.Read().ToList().OrderByDescending(x => x.QueryRaiseDate).Where(x => x.QueryResponse != null).FirstOrDefault();
                    // var OfficerActionDetail =Datas.Read().FirstOrDefault();
                    IN_EvaluationOfficerActionDetails ObjOfficerActionDetail = new IN_EvaluationOfficerActionDetails();
                    //ObjOfficerActionDetail.ActionComment = OfficerActionDetail.ActionComment;
                    ObjOfficerActionDetail.NotingOfficer = OfficerActionDetail.NotingOfficer;
                    ObjOfficerActionDetail.QueryResponse = OfficerActionDetail.QueryResponse;
                    ObjOfficerActionDetail.QueryResponseByOfficer = OfficerActionDetail.QueryResponseByOfficer;
                    ObjOfficerActionDetail.ApplicationCode = OfficerActionDetail.ApplicationCode;

                    finalSubmissionView.applicationBasicDetails.iN_EvaluationOfficerActionDetails = ObjOfficerActionDetail;
                    var aaa = await SP_IN_EvaluationOfficerActionDetails(ApplicationCode, UserId, RoleId);
                    finalSubmissionView.applicationBasicDetails.iN_EvaluationOfficerActionDetailsS = aaa.Item1;


                    connection.Close();
                    return finalSubmissionView;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(List<Domain.Entities.Report.RaiseQueryReport>, int, string)> GetRaiseQueryReportByAppCode(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Report.RaiseQueryReport> ListOfData = new List<Domain.Entities.Report.RaiseQueryReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetRaiseQueryReportByAppCode", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    if (data != null)
                    {
                        ListOfData = data.AsEnumerable()
                          .Select(item => new eNiwarn.Domain.Entities.Report.RaiseQueryReport
                          {
                              PId = item.PId,
                              ApplicationCode = item.ApplicationCode,
                              AppMovementHistoryID = item.AppMovementHistoryID,
                              QueryDate = item.QueryDate,
                              ResponseDate = item.ResponseDate,
                              EOActionDate = item.EOActionDate,
                              CID = Convert.ToInt64(item.CID),
                              QueryType = item.QueryType,
                              QueryRemarks = item.QueryRemarks,
                              AttachmentName = item.AttachmentName,
                              OldFile = item.OldFile,
                              QueryResponse = item.QueryResponse,
                              NewAttachmentName = item.NewAttachmentName,
                              NewFile = item.NewFile,
                              EoRemarks = item.EoRemarks,
                              EoAction = item.EoAction
                          }).ToList();
                    }
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                ReturnMessage = ex.Message + " " + ex.InnerException;
                ReturnValue = 0;
                return (ListOfData, ReturnValue, ReturnMessage);
            }
        }
    }
}
