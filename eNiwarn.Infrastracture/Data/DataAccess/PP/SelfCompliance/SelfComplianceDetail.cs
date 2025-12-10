using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Interface.PP.SelfCompliance;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP.SelfCompliance
{
    public class SelfComplianceDetail : ISelfComplianceDetail
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public SelfComplianceDetail(DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetail>, int, string)> GetSelfComplianceDetail(int userID,long AppCode)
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
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@CreatedBy", userID);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetSelfComplianceDetail", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail
                            {
                                SelfComplianceID = row.SelfComplianceID,
                                AppCode = row.AppCode,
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
                                DueDatePart1 = row.DueDatePart1,
                                WFMInstalled = row.WFMInstalled,

                                WhetherWFMInstalled = (row.WFMInstalled == null) ? null : (row.WFMInstalled == true) ? "Y" : "N",
                                WFMInstalledNos = row.WFMInstalledNos,
                                WFMRemarks = row.WFMRemarks,
                                WFMOutletTypeCode = row.WFMOutletTypeCode,
                                WFMOutletType = row.WFMOutletType,
                                VerifyData = row.VerifyData == null ? false : row.VerifyData,
                                GWAbstractionStructuresNos = row.GWAbstractionStructuresNos,
                                ProposedStructureNos = row.ProposedStructureNos,
                                ExistingStructuresNos = row.ExistingStructuresNos,
                                CommonOutletValue = row.CommonOutletValue,


                                RemarksPart1 = row.RemarksPart1,
                                SubmitDatePart1 = row?.SubmitDatePart1,
                                DueDatePart2 = row.DueDatePart2,
                                SubmitDatePart2 = row?.SubmitDatePart2,
                                DueDatePart3 = row?.DueDatePart3,
                                SubmitDatePart3 = row?.SubmitDatePart3,
                                ComplianceStatusCode = row.ComplianceStatusCode,
                                IsInspectionDone = row.IsInspectionDone,
                                InspectionBy = row.InspectionBy,
                                InspectionDate = row?.InspectionDate,
                                StateCode = row.StateCode,
                                QuantumKLD_abstraction = row.QuantumKLD_abstraction,
                                QuantumKLY_abstraction = row.QuantumKLY_abstraction,
                                QuantumKLD_dewatering = row.QuantumKLD_dewatering,
                                QuantumKLY_dewatering = row.QuantumKLY_dewatering,
                                QuantumKLD_Total = row.QuantumKLD_Total,
                                QuantumKLY_Total = row.QuantumKLY_Total,
                                NoOfMinePitsExisting=row.NoOfMinePitsExisting,
                                NoOfMinePitsProposed=row.NoOfMinePitsProposed,
                                TotalNoOfMinePits=row.TotalNoOfMinePits,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                SlianePartialOrComplete=row.SlianePartialOrComplete,
                                AreaTypeCatCode = row.AreaTypeCatCode,
                                AreaTypeCatDesc = row.AreaTypeCatDesc,
                                WFM_Not_Installed_Date=row?.WFM_Not_Installed_Date,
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

        public async Task<(int, string)> UpsertSelfCompliance(eNiwarn.Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objData)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@AppCode", objData.AppCode, DbType.Int64);
                    objData.WFMInstalled = (objData.WhetherWFMInstalled == "Y") ? true : false;

                    parameters.Add("@WFMInstalled", objData.WFMInstalled, DbType.Boolean);
                    parameters.Add("@WFMInstalledNos", objData.WFMInstalledNos, DbType.Int32);
                    parameters.Add("@WFMRemarks", objData.WFMRemarks, DbType.String);
                    parameters.Add("@WFMOutletTypeCode", objData.WFMOutletTypeCode, DbType.Int32);
                    parameters.Add("@VerifyData", objData.VerifyData, DbType.Boolean);
                    parameters.Add("@ExistingStructuresNos", objData.ExistingStructuresNos, DbType.Int32);
                    parameters.Add("@ProposedStructureNos", objData.ProposedStructureNos, DbType.Int32);
                    parameters.Add("@GWAbstractionStructuresNos", objData.GWAbstractionStructuresNos, DbType.Int32);
                    parameters.Add("@CommonOutletValue", objData.CommonOutletValue, DbType.Int32);
                    parameters.Add("@CreatedBy", objData.CreatedBy, DbType.Int32);
                    parameters.Add("@QueryType", "STAGE_1", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertSelfCompliance", parameters, commandType: CommandType.StoredProcedure);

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

        public async Task<(List<Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails>, int, string)> GetWorkFlowMeterDetails(Guid WFMID, long ACode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails> ListOfData = new List<Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@WFMID", WFMID); 
                    parameters.Add("@Query", Query);
                    parameters.Add("@AppCode", ACode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetWorkFlowMeterDetails", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails
                            {
                                WFMID = row.WFMID,
                                SelfComplianceID = row.SelfComplianceID,
                                AppCode = row.AppCode,
                                MeterID = row.MeterID,
                                WellPurpose = row.WellPurpose,
                                DrillingAgencyDetails = row.DrillingAgencyDetails,
                                LiftingDeviceCode = row.LiftingDeviceCode,
                                AquiferTypeCode = row.AquiferTypeCode,
                                PrincipalAquiferCode = row.PrincipalAquiferCode,
                                MajorAquiferCode = row.MajorAquiferCode,
                                TypeOfAbstStructCode = row.TypeOfAbstStructCode,
                                TypeOfAbstStructDesc = row.TypeOfAbstStructDesc,
                                DataLoggerID = row.DataLoggerID,
                                WFMInstallationDate = row.WFMInstallationDate,
                                Remarks = row.Remarks,
                                SelfInspectionID = row.SelfInspectionID,
                                InspectionBy = row.InspectionBy,
                                InspectionDate = row.InspectionDate,
                                GeoTaggedPhotoPath = row.GeoTaggedPhotoPath,
                                Latitude = row.Latitude,
                                Longitude = row.Longitude,
                                DataFilePdfPath = row.DataFilePdfPath,
                                DataFileExcelPath= row.DataFileExcelPath,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                LiftingDeviceDesc = row.LiftingDeviceDesc,
                                AquiferType = row.AquiferType,
                                PrincipalAquifer = row.PrincipalAquifer,
                                MajorAquifer = row.MajorAquifer
                            }).ToList();
                    }
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());

            }
        }

        public async Task<(int, string)> UpsertWorkFlowMeterDetails(eNiwarn.Domain.Entities.PP.SelfCompliance.WorkFlowMeterDetails objData, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@WFMID", objData.WFMID);
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@AppCode", objData.AppCode, DbType.Int64);
                    parameters.Add("@MeterID", objData.MeterID, DbType.String);
                    parameters.Add("@WellPurpose", objData.WellPurpose, DbType.String);
                    parameters.Add("@DrillingAgencyDetails", objData.DrillingAgencyDetails, DbType.String);
                    parameters.Add("@LiftingDeviceCode", objData.LiftingDeviceCode, DbType.Int32);
                    parameters.Add("@AquiferTypeCode", objData.AquiferTypeCode, DbType.Int32);
                    parameters.Add("@PrincipalAquiferCode", objData.PrincipalAquiferCode, DbType.Int32);
                    parameters.Add("@MajorAquiferCode", objData.MajorAquiferCode, DbType.Int32);
                    parameters.Add("@TypeOfAbstStructCode", objData.TypeOfAbstStructCode, DbType.Int32);
                    parameters.Add("@DataLoggerID", objData.DataLoggerID, DbType.String);
                    parameters.Add("@WFMInstallationDate", objData.WFMInstallationDate, DbType.DateTime);
                    parameters.Add("@GeoTaggedPhotoPath", objData.GeoTaggedPhotoPath);
                    parameters.Add("@Latitude", objData.Latitude);
                    parameters.Add("@Longitude", objData.Longitude);
                    parameters.Add("@DataFileExcelPath", objData.DataFileExcelPath);
                    parameters.Add("@DataFilePdfPath", objData.DataFilePdfPath);
                    parameters.Add("@Remarks", objData.Remarks, DbType.String);
                    parameters.Add("@SelfInspectionID", objData.SelfInspectionID);
                    parameters.Add("@CreatedBy", objData.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", Query);
                    parameters.Add("@IsFinalSubmit", objData.IsFinalSubmit);
                    parameters.Add("@IsDeleted", objData.IsDeleted, DbType.Boolean);
                    parameters.Add("@RaiseQuerySelfInspectionId", objData.RaiseQuerySelfInspectionId);
                    parameters.Add("@RaiseQueryResponse", objData.RaiseQueryResponse);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertWorkFlowMeterDetails", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(List<Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail>, int, string)> GetSelfCompGWAbstractionStructDetail(Guid GWAbstractionStructureID, long AppCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail> ListOfData = new List<Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@GWAbstractionStructureID", GWAbstractionStructureID);
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetSelfCompGWAbstractionStructDetail", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail
                            {
                                GWAbstractionStructureID = row.GWAbstractionStructureID,
                                WFMID = row.WFMID,
                                MeterID = row.MeterID,
                                TypeOfAbstStructDesc = row.TypeOfAbstStructDesc,
                                SelfComplianceID = row.SelfComplianceID,
                                AppCode=row.AppCode,
                                TypeOfAbstStructCode = row.TypeOfAbstStructCode,
                                PhotoPath = row.PhotoPath,
                                Latitute = row.Latitute,
                                Longitute = row.Longitute,
                                ConstructionDate = row.ConstructionDate,
                                Remarks = row.Remarks,
                                SelfInspectionID = row.SelfInspectionID,
                                InspectionDate = row.InspectionDate,
                                InspectionBy = row.InspectionBy,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn
                            }).ToList();
                    }

                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());

            }
        }
        public async Task<(int, string)> UpsertSelfGWAbstractionStructDetail(eNiwarn.Domain.Entities.PP.SelfCompliance.GWAbstractionStructDetail objData, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                if(Query== "FINAL_SUBMIT")
                {
                    objData.ConstructionDate = DateTime.Now;
                }
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@GWAbstractionStructureID", objData.GWAbstractionStructureID);
                    parameters.Add("@WFMID", objData.WFMID);
                    parameters.Add("@AppCode", objData.AppCode);
                    parameters.Add("@TypeOfAbstStructCode", objData.TypeOfAbstStructCode);
                    parameters.Add("@PhotoPath", objData.PhotoPath);
                    parameters.Add("@Latitute", objData.Latitute);
                    parameters.Add("@Longitute", objData.Longitute);
                    parameters.Add("@ConstructionDate",objData.IsDeleted==true?DateTime.Now: objData.ConstructionDate);
                    parameters.Add("@Remarks", objData.Remarks);
                    parameters.Add("@SelfInspectionID", objData.SelfInspectionID);
                    parameters.Add("@CreatedBy", objData.CreatedBy);
                    parameters.Add("@IsDeleted", objData.IsDeleted);
                    parameters.Add("@Query", Query);
                    parameters.Add("@IsFinalSubmit", objData.IsFinalSubmit);
                    parameters.Add("@RaiseQuerySelfInspectionId", objData.RaiseQuerySelfInspectionId);
                    parameters.Add("@RaiseQueryResponse", objData.RaiseQueryResponse);
                    parameters.Add("@WFMOutletTypeCode", objData.WFMOutletTypeCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertSelfGWAbstractionStructDetail", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<int>("@OutputID");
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

        public async Task<(List<Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail>, int, string)> GetTelemetryVendorDetails(long AppCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail> ListOfData = new List<Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetTeletemetryDetails", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail
                            {
                                TelemetryVendorID = row.TelemetryVendorID,
                                SelfComplianceID = row.SelfComplianceID,
                                AppCode = row.AppCode,
                                VendorName = row.VendorName,
                                VendorEmail = row.VendorEmail,
                                VendorContactNo = row.VendorContactNo,
                                TelemetryUrl=row.TelemetryUrl,
                                TelemetryID = row.TelemetryID,
                                TelemetryPassword = row.TelemetryPassword,
                                InspectionDate = row.InspectionDate,
                                InspectionBy = row.InspectionBy,
                                SelfInspectionID = row.SelfInspectionID,
                                ValidFrom = row.ValidFrom,
                                ValidTo = row.ValidTo,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                TelemetryRemarks = row.TelemetryRemarks,
                                TelementryInstalled = row.TelementryInstalled, 
                                TelFilePdfPath=row.TelFilePdfPath
                            }).ToList();
                    }
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());

            }
        }
        public async Task<(int, string)> UpsertTelemetryDetails(eNiwarn.Domain.Entities.PP.SelfCompliance.TelemetryVendorDetail objData, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            { 
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@AppCode", objData.AppCode);
                    parameters.Add("@CreatedBy", objData.CreatedBy);
                    parameters.Add("@TelemetryVendorID", objData.TelemetryVendorID);
                    parameters.Add("@TelementryInstalled", objData.TelementryInstalled);
                    parameters.Add("@TelemetryRemarks", objData.TelemetryRemarks);
                    parameters.Add("@VendorName", objData.VendorName);
                    parameters.Add("@VendorEmail", objData.VendorEmail);
                    parameters.Add("@VendorContactNo", objData.VendorContactNo);
                    parameters.Add("@TelemetryUrl", objData.TelemetryUrl);
                    parameters.Add("@TelemetryID", objData.TelemetryID);
                    parameters.Add("@TelemetryPassword", objData.TelemetryPassword);
                    parameters.Add("@SelfInspectionID", objData.SelfInspectionID);
                    parameters.Add("@RaiseQuerySelfInspectionId", objData.RaiseQuerySelfInspectionId);
                    parameters.Add("@RaiseQueryResponse", objData.RaiseQueryResponse);
                    parameters.Add("@TelFilePdfPath", objData.TelFilePdfPath);
                    parameters.Add("@QueryType", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertSelfCompliance", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<int>("@OutputID");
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

        public async Task<(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2, int, string)> GetSelfComplianceDetailPart2(long AppCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2> ListOfData = new List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2>();
            Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objData = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryMultipleAsync("GetSelfComplianceDetailPart2", parameters, commandType: CommandType.StoredProcedure);

                    if (data != null)
                    {
                        objData = data.Read<Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2>().FirstOrDefault();
                        if (objData != null)
                        { 
                            objData.AddlKeyWells_isConstructed = (objData.AddlKeyWells_isConstructed_Part2 == true) ? "Y" : "N";
                            objData.WaterQuality = (objData.WQIsOk == true) ? "Y" : "N";
                            objData.FLMeter_isCalibrated = (objData.FLMeter_isCalibrated_Part2 == true) ? "Y" : "N";
                            objData.ARRWH_isImplemented = (objData.ARRWH_isImplemented_Part2 == true) ? "Y" : "N";
                            objData.STP_isInstalled = (objData.STP_isInstalled_Part2 == true) ? "Y" : "N";
                            objData.ETP_isInstalled = (objData.ETP_isInstalled_Part2 == true) ? "Y" : "N";

                            objData.ListPZDetails = data.Read<Domain.Entities.PP.SelfCompliance.SelfCompPZDetails>().ToList();
                            objData.ListKWDetail = data.Read<Domain.Entities.PP.SelfCompliance.SelfCompKeyWellDetail>().ToList();
                        }
                        connection.Close();
                        ReturnValue = parameters.Get<int>("@OutputID");
                        ReturnMessage = parameters.Get<string>("@Message");

                    }

                    return (objData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> UpsertSelfComplianceDetailPart2(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart2 objData, string Query)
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
                    parameters.Add("@AppCode", objData.AppCode, DbType.Int64); 
                    parameters.Add("@PZ_isConstructed_Part2", objData.PZ_isConstructed_Part2);
                    parameters.Add("@PZ_NoOfStructures_Part2", objData.PZ_NoOfStructures_Part2);
                    parameters.Add("@PZ_Remarks_Part2", objData.PZ_Remarks_Part2);
                    objData.AddlKeyWells_isConstructed_Part2 = (objData.AddlKeyWells_isConstructed == "Y") ? true : false;
                    parameters.Add("@AddlKeyWells_isConstructed_Part2", objData.AddlKeyWells_isConstructed_Part2);
                    parameters.Add("@AddlKeyWell_NoOfStructures_Part2", objData.AddlKeyWell_NoOfStructures_Part2);
                    parameters.Add("@AddlKeyWells_Remarks_Part2", objData.AddlKeyWells_Remarks_Part2);
                    objData.WQIsOk = (objData.WaterQuality == "Y") ? true : false;
                    parameters.Add("@WQIsOk", objData.WQIsOk);
                    parameters.Add("@WaterQualityType", objData.WaterQualityType);
                    parameters.Add("@WQNoOfSample", objData.WQNoOfSample);
                    parameters.Add("@WQAttacmentFilePath", objData.WQAttacmentFilePath);
                    parameters.Add("@WQRemarks", objData.WQRemarks);
                    objData.FLMeter_isCalibrated_Part2 = (objData.FLMeter_isCalibrated == "Y") ? true : false;
                    parameters.Add("@FLMeter_isCalibrated_Part2", objData.FLMeter_isCalibrated_Part2);
                    parameters.Add("@FLMeter_CalibrationDate_Part2", objData.FLMeter_CalibrationDate_Part2);
                    parameters.Add("@FLMeter_CalibrationCertFilePath_Part2", objData.FLMeter_CalibrationCertFilePath_Part2);
                    parameters.Add("@FLMeter_Remarks_Part2", objData.FLMeter_Remarks_Part2);
                    objData.ARRWH_isImplemented_Part2 = (objData.ARRWH_isImplemented == "Y") ? true : false;
                    parameters.Add("@ARRWH_isImplemented_Part2", objData.ARRWH_isImplemented_Part2);
                    parameters.Add("@ARRWH_ReportFilePath_Part2", objData.ARRWH_ReportFilePath_Part2);
                    parameters.Add("@ARRWH_PhotoFilePath_Part2", objData.ARRWH_PhotoFilePath_Part2);
                    parameters.Add("@ARRWH_PhotoFile_Latitude", objData.ARRWH_PhotoFile_Latitude);
                    parameters.Add("@ARRWH_PhotoFile_Longitude", objData.ARRWH_PhotoFile_Longitude);
                    parameters.Add("@ARRWH_Remarks_Part2", objData.ARRWH_Remarks_Part2);
                    objData.STP_isInstalled_Part2 = (objData.STP_isInstalled == "Y") ? true : false;
                    parameters.Add("@STP_isInstalled_Part2", objData.STP_isInstalled_Part2);
                    parameters.Add("@STP_PhotoFilePath_Part2", objData.STP_PhotoFilePath_Part2);
                    parameters.Add("@STP_PhotoFile_Latitude", objData.STP_PhotoFile_Latitude);
                    parameters.Add("@STP_PhotoFile_Longitude", objData.STP_PhotoFile_Longitude);
                    parameters.Add("@STP_Remarks_Part2", objData.STP_Remarks_Part2);
                    objData.ETP_isInstalled_Part2 = (objData.ETP_isInstalled == "Y") ? true : false;
                    parameters.Add("@ETP_isInstalled_Part2", objData.ETP_isInstalled_Part2);
                    parameters.Add("@ETP_PhotoFilePath_Part2", objData.ETP_PhotoFilePath_Part2);
                    parameters.Add("@ETP_Photo_Latitude", objData.ETP_Photo_Latitude);
                    parameters.Add("@ETP_Photo_Longitude", objData.ETP_Photo_Longitude);
                    parameters.Add("@ETP_Remarks_Part2", objData.ETP_Remarks_Part2);
                    parameters.Add("@AnyOtherAttachmentFilePath_Part2", objData.AnyOtherAttachmentFilePath_Part2);
                    parameters.Add("@Remarks_Part2", objData.Remarks_Part2);
                    parameters.Add("@UT_SelfCom_PZDetails", UT_SelfCom_PZDetails.AsTableValuedParameter());
                    parameters.Add("@UT_SelfCom_KWDetails", UT_SelfCom_KWDetails.AsTableValuedParameter());

                    parameters.Add("@CreatedBy", objData.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", Query);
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

        public async Task<(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3, int, string)> GetSelfComplianceDetailPart3(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3> ListOfData = new List<Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetSelfComplianceDetailPart3", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        ListOfData = data.AsEnumerable()
                           .Select(row => new Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3
                           {
                               SelfCompliancePart3ID = row.SelfCompliancePart3ID,
                               SelfComplianceID = row.SelfComplianceID,
                               AppCode = row.AppCode,
                               WaterAudit_isConducted_Part3 = row.WaterAudit_isConducted_Part3,
                               WaterAudit_ReportFilePath_Part3 = row.WaterAudit_ReportFilePath_Part3,
                               WaterAudit_Remarks_Part3 = row.WaterAudit_Remarks_Part3,
                               WaterAudit_ReductionPercentage = row.WaterAudit_ReductionPercentage,
                               WaterAudit_KLD = row.WaterAudit_KLD,
                               WaterAudit_KLY = row.WaterAudit_KLY,
                               isActive = row.isActive,
                               CreatedBy = row.CreatedBy,
                               CreatedOn = row.CreatedOn,
                           }).ToList();
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                }
                return (ListOfData.FirstOrDefault(), ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData.FirstOrDefault(), 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> UpsertSelfComplianceDetailPart3(Domain.Entities.PP.SelfCompliance.SelfComplianceDetailPart3 objData)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfCompliancePart3ID", objData.SelfCompliancePart3ID);
                    parameters.Add("@SelfComplianceID", objData.SelfComplianceID);
                    parameters.Add("@AppCode", objData.AppCode, DbType.Int64);
                    objData.WaterAudit_isConducted_Part3 = (objData.WaterAudit_isConducted == "Y") ? true : false;
                    parameters.Add("@WaterAudit_isConducted_Part3", objData.WaterAudit_isConducted_Part3);
                    parameters.Add("@WaterAudit_ReportFilePath_Part3", objData.WaterAudit_ReportFilePath_Part3);
                    parameters.Add("@WaterAudit_Remarks_Part3", objData.WaterAudit_Remarks_Part3);
                    parameters.Add("@WaterAudit_ReductionPercentage", objData.WaterAudit_ReductionPercentage);
                    parameters.Add("@WaterAudit_KLD", objData.WaterAudit_KLD);
                    parameters.Add("@WaterAudit_KLY", objData.WaterAudit_KLY);

                    parameters.Add("@CreatedBy", objData.CreatedBy, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertSelfComplianceDetailPart3", parameters, commandType: CommandType.StoredProcedure);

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

        public async Task<(Domain.Entities.PP.SelfCompliance.SelfComplianceDetail, int, string)> GetSelfComplianceSummary(Guid SelfComplianceID, long ACode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            Domain.Entities.PP.SelfCompliance.SelfComplianceDetail objModel = new Domain.Entities.PP.SelfCompliance.SelfComplianceDetail();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SelfComplianceID", SelfComplianceID);
                    parameters.Add("@AppCode", ACode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetSelfComplianceSummary", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null && data.Any())
                    {
                        foreach (var item in data)
                        {
                            objModel.ProjectName = item.ProjectName;
                            objModel.AppCode = item.AppCode;
                            objModel.ApplicationNumber = item.ApplicationNumber;
                            objModel.NOCNumber = item.NOCNumber;
                            objModel.NOCStartDate = item.NOCStartDate;
                            objModel.NOCEndDate = item.NOCEndDate;
                            objModel.ApplicationTypeCode = item.ApplicationTypeCode;
                            objModel.ApplicationTypeName = item.ApplicationTypeName;
                            objModel.AppSubTypeName = item.AppSubTypeName;
                            objModel.ExistingStructuresNos = item.ExistingStructuresNos;
                            objModel.ProposedStructureNos = item.ProposedStructureNos;
                            objModel.ExistingGWStructureCount = item.ExistingGWStructureCount;
                            objModel.ProposedGWStructureCount = item.ProposedGWStructureCount;
                            objModel.QuantumTotalPerDay = item.QuantumTotalPerDay;
                            objModel.AnnualQuantum = item.AnnualQuantum;
                            objModel.GWAbstractionStructuresNos = item.GWAbstractionStructuresNos;
                            objModel.WFMOutletType = item.WFMOutletType;
                            objModel.CommonOutletValue = item.CommonOutletValue;
                            objModel.WFMInstalled = item.WFMInstalled;
                            objModel.WFMInstalledNos = item.WFMInstalledNos;
                            objModel.WFMRemarks = item.WFMRemarks;
                            objModel.DueDatePart1 = item.DueDatePart1;
                            objModel.DueDatePart2 = item.DueDatePart2;
                            objModel.DueDatePart3 = item.DueDatePart3;
                            objModel.SubmitDatePart1 = item.SubmitDatePart1;
                            objModel.SubmitDatePart2 = item.SubmitDatePart2;
                            objModel.SubmitDatePart3 = item.SubmitDatePart3;
                            objModel.TelementryInstalled = item.TelementryInstalled;
                            objModel.TelemetryRemarks = item.TelemetryRemarks;
                            objModel.TelemetryVendorDetail.VendorName = item.VendorName;
                            objModel.TelemetryVendorDetail.VendorEmail = item.VendorEmail;
                            objModel.TelemetryVendorDetail.VendorContactNo = item.VendorContactNo;
                            objModel.TelemetryVendorDetail.TelemetryID = item.TelemetryID;
                            objModel.TelemetryVendorDetail.TelemetryPassword = item.TelemetryPassword;
                            objModel.TelemetryVendorDetail.TelemetryUrl = item.TelemetryUrl;
                            objModel.TelemetryVendorDetail.TelFilePdfPath = item.TelFilePdfPath;
                            objModel.SelfComplianceDetailPart2.WQIsOk = item.WQIsOk;
                            objModel.SelfComplianceDetailPart2.WaterQualityType = item.WaterQualityType;
                            objModel.SelfComplianceDetailPart2.WQNoOfSample = item.WQNoOfSample;
                            objModel.SelfComplianceDetailPart2.WQAttacmentFilePath = item.WQAttacmentFilePath;
                            objModel.SelfComplianceDetailPart2.WQRemarks = item.WQRemarks;
                            objModel.SelfComplianceDetailPart2.FLMeter_isCalibrated_Part2 = item.FLMeter_isCalibrated_Part2;
                            objModel.SelfComplianceDetailPart2.FLMeter_CalibrationDate_Part2 = item.FLMeter_CalibrationDate_Part2;
                            objModel.SelfComplianceDetailPart2.FLMeter_CalibrationCertFilePath_Part2 = item.FLMeter_CalibrationCertFilePath_Part2;
                            objModel.SelfComplianceDetailPart2.FLMeter_Remarks_Part2 = item.FLMeter_Remarks_Part2;
                            objModel.SelfComplianceDetailPart2.ARRWH_isImplemented_Part2 = item.ARRWH_isImplemented_Part2;
                            objModel.SelfComplianceDetailPart2.ARRWH_ReportFilePath_Part2 = item.ARRWH_ReportFilePath_Part2;
                            objModel.SelfComplianceDetailPart2.ARRWH_PhotoFilePath_Part2 = item.ARRWH_PhotoFilePath_Part2;
                            objModel.SelfComplianceDetailPart2.ARRWH_Remarks_Part2 = item.ARRWH_Remarks_Part2;
                            objModel.SelfComplianceDetailPart2.STP_isInstalled_Part2 = item.STP_isInstalled_Part2;
                            objModel.SelfComplianceDetailPart2.STP_PhotoFilePath_Part2 = item.STP_PhotoFilePath_Part2;
                            objModel.SelfComplianceDetailPart2.STP_Remarks_Part2 = item.STP_Remarks_Part2;
                            objModel.SelfComplianceDetailPart2.ETP_isInstalled_Part2 = item.ETP_isInstalled_Part2;
                            objModel.SelfComplianceDetailPart2.ETP_PhotoFilePath_Part2 = item.ETP_PhotoFilePath_Part2;
                            objModel.SelfComplianceDetailPart2.ETP_Remarks_Part2 = item.ETP_Remarks_Part2;
                            objModel.SelfComplianceDetailPart2.AnyOtherAttachmentFilePath_Part2 = item.AnyOtherAttachmentFilePath_Part2;
                            objModel.SelfComplianceDetailPart2.Remarks_Part2 = item.Remarks_Part2;
                            objModel.SelfComplianceDetailPart3.WaterAudit_isConducted_Part3 = item.WaterAudit_isConducted_Part3;
                            objModel.SelfComplianceDetailPart3.WaterAudit_ReportFilePath_Part3 = item.WaterAudit_ReportFilePath_Part3;
                            objModel.SelfComplianceDetailPart3.WaterAudit_ReductionPercentage = item.WaterAudit_ReductionPercentage;
                            objModel.SelfComplianceDetailPart3.WaterAudit_KLD = item.WaterAudit_KLD;
                            objModel.SelfComplianceDetailPart3.WaterAudit_KLY = item.WaterAudit_KLY;
                            objModel.SelfComplianceDetailPart3.WaterAudit_Remarks_Part3 = item.WaterAudit_Remarks_Part3;
                        }
                    }
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                }
                return (objModel, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (objModel, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

    }
}
