using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.SelfCompliance;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.PP.SelfCompliance;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP.SelfCompliance
{
    public class SelfInspection : ISelfInspection
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public SelfInspection(DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails>, int, string)> GetListForInspection(int UserId)
        {
            List<eNiwarn.Domain.Entities.PP.ApplicationBasicDetails> ListOfData = new List<Domain.Entities.PP.ApplicationBasicDetails>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", 0);
                    parameters.Add("@LoggedInUserId", UserId);
                    parameters.Add("@Query", "LIST_FOR_INSPECTION");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("GetListForInspection", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(item => new eNiwarn.Domain.Entities.PP.ApplicationBasicDetails
                            {
                                ApplicationCode = item.ApplicationCode,
                                UserID = item.UserID,
                                RefAppCode = item.RefAppCode,
                                RefNOCNumber = item.RefNOCNumber,
                                RenewalAppCode = item.RenewalAppCode,
                                CompanyNameCode = Convert.ToInt32(item.CompanyNameCode),
                                ApplicationPurposeCode = item.ApplicationPurposeCode,
                                ApplicationTypeCode = item.ApplicationTypeCode,
                                ApplicationTypeCatCode = item.ApplicationTypeCatCode,
                                AppSubTypeCode = (item.AppSubTypeCode == null ? 0 : item.AppSubTypeCode),
                                WaterQualityTypeCode = (item.WaterQualityTypeCode == null ? 0 : item.WaterQualityTypeCode),
                                ProjectName = item.ProjectName,
                                AreaTypeCatCode = item.AreaTypeCatCode == null ? 0 : item.AreaTypeCatCode,
                                AreaTypeCode = item.AreaTypeCode == null ? 0 : item.AreaTypeCode,
                                Address = item.Address,
                                StateCode = item.StateCode,
                                DistrictCode = item.DistrictCode,
                                NocNumber = item.NOCNumber,
                                SubmittedDate = item.SubmittedDate,
                                NOC_ValidUpto = item.NOC_ValidUpto,
                                ApplicationNumber = item.ApplicationNumber,
                                 ApplicationStatus = item.ApplicationStatus,
                                CreatedBy = (long)(item.CreatedBy),
                                CreatedOn = item.CreatedOn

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
        // For Inspection 
        public async Task<(List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail>, int, string)> GetApplicationDetailForInspection(int userID, long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail> ListOfData = new List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode);
                    parameters.Add("@LoggedInUserId", userID);
                    parameters.Add("@Query", "GET_APLICATION_DETAILS_FOR_INSPECTION_BY_CODE");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetListForInspection", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail
                            {
                                SelfComplianceID = row.SelfComplianceID,
                                AppCode = row.ApplicationCode,
                                ApplicationNumber = row.ApplicationNumber,
                                NOCNumber = row.NOCNumber,
                                NOCStartDate = row.NOCStartDate,
                                NOCEndDate = row.NOCEndDate,
                                ProjectName = row.ProjectName,
                                ApplicationTypeCode = row.ApplicationTypeCode,
                                ApplicationTypeName = row.ApplicationTypeName,
                                AppSubTypeCode = row.AppSubTypeCode,
                                AppSubTypeName = row.AppSubTypeName,
                                QuantumTotalPerDay = row.QuantumTotalPerDay,
                                AnnualQuantum = row.AnnualQuantum,
                                ProposedGWStructureCount = row.ProposedGWStructureCount,
                                ExistingGWStructureCount = row.ExistingGWStructureCount,

                                WFMInstalled = row.WFMInstalled,

                                WhetherWFMInstalled = (row.WFMInstalled == null) ? null : (row.WFMInstalled == true) ? "Y" : "N",
                                WFMInstalledNos = row.WFMInstalledNos,
                                WFMRemarks = row.WFMRemarks,
                                WFMOutletTypeCode = row.WFMOutletTypeCode,
                                WFMOutletType = row.WFMOutletType,

                                GWAbstractionStructuresNos = row.GWAbstractionStructuresNos,
                                ProposedStructureNos = row.ProposedStructureNos,
                                ExistingStructuresNos = row.ExistingStructuresNos,
                                CommonOutletValue = row.CommonOutletValue,
                                StateCode = row.StateCode,
                                QuantumKLD_abstraction = row.QuantumKLD_abstraction,
                                QuantumKLY_abstraction = row.QuantumKLY_abstraction,
                                QuantumKLD_dewatering = row.QuantumKLD_dewatering,
                                QuantumKLY_dewatering = row.QuantumKLY_dewatering,
                                QuantumKLD_Total = row.QuantumKLD_Total,
                                QuantumKLY_Total = row.QuantumKLY_Total,

                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                IsNoCap = row.IsNoCap,
                                NocapApplicationCode = row.NocapApplicationCode,
                                AreaTypeCatCode = row.AreaTypeCatCode,
                                AreaTypeCatDesc = row.AreaTypeCatDesc,
                                // ModifiedBy = row.ModifiedBy,
                                //  ModifiedOn = row.ModifiedOn
                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());

            }
        }

        public async Task<(Domain.Entities.PP.SelfCompliance.SelfInspection, int, string)> GetSelfInspection(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.SelfInspection> ListOfData = new List<Domain.Entities.PP.SelfCompliance.SelfInspection>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetSelfInspection", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.SelfCompliance.SelfInspection
                            {
                                SelfInspectionID = row.SelfInspectionID,
                                SelfComplianceID = row.SelfComplianceID,
                                AppCode = row.AppCode,
                                VerifyData = row.VerifyData,
                                DateOfInspection = row.DateOfInspection,
                                DailyGWAbstrationQuantum = row.DailyGWAbstrationQuantum,
                                DailyGWDewateringQuantum = row.DailyGWDewateringQuantum,
                                DailyGWQuantumTotal = row.DailyGWQuantumTotal,
                                AnnualGWAbstrationQuantum = row.AnnualGWAbstrationQuantum,
                                AnnualGWDewateringQuantum = row.AnnualGWDewateringQuantum,
                                AnnualGWQuantumTotal = row.AnnualGWQuantumTotal,
                                InspNoOfStructures = row.InspNoOfStructures,
                                WFMOutletTypeCode = row.WFMOutletTypeCode,
                                CommonOutletValue = row.CommonOutletValue,
                                WFMInstalled = row.WFMInstalled,
                                WFMInstalledNos = row.WFMInstalledNos,
                                PZ_isConstructed_String = row.PZ_isConstructed_String,
                                PZ_isConstructed = row.PZ_isConstructed,
                                PZ_NoOfStructures = row.PZ_NoOfStructures,
                                PZ_Remarks = row.PZ_Remarks,
                                AddlKeyWells_isConstructed = row.AddlKeyWells_isConstructed,
                                AddlKeyWell_NoOfStructures = row.AddlKeyWell_NoOfStructures,
                                AddlKeyWells_Remarks = row.AddlKeyWells_Remarks,
                                WQIsOk = row.WQIsOk,
                                WaterQualityType = row.WaterQualityType,
                                WQNoOfSample = row.WQNoOfSample,
                                WQAttacmentFilePath = row.WQAttacmentFilePath,
                                WQRemarks = row.WQRemarks,
                                WQAnalysedByGov_Mine = row.WQAnalysedByGov_Mine,
                                NoOfSample_Mine = row.NoOfSample_Mine,
                                AttacmentFile_Mine_Path = row.AttacmentFile_Mine_Path,
                                Remarks_Mine = row.Remarks_Mine,
                                FLMeter_isCalibrated = row.FLMeter_isCalibrated,
                                FLMeter_CalibrationDate = row.FLMeter_CalibrationDate,
                                FLMeter_CalibrationCertFilePath = row.FLMeter_CalibrationCertFilePath,
                                FLMeter_Remarks = row.FLMeter_Remarks,
                                ARRWH_isImplemented = row.ARRWH_isImplemented,
                                ARRWH_ReportFilePath = row.ARRWH_ReportFilePath,
                                ARRWH_PhotoFilePath = row.ARRWH_PhotoFilePath,
                                ARRWH_PhotoFile_Latitude = row.ARRWH_PhotoFile_Latitude,
                                ARRWH_PhotoFile_Longitude = row.ARRWH_PhotoFile_Longitude,
                                ARRWH_Remarks = row.ARRWH_Remarks,
                                STP_isInstalled = row.STP_isInstalled,
                                STP_PhotoFilePath = row.STP_PhotoFilePath,
                                STP_PhotoFile_Latitude = row.STP_PhotoFile_Latitude,
                                STP_PhotoFile_Longitude = row.STP_PhotoFile_Longitude,
                                STP_Remarks = row.STP_Remarks,
                                ETP_isInstalled = row.ETP_isInstalled,
                                ETP_PhotoFilePath = row.ETP_PhotoFilePath,
                                ETP_Photo_Latitude = row.ETP_Photo_Latitude,
                                ETP_Photo_Longitude = row.ETP_Photo_Longitude,
                                ETP_Remarks = row.ETP_Remarks,
                                WAuditReportIsSubmitted = row.WAuditReportIsSubmitted,
                                WAuditAttachmentFileData = row.WAuditAttachmentFileData,
                                WaterAudit_ReductionPercentage = row.WaterAudit_ReductionPercentage,
                                WaterAudit_KLD = row.WaterAudit_KLD,
                                WaterAudit_KLY = row.WaterAudit_KLY,
                                WaterAudit_Remarks = row.WaterAudit_Remarks,
                                TreatedWaterIsUsed = row.TreatedWaterIsUsed,
                                IsCheckboxChecked = Convert.ToBoolean(row.IsCheckboxChecked),
                                OtherAttachmentFileData = row.OtherAttachmentFileData,
                                OtherRemarks = row.OtherRemarks,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn,
                                StateCode = row.StateCode,
                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (ListOfData.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string, Guid)> UpsertSelfInspection(Domain.Entities.PP.SelfCompliance.SelfInspection objData)
        { 
            Int64 ReturnAppCode = 0;
            Guid ReturnGuid = new Guid();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                var format = "dd/MM/yyyy"; // your datetime format
                var dateTimeConverter = new IsoDateTimeConverter { DateTimeFormat = format };
                List<ExcessQuantumWDByAppCode> newList = new List<ExcessQuantumWDByAppCode>();
                if (objData.ExcessQuantuamJson != null && objData.ExcessQuantuamJson != "")
                {
                    var RemarkData = JsonConvert.DeserializeObject<List<ExcessQuantumWDByAppCode>>(objData.ExcessQuantuamJson, dateTimeConverter);
                    newList = RemarkData.Where(x => x.ExcessQuantumKLD != 0 && x.NoOfDays != 0).ToList();
                }
                DataTable DtExcessQuantumWDDetail = GenericListToDataTableConverter.ConvertToDataTable<ExcessQuantumWDByAppCode>(newList);
                DtExcessQuantumWDDetail.Columns.Remove("ApplyedValidDays");
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @UT_SelfInsp_ExcessQuantum_WDDetails = DtExcessQuantumWDDetail.AsTableValuedParameter(),
                    });
                    parameters.Add("@SelfInspectionID", objData.SelfInspectionID);
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@AppCode", objData.AppCode);
                    parameters.Add("@VerifyData", objData.VerifyData);
                    parameters.Add("@DateOfInspection", objData.DateOfInspection);
                    parameters.Add("@DailyGWAbstrationQuantum", objData.DailyGWAbstrationQuantum);
                    parameters.Add("@DailyGWDewateringQuantum", objData.DailyGWDewateringQuantum);
                    parameters.Add("@DailyGWQuantumTotal", objData.DailyGWQuantumTotal);
                    parameters.Add("@AnnualGWAbstrationQuantum", objData.AnnualGWAbstrationQuantum);
                    parameters.Add("@AnnualGWDewateringQuantum", objData.AnnualGWDewateringQuantum);
                    parameters.Add("@AnnualGWQuantumTotal", objData.AnnualGWQuantumTotal);
                    parameters.Add("@InspNoOfStructures", objData.InspNoOfStructures);
                    parameters.Add("@WFMOutletTypeCode", objData.WFMOutletTypeCode);
                    parameters.Add("@CommonOutletValue", objData.CommonOutletValue);
                    parameters.Add("@WFMInstalled", objData.WFMInstalled);
                    parameters.Add("@WFMInstalledNos", objData.WFMInstalledNos);
                    parameters.Add("@RaiseQuerySelfInspectionId", objData.RaiseQuerySelfInspectionId);
                    parameters.Add("@RaiseQueryResponse", objData.RaiseQueryResponse);
                    parameters.Add("@CreatedBy", objData.CreatedBy);
                    parameters.Add("@ReturnGuid", dbType: DbType.Guid, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertSelfInspection", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnGuid = parameters.Get<Guid>("@ReturnGuid");
                    return (ReturnValue, ReturnMessage, ReturnGuid);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString(), ReturnGuid);
            }
        }
        public async Task<(int, string)> UpsertSelfInspection_WellMonitor(Domain.Entities.PP.SelfCompliance.SelfInspection objData, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                DataTable UT_SelfCom_PZDetails = GenericListToDataTableConverter.ConvertToDataTable<Domain.Entities.PP.SelfCompliance.SelfCompPZDetails>(objData.ListPZDetails);
                UT_SelfCom_PZDetails.Columns.Remove("Row_No");
                UT_SelfCom_PZDetails.Columns.Remove("DwlrIsInstalled_String");
                UT_SelfCom_PZDetails.Columns.Remove("InspectionDate");
                UT_SelfCom_PZDetails.Columns.Remove("MonitoringStructureTypeName");
                DataTable UT_SelfCom_KWDetails = GenericListToDataTableConverter.ConvertToDataTable<Domain.Entities.PP.SelfCompliance.SelfCompKeyWellDetail>(objData.ListKWDetail);
                UT_SelfCom_KWDetails.Columns.Remove("Row_No");
                UT_SelfCom_KWDetails.Columns.Remove("InspectionDate");
                UT_SelfCom_KWDetails.Columns.Remove("MonitoringStructureTypeName");
                UT_SelfCom_KWDetails.Columns.Remove("MonitoringType");
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfCompliancePart2ID", objData.SelfCompliancePart2ID);
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@SelfInspectionID", objData.SelfInspectionID);
                    parameters.Add("@AppCode", objData.AppCode, DbType.Int64);


                    parameters.Add("@PZ_isConstructed_Part2", objData.PZ_isConstructed);
                    parameters.Add("@PZ_NoOfStructures_Part2", objData.PZ_NoOfStructures);
                    parameters.Add("@PZ_Remarks_Part2", objData.PZ_Remarks);
                    objData.AddlKeyWells_isConstructed = (objData.AddlKeyWells_isConstructed_String == "Y") ? true : false;
                    parameters.Add("@AddlKeyWells_isConstructed_Part2", objData.AddlKeyWells_isConstructed);
                    parameters.Add("@AddlKeyWell_NoOfStructures_Part2", objData.AddlKeyWell_NoOfStructures);
                    parameters.Add("@AddlKeyWells_Remarks_Part2", objData.AddlKeyWells_Remarks);
                    parameters.Add("@UT_SelfCom_PZDetails", UT_SelfCom_PZDetails.AsTableValuedParameter());
                    parameters.Add("@UT_SelfCom_KWDetails", UT_SelfCom_KWDetails.AsTableValuedParameter());

                    objData.WQIsOk = (objData.WaterQuality == "Y") ? true : false;
                    parameters.Add("@WQIsOk", objData.WQIsOk);
                    parameters.Add("@WaterQualityType", objData.WaterQualityType);
                    parameters.Add("@WQNoOfSample", objData.WQNoOfSample);
                    parameters.Add("@WQAttacmentFilePath", objData.WQAttacmentFilePath);
                    parameters.Add("@WQRemarks", objData.WQRemarks);
                    objData.WQAnalysedByGov_Mine = (objData.WQAnalysedByGovString_Mine == "Y") ? true : false;
                    parameters.Add("@WQAnalysedByGov_Mine", objData.WQAnalysedByGov_Mine);
                    parameters.Add("@NoOfSample_Mine", objData.NoOfSample_Mine);
                    parameters.Add("@AttacmentFile_Mine_Path", objData.AttacmentFile_Mine_Path);
                    parameters.Add("@Remarks_Mine", objData.Remarks_Mine);

                    objData.FLMeter_isCalibrated = (objData.FLMeter_isCalibrated_Insp == "Y") ? true : false;
                    parameters.Add("@FLMeter_isCalibrated_Part2", objData.FLMeter_isCalibrated);
                    parameters.Add("@FLMeter_CalibrationDate_Part2", objData.FLMeter_CalibrationDate);
                    parameters.Add("@FLMeter_CalibrationCertFilePath_Part2", objData.FLMeter_CalibrationCertFilePath);
                    parameters.Add("@FLMeter_Remarks_Part2", objData.FLMeter_Remarks);

                    objData.ARRWH_isImplemented = (objData.ARRWH_isImplemented_Insp == "Y") ? true : false;
                    parameters.Add("@ARRWH_isImplemented_Part2", objData.ARRWH_isImplemented);
                    parameters.Add("@ARRWH_ReportFilePath_Part2", objData.ARRWH_ReportFilePath);
                    parameters.Add("@ARRWH_PhotoFilePath_Part2", objData.ARRWH_PhotoFilePath);
                    parameters.Add("@ARRWH_PhotoFile_Latitude", objData.ARRWH_PhotoFile_Latitude);
                    parameters.Add("@ARRWH_PhotoFile_Longitude", objData.ARRWH_PhotoFile_Longitude);
                    parameters.Add("@ARRWH_Remarks_Part2", objData.ARRWH_Remarks);

                    objData.STP_isInstalled = (objData.STP_isInstalled_Insp == "Y") ? true : false;
                    parameters.Add("@STP_isInstalled_Part2", objData.STP_isInstalled);
                    parameters.Add("@STP_PhotoFilePath_Part2", objData.STP_PhotoFilePath);
                    parameters.Add("@STP_PhotoFile_Latitude", objData.STP_PhotoFile_Latitude);
                    parameters.Add("@STP_PhotoFile_Longitude", objData.STP_PhotoFile_Longitude);
                    parameters.Add("@STP_Remarks_Part2", objData.STP_Remarks);


                    objData.ETP_isInstalled = (objData.ETP_isInstalled_Insp == "Y") ? true : false;
                    parameters.Add("@ETP_isInstalled_Part2", objData.ETP_isInstalled);
                    parameters.Add("@ETP_PhotoFilePath_Part2", objData.ETP_PhotoFilePath);
                    parameters.Add("@ETP_Photo_Latitude", objData.ETP_Photo_Latitude);
                    parameters.Add("@ETP_Photo_Longitude", objData.ETP_Photo_Longitude);
                    parameters.Add("@ETP_Remarks_Part2", objData.ETP_Remarks);

                    objData.WAuditReportIsSubmitted = (objData.WARIsSubmitted == "Y") ? true : false;
                    parameters.Add("@WAuditReportIsSubmitted", objData.WAuditReportIsSubmitted);
                    parameters.Add("@WAuditAttachmentFileData", objData.WAuditAttachmentFileData);
                    parameters.Add("@WaterAudit_ReductionPercentage", objData.WaterAudit_ReductionPercentage);
                    parameters.Add("@WaterAudit_KLD", objData.WaterAudit_KLD);
                    parameters.Add("@WaterAudit_KLY", objData.WaterAudit_KLY);
                    parameters.Add("@WaterAudit_Remarks", objData.WaterAudit_Remarks);


                    objData.TreatedWaterIsUsed = (objData.TreatedWaterUse == "Y") ? true : false;
                    parameters.Add("@TreatedWaterIsUsed", objData.TreatedWaterIsUsed);
                    parameters.Add("@IsCheckboxChecked", objData.IsCheckboxChecked);
                    parameters.Add("@OtherAttachmentFileData", objData.OtherAttachmentFileData);
                    parameters.Add("@OtherRemarks", objData.OtherRemarks);

                    parameters.Add("@IsAvailRebate", objData.IsAvailRebate);
                    parameters.Add("@CreatedBy", objData.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", Query);
                    parameters.Add("@RaiseQuerySelfInspectionId", objData.RaiseQuerySelfInspectionId);
                    parameters.Add("@RaiseQueryResponse", objData.RaiseQueryResponse);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertSelfComplianceDetailPart2", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<int>("@OutputID");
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

        public async Task<(Domain.Entities.PP.SelfCompliance.SelfInspection, int, string)> GetSelfInspectionSummary(Guid SelfComplianceID, long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Domain.Entities.PP.SelfCompliance.SelfInspection objModel = new Domain.Entities.PP.SelfCompliance.SelfInspection();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfComplianceID", SelfComplianceID);
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetSelfInspectionSummary", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null && data.Any())
                    {
                        foreach (var item in data)
                        {
                            objModel.SCDetails.ProjectName = item.ProjectName;
                            objModel.AppCode = item.AppCode;
                            objModel.SCDetails.ApplicationNumber = item.ApplicationNumber;
                            objModel.SCDetails.NOCNumber = item.NOCNumber;
                            objModel.SCDetails.NOCStartDate = item.NOCStartDate;
                            objModel.SCDetails.NOCEndDate = item.NOCEndDate;
                            objModel.SCDetails.ApplicationTypeName = item.ApplicationTypeName;
                            objModel.SCDetails.AppSubTypeName = item.AppSubTypeName;
                            objModel.SCDetails.ExistingStructuresNos = item.ExistingStructuresNos;
                            objModel.SCDetails.ProposedStructureNos = item.ProposedStructureNos;
                            objModel.SCDetails.ExistingGWStructureCount = item.ExistingGWStructureCount;
                            objModel.SCDetails.ProposedGWStructureCount = item.ProposedGWStructureCount;
                            objModel.SCDetails.QuantumTotalPerDay = item.QuantumTotalPerDay;
                            objModel.SCDetails.AnnualQuantum = item.AnnualQuantum;
                            objModel.DateOfInspection = item.DateOfInspection;
                            objModel.SCDetails.QuantumKLD_abstraction = item.QuantumKLD_abstraction;
                            objModel.SCDetails.QuantumKLY_abstraction = item.QuantumKLY_abstraction;
                            objModel.SCDetails.QuantumKLD_dewatering = item.QuantumKLD_dewatering;
                            objModel.SCDetails.QuantumKLY_dewatering = item.QuantumKLY_dewatering;
                            objModel.SCDetails.QuantumKLD_Total = item.QuantumKLD_Total;
                            objModel.SCDetails.QuantumKLY_Total = item.QuantumKLY_Total;
                            objModel.DailyGWAbstrationQuantum = item.DailyGWAbstrationQuantum;
                            objModel.DailyGWDewateringQuantum = item.DailyGWDewateringQuantum;
                            objModel.DailyGWQuantumTotal = item.DailyGWQuantumTotal;
                            objModel.AnnualGWAbstrationQuantum = item.AnnualGWAbstrationQuantum;
                            objModel.AnnualGWDewateringQuantum = item.AnnualGWDewateringQuantum;
                            objModel.AnnualGWQuantumTotal = item.AnnualGWQuantumTotal;
                            objModel.InspNoOfStructures = item.InspNoOfStructures;
                            objModel.WFMOutletTypeCode = item.WFMOutletTypeCode;
                            objModel.SCDetails.WFMOutletType = item.WFMOutletType;
                            objModel.CommonOutletValue = item.CommonOutletValue;
                            objModel.WFMInstalled = item.WFMInstalled;
                            objModel.WFMInstalledNos = item.WFMInstalledNos;
                            objModel.SCDetails.TelementryInstalled = item.TelementryInstalled;
                            objModel.SCDetails.TelemetryRemarks = item.TelemetryRemarks;
                            objModel.SCDetails.TelemetryVendorDetail.VendorName = item.VendorName;
                            objModel.SCDetails.TelemetryVendorDetail.VendorEmail = item.VendorEmail;
                            objModel.SCDetails.TelemetryVendorDetail.VendorContactNo = item.VendorContactNo;
                            objModel.SCDetails.TelemetryVendorDetail.TelemetryUrl = item.TelemetryUrl;
                            objModel.SCDetails.TelemetryVendorDetail.TelemetryID = item.TelemetryID;
                            objModel.SCDetails.TelemetryVendorDetail.TelemetryPassword = item.TelemetryPassword;
                            objModel.SCDetails.TelemetryVendorDetail.TelFilePdfPath = item.TelFilePdfPath;
                            objModel.SCDetails.SelfComplianceDetailPart2.WQIsOk = item.WQIsOk;
                            objModel.SCDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            objModel.PZ_isConstructed = item.PZ_isConstructed;
                            objModel.PZ_NoOfStructures = item.PZ_NoOfStructures;
                            objModel.PZ_Remarks = item.PZ_Remarks;
                            objModel.WQIsOk = item.WQIsOk;
                            objModel.WaterQualityType = item.WaterQualityType;
                            objModel.WQNoOfSample = item.WQNoOfSample;
                            objModel.WQAttacmentFilePath = item.WQAttacmentFilePath;
                            objModel.WQRemarks = item.WQRemarks;
                            objModel.FLMeter_isCalibrated = item.FLMeter_isCalibrated;
                            objModel.FLMeter_CalibrationDate = item.FLMeter_CalibrationDate;
                            objModel.FLMeter_CalibrationCertFilePath = item.FLMeter_CalibrationCertFilePath;
                            objModel.FLMeter_Remarks = item.FLMeter_Remarks;
                            objModel.ARRWH_isImplemented = item.ARRWH_isImplemented;
                            objModel.ARRWH_ReportFilePath = item.ARRWH_ReportFilePath;
                            objModel.ARRWH_PhotoFilePath = item.ARRWH_PhotoFilePath;
                            objModel.ARRWH_Remarks = item.ARRWH_Remarks;
                            objModel.STP_isInstalled = item.STP_isInstalled;
                            objModel.STP_PhotoFilePath = item.STP_PhotoFilePath;
                            objModel.STP_Remarks = item.STP_Remarks;
                            objModel.ETP_isInstalled = item.ETP_isInstalled;
                            objModel.ETP_PhotoFilePath = item.ETP_PhotoFilePath;
                            objModel.ETP_Remarks = item.ETP_Remarks;
                            objModel.WAuditReportIsSubmitted = item.WAuditReportIsSubmitted;
                            objModel.WAuditAttachmentFileData = item.WAuditAttachmentFileData;
                            objModel.TreatedWaterIsUsed = item.TreatedWaterIsUsed;
                            objModel.OtherAttachmentFileData = item.OtherAttachmentFileData;
                            objModel.OtherRemarks = item.OtherRemarks;
                            objModel.AddlKeyWells_isConstructed = item.AddlKeyWells_isConstructed;
                            objModel.AddlKeyWell_NoOfStructures = item.AddlKeyWell_NoOfStructures;
                            objModel.AddlKeyWells_Remarks = item.AddlKeyWells_Remarks;
                            objModel.WQAnalysedByGov_Mine = item.WQAnalysedByGov_Mine;
                            objModel.NoOfSample_Mine = item.NoOfSample_Mine;
                            objModel.AttacmentFile_Mine_Path = item.AttacmentFile_Mine_Path;
                            objModel.Remarks_Mine = item.Remarks_Mine;

                            objModel.Existing_DWCount = item.Existing_DWCount;
                            objModel.Existing_DCBCount = item.Existing_DCBCount;
                            objModel.Existing_BWCount = item.Existing_BWCount;
                            objModel.Existing_TWCount = item.Existing_TWCount;
                            objModel.Existing_MPuCount = item.Existing_MPuCount;
                            objModel.Proposed_DWCount = item.Proposed_DWCount;
                            objModel.Proposed_DCBCount = item.Proposed_DCBCount;
                            objModel.Proposed_BWCount = item.Proposed_BWCount;
                            objModel.Proposed_TWCount = item.Proposed_TWCount;
                            objModel.Proposed_MPuCount = item.Proposed_MPuCount;
                            objModel.NumberOfPZ = item.NumberOfPZ;
                            objModel.NumberOfDWLR = item.NumberOfDWLR;
                            objModel.NumberOfDWLRwithTelemetry = item.NumberOfDWLRwithTelemetry;
                            objModel.AppTypeCatDesc = item.AppTypeCatDesc;
                            objModel.RefNOCNumber = item.RefNOCNumber;
                            objModel.FinalTotalStructure = item.FinalTotalStructure;
                            objModel.SCDetails.TelemetryVendorDetail.TelFilePdfPath = item.TelFilePdfPath;                           
                        }
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (objModel, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objModel, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(int, string)> CheckComplianceIsCompleted(long AppCode)
        {
            try
            {
                int ReturnValue = 0;
                string ReturnMessage = "";
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("CheckComplianceIsCompleted", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<ExcessQuantumWDByAppCode>, int, string)> GetExcessQuantumWDByAppCodeDetailForInspection(long AppCode)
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
                    parameters.Add("@Query", "LIST_FOR_EXCESS_QUANTUM_WD_SI");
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
                                ApplyedValidDays = item.ApplyedValidDays,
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

        public async Task<(int, string)> ExcessQuantumDetailForSI(int userID, long AppCode, List<ExcessQuantumWDDetail> excessQuantumWDs, Guid? RaiseQuerySelfInspectionId, string RaiseQueryResponse)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                List<ExcessQuantumWDByAppCode> LisData = new List<ExcessQuantumWDByAppCode>();
                LisData = excessQuantumWDs.AsEnumerable().Select(row => new ExcessQuantumWDByAppCode
                {
                    AppCode = row.AppCode,
                    StartDate = Convert.ToDateTime(row.PeriodFrom),
                    EndDate = Convert.ToDateTime(row.PeriodTo),
                    ExcessQuantumKLD = row.ExcessQuantumKLD,
                    NoOfDays = row.NoOfDays,
                }).ToList();
                DataTable DtExcessQuantumWDDetail = GenericListToDataTableConverter.ConvertToDataTable<ExcessQuantumWDByAppCode>(LisData);
                DtExcessQuantumWDDetail.Columns.Remove("ApplyedValidDays");
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @UT_SelfInsp_ExcessQuantum_WDDetails = DtExcessQuantumWDDetail.AsTableValuedParameter(),
                    });
                    parameters.Add("@RaiseQuerySelfInspectionId", RaiseQuerySelfInspectionId);
                    parameters.Add("@RaiseQueryResponse", RaiseQueryResponse);
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@CreatedBy", userID, DbType.Int64);
                    parameters.Add("@Query", "INSERT_FOR_EXCESS_QUANTUM_WD_SI", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "sp_SelfInsp_ExcessQuantum_WD", param: parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(int, string)> DeleteExcessQuantumDetail(int userID, long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@CreatedBy", userID, DbType.Int64);
                    parameters.Add("@Query", "DELETE_IF_QUANTUM_CHANGE", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "sp_SelfInsp_ExcessQuantum_WD", param: parameters, commandType: CommandType.StoredProcedure);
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
                                ChargeDesc = item.PaymentHead,
                                Fees = item.Fees,
                                SortName = item.SortName,
                                NoOfPenaltyCharged = item.NoOfPenaltyCharged
                            }).ToList();
                        connection.Close();

                    }
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    Is1_Or_2_RenewalNoCap = parameters.Get<bool>("@Is1_Or_2_RenewalNoCap");
                }
                return (ListOfData, ReturnValue, ReturnMessage, Is1_Or_2_RenewalNoCap);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message, Is1_Or_2_RenewalNoCap);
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


        public async Task<(List<NOCAP_Charge_Verification>, int, string)> ShowOnPPVerificationNOCForRejected(long UserId, string Action)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NOCAP_Charge_Verification> ListOfData = new List<NOCAP_Charge_Verification>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@Query", Action, dbType: DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("SP_Show_RejectNOC_ON_PP", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new NOCAP_Charge_Verification
                            {
                                NOCAP_CVID = row.NOCAP_CVID,
                                ApplicationCode = row.ApplicationCode,
                                PaymentHeadCode = row.PaymentHeadCode,
                                PaymentHeadName = row.PaymentHeadName,
                                TotalCharge = row.TotalCharge,
                                TotalPaymentCharge = row.TotalPaymentCharge,
                                TotalPendingCharge = row.TotalPendingCharge,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                InvoiceRefId = row.InvoiceRefId,
                                EO_CreateDate = row.EO_CreateDate,
                                HOD_ApprovedDate = row.HOD_ApprovedDate,
                                NOCNumber = row.NOCNumber,
                                ApplicationNumber = row.ApplicationNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                CreatedOn = Convert.ToDateTime(row.CreatedOn),
                                EO_Name = Convert.ToString(row.EO_Name),
                                HOD_Name = Convert.ToString(row.HOD_Name),
                                Remarks = row.Remarks

                            }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, "EXCEPTION: " + ex.Message + " " + ex.InnerException?.ToString());
            }
        }

    }
}
