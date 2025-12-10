using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class AppBasicDetails : IAppBasicDetails
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public AppBasicDetails(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(ApplicationBasicDetails, int, string)> GetAppBasicDetailsDetails(long id)
        {
            ApplicationBasicDetails objData = new ApplicationBasicDetails();
            string ReturnMessage = "";
            int ReturnValue = 0;

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                        foreach (var item in data)
                        {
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
                            applicationBasicDetails.NocFileName= Convert.ToInt32(item.NocFilePath);
                            objData = applicationBasicDetails;
                        }
                    }
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                }
                return (objData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (objData, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, long, string)> UpsertAppBasicDetails(ApplicationBasicDetails entity)
        {
            ApplicationBasicDetails objAppData = new ApplicationBasicDetails();
            try
            {
                if (entity.ApplicationCode == 0 || (entity.ApplicationCode != 0 && entity.IsReviveProcessing == 1))
                {
                    using (var connection = _dapperApplicationContext.CreateConnection())
                    {
                        connection.Open();
                        var parameters = new DynamicParameters();
                        parameters.Add("@bintApplicationCode", entity.ApplicationCode, DbType.Int64);
                        parameters.Add("@bintUserID", entity.UserID, DbType.Int64);
                        parameters.Add("@bintCompanyNameCode", entity.companyProfile.CompanyID, DbType.Int64);
                        parameters.Add("@intApplicationPurposeCode", entity.applicationPurpose.AppPurposeCode, DbType.Int32);
                        parameters.Add("@intQuantumCode", entity.quantum.QuantumCode, DbType.Int32);

                        parameters.Add("@intApplicationTypeCode", entity.applicationType.AppTypeCode, DbType.Int32);
                        parameters.Add("@intApplicationTypeCatCode", entity.applicationTypeCategory.AppTypeCatCode, DbType.Int32);
                        parameters.Add("@intWaterQualityTypeCode", entity.waterQualityType.WaterQualityCode, DbType.Int32);
                        parameters.Add("@intApplicationSubTypeCode", entity.applicationSubType.AppSubTypeCode, DbType.Int32);

                        parameters.Add("@intEC", entity.EC, DbType.Int32);
                        parameters.Add("@strOldApplicationNumber", entity.OldApplicationNumber, DbType.String);

                        parameters.Add("@strAddress", entity.Address, DbType.String);
                        parameters.Add("@intStateCode", entity.states.StateCode, DbType.Int32);
                        parameters.Add("@intDistrictCode", entity.districts.DistrictCode, DbType.Int32);

                        parameters.Add("@intSubDistrict", entity.subDistrictBlocks.BlockCode, DbType.Int32);
                        parameters.Add("@intPincode", entity.Pincode, DbType.Int32);
                        parameters.Add("@dcLatitude", entity.Latitude, DbType.Decimal);
                        parameters.Add("@dcLongitude", entity.Longitude, DbType.Decimal);

                        parameters.Add("@bitisMSME", entity.WhetherIndustryIsMSME, DbType.String);
                        if (entity.WhetherIndustryIsMSME == "Y")
                        {
                            parameters.Add("@intMSMETypeCode", entity.MSMETypeCode, DbType.Int32);
                        }
                        else
                        {
                            parameters.Add("@intMSMETypeCode", 0, DbType.Int32);
                        }
                        // parameters.Add("@intMSMETypeCode", entity.MSMETypeCode, DbType.Int32);
                        parameters.Add("@chIsWetLandArea", entity.isWetLandArea, DbType.String);
                        parameters.Add("@WetLandCode", entity.WetLandCode, DbType.Int32);
                        parameters.Add("@intGWUtilizationPurposeCode", entity.GWUtilizationPurposeCode, DbType.Int32);
                        parameters.Add("@chisExistingNOC", entity.isExistingNOC, DbType.String);
                        parameters.Add("@strProjectName", entity.ProjectName, DbType.String);

                        parameters.Add("@bitOtherCGWA_NOC", entity.OtherCGWA_NOC, DbType.Byte);
                        parameters.Add("@strOtherCGWADepartmentName", entity.OtherCGWADepartmentName, DbType.String);
                        parameters.Add("@dtOtherCGWAFromDate", entity.OtherCGWAFromDate, DbType.DateTime);
                        parameters.Add("@dtOtherCGWAToDate", entity.OtherCGWAToDate, DbType.DateTime);
                        parameters.Add("@dcOtherCGWATotalAmount", entity.OtherCGWATotalAmount, DbType.Decimal);


                        if (entity.GWUtilizationPurposeCode == 1)
                        {
                            parameters.Add("@dtDateOfCommencementExistingNOC", null, DbType.DateTime);
                        }
                        else
                        {
                            parameters.Add("@dtDateOfCommencementExistingNOC", entity.DateOfCommencementExistingNOC, DbType.DateTime);
                        }
                        if (entity.GWUtilizationPurposeCode == 2 && entity.isExistingNOC == 'Y')
                        {
                            parameters.Add("@strExistingNOCNumber", entity.ExistingNOCNumber, DbType.String);
                            parameters.Add("@strOtherCGWAFilePath", entity.OtherCGWAFilePath, DbType.String);
                        }
                        else
                        {
                            parameters.Add("@strExistingNOCNumber", "", DbType.String);
                            parameters.Add("@strOtherCGWAFilePath", "", DbType.String);

                        }
                        parameters.Add("@IntegratedTypeId", entity.IntegratedTypeId);
                        parameters.Add("@intGWRECategoryCode", entity.GWRECategoryCode, DbType.Int32);
                        parameters.Add("@dcGreenBeltArea", entity.GreenBeltArea, DbType.Decimal);
                        parameters.Add("@GreenBeltCheck", entity.GreenBeltCheck);
                        parameters.Add("@SwimmingPoolCheck", entity.SwimmingPoolCheck);
                        parameters.Add("@intGeology", entity.Geology_PP, DbType.Int32);



                        parameters.Add("@bitDrinkingDomesticUse", entity.DrinkingDomesticUse, DbType.Byte);
                        parameters.Add("@bitConstructionUse", entity.ConstructionUse, DbType.Byte);
                        parameters.Add("@bitCommercialUse", entity.CommercialUse, DbType.Byte);
                        parameters.Add("@bitDewateringUse", entity.DewateringUse, DbType.Byte);

                        parameters.Add("@bitSubmitted", false, DbType.Byte);
                        parameters.Add("@bitisActive", true, DbType.Byte);
                        parameters.Add("@intCreatedBy", entity.UserID);

                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                        string @uery = entity.IsReviveProcessing == 1 ? "REVIVE_APPLICATION" : "INSERT_DATA";
                        parameters.Add("@Query", @uery, DbType.String);
                        CommandType? commandType = CommandType.StoredProcedure;
                        connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, null, null, commandType);
                        entity.ErrorMessage = parameters.Get<string>("@Message");
                        entity.OutputID = parameters.Get<long>("@OutputID");
                        connection.Close();

                        if (entity.OutputID > 0)
                        {
                            entity.ApplicationCode = entity.OutputID;
                            var result = await UpdateAppBasicDetail(entity);
                            return (objAppData, result.Item1, result.Item2);

                        }
                    }
                    return (entity, entity.OutputID, entity.ErrorMessage);
                } 
                else
                {
                    var result = await UpdateAppBasicDetail(entity);
                    return (objAppData, result.Item1, result.Item2);
                }
            }
            catch (Exception ex)
            {
                return (objAppData, 0, ex.Message);
            }
        }

        public async Task<(long, string)> UpdateAppBasicDetail(ApplicationBasicDetails entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    if (entityToUpdate.ApplicationCode != 0)
                    {
                        parameters.Add("@bintApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
                        parameters.Add("@bintUserID", entityToUpdate.UserID, DbType.Int64);
                        parameters.Add("@bintCompanyNameCode", entityToUpdate.companyProfile.CompanyID, DbType.Int64);
                        parameters.Add("@intApplicationPurposeCode", entityToUpdate.applicationPurpose.AppPurposeCode, DbType.Int32);
                        parameters.Add("@intQuantumCode", entityToUpdate.quantum.QuantumCode, DbType.Int32);
                        parameters.Add("@intApplicationSubTypeCode", entityToUpdate.applicationSubType.AppSubTypeCode, DbType.Int32);
                        parameters.Add("@intApplicationTypeCode", entityToUpdate.applicationType.AppTypeCode, DbType.Int32);
                        parameters.Add("@intApplicationTypeCatCode", entityToUpdate.applicationTypeCategory.AppTypeCatCode, DbType.Int32);
                        parameters.Add("@intWaterQualityTypeCode", entityToUpdate.waterQualityType.WaterQualityCode, DbType.Int32);
                        parameters.Add("@intEC", entityToUpdate.EC, DbType.Int32); 
                        parameters.Add("@bitisMSME", entityToUpdate.WhetherIndustryIsMSME, DbType.String);
                        if (entityToUpdate.WhetherIndustryIsMSME == "Y")
                        {
                            parameters.Add("@intMSMETypeCode", entityToUpdate.MSMETypeCode, DbType.Int32);
                        }
                        else
                        {
                            parameters.Add("@intMSMETypeCode", 0, DbType.Int32);
                        }
                        parameters.Add("@intGWUtilizationPurposeCode", entityToUpdate.GWUtilizationPurposeCode, DbType.Int32);
                        parameters.Add("@chisExistingNOC", entityToUpdate.isExistingNOC, DbType.String);
                        if (entityToUpdate.GWUtilizationPurposeCode == 1)
                        {
                            parameters.Add("@dtDateOfCommencementExistingNOC", null, DbType.DateTime);
                        }
                        else
                        {
                            parameters.Add("@dtDateOfCommencementExistingNOC", entityToUpdate.DateOfCommencementExistingNOC, DbType.DateTime);
                        }
                        if (entityToUpdate.GWUtilizationPurposeCode == 2 && entityToUpdate.isExistingNOC == 'Y')
                        {
                            parameters.Add("@strExistingNOCNumber", entityToUpdate.ExistingNOCNumber, DbType.String);
                        }
                        else
                        {
                            parameters.Add("@strExistingNOCNumber", "", DbType.String);

                        }
                        parameters.Add("@intGWRECategoryCode", entityToUpdate.GWRECategoryCode, DbType.Int32);
                        parameters.Add("@bitDrinkingDomesticUse", entityToUpdate.DrinkingDomesticUse, DbType.Byte);
                        parameters.Add("@bitConstructionUse", entityToUpdate.ConstructionUse, DbType.Byte);
                        parameters.Add("@bitCommercialUse", entityToUpdate.CommercialUse, DbType.Byte);
                        parameters.Add("@bitDewateringUse", entityToUpdate.DewateringUse, DbType.Byte); 
                        parameters.Add("@strAddress", entityToUpdate.Address, DbType.String);
                        parameters.Add("@intStateCode", entityToUpdate.states.StateCode, DbType.Int32);
                        parameters.Add("@intDistrictCode", entityToUpdate.districts.DistrictCode, DbType.Int32);

                        parameters.Add("@bitOtherCGWA_NOC", entityToUpdate.OtherCGWA_NOC, DbType.Byte);
                        parameters.Add("@strOtherCGWADepartmentName", entityToUpdate.OtherCGWADepartmentName, DbType.String);
                        parameters.Add("@dtOtherCGWAFromDate", entityToUpdate.OtherCGWAFromDate, DbType.DateTime);
                        parameters.Add("@dtOtherCGWAToDate", entityToUpdate.OtherCGWAToDate, DbType.DateTime);
                        parameters.Add("@dcOtherCGWATotalAmount", entityToUpdate.OtherCGWATotalAmount, DbType.Decimal);

                        parameters.Add("@intSubDistrict", entityToUpdate.subDistrictBlocks.BlockCode, DbType.Int32);
                        parameters.Add("@intPincode", entityToUpdate.Pincode, DbType.Int32);
                        parameters.Add("@dcLatitude", entityToUpdate.Latitude, DbType.Decimal);
                        parameters.Add("@dcLongitude", entityToUpdate.Longitude, DbType.Decimal); 
                        parameters.Add("@chIsWetLandArea", entityToUpdate.isWetLandArea, DbType.String);
                        parameters.Add("@WetLandCode", entityToUpdate.WetLandCode, DbType.Int32);
                        parameters.Add("@strProjectName", entityToUpdate.ProjectName, DbType.String); 
                        parameters.Add("@dcGreenBeltArea", entityToUpdate.GreenBeltArea, DbType.Decimal);
                        parameters.Add("@GreenBeltCheck", entityToUpdate.GreenBeltCheck);
                        parameters.Add("@SwimmingPoolCheck", entityToUpdate.SwimmingPoolCheck);
                        parameters.Add("@intGeology", entityToUpdate.Geology_PP, DbType.Int32);
                        parameters.Add("@bitisActive", true, DbType.Byte);
                        parameters.Add("@intModifiedBy", entityToUpdate.UserID);
                        parameters.Add("@IntegratedTypeId", entityToUpdate.IntegratedTypeId);
                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200); 
                        parameters.Add("@Query", "UPDATE_APPBASIC_AND_LOCATION_DATA", DbType.String);

                        CommandType? commandType = CommandType.StoredProcedure;
                        connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, null, null, commandType);
                         
                        entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
                        entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
                    }
                    connection.Close();


                    return (entityToUpdate.OutputID, entityToUpdate.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(ConstructionCompletionM, int, string)> sp_ConstructionCompletionDetails(ConstructionCompletionM objData,Attachments attachments)
        {
            ConstructionCompletionM constructionCompletionM=new ConstructionCompletionM();
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", objData.ApplicationCode, DbType.Int64);
                    parameters.Add("@strGWCONSTRUCTION", objData.GWCONSTRUCTION, DbType.String);
                    parameters.Add("@strNOCTAKEN", objData.NOCTAKEN, DbType.String);
                    parameters.Add("@strNOCNO", objData.NOCNO, DbType.String);
                    parameters.Add("@dtVALIDUPTO", objData.VALIDUPTO, DbType.Date);
                    parameters.Add("@intQUANTUM", objData.QUANTUM, DbType.Int32);
                    parameters.Add("@dtSTARTDCONSTRUCTION", objData.STARTDCONSTRUCTION, DbType.Date);
                    parameters.Add("@dtDATEOFCOMPLETION", objData.DATEOFCOMPLETION, DbType.Date); 
                    parameters.Add("@FileDrive", attachments.uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", attachments.uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", attachments.uploadFile.FileType, DbType.String);
                    parameters.Add("@intCreatedBy", attachments.CreatedBy);

                    //parameters.Add("@COMPLETIONCERTIFICATE", "", DbType.String);
                    //parameters.Add("@NOCCERTIFICATE", "", DbType.String); 
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPSERT_DATA", DbType.String);
                    var data = await connection.ExecuteAsync("sp_ConstructionCompletionDetails", param: parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    return (constructionCompletionM, ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (constructionCompletionM, 0, ex.Message);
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
                    parameters.Add("@Query", "APP_BASIC_EXISTING_NOC", DbType.String);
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
        public async Task<(Attachments, int, string)> sp_EvaluationOtherCGWAAttachment(Attachments attachments)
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
                    parameters.Add("@Query", "APP_BASIC_EXISTING_OTHER_CGWA_NOC", DbType.String);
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
        public async Task<(int, string)> sp_DeleteConstructionUserIfNotUse(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@AppCode", AppCode, DbType.Int64);
                    var data = await connection.QueryAsync("sp_DeleteConstructionUserIfNotUse", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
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

        public async Task<(int, string)> sp_ExistingNOCCheckForNOCAPAndSamePortal(string existingNOCNumber)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@strExistingNOCNumber", existingNOCNumber, DbType.String);
                    parameters.Add("@Query", "FIND_EXISTING_NOCNUMBER_DATA", DbType.String);
                    var data = await connection.QueryAsync("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(List<ApplicationBasicDetails>, int, string)> GetApplicationForAdmin(int ApplicationTypeId, string ApplicationNumber, DateTime FromDate, DateTime ToDate)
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
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NotProposedGWAbstractionStructuresCode);
                            
                            applicationBasicDetails.ApplicationStatus = Convert.ToString(item.AppStatusDesc);  
                          //  applicationBasicDetails.NocFileName = Convert.ToInt32(item.NoOfExistingGWAbstractionStructuresCode);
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


        public async Task<(long, int, string)> UpsertApplicationExemptionGWD(ApplicationBasicDetails entityToUpdate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            long ReturnAppCode = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@ApplicationCode", entityToUpdate.ApplicationCode);
                    parameters.Add("@UserID", entityToUpdate.UserID);
                    parameters.Add("@AppTypeCode", entityToUpdate.applicationType.AppTypeCode);
                    parameters.Add("@AppTypeCatCode", entityToUpdate.applicationTypeCategory.AppTypeCatCode);
                    parameters.Add("@AppSubTypeCode", entityToUpdate.applicationSubType.AppSubTypeCode);
                    parameters.Add("@WaterQualityCode", entityToUpdate.waterQualityType.WaterQualityCode);
                    parameters.Add("@GWUtilizationPurposeCode", entityToUpdate.GWUtilizationPurposeCode);
                    parameters.Add("@ApplicationPurposeCode", entityToUpdate.ApplicationPurposeCode);
                    parameters.Add("@DateOfCommencementExistingNOC", entityToUpdate.DateOfCommencementExistingNOC);
                    parameters.Add("@DrinkingDomesticUse", entityToUpdate.DrinkingDomesticUse);
                    parameters.Add("@ConstructionUse", entityToUpdate.ConstructionUse);

                    parameters.Add("@StateCode", entityToUpdate.states.StateCode);
                    parameters.Add("@DistrictCode", entityToUpdate.districts.DistrictCode);
                    parameters.Add("@SubDistrict", entityToUpdate.subDistrictBlocks.BlockCode);
                    parameters.Add("@Address", entityToUpdate.Address);
                    parameters.Add("@Pincode", entityToUpdate.Pincode);

                    parameters.Add("@NoOfFamilyMember", entityToUpdate.applicationIndivisualHouseHold.NoOfFamilyMember);
                    parameters.Add("@WaterRequirementInLtr", entityToUpdate.applicationIndivisualHouseHold.WaterRequirementInLtr);
                    parameters.Add("@WaterRequirementInKltr", entityToUpdate.applicationIndivisualHouseHold.WaterRequirementInKltr);

                    parameters.Add("@LandHoldingArea", entityToUpdate.applicationAgricultureActivities.LandHoldingArea);
                    parameters.Add("@LandDetailsKhasraNo", entityToUpdate.applicationAgricultureActivities.LandDetailsKhasraNo);
                    parameters.Add("@GramPanchayatName", entityToUpdate.applicationAgricultureActivities.GramPanchayatName);
                    parameters.Add("@WaterRequirementKltr", entityToUpdate.applicationAgricultureActivities.WaterRequirementKltr);

                    parameters.Add("@CreatedBy", entityToUpdate.UserID);
                    parameters.Add("@Query", "FOR_UPSERT");
                    parameters.Add("@ReturnId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    CommandType? commandType = CommandType.StoredProcedure;
                    connection.Execute("UpsertApplicationExemptionGWD", parameters, null, null, commandType);

                    ReturnAppCode = parameters.Get<long>("@ReturnId");
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<Int32>("@OutputID");

                    connection.Close();
                    return (ReturnAppCode, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, 0, ex.Message);
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> GetExemptionGroundWaterDetails(long appCode, long userCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", appCode);
                    parameters.Add("@UserID", userCode);
                    parameters.Add("@Query", "GET_BY_APP_CODE");
                    parameters.Add("@ReturnId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryMultipleAsync("UpsertApplicationExemptionGWD", parameters, commandType: CommandType.StoredProcedure);
                    var AppBasicDetailsData = data.Read<dynamic>().FirstOrDefault();
                    if (AppBasicDetailsData != null)
                    {

                        applicationBasicDetails.ApplicationCode = AppBasicDetailsData.ApplicationCode;
                        applicationBasicDetails.UserID = AppBasicDetailsData.UserID;
                        applicationBasicDetails.applicationPurpose.AppPurposeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationPurposeCode);
                        applicationBasicDetails.applicationSubType.AppSubTypeCode = Convert.ToInt32(AppBasicDetailsData.AppSubTypeCode);
                        applicationBasicDetails.applicationType.AppTypeCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCode);
                        applicationBasicDetails.ApplicationTypeCode= Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCode);
                        applicationBasicDetails.applicationTypeCategory.AppTypeCatCode = Convert.ToInt32(AppBasicDetailsData.ApplicationTypeCatCode);
                        applicationBasicDetails.waterQualityType.WaterQualityCode = Convert.ToInt32(AppBasicDetailsData.WaterQualityTypeCode);
                        applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(AppBasicDetailsData.GWUtilizationPurposeCode);
                        applicationBasicDetails.DateOfCommencementExistingNOC = AppBasicDetailsData.DateOfCommencementExistingNOC;
                        applicationBasicDetails.ProjectName = AppBasicDetailsData.ProjectName;
                        applicationBasicDetails.offices.OfficeID = Convert.ToInt32(AppBasicDetailsData.OfficeId);
                        applicationBasicDetails.states.StateCode = Convert.ToInt32(AppBasicDetailsData.StateCode);
                        applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(AppBasicDetailsData.DistrictCode);
                        applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(AppBasicDetailsData.SubDistrict);
                        applicationBasicDetails.Address = AppBasicDetailsData.Address;
                        applicationBasicDetails.Pincode = Convert.ToInt32(AppBasicDetailsData.Pincode);
                        applicationBasicDetails.DrinkingDomesticUse = Convert.ToBoolean(AppBasicDetailsData.DrinkingDomesticUse);
                        applicationBasicDetails.ConstructionUse = Convert.ToBoolean(AppBasicDetailsData.ConstructionUse);
                        applicationBasicDetails.ApplicationStatus = AppBasicDetailsData.ApplicationStatus.ToString();
                        applicationBasicDetails.isActive = Convert.ToBoolean(AppBasicDetailsData.isActive);
                        applicationBasicDetails.CreatedBy = Convert.ToInt32(AppBasicDetailsData.CreatedBy);
                        applicationBasicDetails.CreatedOn = Convert.ToDateTime(AppBasicDetailsData.CreatedOn);
                        applicationBasicDetails.ModifiedBy = Convert.ToInt32(AppBasicDetailsData.ModifiedBy);
                        applicationBasicDetails.ModifiedOn = Convert.ToDateTime(AppBasicDetailsData.ModifiedOn);

                        applicationBasicDetails.applicationIndivisualHouseHold = data.Read<eNiwarn.Domain.Entities.PP.ApplicationIndivisualHouseHold>().FirstOrDefault();
                        applicationBasicDetails.applicationAgricultureActivities = data.Read<eNiwarn.Domain.Entities.PP.ApplicationAgricultureActivities>().FirstOrDefault();

                        var newDataGet = applicationBasicDetails;
                        ReturnValue = parameters.Get<Int32>("@OutputID");
                        ReturnMessage = parameters.Get<string>("@Message");
                        connection.Close();
                        return (newDataGet, ReturnValue, ReturnMessage);
                    }
                    else
                    {
                        return (applicationBasicDetails, ReturnValue, ReturnMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }
        }
        public async Task<(int, string)> RevivalFeeOff(RevivalWaiveOff objD, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", objD.ApplicationCode, DbType.Int64);
                    parameters.Add("@IsRevivalFeeApplicable", objD.IsRevivalFeeApplicable);
                    parameters.Add("@RevivalWaiveOffRemarks", objD.RevivalWaiveOffRemarks);
                    parameters.Add("@RevivalWaiveOffFilePath", objD.RevivalWaiveOffFilePath);

                    parameters.Add("@EOIsRevivalFeeApplicable", objD.EOIsRevivalFeeApplicable);
                    parameters.Add("@EORevivalWaiveOffRemarks", objD.EORevivalWaiveOffRemarks);
                    parameters.Add("@EORevivalWaiveOffFilePath", objD.EORevivalWaiveOffFilePath);
                    parameters.Add("@InternalUserId", objD.InternalUserId);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    var data = await connection.ExecuteAsync("Sp_RevivalFeeWaiveOff", param: parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(RevivalWaiveOff, int, string)> GetRevivalWaiveOff(long ApplicationCode)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            RevivalWaiveOff objData = new RevivalWaiveOff();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_BY_APP_CODE", DbType.String);
                    var data = await connection.QueryAsync<RevivalWaiveOff>("Sp_RevivalFeeWaiveOff", parameters, commandType: CommandType.StoredProcedure); 
                    connection.Close();
                    objData = data.FirstOrDefault();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (objData,ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objData,0, ex.Message+" "+ex.InnerException?.ToString());
            }
        }
    }
}
