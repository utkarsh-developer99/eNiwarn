using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static eNiwarn.Domain.Base.Comman;
using static eNiwarn.Domain.Entities.Common.EnumComman;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal
{
    public class OrgDashBoard : IOrgDashboard

    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public OrgDashBoard(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }




        public async Task<(IEnumerable<Office>, int, string)> GetAllTypeOfOffice()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Office> dataList = new List<Office>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Office>("SP_M_Office", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new Office
                            {
                                OfficeID = row.OfficeID,
                                OfficeName = row.OfficeName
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



        public async Task<(List<OrgDashBoardCount>, int, string)> SP_IN_Org_Dashboard_Count(int ApplicationPurposeCode, string firstDay, string lastDay, int? officeId,
            int? ApplicationTypeCode, int? StateCode, int? DistrictCode, int? BlockCode)
        {
            List<OrgDashBoardCount> datas = new List<OrgDashBoardCount>();
            try
            {
                DateTime FDate = Convert.ToDateTime(firstDay);
                DateTime TDate = Convert.ToDateTime(lastDay);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationPurposeCode", null, DbType.Int64);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@FromDate", firstDay);
                    parameters.Add("@ToDate", lastDay);
                    parameters.Add("@OfficeId", officeId, DbType.Int32);
                    parameters.Add("@intStateCode", StateCode, DbType.Int32);
                    parameters.Add("@intDistrictCode", DistrictCode, DbType.Int32);
                    parameters.Add("@intBlockCode", BlockCode, DbType.Int32);
                    var data = await connection.QueryAsync<OrgDashBoardCount>("SP_IN_Org_Dashboard_Count", parameters, commandType: CommandType.StoredProcedure);
                    datas = data.ToList();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (datas, ReturnValue, error);
                }
            }
            catch (Exception ex)
            {
                return (datas, 0, ex.Message);
            }
        }

        public async Task<(List<OrgDashBoardAllData>, int, string)> SP_IN_Org_Dashboard_AllData(string FromDate, string ToDate, int? officeId, int? ApplicationTypeCode, int ApplicationStatus)
        {
            List<OrgDashBoardAllData> list_datas = new List<OrgDashBoardAllData>();
            try
            {
                DateTime FDate = Convert.ToDateTime(FromDate);
                DateTime TDate = Convert.ToDateTime(ToDate);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationPurposeCode", null, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int32);
                    parameters.Add("@ApplicationStatus", ApplicationStatus, DbType.Int32);
                    parameters.Add("@FromDate", FDate);
                    parameters.Add("@ToDate", TDate);
                    parameters.Add("@OfficeId", officeId, DbType.Int32);
                    if (ApplicationStatus == 4)
                    {
                        parameters.Add("@Query", "AllApplication", DbType.String);
                    }
                    else if (ApplicationStatus == 8)
                    {
                        parameters.Add("@Query", "NOCIssued", DbType.String);
                    }
                    else if (ApplicationStatus == 6)
                    {
                        parameters.Add("@Query", "UnderProcess", DbType.String);
                    }
                    else if (ApplicationStatus == 7)
                    {
                        parameters.Add("@Query", "Reject", DbType.String);
                    }
                    else if (ApplicationStatus == 12)
                    {
                        parameters.Add("@Query", "NOCAP_Pending_Verification", DbType.String);
                    }
                    else
                    {
                        parameters.Add("@Query", "AppTypeWise", DbType.String);
                    }
                    //var data = await connection.QueryAsync<OrgDashBoardAllData>("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BitweenDate", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<OrgDashBoardAllData>("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BetweenDate", parameters, commandType: CommandType.StoredProcedure);
                    list_datas = data.ToList();
                    //int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (list_datas, 1, error);
                }
            }
            catch (Exception ex)
            {
                return (list_datas, 0, ex.Message);
            }
        }

        public async Task<(List<OrgDashBoardAllData>, int, string)> SP_IN_Org_Dashboard_AllData1(string FromDate, string ToDate, int? officeId, int? ApplicationTypeCode, int ApplicationStatus, int ApplicationRebate)
        {
            List<OrgDashBoardAllData> list_datas = new List<OrgDashBoardAllData>();
            try
            {
                DateTime FDate = Convert.ToDateTime(FromDate);
                DateTime TDate = Convert.ToDateTime(ToDate);
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationPurposeCode", null, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int32);
                    parameters.Add("@ApplicationStatus", ApplicationStatus, DbType.Int32);
                    parameters.Add("@FromDate", FDate);
                    parameters.Add("@ToDate", TDate);
                    parameters.Add("@OfficeId", officeId, DbType.Int32);
                    if (ApplicationStatus == 4)
                    {
                        parameters.Add("@Query", "AllApplication", DbType.String);
                    }
                    else if (ApplicationStatus == 8)
                    {
                        parameters.Add("@Query", "NOCIssued", DbType.String);
                    }
                    else if (ApplicationStatus == 6)
                    {
                        parameters.Add("@Query", "UnderProcess", DbType.String);
                    }
                    else if (ApplicationStatus == 7)
                    {
                        parameters.Add("@Query", "Reject", DbType.String);
                    }
                    else if (ApplicationStatus == 12 && ApplicationRebate == 0)
                    {
                        parameters.Add("@Query", "NOCAP_Pending_Verification", DbType.String);
                    }
                    else if (ApplicationStatus == 12 && ApplicationRebate == 1)
                    {
                        parameters.Add("@Query", "Site_Inspection", DbType.String);
                    }
                    else if (ApplicationStatus == 13)
                    {
                        parameters.Add("@Query", "Raise_Query", DbType.String);
                    }
                    else
                    {
                        parameters.Add("@Query", "AppTypeWise", DbType.String);
                    }
                    //var data = await connection.QueryAsync<OrgDashBoardAllData>("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BitweenDate", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<OrgDashBoardAllData>("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BetweenDate", parameters, commandType: CommandType.StoredProcedure);
                    list_datas = data.ToList();
                    //int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    var error = parameters.Get<string>("@Message");
                    connection.Close();

                    return (list_datas, 1, error);
                }
            }
            catch (Exception ex)
            {
                return (list_datas, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<PendancyReport>, int, string)> GetPendencyReport()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendancyReport> ListOfData = new List<PendancyReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 400);
                    var data = await connection.QueryAsync("GetPendencyReport", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        var NData = data.ToList();
                        ListOfData = data.AsEnumerable()
                            .Select(row => new PendancyReport
                            {
                                RowNo = NData.IndexOf(row) + 1,
                                OfficeName = row.OfficeName,
                                BulkWaterSupply = row.BulkWaterSupply,
                                Industry = row.Industry,
                                Infrastructure = row.Infrastructure,
                                Mining = row.Mining,
                                NOCAP_ChargeVerification = row.NOCAP_ChargeVerification,
                                SiteInspection = row.SiteInspection,
                                ColumnTotal = row.ColumnTotal,
                                OfficeId = row.OfficeId,
                                UserID = row.UserID,
                                QueryRaise = row.QueryRaise ?? 0
                            }).ToList();
                    }
                    connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<PendancyReport>, int, string)> GetSiteInspectionReport(DateTime FromDate, DateTime ToDate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendancyReport> ListOfData = new List<PendancyReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@FromDate", FromDate);
                    parameters.Add("@ToDate", ToDate);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 400);
                    var data = await connection.QueryAsync("GetSiteInspectionReport", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        var NData = data.ToList();
                        ListOfData = data.AsEnumerable()
                            .Select(row => new PendancyReport
                            {
                                RowNo = NData.IndexOf(row) + 1,
                                OfficeName = row.OfficeName,
                                OfficeId = row.OfficeId,
                                OpeningBalance = row.OpeningBalance,
                                Received = row.Received,
                                Completed = row.Completed,
                                Pending = row.Pending
                            }).ToList();
                    }
                    connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<PendancyReport>, int, string)> PeriodWiseSummary(string Status, int ApplicationType, string Quntum_KLD)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendancyReport> ListOfData = new List<PendancyReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Status", Status);
                    parameters.Add("@ApplicationType", ApplicationType);
                    parameters.Add("@Quntum_KLD", Quntum_KLD);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 400);
                    var data = await connection.QueryAsync("PeriodWiseSummary", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        var NData = data.ToList();
                        ListOfData = data.AsEnumerable()
                            .Select(row => new PendancyReport
                            {
                                RowNo = NData.IndexOf(row) + 1,
                                OfficeName = row.OfficeName,
                                OfficeId = row.OfficeID,
                                Count_Total = row.Count_Total,
                                WITHIN_0_5_DAYS = row.WITHIN_0_5_DAYS,
                                WITHIN_6_10_DAYS = row.WITHIN_6_10_DAYS,
                                WITHIN_11_15_DAYS = row.WITHIN_11_15_DAYS,
                                WITHIN_16_20_DAYS = row.WITHIN_16_20_DAYS,
                                WITHIN_21_30_DAYS = row.WITHIN_21_30_DAYS,
                                WITHIN_31_45_DAYS = row.WITHIN_31_45_DAYS,
                                WITHIN_46_60_DAYS = row.WITHIN_46_60_DAYS,
                                WITHIN_61_90_DAYS = row.WITHIN_61_90_DAYS,
                                WITHIN_91_120_DAYS = row.WITHIN_91_120_DAYS,
                                MORE_THAN_120_DAYS = row.MORE_THAN_120_DAYS
                            }).ToList();
                    }
                    connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<OrgDashBoardAllData>, int, string)> PeriodWiseDetails(int OfficeId, string Status, int ApplicationType, string Quntum_KLD, string WorkingDays)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<OrgDashBoardAllData> list_datas = new List<OrgDashBoardAllData>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OfficeId", OfficeId);
                    parameters.Add("@Status", Status);
                    parameters.Add("@ApplicationType", ApplicationType);
                    parameters.Add("@Quntum_KLD", Quntum_KLD);
                    parameters.Add("@WorkingDays", WorkingDays);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 400);
                    var data = await connection.QueryAsync("PeriodWiseDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        var NData = data.ToList();
                        list_datas = data.AsEnumerable()
                            .Select(row => new OrgDashBoardAllData
                            {
                                RowNo = NData.IndexOf(row) + 1,
                                ApplicationCode = row.ApplicationCode,
                                ApplicationNumber = row.ApplicationNumber,
                                SortOfficeName = row.SortOfficeName,
                                SubmittedDate = row.SubmittedDate,
                                ApplicationTypeCode = row.ApplicationTypeCode,
                                AppTypeDesc = row.AppTypeDesc,
                                ApplicationPurposeCode = row.ApplicationPurposeCode,
                                AppPurposeDesc = row.AppPurposeDesc,
                                ProjectName = row.ProjectName,
                                NOCNumber = row.NOCNumber,
                                QuantumKLD = row.QuantumKLD,
                                AreaTypeCatDesc = row.AreaTypeCatDesc,
                                IsPaymentStatus = Convert.ToBoolean(row.IsPaymentStatus),
                                CurrentStageId = row.CurrentStageId,
                                CurrentActionId = row.CurrentActionId,
                                CurrentStatusDate = row.CurrentStatusDate,
                                CurrentUserName = row.CurrentUserName,
                                CurrentStage = row.CurrentStage,
                                WorkingDaysCount = row.WorkingDaysCount,

                            }).ToList();
                    }

                    return (list_datas, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_datas, 0, ex.Message);
            }
        }

        public async Task<(List<ApplicationBasicDetails>, int, string)> GetApplicationForAdmin(int ApplicationTypeId, string ApplicationNumber, DateTime FromDate, DateTime ToDate, string ProjectName, Int64 ApplicationCode)
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            string ReturnMessage = "";
            int ReturnValue = 0;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationTypeId", ApplicationTypeId.ToString());
                    parameters.Add("@ApplicationNumber", ApplicationNumber);
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@ProjectName", ProjectName);
                    parameters.Add("@FromDate", FromDate.Year == 0001 ? null : FromDate);
                    parameters.Add("@ToDate", ToDate.Year == 0001 ? null : ToDate);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("GetApplicationForAdmin", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;

                            applicationBasicDetails.companyProfile.CompanyID = Convert.ToInt64(item.CompanyNameCode);
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;
                            applicationBasicDetails.companyProfile = await GetUserByIDCompanyList(Convert.ToInt32(item.UserID));
                            if (applicationBasicDetails.companyProfile.CompanyGSTNo == "")
                            {
                                applicationBasicDetails.companyProfile.CompanyGSTNo = "NA";
                            }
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
                            applicationBasicDetails.ChargeRevisionStatus = item.ChargeRevisionStatus;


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
                            applicationBasicDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            applicationBasicDetails.SubmittedDate = Convert.ToDateTime(item.SubmittedDate);
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);

                            applicationBasicDetails.ApplicationStatus = Convert.ToString(item.AppStatusDesc);
                            //  applicationBasicDetails.NocFileName = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.ActionDate = Convert.ToDateTime(item.LastActionDate);
                            applicationBasicDetails.InternalTOUserName = item.CurrentUser;
                            ListOfData.Add(applicationBasicDetails);
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }

        public async Task<CompanyProfile> GetUserByIDCompanyList(int UserID)
        {
            CompanyProfile CP = new CompanyProfile();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", UserID, DbType.Int64);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var result = await connection.QueryAsync<CompanyProfile>("sp_Pp_ApplicationCompanyProfile", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return CP;
            }
        }

		public async Task<(OrgDashBoardCount, int, string)> GetTotalCountForDashboardData(string Query)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<OrgDashBoardCount> list_datas = new List<OrgDashBoardCount>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", Query);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var data = await connection.QueryAsync<OrgDashBoardCount>("GetNewDashboardData", parameters, commandType: CommandType.StoredProcedure);
					ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					if (!data.IsNullOrEmpty())
					{
						var NData = data.ToList();
						list_datas = data.AsEnumerable()
							.Select(row => new OrgDashBoardCount
							{
								Count_Total = row.Count_Total,
								Count_NOC_Issued = row.Count_NOC_Issued,
								Count_Exempted = row.Count_Exempted,
								Count_Rejected = row.Count_Rejected,
								Count_UnderProcess = row.Count_UnderProcess,
								Count_RaiseQuery = row.Count_RaiseQuery,
								Count_InProcess = row.Count_InProcess,

							}).ToList();
					}
					return (list_datas.FirstOrDefault(), ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (list_datas.FirstOrDefault(), 0, ex.Message);
			}
		}

		public async Task<(eNiwarn.Domain.Entities.Internal.DashBoardSearchData, int, string)> GetCountForDashboard(eNiwarn.Domain.Entities.Internal.DashBoardSearchData objData, string Query)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<eNiwarn.Domain.Entities.Internal.NewDashboardData> list_datas = new List<eNiwarn.Domain.Entities.Internal.NewDashboardData>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", Query);
					parameters.Add("@OfficeId", objData.OfficeId);
					parameters.Add("@FromDate", objData.FromDateOrgDashboard);
					parameters.Add("@ToDate", objData.ToDateOrgDashboard);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var data = await connection.QueryAsync("GetNewDashboardData", parameters, commandType: CommandType.StoredProcedure);
					ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					if (!data.IsNullOrEmpty())
					{
						var NData = data.ToList();
						list_datas = data.AsEnumerable()
							.Select(row => new eNiwarn.Domain.Entities.Internal.NewDashboardData
							{
								OfficeId = objData.OfficeId,
								FromDateOrgDashboard = objData.FromDateOrgDashboard,
								ToDateOrgDashboard = objData.ToDateOrgDashboard,
								AppTypeCode = row.AppTypeCode,
								AppTypeDesc = row.AppTypeDesc,
								CarryOver = Convert.ToInt32(row.CarryOver),
								Received = Convert.ToInt32(row.Received),
								NOC_Issued = Convert.ToInt32(row.NOC_Issued),
								Rejected = Convert.ToInt32(row.Rejected),
								UnderProcess = Convert.ToInt32(row.UnderProcess),
								Exemption = Convert.ToInt32(row.Exemption),
								CarryOver_CV = Convert.ToInt32(row.CarryOver_CV),
								Received_CV = Convert.ToInt32(row.Received_CV),
								Completed_CV = Convert.ToInt32(row.Completed_CV),
								UnderProcess_CV = Convert.ToInt32(row.UnderProcess_CV),
							}).ToList();
					}
					objData.ListOfDashboardData = list_datas;
					return (objData, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (objData, 0, ex.Message);
			}
		}

		public async Task<(List<eNiwarn.Domain.Entities.Internal.DashboardFilterData>, int, string)> GetDashboardFilerDetail(int OfficeId, DateTime FDate, DateTime TDate, int apptcode, string StausType, string Query)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<eNiwarn.Domain.Entities.Internal.DashboardFilterData> list_datas = new List<eNiwarn.Domain.Entities.Internal.DashboardFilterData>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", Query);
					parameters.Add("@OfficeId", OfficeId);
					parameters.Add("@FromDate", FDate);
					parameters.Add("@ToDate", TDate);
					parameters.Add("@AppTypeCode", apptcode);
					parameters.Add("@StausType", StausType);
					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var data = await connection.QueryAsync("GetNewDashboardData", parameters, commandType: CommandType.StoredProcedure);
					ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
					if (!data.IsNullOrEmpty())
					{
						list_datas = data.AsEnumerable()
							.Select(row => new eNiwarn.Domain.Entities.Internal.DashboardFilterData
							{
								OfficeId = OfficeId,
								FromDateOrgDashboard = FDate,
								ToDateOrgDashboard = TDate,
								AppTypeCode = apptcode,
								ApplicationCode = row.ApplicationCode,
								ApplicationNumber = row.ApplicationNumber,
								SubmittedDate = row.SubmittedDate,
								AppTypeDesc = row.AppTypeDesc,
								ApplicationPurposeCode = row.ApplicationPurposeCode,
								AppPurposeDesc = row.AppPurposeDesc,
								ProjectName = row.ProjectName,
								NOCNumber = row.NOCNumber,
								QuantumKLD = row.QuantumKLD,
								QuantumKLY = row.QuantumKLY,
								AreaTypeCatCode = row.AreaTypeCatCode,
								AreaTypeCatDesc = row.AreaTypeCatDesc,
								CurrentStageId = row.CurrentStageId,
								CurrentStage = row.CurrentStage,
								CurrentActionId = row.CurrentActionId,
								CurrentStatusDate = row.CurrentStatusDate,
								CurrentUserId = row.CurrentUserId,
								CurrentUserName = row.CurrentUserName,
								EoUserId = row.EoUserId,
								EoUserName = row.EoUserName,
								ApplicationStatus = row.ApplicationStatus,
								StateCode = row.StateCode,
								StageName = row.StageName,
								OfficeName = row.OfficeName,
								SortOfficeName = row.SortOfficeName,
								IsPaymentStatus = row.IsPaymentStatus,
                                NocFilePath = row.NocFilePath
                            }).ToList();
					}
					return (list_datas, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (list_datas, 0, ex.Message);
			}
		}
    }
}
