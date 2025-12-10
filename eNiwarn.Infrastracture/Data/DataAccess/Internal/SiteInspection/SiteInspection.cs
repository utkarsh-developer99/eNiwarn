using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal.SiteInspection;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Internal.SiteInspection
{
    public class SiteInspection : ISiteInspection
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public SiteInspection(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {

            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(SiteInspection_PZDetails, int, string)> SiteInspection_PZDetailsAttachment(SiteInspection_PZDetails siteInspection_PZ)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", siteInspection_PZ.AppCode, DbType.Int64);
                    parameters.Add("@bintSiteInspectionID", siteInspection_PZ.SiteInspectionID, DbType.Int64);
                    parameters.Add("@intNos_PZWithDWLR", siteInspection_PZ.Nos_PZWithDWLR, DbType.Int32);
                    parameters.Add("@intNos_PZWithTelemetry", siteInspection_PZ.Nos_PZWithTelemetry, DbType.Int32);
                    parameters.Add("@strNosOfPZ_Remarks", siteInspection_PZ.NosOfPZ_Remarks, DbType.String);
                    parameters.Add("@strFolderName", siteInspection_PZ.FolderName, DbType.String);
                    parameters.Add("@strPhotoPath", siteInspection_PZ.PhotoPath, DbType.String);
                    parameters.Add("@dcLatitude", siteInspection_PZ.Latitude, DbType.Decimal);
                    parameters.Add("@dcLongitude", siteInspection_PZ.Longitude, DbType.Decimal);
                    
                    parameters.Add("@Query", "ATTACHMENT_INSERT_PZ_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (siteInspection_PZ, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (siteInspection_PZ, 0, ex.Message);
            }
        }

        public async Task<(IList<SiteInspection_PZDetails>, int, string)> GetSiteInspection_PZDetailsAttachmentlist(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var Obj_List = new List<SiteInspection_PZDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", AppCode, DbType.Int64);                  
                    parameters.Add("@Query", "ATTACHMENT_PZ_LIST_BY_APPCODE_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    dynamic data = await connection.QueryAsync<SiteInspection_PZDetails>("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (Obj_List, 0, ex.Message);
            }
        }

        public async Task<(int, string)> DeleteAttachmentFile(long ApplicationCode, string AttachmentTypeCode)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@longAttachment_PZ_ID", AttachmentTypeCode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_PZ_ATTACHMENT", DbType.String);
                    var data = await connection.QueryAsync("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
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

        public async Task<(dynamic, int, string)> GetListConditionAsPerNOC(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            dynamic Obj_List = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@Query", "CONDITION_AS_PER_NOC_LIST_BY_APPCODE_SI", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);                  
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    Obj_List = data.FirstOrDefault();
                    connection.Close();
                    return (Obj_List, ReturnValue, ReturnMessage);
                };
            }         
            catch (Exception ex)
            {
                return (Obj_List, 0, ex.Message);
            }
        }

        public async Task<(SiteInspectionDetail, int, string)> AddConditionAsPerNOCData(SiteInspectionDetail siteInspection)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", siteInspection.AppCode, DbType.Int64);
                    parameters.Add("@bintCreatedBy", siteInspection.CreatedBy, DbType.Int64);
                    parameters.Add("@dtDateOfInspection", siteInspection.DateOfInspection, DbType.DateTime);
                    parameters.Add("@dcQuantumKLD", siteInspection.QuantumKLD, DbType.Decimal);
                    parameters.Add("@strQuantumKLD_Remarks", siteInspection.QuantumKLD_Remarks, DbType.String);
                    parameters.Add("@intNos_DW", siteInspection.Nos_DW, DbType.Int32);
                    parameters.Add("@intNos_TW", siteInspection.Nos_TW, DbType.Int32);
                    parameters.Add("@intNos_BW", siteInspection.Nos_BW, DbType.Int32);
                    parameters.Add("@intNos_DCBW", siteInspection.Nos_DCBW, DbType.Int32);
                    parameters.Add("@strNoOfStrucures_Remarks", siteInspection.NoOfStrucures_Remarks, DbType.String);
                    parameters.Add("@intNos_WellsDWLR", siteInspection.Nos_WellsDWLR, DbType.Int32);
                    parameters.Add("@strNos_WellsDWLR_Remarks", siteInspection.Nos_WellsDWLR_Remarks, DbType.String);
                    parameters.Add("@intWorkingStatusOfDWLR", siteInspection.WorkingStatusOfDWLR, DbType.Int32);
                    parameters.Add("@strWorkingStatusOfDWLR_Remarks", siteInspection.WorkingStatusOfDWLR_Remarks, DbType.String);
                    parameters.Add("@dcDeWateringKLD", siteInspection.DeWateringKLD, DbType.Decimal);
                    parameters.Add("@strDeWateringKLD_Remarks", siteInspection.DeWateringKLD_Remarks, DbType.String);
                    parameters.Add("@intNos_Minepits", siteInspection.Nos_Minepits, DbType.Int32);
                    parameters.Add("@intNos_Pumps", siteInspection.Nos_Pumps, DbType.Int32);
                    parameters.Add("@strNos_MinePitsPumps_Remarks", siteInspection.Nos_MinePitsPumps_Remarks, DbType.String);
                    parameters.Add("@intNos_DeWateringStructresDWLR", siteInspection.Nos_DeWateringStructresDWLR, DbType.Int32);
                    parameters.Add("@strNoOfDeWateringStrucure_Remarks", siteInspection.NoOfDeWateringStrucure_Remarks, DbType.String);
                    parameters.Add("@intIsGWDataSubmitted", siteInspection.IsGWDataSubmitted, DbType.Int32);
                    parameters.Add("@dtGWDataSubmittedUpto", siteInspection.GWDataSubmittedUpto, DbType.DateTime);
                    parameters.Add("@strGWDataSubmitted_Remarks", siteInspection.GWDataSubmitted_Remarks, DbType.String);
                    parameters.Add("@intNos_PZ", siteInspection.Nos_PZ, DbType.Int32);
                    parameters.Add("@strPZ_Remarks", siteInspection.PZ_Remarks, DbType.String);                   
                    //parameters.Add("@intNos_PZWithDWLR", siteInspection.Nos_PZWithDWLR, DbType.Int32);
                    //parameters.Add("@intNos_PZWithTelemetry", siteInspection.Nos_PZWithTelemetry, DbType.Int32);
                    //parameters.Add("@strNosOfPZ_Remarks", siteInspection.NosOfPZ_Remarks, DbType.String);
                    parameters.Add("@intIsWaterLevelDataSubmitted", siteInspection.IsWaterLevelDataSubmitted, DbType.Int32);
                    parameters.Add("@strIsWaterLevelDataSubmitted_Remarks", siteInspection.IsWaterLevelDataSubmitted_Remarks, DbType.String);
                    parameters.Add("@intIsWaterQualityDataSubmitted", siteInspection.IsWaterQualityDataSubmitted, DbType.Int32);
                    parameters.Add("@chWaterQualityDataSubmittedUpto", siteInspection.WaterQualityDataSubmittedUpto, DbType.String);
                    parameters.Add("@strWaterQualityDataSubmitted_Remarks", siteInspection.WaterQualityDataSubmitted_Remarks, DbType.String);
                    parameters.Add("@intNos_WellMonitoredAround", siteInspection.Nos_WellMonitoredAround, DbType.Int32);
                    parameters.Add("@strWellMonitored_Remarks", siteInspection.WellMonitored_Remarks, DbType.String);
                    parameters.Add("@intIsWLWellsDataSubmittedRO", siteInspection.IsWLWellsDataSubmittedRO, DbType.Int32);
                    parameters.Add("@strWLWellsData_Remarks", siteInspection.WLWellsData_Remarks, DbType.String);
                    parameters.Add("@dcRechargeKLY", siteInspection.RechargeKLY, DbType.Decimal);
                    parameters.Add("@strReahcrageKLY_Remarks", siteInspection.ReahcrageKLY_Remarks, DbType.String);
                    parameters.Add("@intNoOfRechargeStructuresInside", siteInspection.NoOfRechargeStructuresInside, DbType.Int32);
                    parameters.Add("@strNoOfRechargeStructuresInside_Remarks", siteInspection.NoOfRechargeStructuresInside_Remarks, DbType.String);
                    parameters.Add("@intNoOfRechargeStructuresOutside", siteInspection.NoOfRechargeStructuresOutside, DbType.Int32);
                    parameters.Add("@strNoOfRechargeStructuresOutside_Remarks", siteInspection.NoOfRechargeStructuresOutside_Remarks, DbType.String);
                    parameters.Add("@intIsSTPInstalled", siteInspection.IsSTPInstalled, DbType.Int32);
                    parameters.Add("@strSTPInstalled_Remarks", siteInspection.STPInstalled_Remarks, DbType.String);
                    parameters.Add("@strDeWateringActivities", siteInspection.DeWateringActivities, DbType.String);
                    parameters.Add("@strDeWateringActivities_Remarks", siteInspection.DeWateringActivities_Remarks, DbType.String);

                    parameters.Add("@bitisActive", false, DbType.Byte);

                    parameters.Add("@Query", "INSERT_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<SiteInspectionDetail>("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data.FirstOrDefault(), ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (siteInspection, 0, ex.Message);
            }
        }

        public async Task<(SiteInspectionDetail, int, string)> GetByAppCodeSiteInspection_Details(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var Obj = new SiteInspectionDetail();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@Query", "GET_BY_APPCODE_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<SiteInspectionDetail>("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");                   
                    connection.Close();
                    return (data.FirstOrDefault(), ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (Obj, 0, ex.Message);
            }
        }

        public async Task<(int, string)> UpdateConditionAsPerNOCData(SiteInspectionDetail siteInspection)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", siteInspection.AppCode, DbType.Int64);
                    parameters.Add("@bintSiteInspectionID", siteInspection.SiteInspectionID, DbType.Int64);
                    parameters.Add("@bintCreatedBy", siteInspection.CreatedBy, DbType.Int64);
                    parameters.Add("@dtDateOfInspection", siteInspection.DateOfInspection, DbType.DateTime);
                    parameters.Add("@dcQuantumKLD", siteInspection.QuantumKLD, DbType.Decimal);
                    parameters.Add("@strQuantumKLD_Remarks", siteInspection.QuantumKLD_Remarks, DbType.String);
                    parameters.Add("@intNos_DW", siteInspection.Nos_DW, DbType.Int32);
                    parameters.Add("@intNos_TW", siteInspection.Nos_TW, DbType.Int32);
                    parameters.Add("@intNos_BW", siteInspection.Nos_BW, DbType.Int32);
                    parameters.Add("@intNos_DCBW", siteInspection.Nos_DCBW, DbType.Int32);
                    parameters.Add("@strNoOfStrucures_Remarks", siteInspection.NoOfStrucures_Remarks, DbType.String);
                    parameters.Add("@intNos_WellsDWLR", siteInspection.Nos_WellsDWLR, DbType.Int32);
                    parameters.Add("@strNos_WellsDWLR_Remarks", siteInspection.Nos_WellsDWLR_Remarks, DbType.String);
                    parameters.Add("@intWorkingStatusOfDWLR", siteInspection.WorkingStatusOfDWLR, DbType.Int32);
                    parameters.Add("@strWorkingStatusOfDWLR_Remarks", siteInspection.WorkingStatusOfDWLR_Remarks, DbType.String);
                    parameters.Add("@dcDeWateringKLD", siteInspection.DeWateringKLD, DbType.Decimal);
                    parameters.Add("@strDeWateringKLD_Remarks", siteInspection.DeWateringKLD_Remarks, DbType.String);
                    parameters.Add("@intNos_Minepits", siteInspection.Nos_Minepits, DbType.Int32);
                    parameters.Add("@intNos_Pumps", siteInspection.Nos_Pumps, DbType.Int32);
                    parameters.Add("@strNos_MinePitsPumps_Remarks", siteInspection.Nos_MinePitsPumps_Remarks, DbType.String);
                    parameters.Add("@intNos_DeWateringStructresDWLR", siteInspection.Nos_DeWateringStructresDWLR, DbType.Int32);
                    parameters.Add("@strNoOfDeWateringStrucure_Remarks", siteInspection.NoOfDeWateringStrucure_Remarks, DbType.String);
                    parameters.Add("@intIsGWDataSubmitted", siteInspection.IsGWDataSubmitted, DbType.Int32);
                    parameters.Add("@dtGWDataSubmittedUpto", siteInspection.GWDataSubmittedUpto, DbType.DateTime);
                    parameters.Add("@strGWDataSubmitted_Remarks", siteInspection.GWDataSubmitted_Remarks, DbType.String);
                    parameters.Add("@intNos_PZ", siteInspection.Nos_PZ, DbType.Int32);
                    parameters.Add("@strPZ_Remarks", siteInspection.PZ_Remarks, DbType.String);
                    //parameters.Add("@intNos_PZWithDWLR", siteInspection.Nos_PZWithDWLR, DbType.Int32);
                    //parameters.Add("@intNos_PZWithTelemetry", siteInspection.Nos_PZWithTelemetry, DbType.Int32);
                    //parameters.Add("@strNosOfPZ_Remarks", siteInspection.NosOfPZ_Remarks, DbType.String);
                    parameters.Add("@intIsWaterLevelDataSubmitted", siteInspection.IsWaterLevelDataSubmitted, DbType.Int32);
                    parameters.Add("@strIsWaterLevelDataSubmitted_Remarks", siteInspection.IsWaterLevelDataSubmitted_Remarks, DbType.String);
                    parameters.Add("@intIsWaterQualityDataSubmitted", siteInspection.IsWaterQualityDataSubmitted, DbType.Int32);
                    parameters.Add("@chWaterQualityDataSubmittedUpto", siteInspection.WaterQualityDataSubmittedUpto, DbType.String);
                    parameters.Add("@strWaterQualityDataSubmitted_Remarks", siteInspection.WaterQualityDataSubmitted_Remarks, DbType.String);
                    parameters.Add("@intNos_WellMonitoredAround", siteInspection.Nos_WellMonitoredAround, DbType.Int32);
                    parameters.Add("@strWellMonitored_Remarks", siteInspection.WellMonitored_Remarks, DbType.String);
                    parameters.Add("@intIsWLWellsDataSubmittedRO", siteInspection.IsWLWellsDataSubmittedRO, DbType.Int32);
                    parameters.Add("@strWLWellsData_Remarks", siteInspection.WLWellsData_Remarks, DbType.String);
                    parameters.Add("@dcRechargeKLY", siteInspection.RechargeKLY, DbType.Decimal);
                    parameters.Add("@strReahcrageKLY_Remarks", siteInspection.ReahcrageKLY_Remarks, DbType.String);
                    parameters.Add("@intNoOfRechargeStructuresInside", siteInspection.NoOfRechargeStructuresInside, DbType.Int32);
                    parameters.Add("@strNoOfRechargeStructuresInside_Remarks", siteInspection.NoOfRechargeStructuresInside_Remarks, DbType.String);
                    parameters.Add("@intNoOfRechargeStructuresOutside", siteInspection.NoOfRechargeStructuresOutside, DbType.Int32);
                    parameters.Add("@strNoOfRechargeStructuresOutside_Remarks", siteInspection.NoOfRechargeStructuresOutside_Remarks, DbType.String);
                    parameters.Add("@intIsSTPInstalled", siteInspection.IsSTPInstalled, DbType.Int32);
                    parameters.Add("@strSTPInstalled_Remarks", siteInspection.STPInstalled_Remarks, DbType.String);
                    parameters.Add("@strDeWateringActivities", siteInspection.DeWateringActivities, DbType.String);
                    parameters.Add("@strDeWateringActivities_Remarks", siteInspection.DeWateringActivities_Remarks, DbType.String);

                    parameters.Add("@bitisActive", false, DbType.Byte);

                    parameters.Add("@Query", "UPDATE_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return ( ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(int, string)> SiteInspectionRechareStructureDetailsAttachment(SiteInspection_RechargeInsideAndOutsideDetails siteInspection_Recharge)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", siteInspection_Recharge.AppCode, DbType.Int64);
                    parameters.Add("@bintSiteInspectionID", siteInspection_Recharge.SiteInspectionID, DbType.Int64);

                    parameters.Add("@intTypeOfRechargeStructureCode", siteInspection_Recharge.TypeOfRechargeStructureCode, DbType.Int32);
                    parameters.Add("@strLocationStatusFromPremises", siteInspection_Recharge.LocationStatusFromPremises, DbType.String);

                    parameters.Add("@intIsStructureMaintained", siteInspection_Recharge.IsStructureMaintained, DbType.Int32);
                    parameters.Add("@strLocationOfStructure", siteInspection_Recharge.LocationOfStructure, DbType.String);
                    parameters.Add("@strRechargeStructureRemarks", siteInspection_Recharge.RechargeStructureRemarks, DbType.String);

                    parameters.Add("@strFolderName", siteInspection_Recharge.FolderName, DbType.String);
                    parameters.Add("@strPhotoPath", siteInspection_Recharge.PhotoPath, DbType.String);
                    parameters.Add("@dcLatitude", siteInspection_Recharge.Latitude, DbType.Decimal);
                    parameters.Add("@dcLongitude", siteInspection_Recharge.Longitude, DbType.Decimal);

                    parameters.Add("@Query", "ATTACHMENT_INSERT_RECHARESTRUCTURE_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync("sp_SiteInspectionRechareStructure", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return ( 0, ex.Message);
            }
        }

        public async Task<(IList<SiteInspection_RechargeInsideAndOutsideDetails>, int, string)> GetSiteInspectionRechareStructureDetailsAttachmentlist(long AppCode,long siteInspectionID)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var Obj_List = new List<SiteInspection_RechargeInsideAndOutsideDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@bintSiteInspectionID", siteInspectionID, DbType.Int64);
                    parameters.Add("@Query", "RECHARE_STRUCTURE_LIST_BY_APPCODE_SITE_INSPE", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    dynamic data = await connection.QueryAsync<SiteInspection_RechargeInsideAndOutsideDetails>("sp_SiteInspectionRechareStructure", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (Obj_List, 0, ex.Message);
            }
        }

        public async Task<(int, string)> DeleteRechareStructureDetailsAttachmentFile(long applicationCode, string attachmentRechareStructureID)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", applicationCode, DbType.Int64);
                    parameters.Add("@longSiteInspectionRechareStructureID", attachmentRechareStructureID, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_RECHARESTRUCTURE_ATTACHMENT", DbType.String);
                    var data = await connection.QueryAsync("sp_SiteInspectionRechareStructure", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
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

        public async Task<(int, int, string)> submit_SiteInspectionfinal(SiteInspectionDetail siteInspectionDetail)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
                int ReturnPage = 0;

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", siteInspectionDetail.AppCode, DbType.Int64);
                    parameters.Add("@bintSiteInspectionID", siteInspectionDetail.SiteInspectionID, DbType.Int64);
                    parameters.Add("@strPhotoPath", siteInspectionDetail.PhotoPath_STP, DbType.String);    

                    parameters.Add("@intStatusofNOCComplianceCode", siteInspectionDetail.StatusofNOCComplianceCode, DbType.Int32);    
                    parameters.Add("@strNonComplianceReason", siteInspectionDetail.NonComplianceReason, DbType.String);    
                    parameters.Add("@intActionAgainstIndustry", siteInspectionDetail.ActionAgainstIndustry, DbType.Int32);    
                    parameters.Add("@strActionTakenDetailbyRD", siteInspectionDetail.ActionTakenDetailbyRD, DbType.String);    
                    parameters.Add("@dtShowCauseNoticeDate", siteInspectionDetail.ShowCauseNoticeDate, DbType.DateTime);    
                    parameters.Add("@strFollowUpActionTaken", siteInspectionDetail.FollowUpActionTaken, DbType.String);    
                    parameters.Add("@intIsEligibleForRebate", siteInspectionDetail.IsEligibleForRebate, DbType.Int32);                        
                    parameters.Add("@intActionId", siteInspectionDetail.ActionId, DbType.Int32);                        
                    parameters.Add("@strEO_Remarks", siteInspectionDetail.EO_Remarks, DbType.String);                        

                    parameters.Add("@IsSubmit", siteInspectionDetail.IsSubmit);
                    parameters.Add("@OutputReturnPage", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SUBMIT_FINAL_STP_ATTACHMENT_SITE_INSPECTION", DbType.String);
                    var data = await connection.QueryAsync("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnPage = parameters.Get<Int32>("@OutputReturnPage");
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ReturnValue, ReturnPage, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0,0, ex.Message);
            }
        }

        public async Task<(IList<SiteinspecAvailableRebateDetails>, int, string)> GetListNOCForSiteInspection(long userID, string typeForAction)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            IList<SiteinspecAvailableRebateDetails> Obj_List = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longUserId", userID, DbType.Int64);
                    parameters.Add("@strTypeForAction", typeForAction, DbType.String);
                    parameters.Add("@Query", "NOCAP_AVAILABLE_REBATE_SITE_INSPE", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                  //var data = await connection.QueryAsync<SiteinspecAvailableRebateDetails>("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
                    var data = await connection.QueryAsync("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    connection.Close();
                    if (data != null)
                    {
                        Obj_List = data.AsEnumerable().
                            Select(row => new SiteinspecAvailableRebateDetails
                            {
                                NOCAP_Available_Rebate_Detail_ID = row.NOCAP_Available_Rebate_Detail_ID,
                                ApplicationCode = row.ApplicationCode,
                                EO_UserId = row.EO_UserId,
                                Hod_UserId = row.Hod_UserId,
                                ActionId = row.ActionId,
                                ActionDate = row.ActionDate,
                                isActive = row.isActive,
                                EO_Remarks = row.EO_Remarks,
                                HOD_Remarks = row.HOD_Remarks,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ProjectName = row.ProjectName,
                                ApplicationNumber = row.ApplicationNumber,
                                ApplicationPurposeCode = row.ApplicationPurposeCode,
                                ApplicationTypeCode = row.ApplicationTypeCode,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                HOD_UserName = row.HOD_UserName,
                                EO_UserName = row.EO_UserName,
                                EOSubmittedOn = row.EOSubmittedOn,
                                RefAppCode = row.RefAppCode,
                                RefNOCNumber = row.RefNOCNumber,
                                SelfComplianceNOCAPFolderPath = row.SelfComplianceNOCAPFolderPath,
                                IsSubmit=row.IsSubmit
                            }).ToList();
                    } 
                    return (Obj_List, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (Obj_List, 0, ex.Message);
            }
        }

        public async  Task<(SiteinspecAvailableRebateDetails, int, string)> GetByAppCodeNOCForSiteInspection(long appCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            SiteinspecAvailableRebateDetails Obj_List = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@Query", "GET_REBATE_SITE_INSPE", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<SiteinspecAvailableRebateDetails>("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    Obj_List = data.FirstOrDefault();
                    connection.Close();
                    return (Obj_List, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (Obj_List, 0, ex.Message);
            }
        }

        public async Task<(int, string)> submitForRebateSiteInspection(SiteinspecAvailableRebateDetails siteinspecAvailableRebate)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
              
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", siteinspecAvailableRebate.ApplicationCode, DbType.Int64);
                    parameters.Add("@longUserId", siteinspecAvailableRebate.UserId, DbType.Int64);
                    
                    parameters.Add("@intActionId", siteinspecAvailableRebate.ActionId, DbType.Int32);
                    parameters.Add("@strRemarks", siteinspecAvailableRebate.HOD_Remarks, DbType.String);
                    parameters.Add("@intCreatedBy", siteinspecAvailableRebate.CreatedBy, DbType.Int32);
                    parameters.Add("@intRecommendedRenewal", siteinspecAvailableRebate.RecommendedForRenewal, DbType.Int32);
                   
                   
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "REBATE_SUBMIT_TO_ACTION", DbType.String);
                    var data = await connection.QueryAsync("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure);
                
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ReturnValue,  ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0,  ex.Message);
            }
        }

        public async Task<(int, string)> RejectSiteInspectionByEO(long userID, int ActionId, long ApplicationCode,string EO_Remarks)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
           // IList<SiteinspecAvailableRebateDetails> Obj_List = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@longUserId", userID, DbType.Int64);
                    parameters.Add("@intActionId", ActionId, DbType.String);
                    parameters.Add("@strRemarks", EO_Remarks, DbType.String);
                    parameters.Add("@Query", "REBATE_REJECT_BY_EO", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure);
                   // var data = await connection.QueryAsync<SiteinspecAvailableRebateDetails>("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                   // Obj_List = data.ToList();
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

		public async Task<(IList<SiteinspecAvailableRebateDetails>, int, string)> GetListNOCForSiteInspectionCompleted(long userID, string typeForAction, string QueryType)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			IList<SiteinspecAvailableRebateDetails> Obj_List = null;
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@longUserId", userID, DbType.Int64);
					parameters.Add("@strTypeForAction", typeForAction, DbType.String);
					parameters.Add("@Query", QueryType, DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
					var data = await connection.QueryAsync<SiteinspecAvailableRebateDetails>("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
					ReturnMessage = parameters.Get<string>("@Message");
					ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
					Obj_List = data.ToList();
					connection.Close();
					return (Obj_List, ReturnValue, ReturnMessage);
				};
			}
			catch (Exception ex)
			{
				return (Obj_List, 0, ex.Message);
			}
		}

		public async Task<(IList<SiteinspecAvailableRebateDetails>, int, string)> SearchListNOCForSiteInspection(long UserId, string Type, DateTime FromDate, DateTime ToDate, long ApplicationCode, string QueryType)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			IList<SiteinspecAvailableRebateDetails> Obj_List = null;

			string formattedFromDate = FromDate.ToString("dd/MM/yyyy");
			string formattedToDate = ToDate.ToString("dd/MM/yyyy");

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@longUserId", UserId, DbType.Int64);
					parameters.Add("@strTypeForAction", Type, DbType.String);
					parameters.Add("@FromDate", formattedFromDate, DbType.DateTime);
					parameters.Add("@ToDate", formattedToDate, DbType.DateTime);
					parameters.Add("@longApplicationCode", ApplicationCode, DbType.Int64);
					parameters.Add("@Query", QueryType, DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
					var data = await connection.QueryAsync<SiteinspecAvailableRebateDetails>("sp_Rebate_Available_Site_Inspection", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);
					ReturnMessage = parameters.Get<string>("@Message");
					ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
					Obj_List = data.ToList();
					connection.Close();
					return (Obj_List, ReturnValue, ReturnMessage);
				};
			}
			catch (Exception ex)
			{
				return (Obj_List, 0, ex.Message);
			}
		}

        public async Task<(IList<SiteInspectionDetail>, int, string)> FinalViewSubmit(long AppCode, bool IsSubmit, int ActionId, string QueryType, string eo_Remarks)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            IList<SiteInspectionDetail> Obj_List = null;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@IsSubmit", IsSubmit, DbType.Boolean);
                    parameters.Add("@intActionId", ActionId, DbType.Int32);
                    parameters.Add("@Query", "SUBMIT_ON", DbType.String);
                    parameters.Add("@strEO_Remarks", eo_Remarks, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<SiteInspectionDetail>("sp_SiteInspectionAttachment", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120);                   
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    Obj_List = data.ToList();
                    connection.Close();
                    return (Obj_List, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (Obj_List, 0, ex.Message);
            }
        }

    }
}

