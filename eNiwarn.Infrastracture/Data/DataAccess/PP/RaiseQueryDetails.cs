
using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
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
using System.Web.Mvc;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class RaiseQueryDetails : IRaiseQueryDetail
    {
        private readonly DapperApplicationContext _dapperApplicationContext;

        public RaiseQueryDetails(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<RaiseQueryDetail>, int, string)> SP_IN_RaisedQueryResponse(long userID)
        {
            List<RaiseQueryDetail> ObjRaiseQueryDetail = new List<RaiseQueryDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", userID, DbType.Int64);
                    parameters.Add("@Query", "EOTOPP", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryAsync("SP_IN_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure);

                    if (!Datas.IsNullOrEmpty())
                    {
                        foreach (var item in Datas)
                        {
                            RaiseQueryDetail raiseQueryDetail = new RaiseQueryDetail();
                            raiseQueryDetail.ApplicationCode = item.ApplicationCode;
                            raiseQueryDetail.UserID = Convert.ToInt64(item.UserID);
                            raiseQueryDetail.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            raiseQueryDetail.ProjectName = Convert.ToString(item.ProjectName);
                            raiseQueryDetail.ReceiptDate = Convert.ToDateTime(item.ReceiptDate);

                            raiseQueryDetail.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
                            raiseQueryDetail.AppPurposeDesc = Convert.ToString(item.AppPurposeDesc);
                            ObjRaiseQueryDetail.Add(raiseQueryDetail);
                        }
                    }
                    string ErrorMessage = parameters.Get<string>("@Message");
                    Int64 OutputID = parameters.Get<long>("@OutputID");


                    connection.Close();
                    return (ObjRaiseQueryDetail, Convert.ToInt32(OutputID), ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjRaiseQueryDetail, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<Holidays>, int, string)> HolidayDetails()
        {
            List<Holidays> dataList = new List<Holidays>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_AppCode", DbType.String);
                    var data = await connection.QueryAsync<Holidays>("sp_Holidays", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        //foreach (var item in data)
                        //{
                        //    Holidays rs_rs = new Holidays();
                        //    rs_rs.Date = Convert.ToDateTime(item.Date);
                        //    dataList.Add(rs_rs);
                        //} 
                    }
                    //var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data.ToList(), 1, "Success");
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<EO_AttachmentRemarks>, int, string, int)> SP_IN_RaisedQueryResponse1(long ApplicationCode, string ApplicationNumber)
        {
            int StateCode = 0;
            string NewFilePath = "";
            List<EO_AttachmentRemarks> dataList = new List<EO_AttachmentRemarks>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "GET_EXTERNAL_RAISEQUERY", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@StateCode", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    var Datas = await connection.QueryAsync("SP_IN_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    if (!Datas.IsNullOrEmpty())
                    {
                        foreach (var item in Datas)
                        {
                            EO_AttachmentRemarks rs_rs = new EO_AttachmentRemarks();
                            rs_rs.ApplicationCode = item.ApplicationCode;
                            rs_rs.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            rs_rs.QueryStatus = Convert.ToBoolean(item.QueryStatus);
                            rs_rs.AttachmentName = item.AttachmentName;
                            rs_rs.FilePath = item.FilePath;
                            rs_rs.NewFilePath = item.OldFilePath;
                            rs_rs.EO_IsRaisedQuery = Convert.ToBoolean(item.EO_IsRaisedQuery);
                            rs_rs.AttachmentID = item.AttachmentID;
                            rs_rs.EO_Remarks = item.EO_Remarks;
                            rs_rs.QueryRemarks = item.Remark;
                            rs_rs.QueryResponse = item.QueryResponse;
                            rs_rs.AttachmentTypeCode = item.AttachmentTypeCode;
                            rs_rs.RequiredFeild = item.RequiredFeild;
                            rs_rs.MaxSize_MB = item.MaxSize_MB;
                            dataList.Add(rs_rs);
                        }

                    }
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    StateCode = parameters.Get<Int32>("@StateCode");
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage, StateCode);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message, 0);
            }
        }
        public async Task<(IEnumerable<RaiseQueryDetail>, int, string)> sp_Pp_ApplicationsAttachmentForm1(long ApplicationCode, string ApplicationNumber)
        {
            List<RaiseQueryDetail> ListofData = new List<RaiseQueryDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_AppCode", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<RaiseQueryDetail>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (data.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListofData.ToList(), 0, ex.Message);
            }
        }
        public async Task<(int, string)> sp_Pp_ApplicationsAttachmentForm(Attachments entity)
        {
            List<RaiseQueryDetail> ListData = new List<RaiseQueryDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longAttachmentID", entity.AttachmentID, DbType.Int64);
                    parameters.Add("@longApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@strAttachmentTypeCode", entity.AttachmentTypeCode, DbType.String);
                    parameters.Add("@strFileName", entity.NewFileName, DbType.String);
                    parameters.Add("@strRemark", entity.Remark, DbType.String);

                    //parameters.Add("@strFilePath", entity.FilePath, DbType.String);
                    parameters.Add("@bitIsActive", true, DbType.Byte);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA_RAISEQUERY", DbType.String);

                    parameters.Add("@FileDrive", entity.uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", entity.uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", entity.uploadFile.FileType, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    //   var data = await connection.QueryAsync<RaiseQueryDetail>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure); 
                    var data = await connection.QueryAsync("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                    string ErrorMessage = parameters.Get<string>("@Message");
                    int OutputID = parameters.Get<int>("@OutputID");
                    connection.Close();
                    return (OutputID, ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }

        }
        //public async Task UpdateAsyncRemarksAttachmentID(Attachments entityToUpdate)
        //{
        //    try
        //    {
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();

        //            var parameters = new DynamicParameters();

        //            parameters.Add("@bigintApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
        //            parameters.Add("@intAttachmentID", entityToUpdate.AttachmentID, DbType.Int32);
        //            parameters.Add("@strRemark", entityToUpdate.Remark, DbType.String);

        //            parameters.Add("@Query", "ATTACHMENTID_REMARKS_UPDATE_DATA", DbType.String);

        //            parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
        //            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);


        //            await connection.ExecuteAsync("SP_Ex_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure);

        //            entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
        //            entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
        //            connection.Close();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        public async Task<(RaiseQueryDetail, int, string)> SP_Ex_RaisedQueryResponse(long ApplicationCode, string Remarks, Int64 CreatedBy)
        {
            RaiseQueryDetail raiseQueryDetail = new RaiseQueryDetail();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@bigintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@strRemark", Remarks, DbType.String);
                    parameters.Add("@CreatedBy", CreatedBy, DbType.Int64);
                    parameters.Add("@Query", "UPSERT", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    //var data = await connection.QueryMultipleAsync<RaiseQueryDetail>("SP_Ex_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure);
                    await connection.ExecuteAsync(sql: "SP_Ex_RaisedQueryResponse", param: parameters, commandType: CommandType.StoredProcedure);
                    raiseQueryDetail.ErrorMessage = parameters.Get<string>("@Message");
                    raiseQueryDetail.OutputID = parameters.Get<long>("@OutputID");
                    return (raiseQueryDetail, Convert.ToInt32(raiseQueryDetail.OutputID), raiseQueryDetail.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (raiseQueryDetail, 0, ex.Message);
            }
        }

        public async Task<(int, int, int)> Schedule_EAC_For_PP_COUNT(int UserID)
        {
            int EvalutionOfficerRaisedQueryCount = 0;
            int EacScheduleStatusCount = 0;
            int EacReviceReportCount = 0;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", UserID, DbType.Int64);
                    parameters.Add("@EvalutionOfficerRaisedQueryCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@EacScheduleStatusCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@EacReviceReportCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    var data = await connection.ExecuteAsync("Schedule_EAC_For_PP_COUNT", parameters, commandType: CommandType.StoredProcedure);
                    EvalutionOfficerRaisedQueryCount = parameters.Get<int?>("@EvalutionOfficerRaisedQueryCount") ?? 0;
                    EacScheduleStatusCount = parameters.Get<int?>("@EacScheduleStatusCount") ?? 0;
                    EacReviceReportCount = parameters.Get<int?>("@EacReviceReportCount") ?? 0;

                }
                return (EvalutionOfficerRaisedQueryCount, EacScheduleStatusCount, EacReviceReportCount);
            }
            catch (Exception ex)
            {
                return (0, 0, 0);

            }
        }

        public async Task<(List<Domain.Entities.Common.SelfCompliance.RaiseQuerySelfInspection>, int, string)> GetRaiseQuerySelfInspection(long ApplicationCode, int UserID)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Common.SelfCompliance.RaiseQuerySelfInspection> ListOfData = new List<Domain.Entities.Common.SelfCompliance.RaiseQuerySelfInspection>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@UserID", UserID);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync("GetRaiseQuerySelfInspection", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    if (!Datas.IsNullOrEmpty())
                    {
                        ListOfData = Datas.AsEnumerable()
                             .Select(row => new Domain.Entities.Common.SelfCompliance.RaiseQuerySelfInspection
                             {
                                 RaiseQuerySelfInspectionId = row.RaiseQuerySelfInspectionId,
                                 ApplicationCode = row.ApplicationCode,
                                 SelfInspectionHeadId = row.SelfInspectionHeadId,
                                 Name = row.Name,
                                 Description = row.Description,
                                 ActionName = row.ActionName,
                                 ControllerName = row.ControllerName,
                                 QueryRemarks = row.QueryRemarks,
                                 QueryRaisedBy = row.QueryRaisedBy,
                                 QueryRaiseDate = row.QueryRaiseDate,
                                 QueryResponseByPP = row.QueryResponseByPP,
                                 ResponseRemarks = row.ResponseRemarks,
                                 ResponseDate = row.ResponseDate,
                                 EO_IsRaisedQueryVerified = row.EO_IsRaisedQueryVerified,
                                 EO_IsRaisedQuery = row.EO_IsRaisedQuery,
                                 IsActive = row.IsActive,
                                 CreatedBy = row.CreatedBy,
                                 CreatedOn = row.CreatedOn,
                                 ModifiedBy = row.ModifiedBy,
                                 ModifiedOn = row.ModifiedOn,
                                 RefAppCode = row.RefAppCode,
                                 RefNOCNumber= row.RefNOCNumber,
                                 QueryRaisedByEmail=row.QueryRaisedByEmail,
                                 QueryRaisedByName=row.QueryRaisedByName,
                                 QueryResponseByPPEmail=row.QueryResponseByPPEmail,
                                 QueryResponseByPPName=row.QueryResponseByPPName,
                             }).ToList();

                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

		public async Task<(IEnumerable<RaiseQueryDetail>, int, string)> SP_RaiseQueryApplicationdetail(long ApplicationCode)
		{
			List<RaiseQueryDetail> ObjRaiseQueryDetail = new List<RaiseQueryDetail>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
					parameters.Add("@Query", "GETAPLLICATIONDETAIL", DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var Datas = await connection.QueryAsync("SP_IN_RaisedQueryResponse", parameters, commandType: CommandType.StoredProcedure);

					if (!Datas.IsNullOrEmpty())
					{
						foreach (var item in Datas)
						{
							RaiseQueryDetail raiseQueryDetail = new RaiseQueryDetail();
							raiseQueryDetail.ApplicationCode = item.ApplicationCode;
							raiseQueryDetail.ApplicationNumber = item.ApplicationNumber;
							raiseQueryDetail.AppTypeDesc = item.AppTypeDesc;
							raiseQueryDetail.AppSubTypeName = item.AppSubTypeName;
							raiseQueryDetail.AppPurposeDesc = item.AppPurposeDesc;
							raiseQueryDetail.AreaTypeCatDesc = item.AreaTypeCatDesc;
							raiseQueryDetail.WaterQualityDesc = item.WaterQualityDesc;
							raiseQueryDetail.MSMETypeDesc = item.MSMETypeDesc;
							raiseQueryDetail.GeologyName_PP = item.Geology; 
							raiseQueryDetail.QuantumKLD = item.QuantumKLD;
							raiseQueryDetail.QuantumKLY = item.QuantumKLY;
                            raiseQueryDetail.isWetLandArea =Convert.ToChar(item.isWetLandArea);
							raiseQueryDetail.DewateringUse =item.DewateringUse;
							raiseQueryDetail.DrinkingDomesticUse = item.DrinkingDomesticUse;
							raiseQueryDetail.CommercialUse = item.CommercialUse;
                            raiseQueryDetail.WeatherGWUtilizationDesc = item.WeatherGWUtilizationDesc;
							//raiseQueryDetail.AppSubTypeCode = Convert.ToInt64(item.AppSubTypeCode);
							//raiseQueryDetail.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
							//raiseQueryDetail.ProjectName = Convert.ToString(item.ProjectName);
							//raiseQueryDetail.ReceiptDate = Convert.ToDateTime(item.ReceiptDate);

							//raiseQueryDetail.AppTypeDesc = Convert.ToString(item.AppTypeDesc);
							//raiseQueryDetail.AppPurposeDesc = Convert.ToString(item.AppPurposeDesc);
							ObjRaiseQueryDetail.Add(raiseQueryDetail);
						}
					}
					string ErrorMessage = parameters.Get<string>("@Message");
					Int64 OutputID = parameters.Get<long>("@OutputID");


					connection.Close();
					return (ObjRaiseQueryDetail, Convert.ToInt32(OutputID), ErrorMessage);
				}
			}
			catch (Exception ex)
			{
				return (ObjRaiseQueryDetail, 0, ex.Message);
			}
		}
        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> RaiseQueryAtPPList(long userID)
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", userID, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_REPORT_LIST_BY_USER", DbType.String);

                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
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
                            applicationBasicDetails.IsRaisedQuery = item.IsRaisedQuery;
                            applicationBasicDetails.EAC_Details.IsEAC_Schedule = item.IsEAC_Schedule;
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
    }
}
