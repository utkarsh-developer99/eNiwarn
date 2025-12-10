using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal.EAC;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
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
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static eNiwarn.Domain.Base.Comman;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationBasicDetailsPP : SqlRepository<ApplicationBasicDetails>, IApplicationBasicDetails
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationBasicDetailsPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override async void DeleteAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", id, DbType.Int64);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<ApplicationBasicDetails> FindAsync(long id)
        {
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
                    //var data = await connection.QueryAsync("sp_Pp_ApplicationBasicDetailsForm",parameters, commandType: CommandType.StoredProcedure);
                    ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.PPUserEmail = item.Email;
                            applicationBasicDetails.PPUserMobile = item.Mobile;
                            applicationBasicDetails.PPUserName = item.FirstName + " " + item.LastName;
                            applicationBasicDetails.OfficeEmail = item.OfficeEmail;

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

                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC); ;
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


                            applicationBasicDetails.objUserNswsM.ApprovalId = Convert.ToString(item.ApprovalId);
                            applicationBasicDetails.objUserNswsM.InvestorSwsId = Convert.ToString(item.InvestorSwsId);
                            applicationBasicDetails.objUserNswsM.InvestorReqId = Convert.ToString(item.InvestorReqId);
                            applicationBasicDetails.objUserNswsM.ProjectId = Convert.ToString(item.ProjectId);
                        }

                    }

                    var newDataGet = applicationBasicDetails;

                    var error = parameters.Get<string>("@Message");
                    var Output = parameters.Get<Int64>("@OutputID");
                    applicationBasicDetails.OutputID = Output;
                    applicationBasicDetails.ErrorMessage = error;
                    connection.Close();
                    return newDataGet;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<IEnumerable<ApplicationBasicDetails>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    // var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                        foreach (var item in data)
                        {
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

                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC); ;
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

                            // applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);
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

        public override void InsertAsync(ApplicationBasicDetails entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", entity.UserID, DbType.Int64);
                    parameters.Add("@bintCompanyNameCode", entity.companyProfile.CompanyID, DbType.Int64);
                    parameters.Add("@intApplicationPurposeCode", entity.applicationPurpose.AppPurposeCode, DbType.Int32);
                    parameters.Add("@intQuantumCode", entity.quantum.QuantumCode, DbType.Int32);

                    parameters.Add("@intApplicationSubTypeCode", entity.applicationSubType.AppSubTypeCode, DbType.Int32);
                    parameters.Add("@intApplicationTypeCode", entity.applicationType.AppTypeCode, DbType.Int32);
                    parameters.Add("@intApplicationTypeCatCode", entity.applicationTypeCategory.AppTypeCatCode, DbType.Int32);
                    parameters.Add("@intWaterQualityTypeCode", entity.waterQualityType.WaterQualityCode, DbType.Int32);
                    parameters.Add("@intEC", entity.EC, DbType.Int32);

                    parameters.Add("@strAddress", entity.Address, DbType.String);
                    parameters.Add("@strOldApplicationNumber", entity.OldApplicationNumber, DbType.String);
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
                    parameters.Add("@intGWUtilizationPurposeCode", entity.GWUtilizationPurposeCode, DbType.Int32);
                    parameters.Add("@chisExistingNOC", entity.isExistingNOC, DbType.String);
                    parameters.Add("@strProjectName", entity.ProjectName, DbType.String);

                    parameters.Add("@bitOtherCGWA_NOC", entity.OtherCGWA_NOC, DbType.Byte);
                    parameters.Add("@strOtherCGWADepartmentName", entity.OtherCGWADepartmentName, DbType.String);
                    parameters.Add("@dtOtherCGWAFromDate", entity.OtherCGWAFromDate, DbType.DateTime);
                    parameters.Add("@dtOtherCGWAToDate", entity.OtherCGWAToDate, DbType.DateTime);
                    parameters.Add("@dcOtherCGWATotalAmount", entity.OtherCGWATotalAmount, DbType.Decimal);

                    parameters.Add("@dtDateOfCommencementExistingNOC", entity.DateOfCommencementExistingNOC, DbType.DateTime);

                    if (entity.GWUtilizationPurposeCode == 2 && entity.isExistingNOC == 'Y')
                    {
                        parameters.Add("@strExistingNOCNumber", entity.ExistingNOCNumber, DbType.String);
                        parameters.Add("@strExistingNOCFilePath", entity.ExistingNOCFilePath, DbType.String);
                        parameters.Add("@strOtherCGWAFilePath", entity.OtherCGWAFilePath, DbType.String);
                    }
                    else
                    {
                        parameters.Add("@strExistingNOCNumber", "", DbType.String);
                        parameters.Add("@strExistingNOCFilePath", "", DbType.String);
                        parameters.Add("@strOtherCGWAFilePath", "", DbType.String);
                    }



                    parameters.Add("@intGWRECategoryCode", entity.GWRECategoryCode, DbType.Int32);
                    parameters.Add("@dcGreenBeltArea", entity.GreenBeltArea, DbType.Decimal);

                    //parameters.Add("@dcQuantumKLD", entity.QuantumKLD, DbType.Int32);
                    //parameters.Add("@intQuantumKLY", entity.QuantumKLY, DbType.Decimal);


                    parameters.Add("@bitDrinkingDomesticUse", entity.DrinkingDomesticUse, DbType.Byte);
                    parameters.Add("@bitConstructionUse", entity.ConstructionUse, DbType.Byte);
                    parameters.Add("@bitCommercialUse", entity.CommercialUse, DbType.Byte);
                    parameters.Add("@bitDewateringUse", entity.DewateringUse, DbType.Byte);
                    parameters.Add("@intCreatedBy", entity.UserID);
                    parameters.Add("@bitisActive", true, DbType.Byte);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");


                    connection.Close();

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async void UpdateAsync(ApplicationBasicDetails entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    //var existingEntity = await FindAsync(Convert.ToInt64(entityToUpdate.ApplicationCode));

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

                        parameters.Add("@strAddress", entityToUpdate.Address, DbType.String);
                        parameters.Add("@intStateCode", entityToUpdate.states.StateCode, DbType.Int32);
                        parameters.Add("@intDistrictCode", entityToUpdate.districts.DistrictCode, DbType.Int32);

                        parameters.Add("@intSubDistrict", entityToUpdate.subDistrictBlocks.BlockCode, DbType.Int32);
                        parameters.Add("@intPincode", entityToUpdate.Pincode, DbType.Int32);
                        parameters.Add("@dcLatitude", entityToUpdate.Latitude, DbType.Decimal);
                        parameters.Add("@dcLongitude", entityToUpdate.Longitude, DbType.Decimal);
                        parameters.Add("@bitisMSME", entityToUpdate.WhetherIndustryIsMSME, DbType.String);
                        if (entityToUpdate.WhetherIndustryIsMSME == "Y")
                        {
                            parameters.Add("@intMSMETypeCode", entityToUpdate.MSMETypeCode, DbType.Int32);
                        }
                        else
                        {
                            parameters.Add("@intMSMETypeCode", 0, DbType.Int32);
                        }


                        parameters.Add("@chIsWetLandArea", entityToUpdate.isWetLandArea, DbType.String);
                        parameters.Add("@intGWUtilizationPurposeCode", entityToUpdate.GWUtilizationPurposeCode, DbType.Int32);
                        parameters.Add("@chisExistingNOC", entityToUpdate.isExistingNOC, DbType.String);
                        parameters.Add("@strProjectName", entityToUpdate.ProjectName, DbType.String);

                        parameters.Add("@bitOtherCGWA_NOC", entityToUpdate.OtherCGWA_NOC, DbType.Byte);
                        parameters.Add("@strOtherCGWADepartmentName", entityToUpdate.OtherCGWADepartmentName, DbType.String);
                        parameters.Add("@dtOtherCGWAFromDate", entityToUpdate.OtherCGWAFromDate, DbType.DateTime);
                        parameters.Add("@dtOtherCGWAToDate", entityToUpdate.OtherCGWAToDate, DbType.DateTime);
                        parameters.Add("@dcOtherCGWATotalAmount", entityToUpdate.OtherCGWATotalAmount, DbType.Decimal);

                        if (entityToUpdate.GWUtilizationPurposeCode == 2 && entityToUpdate.isExistingNOC == 'Y')
                        {
                            parameters.Add("@strExistingNOCNumber", entityToUpdate.ExistingNOCNumber, DbType.String);
                            parameters.Add("@strExistingNOCFilePath", entityToUpdate.ExistingNOCFilePath, DbType.String);
                            parameters.Add("@strOtherCGWAFilePath", entityToUpdate.OtherCGWAFilePath, DbType.String);
                        }
                        else
                        {
                            parameters.Add("@strExistingNOCNumber", "", DbType.String);
                            parameters.Add("@strExistingNOCFilePath", "", DbType.String);
                            parameters.Add("@strOtherCGWAFilePath", "", DbType.String);
                        }


                        parameters.Add("@dtDateOfCommencementExistingNOC", entityToUpdate.DateOfCommencementExistingNOC, DbType.DateTime);


                        parameters.Add("@intGWRECategoryCode", entityToUpdate.GWRECategoryCode, DbType.Int32);
                        parameters.Add("@dcGreenBeltArea", entityToUpdate.GreenBeltArea, DbType.Decimal);

                        //parameters.Add("@dcQuantumKLD", entityToUpdate.QuantumKLD, DbType.Int32);
                        //parameters.Add("@intQuantumKLY", entityToUpdate.QuantumKLY, DbType.Decimal);
                        parameters.Add("@intModifiedBy", entityToUpdate.UserID);

                        parameters.Add("@bitDrinkingDomesticUse", entityToUpdate.DrinkingDomesticUse, DbType.Byte);
                        parameters.Add("@bitConstructionUse", entityToUpdate.ConstructionUse, DbType.Byte);
                        parameters.Add("@bitCommercialUse", entityToUpdate.CommercialUse, DbType.Byte);
                        parameters.Add("@bitDewateringUse", entityToUpdate.DewateringUse, DbType.Byte);

                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                        parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                        var data = connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                        entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
                        entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllListByUserID(long userID)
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
                    parameters.Add("@Query", "GET_SELECT_LIST_BY_USERID_DATA", DbType.String);
                    // var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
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
                            applicationBasicDetails.ChargeRevisionStatus = item.ChargeRevisionStatus;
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
                            applicationBasicDetails.RevivalStatus = item.RevivalStatus;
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

        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllPendingpaymentList(long userID)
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
                    parameters.Add("@Query", "PaymentPending", DbType.String);
                    // var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(ApplicationBasicDetails, int, string)> InsertAsyncs(ApplicationBasicDetails entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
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
                        parameters.Add("@strExistingNOCFilePath", entity.ExistingNOCFilePath, DbType.String);
                        parameters.Add("@strOtherCGWAFilePath", entity.OtherCGWAFilePath, DbType.String);
                    }
                    else
                    {
                        parameters.Add("@strExistingNOCNumber", "", DbType.String);
                        parameters.Add("@strExistingNOCFilePath", "", DbType.String);
                        parameters.Add("@strOtherCGWAFilePath", "", DbType.String);
                    }



                    parameters.Add("@intGWRECategoryCode", entity.GWRECategoryCode, DbType.Int32);
                    parameters.Add("@dcGreenBeltArea", entity.GreenBeltArea, DbType.Decimal);

                    //parameters.Add("@dcQuantumKLD", entity.QuantumKLD, DbType.Int32);
                    //parameters.Add("@intQuantumKLY", entity.QuantumKLY, DbType.Decimal);


                    parameters.Add("@bitDrinkingDomesticUse", entity.DrinkingDomesticUse, DbType.Byte);
                    parameters.Add("@bitConstructionUse", entity.ConstructionUse, DbType.Byte);
                    parameters.Add("@bitCommercialUse", entity.CommercialUse, DbType.Byte);
                    parameters.Add("@bitDewateringUse", entity.DewateringUse, DbType.Byte);

                    parameters.Add("@bitSubmitted", false, DbType.Byte);
                    parameters.Add("@bitisActive", true, DbType.Byte);
                    parameters.Add("@intCreatedBy", entity.UserID);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    CommandType? commandType = CommandType.StoredProcedure;
                    connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, null, null, commandType);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();
                    return (entity, Convert.ToInt32(entity.OutputID), entity.ErrorMessage);

                }
            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message);
            }

        }

        public async Task<(ApplicationBasicDetails, int, string)> UpdateAsyncs(ApplicationBasicDetails entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    //var existingEntity = await FindAsync(Convert.ToInt64(entityToUpdate.ApplicationCode));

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

                        parameters.Add("@strAddress", entityToUpdate.Address, DbType.String);
                        parameters.Add("@intStateCode", entityToUpdate.states.StateCode, DbType.Int32);
                        parameters.Add("@intDistrictCode", entityToUpdate.districts.DistrictCode, DbType.Int32);

                        parameters.Add("@intSubDistrict", entityToUpdate.subDistrictBlocks.BlockCode, DbType.Int32);
                        parameters.Add("@intPincode", entityToUpdate.Pincode, DbType.Int32);
                        parameters.Add("@dcLatitude", entityToUpdate.Latitude, DbType.Decimal);
                        parameters.Add("@dcLongitude", entityToUpdate.Longitude, DbType.Decimal);
                        parameters.Add("@bitisMSME", entityToUpdate.WhetherIndustryIsMSME, DbType.String);
                        if (entityToUpdate.WhetherIndustryIsMSME == "Y")
                        {
                            parameters.Add("@intMSMETypeCode", entityToUpdate.MSMETypeCode, DbType.Int32);
                        }
                        else
                        {
                            parameters.Add("@intMSMETypeCode", 0, DbType.Int32);
                        }


                        parameters.Add("@chIsWetLandArea", entityToUpdate.isWetLandArea, DbType.String);
                        parameters.Add("@intGWUtilizationPurposeCode", entityToUpdate.GWUtilizationPurposeCode, DbType.Int32);
                        parameters.Add("@chisExistingNOC", entityToUpdate.isExistingNOC, DbType.String);
                        parameters.Add("@strProjectName", entityToUpdate.ProjectName, DbType.String);

                        parameters.Add("@bitOtherCGWA_NOC", entityToUpdate.OtherCGWA_NOC, DbType.Byte);
                        parameters.Add("@strOtherCGWADepartmentName", entityToUpdate.OtherCGWADepartmentName, DbType.String);
                        parameters.Add("@dtOtherCGWAFromDate", entityToUpdate.OtherCGWAFromDate, DbType.DateTime);
                        parameters.Add("@dtOtherCGWAToDate", entityToUpdate.OtherCGWAToDate, DbType.DateTime);
                        parameters.Add("@dcOtherCGWATotalAmount", entityToUpdate.OtherCGWATotalAmount, DbType.Decimal);


                        if (entityToUpdate.GWUtilizationPurposeCode == 2 && entityToUpdate.isExistingNOC == 'Y')
                        {
                            parameters.Add("@strExistingNOCNumber", entityToUpdate.ExistingNOCNumber, DbType.String);
                            parameters.Add("@strExistingNOCFilePath", entityToUpdate.ExistingNOCFilePath, DbType.String);
                            parameters.Add("@strOtherCGWAFilePath", entityToUpdate.OtherCGWAFilePath, DbType.String);

                        }
                        else
                        {
                            parameters.Add("@strExistingNOCNumber", "", DbType.String);
                            parameters.Add("@strExistingNOCFilePath", "", DbType.String);
                            parameters.Add("@strOtherCGWAFilePath", "", DbType.String);
                        }

                        if (entityToUpdate.GWUtilizationPurposeCode == 1)
                        {
                            parameters.Add("@dtDateOfCommencementExistingNOC", null, DbType.DateTime);
                        }
                        else
                        {
                            parameters.Add("@dtDateOfCommencementExistingNOC", entityToUpdate.DateOfCommencementExistingNOC, DbType.DateTime);
                        }

                        // parameters.Add("@dtDateOfCommencementExistingNOC", entityToUpdate.DateOfCommencementExistingNOC, DbType.DateTime);


                        parameters.Add("@intGWRECategoryCode", entityToUpdate.GWRECategoryCode, DbType.Int32);
                        parameters.Add("@dcGreenBeltArea", entityToUpdate.GreenBeltArea, DbType.Decimal);
                        parameters.Add("@GreenBeltCheck", entityToUpdate.GreenBeltCheck);
                        parameters.Add("@SwimmingPoolCheck", entityToUpdate.SwimmingPoolCheck);

                        //parameters.Add("@dcQuantumKLD", entityToUpdate.QuantumKLD, DbType.Int32);
                        //parameters.Add("@intQuantumKLY", entityToUpdate.QuantumKLY, DbType.Decimal);


                        parameters.Add("@bitDrinkingDomesticUse", entityToUpdate.DrinkingDomesticUse, DbType.Byte);
                        parameters.Add("@bitConstructionUse", entityToUpdate.ConstructionUse, DbType.Byte);
                        parameters.Add("@bitCommercialUse", entityToUpdate.CommercialUse, DbType.Byte);
                        parameters.Add("@bitDewateringUse", entityToUpdate.DewateringUse, DbType.Byte);
                        parameters.Add("@intModifiedBy", entityToUpdate.UserID);
                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                        if (entityToUpdate.states.StateCode != 0)
                        {
                            parameters.Add("@Query", "UPDATE_AppLocation_DATA", DbType.String);
                        }
                        else
                        {
                            parameters.Add("@Query", "UPDATE_AppBasic_DATA", DbType.String);
                        }


                        CommandType? commandType = CommandType.StoredProcedure;
                        connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, null, null, commandType);

                        //await connection.Execute("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                        entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
                        entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
                    }

                    connection.Close();
                }
                return (entityToUpdate, Convert.ToInt32(entityToUpdate.OutputID), entityToUpdate.ErrorMessage);
            }
            catch (Exception ex)
            {
                return (entityToUpdate, 0, ex.Message);
            }

        }

        public async Task<FormLinkActionClassProp> GetFormLinkActiveClass(long AppCode)
        {
            FormLinkActionClassProp obj = new FormLinkActionClassProp();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    //parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<FormLinkActionClassProp>("GetAllFormLinkActiveClass", parameters, commandType: CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return data.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return obj;
            }
        }

        public async Task<(ApplicationBasicDetails, int, string)> GetApplicationBasicDetails(long appCode, long userCode)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@bintUserID", userCode, DbType.Int64);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "GETBY_APPCODE_AND_USERCODE_DATA", DbType.String);
                    //var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.PPUserEmail = item.Email;
                            applicationBasicDetails.PPUserMobile = item.Mobile;
                            applicationBasicDetails.PPUserName = item.FirstName + " " + item.LastName;
                            applicationBasicDetails.NocNumber = item.NOCNumber;
                            applicationBasicDetails.companyProfile.PostalAddress = item.PostalAddress;

                            applicationBasicDetails.AreaTypeCatDesc = Convert.ToString(item.AreaTypeCatDesc);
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
                            applicationBasicDetails.RegionalOfficeAddress = Convert.ToString(item.RegionalOfficeAddress);

                            applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);

                            applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                            applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                            applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);

                            applicationBasicDetails.nbcDataDetail.TotalRequirementKLD = Convert.ToString(item.TotalReqKLD);//NBC +NON NBC  
                            applicationBasicDetails.nbcDataDetail.TotalFreshWaterRequirementKLD = Convert.ToString(item.TotalFWKLD);//NBC +NON NBC  
                            applicationBasicDetails.nbcDataDetail.TotalTreatedWaterRequirementKLD = Convert.ToString(item.TotalTWKLD);//NBC +NON NBC  

                            applicationBasicDetails.nonNBCDataDetail.TotalRequirementKLD = Convert.ToString(item.TotalRequirementKLD);

                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.Latitude = Convert.ToDecimal(item.Latitude);
                            applicationBasicDetails.Longitude = Convert.ToDecimal(item.Longitude);

                            //if (Convert.ToInt32(item.GWUtilizationPurposeCode) == 1)
                            //{
                            //    applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(DateTime.UtcNow);
                            //}
                            //else
                            //{
                            //    applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            //}

                            applicationBasicDetails.DateOfCommencementExistingNOC = item.DateOfCommencementExistingNOC;
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.WeatherGWUtilizationDesc = Convert.ToString(item.WeatherGWUtilizationDesc);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.ExistingNOCAttachmentFilePath = item.ExistingNOCAttachmentFilePath;


                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC); ;
                            applicationBasicDetails.OtherCGWADepartmentName = Convert.ToString(item.OtherCGWADepartmentName);
                            applicationBasicDetails.OtherCGWAFromDate = item.OtherCGWAFromDate;
                            applicationBasicDetails.OtherCGWAToDate = item.OtherCGWAToDate;
                            applicationBasicDetails.OtherCGWATotalAmount = item.OtherCGWATotalAmount;
                            applicationBasicDetails.OtherCGWAAttachmentFilePath = item.OtherCGWAAttachmentFilePath;
                            applicationBasicDetails.OtherCGWAFilePath = Convert.ToString(item.OtherCGWAFilePath);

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
                            applicationBasicDetails.WetLandCode = item.WetLandCode;
                            applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(item.WhetherIndustryIsMSME);
                            if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                            {
                                applicationBasicDetails.MSMETypeCode = item.MSMETypeCode;

                            }
                            //applicationBasicDetails.WeatherGWUtilizationDesc = AppBasicDetailsData.WeatherGWUtilizationDesc;
                            // applicationBasicDetails.MSMETypeDesc = item.msmeTypeDesc;
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltCheck = item.GreenBeltCheck;
                            applicationBasicDetails.SwimmingPoolCheck = item.SwimmingPoolCheck;
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.Geology_PP = Convert.ToInt32(item.Geology_PP);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructures);


                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NoOfProposedGWAbstractionStructures);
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
                            applicationBasicDetails.ModifiedBy = Convert.ToInt64(item.ModifiedBy);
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
                            applicationBasicDetails.NOC_ValidUpto = Convert.ToDateTime(item.NOC_ValidUpto);

                            applicationBasicDetails.subDistrictBlocks.LatMin = Convert.ToDecimal(item.LatMin);
                            applicationBasicDetails.subDistrictBlocks.LatMax = Convert.ToDecimal(item.LatMax);
                            applicationBasicDetails.subDistrictBlocks.LongMin = Convert.ToDecimal(item.LongMin);
                            applicationBasicDetails.subDistrictBlocks.LongMax = Convert.ToDecimal(item.LongMax);
                            applicationBasicDetails.RefAppCode = item.RefAppCode;
                            applicationBasicDetails.RefNOCNumber = item.RefNOCNumber;
                            applicationBasicDetails.RenewalAppCode = item.RenewalAppCode;
                            applicationBasicDetails.IsInspectionDone = item.IsInspectionDone;
                            applicationBasicDetails.InspectionDate = item.InspectionDate;
                            applicationBasicDetails.Previous_Noc_Quantum_KLD = item.Previous_Noc_Quantum_KLD;
                            applicationBasicDetails.Previous_Noc_Quantum_KLY = item.Previous_Noc_Quantum_KLY;
                            applicationBasicDetails.RenewalQuantumConditionId = item.RenewalQuantumConditionId;
                            applicationBasicDetails.RenewalQuantum_KLD = item.RenewalQuantum_KLD;
                            applicationBasicDetails.RenewalQuantum_KLY = item.RenewalQuantum_KLY;
                            applicationBasicDetails.ApplicationStatus1 = item.ApplicationStatus1;
                            applicationBasicDetails.RejectMovement = item.RejectMovement;
                            applicationBasicDetails.IsRevivedApplication = item.IsRevivedApplication;
                            applicationBasicDetails.RevivalRefAppCode = item.RevivalRefAppCode;
                            applicationBasicDetails.RevivalRefApplicationNumber = item.RevivalRefApplicationNumber;
                            applicationBasicDetails.RevivalRefApplicationPurposeCode = item.RevivalRefApplicationPurposeCode;
                            applicationBasicDetails.IsNocapDataOnRevival = item.IsNocapDataOnRevival;

                            applicationBasicDetails.IsRevivalFeeApplicable = item.IsRevivalFeeApplicable;
                            applicationBasicDetails.RevivalWaiveOffRemarks = item.RevivalWaiveOffRemarks;
                            applicationBasicDetails.RevivalWaiveOffFilePath = item.RevivalWaiveOffFilePath;
                            applicationBasicDetails.IntegratedTypeId = Convert.ToInt32(item.IntegratedTypeId);
                            applicationBasicDetails.DateOfRejection = item.DateOfRejection;
                            applicationBasicDetails.Rev_NOCValidFrom = item.Rev_NOCValidFrom;
                            applicationBasicDetails.Rev_NOCValidTo = item.Rev_NOCValidTo;

                        }
                    }
                    if (applicationBasicDetails.applicationPurpose.AppPurposeCode == 2)
                    {
                        var rData = await PreviousApplicationDetails(applicationBasicDetails.ApplicationCode);
                        applicationBasicDetails.previousApplicationDetails = rData.Item1;
                    }
                    var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(appCode, "Query");
                    if (result_ApplicationChargeCalculate.Item2 == 1)
                    {
                        applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                    }

                    var minisitry_Details = await GetMinistryDetails();
                    if (minisitry_Details.Item2 == 1)
                    {
                        //applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1 as Comman_HeaderDetail;
                        applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1.FirstOrDefault();
                    }
                    var newDataGet = applicationBasicDetails;
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return (newDataGet, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }
        }


        /// <summary>
        /// Based on param , it provides record from one ApplicationBasicDetails table only
        /// </summary>
        /// <param name="appCode"></param>
        /// <param name="userCode"></param>
        /// <returns></returns>
        public async Task<(ApplicationBasicDetails, int, string)> PopulateApplicationBasicDetails(long appCode)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "GET_FROM_ApplicationBasicDetails_ONLY_DATA", DbType.String);
                    //var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {

                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.UserID = item.UserID;

                            applicationBasicDetails.NocNumber = item.NOCNumber;
                            applicationBasicDetails.companyProfile.PostalAddress = item.PostalAddress;

                            applicationBasicDetails.AreaTypeCatDesc = Convert.ToString(item.AreaTypeCatDesc);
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
                            applicationBasicDetails.RegionalOfficeAddress = Convert.ToString(item.RegionalOfficeAddress);

                            applicationBasicDetails.states.StateCode = Convert.ToInt32(item.StateCode);
                            applicationBasicDetails.states.StateName = Convert.ToString(item.StateName);

                            applicationBasicDetails.districts.DistrictCode = Convert.ToInt32(item.DistrictCode);
                            applicationBasicDetails.districts.DistrictName = Convert.ToString(item.DistrictName);

                            applicationBasicDetails.subDistrictBlocks.BlockCode = Convert.ToInt32(item.SubDistrict);
                            applicationBasicDetails.subDistrictBlocks.BlockName = Convert.ToString(item.BlockName);

                            applicationBasicDetails.nbcDataDetail.TotalRequirementKLD = Convert.ToString(item.TotalReqKLD);//NBC +NON NBC  
                            applicationBasicDetails.nbcDataDetail.TotalFreshWaterRequirementKLD = Convert.ToString(item.TotalFWKLD);//NBC +NON NBC  
                            applicationBasicDetails.nbcDataDetail.TotalTreatedWaterRequirementKLD = Convert.ToString(item.TotalTWKLD);//NBC +NON NBC  

                            applicationBasicDetails.nonNBCDataDetail.TotalRequirementKLD = Convert.ToString(item.TotalRequirementKLD);

                            applicationBasicDetails.Pincode = Convert.ToInt32(item.Pincode);
                            applicationBasicDetails.Latitude = Convert.ToDecimal(item.Latitude);
                            applicationBasicDetails.Longitude = Convert.ToDecimal(item.Longitude);



                            applicationBasicDetails.DateOfCommencementExistingNOC = item.DateOfCommencementExistingNOC;
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.WeatherGWUtilizationDesc = Convert.ToString(item.WeatherGWUtilizationDesc);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.ExistingNOCAttachmentFilePath = item.ExistingNOCAttachmentFilePath;


                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC); ;
                            applicationBasicDetails.OtherCGWADepartmentName = Convert.ToString(item.OtherCGWADepartmentName);
                            applicationBasicDetails.OtherCGWAFromDate = item.OtherCGWAFromDate;
                            applicationBasicDetails.OtherCGWAToDate = item.OtherCGWAToDate;
                            applicationBasicDetails.OtherCGWATotalAmount = item.OtherCGWATotalAmount;
                            applicationBasicDetails.OtherCGWAAttachmentFilePath = item.OtherCGWAAttachmentFilePath;
                            applicationBasicDetails.OtherCGWAFilePath = Convert.ToString(item.OtherCGWAFilePath);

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
                            applicationBasicDetails.WetLandCode = item.WetLandCode;
                            applicationBasicDetails.WhetherIndustryIsMSME = Convert.ToString(item.WhetherIndustryIsMSME);
                            if (Convert.ToString(applicationBasicDetails.WhetherIndustryIsMSME) == "Y")
                            {
                                applicationBasicDetails.MSMETypeCode = item.MSMETypeCode;

                            }
                            //applicationBasicDetails.WeatherGWUtilizationDesc = AppBasicDetailsData.WeatherGWUtilizationDesc;
                            // applicationBasicDetails.MSMETypeDesc = item.msmeTypeDesc;
                            applicationBasicDetails.GWUtilizationPurposeCode = Convert.ToInt32(item.GWUtilizationPurposeCode);
                            applicationBasicDetails.GreenBeltCheck = item.GreenBeltCheck;
                            applicationBasicDetails.SwimmingPoolCheck = item.SwimmingPoolCheck;
                            applicationBasicDetails.GreenBeltArea = Convert.ToDecimal(item.GreenBeltArea);
                            applicationBasicDetails.Geology_PP = Convert.ToInt32(item.Geology_PP);
                            applicationBasicDetails.NoOfExistingGWAbstractionStructures = Convert.ToInt32(item.NoOfExistingGWAbstractionStructures);


                            applicationBasicDetails.NoOfProposedGWAbstractionStructures = Convert.ToInt32(item.NoOfProposedGWAbstractionStructures);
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
                            applicationBasicDetails.ModifiedBy = Convert.ToInt64(item.ModifiedBy);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);

                            //// App_ConstructionCompletionDetails 
                            //applicationBasicDetails.constructionCompletionM.ApplicationCode = item.ApplicationCode;
                            //applicationBasicDetails.constructionCompletionM.GWCONSTRUCTION = item.GWCONSTRUCTION;
                            //applicationBasicDetails.constructionCompletionM.NOCTAKEN = item.NOCTAKEN;
                            //applicationBasicDetails.constructionCompletionM.NOCNO = item.NOCNO;
                            //applicationBasicDetails.constructionCompletionM.VALIDUPTO = item.VALIDUPTO;
                            //applicationBasicDetails.constructionCompletionM.QUANTUM = item.QUANTUM;
                            //applicationBasicDetails.constructionCompletionM.STARTDCONSTRUCTION = item.STARTDCONSTRUCTION;
                            //applicationBasicDetails.constructionCompletionM.DATEOFCOMPLETION = item.DATEOFCOMPLETION;
                            //applicationBasicDetails.constructionCompletionM.COMPLETIONCERTIFICATE = item.COMPLETIONCERTIFICATE;
                            //applicationBasicDetails.constructionCompletionM.NOCCERTIFICATE = item.NOCCERTIFICATE;
                            //applicationBasicDetails.constructionCompletionM.CompletionCertificateFilePath = item.CompletionCertificateFilePath;
                            //applicationBasicDetails.NOC_ValidUpto = Convert.ToDateTime(item.NOC_ValidUpto);

                            //applicationBasicDetails.subDistrictBlocks.LatMin = Convert.ToDecimal(item.LatMin);
                            //applicationBasicDetails.subDistrictBlocks.LatMax = Convert.ToDecimal(item.LatMax);
                            //applicationBasicDetails.subDistrictBlocks.LongMin = Convert.ToDecimal(item.LongMin);
                            //applicationBasicDetails.subDistrictBlocks.LongMax = Convert.ToDecimal(item.LongMax);
                            //applicationBasicDetails.RefAppCode = item.RefAppCode;
                            //applicationBasicDetails.RefNOCNumber = item.RefNOCNumber;
                            //applicationBasicDetails.RenewalAppCode = item.RenewalAppCode;
                            //applicationBasicDetails.IsInspectionDone = item.IsInspectionDone;
                            //applicationBasicDetails.InspectionDate = item.InspectionDate;
                            //applicationBasicDetails.Previous_Noc_Quantum_KLD = item.Previous_Noc_Quantum_KLD;
                            //applicationBasicDetails.Previous_Noc_Quantum_KLY = item.Previous_Noc_Quantum_KLY;
                            //applicationBasicDetails.RenewalQuantumConditionId = item.RenewalQuantumConditionId;
                            //applicationBasicDetails.RenewalQuantum_KLD = item.RenewalQuantum_KLD;
                            //applicationBasicDetails.RenewalQuantum_KLY = item.RenewalQuantum_KLY;
                            //applicationBasicDetails.ApplicationStatus1 = item.ApplicationStatus1;
                            //applicationBasicDetails.RejectMovement = item.RejectMovement;
                            //applicationBasicDetails.IsRevivedApplication = item.IsRevivedApplication;
                            //applicationBasicDetails.RevivalRefAppCode = item.RevivalRefAppCode;
                            //applicationBasicDetails.RevivalRefApplicationNumber = item.RevivalRefApplicationNumber;
                            //applicationBasicDetails.RevivalRefApplicationPurposeCode = item.RevivalRefApplicationPurposeCode;
                            //applicationBasicDetails.IsNocapDataOnRevival = item.IsNocapDataOnRevival;

                            //applicationBasicDetails.IsRevivalFeeApplicable = item.IsRevivalFeeApplicable;
                            //applicationBasicDetails.RevivalWaiveOffRemarks = item.RevivalWaiveOffRemarks;
                            //applicationBasicDetails.RevivalWaiveOffFilePath = item.RevivalWaiveOffFilePath;
                            //applicationBasicDetails.IntegratedTypeId = Convert.ToInt32(item.IntegratedTypeId);
                            //applicationBasicDetails.DateOfRejection = item.DateOfRejection;
                            //applicationBasicDetails.Rev_NOCValidFrom = item.Rev_NOCValidFrom;
                            //applicationBasicDetails.Rev_NOCValidTo = item.Rev_NOCValidTo;

                        }
                    }
                    if (applicationBasicDetails.applicationPurpose.AppPurposeCode == 2)
                    {
                        var rData = await PreviousApplicationDetails(applicationBasicDetails.ApplicationCode);
                        applicationBasicDetails.previousApplicationDetails = rData.Item1;
                    }
                    var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(appCode, "Query");
                    if (result_ApplicationChargeCalculate.Item2 == 1)
                    {
                        applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                    }

                    var minisitry_Details = await GetMinistryDetails();
                    if (minisitry_Details.Item2 == 1)
                    {
                        //applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1 as Comman_HeaderDetail;
                        applicationBasicDetails.comman_HeaderDetail = minisitry_Details.Item1.FirstOrDefault();
                    }
                    var newDataGet = applicationBasicDetails;
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return (newDataGet, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (applicationBasicDetails, 0, ex.Message);
            }
        }



        public async Task<(ApplicationBasicDetails, int, string)> GetExemptionDetails(long appCode, long userCode)
        {
            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@bintUserID", userCode, DbType.Int64);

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
                            //NOC CONDITIONS
                            applicationBasicDetails.NOC_Condition = Convert.ToString(item.NOC_Condition);
                            applicationBasicDetails.NOC_Condition1 = Convert.ToString(item.NOC_Condition1);
                            applicationBasicDetails.SchemeId = Convert.ToInt32(item.SchemeId);
                            applicationBasicDetails.SchemeName = Convert.ToString(item.SchemeName);

                        }
                        //applicationBasicDetails.EAC_ActionHistory_List = Convert.ToString(item.Remarks);

                        var result_ApplicationChargeCalculate = await sp_IN_ApplicationChargeDetail(appCode, "Query");
                        if (result_ApplicationChargeCalculate.Item2 == 1)
                        {
                            applicationBasicDetails.applicationInvoiceDetail = result_ApplicationChargeCalculate.Item1 as List<ApplicationInvoiceDetail>;
                        }
                        //var EAC_Remark = await sp_List_EAC_Remarks(ApplicationCode);
                        //if (result_ApplicationChargeCalculate.Item2 == 1)
                        //{
                        //    applicationBasicDetails.list_EAC_Condition_Remarks = EAC_Remark.Item1 as List<EAC_Condition_Remarks>;
                        //}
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
        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> I_sp_Pp_ApplicationBasicDetailsForm(long userID, string Query)
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    // var data = await connection.QueryAsync<ApplicationBasicDetails>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationBasicDetails applicationBasicDetails;
                        foreach (var item in data)
                        {
                            applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.UserID = item.UserID;
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;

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

                            applicationBasicDetails.OtherCGWA_NOC = Convert.ToBoolean(item.OtherCGWA_NOC); ;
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

                            // applicationBasicDetails.DateOfCommencementExistingNOC = Convert.ToDateTime(item.DateOfCommencementExistingNOC);
                            applicationBasicDetails.ExistingNOCNumber = Convert.ToString(item.ExistingNOCNumber);
                            applicationBasicDetails.ExistingNOCFilePath = Convert.ToString(item.ExistingNOCFilePath);
                            applicationBasicDetails.isExistingNOC = Convert.ToChar(item.isExistingNOC);
                            applicationBasicDetails.ProjectName = Convert.ToString(item.ProjectName);
                            applicationBasicDetails.isExistingNOCVerified = Convert.ToInt32(item.IsExistingNOCVerified);
                            applicationBasicDetails.GWRECategoryCode = Convert.ToInt32(item.GWRECategoryCode);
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
                            applicationBasicDetails.ModifiedBy = Convert.ToInt64(item.ModifiedBy);
                            applicationBasicDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);

                            dataList.Add(applicationBasicDetails);
                        }
                    }

                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }



        public async Task<ApplicationBasicDetails> PaymentReceiptsDetails(long ApplicationCode, string ReceiptId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@ReceiptId", ReceiptId, DbType.String);
                    parameters.Add("@Query", "", DbType.String);
                    var Datas = await connection.QueryMultipleAsync("SP_GetInvoiceDetail", parameters, commandType: CommandType.StoredProcedure);
                    // var data = await connection.ExecuteReaderAsync("sp_Pp_ApplicationNBCResidential", parameters, commandType: CommandType.StoredProcedure);
                    ApplicationBasicDetails PaymentReceiptsDetailsObj = new ApplicationBasicDetails();
                    PaymentReceiptsDetailsObj = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                    PaymentReceiptsDetailsObj.chargeCalculations = Datas.Read<ChargeCalculation>().ToList();
                    PaymentReceiptsDetailsObj.offices = Datas.Read<Office>().FirstOrDefault();
                    PaymentReceiptsDetailsObj.comman_HeaderDetail = Datas.Read<Comman_HeaderDetail>().FirstOrDefault();
                    connection.Close();
                    return PaymentReceiptsDetailsObj;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(ApplicationCount, int, string)> Get_External_Application_Count(long userID)
        {
            ApplicationCount datas = new ApplicationCount();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", userID, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "", DbType.String);
                    var data = await connection.QueryAsync<ApplicationCount>("Get_External_Application_Count", parameters, commandType: CommandType.StoredProcedure);
                    // var data = await connection.QueryAsync("Get_External_Application_Count", parameters, commandType: CommandType.StoredProcedure);
                    datas = data.FirstOrDefault();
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

        public async Task<(int, string)> DeleteApplicationByApplicationCode(long userID, long ApplicationCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", userID, DbType.Int64);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("DeleteApplicationByApplicationCode", parameters, commandType: CommandType.StoredProcedure);
                    int ReturnValue = parameters.Get<Int32>("@OutputID");
                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, error);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(List<string>, string)> GetExemptionRemrks_ByAppCode(long ApplicationCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@str_Remark", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    parameters.Add("@str_Status", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("GetExemptionRemrks_ByAppCode", parameters, commandType: CommandType.StoredProcedure);
                    string Remark = parameters.Get<string>("@str_Remark");
                    List<string> remarksList = Remark.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries).Select(r => r.Trim()).ToList();  // Convert to List<string>
                    string Status = parameters.Get<string>("@str_Status");
                    connection.Close();
                    return (remarksList, Status);
                }
            }
            catch (Exception ex)
            {
                return (new List<string> { "Exception", ex.Message }, null);
            }
        }
        public async Task<(int, string)> SP_PP_UPDATE_ApplicationStatus(long userID, long ApplicationCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserID", userID, DbType.Int64);
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_PP_UPDATE_ApplicationStatus", parameters, commandType: CommandType.StoredProcedure);
                    int ReturnValue = parameters.Get<Int32>("@OutputID");
                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, error);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(IEnumerable<TypeOfAbstractionStructure>, int, string)> GetAllTypeOfAbstractionStructure(long ApplicationCode)
        {
            List<TypeOfAbstractionStructure> ObjList = new List<TypeOfAbstractionStructure>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync("GetTypeOfAbstractionStructurePP", parameters, commandType: CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        TypeOfAbstractionStructure typeOfAbstractionStructure;
                        foreach (var item in data)
                        {
                            typeOfAbstractionStructure = new TypeOfAbstractionStructure();
                            typeOfAbstractionStructure.ApplicationCode = item.ApplicationCode;
                            typeOfAbstractionStructure.TypeOfAbstStructCode = item.TypeOfAbstStructCode;
                            typeOfAbstractionStructure.TypeOfAbstStructDesc = item.TypeOfAbstStructDesc;
                            typeOfAbstractionStructure.StructureCount = item.StructureCount;
                            ObjList.Add(typeOfAbstractionStructure);
                        }
                    }
                    //var result = await connection.QueryAsync<TypeOfAbstractionStructure>("GetAllTypeOfAbstractionStructure", null, commandType: System.Data.CommandType.StoredProcedure).ConfigureAwait(false);

                    return (ObjList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (ObjList.ToList(), 0, ex.Message);
            }
        }



        public async Task<(int, string)> sp_IN_ApplicationProposedGWStructure(List<TypeOfAbstractionStructureUpSert> typeOfAbstractionStructure)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {


                    DataTable DtTblAbstractionStructure = GenericListToDataTableConverter.ConvertToDataTable<TypeOfAbstractionStructureUpSert>(typeOfAbstractionStructure);
                    DtTblAbstractionStructure.Columns.Remove("DecodeId");
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @ApplicationProposedGWStructure = DtTblAbstractionStructure.AsTableValuedParameter(),
                        ApplicationCode = typeOfAbstractionStructure[0].ApplicationCode,
                        CreatedBy = typeOfAbstractionStructure[0].CreatedBy
                    });
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    await connection.QueryAsync(sql: "sp_IN_ApplicationProposedGWStructure", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message);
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
                    parameters.Add("@strAttachmentTypeCode", AttachmentTypeCode, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_ATTACHMENT", DbType.String);
                    var data = await connection.QueryAsync("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(int, string)> SP_PP_DeleteNBC(long ApplicationCode)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);

                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "", DbType.String);
                    var data = await connection.QueryAsync("SP_PP_DeleteNBC", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<ApplicationBasicDetails> PaymentReceiptsDetailsRenew(long ApplicationCode, string ReceiptId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@ReceiptId", ReceiptId, DbType.String);
                    parameters.Add("@Query", "", DbType.String);
                    var Datas = await connection.QueryMultipleAsync("SP_GetInvoiceDetailRenew", parameters, commandType: CommandType.StoredProcedure);
                    // var data = await connection.ExecuteReaderAsync("sp_Pp_ApplicationNBCResidential", parameters, commandType: CommandType.StoredProcedure);
                    ApplicationBasicDetails PaymentReceiptsDetailsObj = new ApplicationBasicDetails();
                    PaymentReceiptsDetailsObj = Datas.Read<ApplicationBasicDetails>().FirstOrDefault();
                    PaymentReceiptsDetailsObj.chargeCalculations = Datas.Read<ChargeCalculation>().ToList();
                    PaymentReceiptsDetailsObj.offices = Datas.Read<Office>().FirstOrDefault();
                    connection.Close();
                    return PaymentReceiptsDetailsObj;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(int, string)> UpsertApplicationOnRenewal(ApplicationBasicDetails entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            long ReturnAppcode = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationPurposeCode", entity.applicationPurpose.AppPurposeCode);

                    parameters.Add("@ApplicationCode", entity.ApplicationCode);
                    parameters.Add("@ApplicationTypeCode", entity.applicationType.AppTypeCode);
                    parameters.Add("@ApplicationTypeCatCode", entity.applicationTypeCategory.AppTypeCatCode);
                    parameters.Add("@AppSubTypeCode", entity.applicationSubType.AppSubTypeCode);
                    parameters.Add("@GWUtilizationPurposeCode", entity.GWUtilizationPurposeCode);
                    parameters.Add("@WaterQualityTypeCode", entity.waterQualityType.WaterQualityCode);
                    parameters.Add("@QuantumKLD", entity.QuantumKLD);
                    parameters.Add("@QuantumKLY", entity.QuantumKLY);

                    parameters.Add("@Address", entity.Address);
                    parameters.Add("@StateCode", entity.states.StateCode);
                    parameters.Add("@DistrictCode", entity.districts.DistrictCode);

                    parameters.Add("@SubDistrict", entity.subDistrictBlocks.BlockCode);
                    parameters.Add("@Pincode", entity.Pincode);
                    parameters.Add("@Latitude", entity.Latitude);
                    parameters.Add("@Longitude", entity.Longitude);

                    parameters.Add("@WhetherIndustryIsMSME", entity.WhetherIndustryIsMSME, DbType.String);
                    if (entity.WhetherIndustryIsMSME == "Y")
                    {
                        parameters.Add("@MSMETypeCode", entity.MSMETypeCode);
                    }
                    else
                    {
                        parameters.Add("@MSMETypeCode", 0);
                    }
                    parameters.Add("@isWetLandArea", entity.isWetLandArea, DbType.String);
                    parameters.Add("@WetLandCode", entity.WetLandCode);
                    parameters.Add("@GWRECategoryCode", entity.GWRECategoryCode);
                    parameters.Add("@GreenBeltArea", entity.GreenBeltArea);
                    parameters.Add("@GreenBeltCheck", entity.GreenBeltCheck);
                    parameters.Add("@SwimmingPoolCheck", entity.SwimmingPoolCheck);
                    parameters.Add("@Geology_PP", entity.Geology_PP);
                    parameters.Add("@DrinkingDomesticUse", entity.DrinkingDomesticUse);
                    parameters.Add("@ConstructionUse", entity.ConstructionUse);
                    parameters.Add("@CommercialUse", entity.CommercialUse);
                    parameters.Add("@DewateringUse", entity.DewateringUse);
                    parameters.Add("@RenewalQuantumConditionId", entity.RenewalQuantumConditionId);
                    parameters.Add("@RenewalQuantum_KLD", entity.RenewalQuantum_KLD);
                    parameters.Add("@RenewalQuantum_KLY", entity.RenewalQuantum_KLY);
                    parameters.Add("@IsReviveProcessing", entity.IsReviveProcessing);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@ReturnAppcode", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = connection.Execute("UpsertApplicationOnRenewal", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnAppcode = parameters.Get<long>("@ReturnAppcode");
                    if (ReturnAppcode > 0 && entity.IsReviveProcessing == 1)
                    {
                        entity.ApplicationCode = ReturnAppcode;
                    }
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(int, string)> CheckConditionOnRenew(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QuerySingleOrDefaultAsync<int>("CheckConditionOnRenew", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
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

        public async Task<(PreviousApplicationDetails, int, string)> PreviousApplicationDetails(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            PreviousApplicationDetails ObjApplicationInvoiceDetail = new PreviousApplicationDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync<PreviousApplicationDetails>("GetPreviousApplicationDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (Datas.FirstOrDefault(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ObjApplicationInvoiceDetail, 0, ex.Message);
            }
        }

        public async Task<(int, string)> CheckConditionOnRevival(long ApplicationCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync("CheckConditionOnRevival", parameters, commandType: CommandType.StoredProcedure);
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

        public async Task<(IList<dynamic>, int, string)> SP_InvoicePaymentDetails(int UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var objList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_INVOICEReceipt_DETAILS_UserWise", DbType.String);
                    dynamic data = await connection.QueryAsync("SP_Pp_ApplicationInvoiceOnlinePaymentDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objList, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetApplicationNumberListByUserID(long userID)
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
                    parameters.Add("@Query", "Get_ApplicationNumber_By_UserID", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_GetApplicationNumberByUserID", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();


                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.ApplicationCode = Convert.ToInt64(item.ApplicationCode);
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
        public async Task<(int, string)> CheckNocapNocNumberForIntegratedType(string OldNocNumber, int AppTypeCode, int IntegratedTypeId, int WaterQualityCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OldNocNumber", OldNocNumber);
                    parameters.Add("@AppTypeCode", AppTypeCode);
                    parameters.Add("@IntegratedTypeId", IntegratedTypeId);
                    parameters.Add("@WaterQualityCode", WaterQualityCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var Datas = await connection.QueryAsync("CheckNocapNocNumberForIntegratedType", parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<(int, string)> UpsertAdditionalAttachment(Domain.Entities.PP.AdditionalAttachments ObjADoc)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AdditionalAttachmentId", ObjADoc.AdditionalAttachmentId);
                    parameters.Add("@ApplicationCode", ObjADoc.ApplicationCode);
                    parameters.Add("@AdditionalDocumentCategoryId", ObjADoc.AdditionalDocumentCategoryId);
                    parameters.Add("@Remarks", ObjADoc.Remarks);
                    parameters.Add("@FilePath", ObjADoc.FilePath);
                    parameters.Add("@CreatedBy", ObjADoc.CreatedBy);
                    parameters.Add("@Query", "UPSERT");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<RevivalWaiveOff>("UpsertAdditionalAttachment", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.PP.AdditionalAttachments>, int, string)> GetAdditionalAttachment(long ApplicationCode)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            List<Domain.Entities.PP.AdditionalAttachments> ListOfAttachment = new List<AdditionalAttachments>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    //parameters.Add("@AdditionalAttachmentId", AdditionId);
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@Query", "GET");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Domain.Entities.PP.AdditionalAttachments>("UpsertAdditionalAttachment", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ListOfAttachment = data.ToList();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfAttachment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfAttachment, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(IEnumerable<AddDocumentCategory>, int, string)> GetDocumentCategory(string Query)
        {
            try
            {
                int ReturnValue = 0;
                string ReturnMessage = "";
                List<AddDocumentCategory> dataList = new List<AddDocumentCategory>();

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<AddDocumentCategory>("Sp_DocumentCategory", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");

                    if (result != null && result.Any())
                    {
                        dataList = result.Select(row => new AddDocumentCategory
                        {
                            AdditionalId = row.AdditionalId,
                            Name = row.Name,

                        }).ToList();
                    }

                    connection.Close();
                    return (dataList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<(List<Domain.Entities.PP.AdditionalAttachments>, int, string)> DeleteAdditionalAttachment(long AddAttachId)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            List<Domain.Entities.PP.AdditionalAttachments> ListOfAttachment = new List<AdditionalAttachments>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AdditionalAttachmentId", AddAttachId);
                    parameters.Add("@Query", "DELETE");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Domain.Entities.PP.AdditionalAttachments>("UpsertAdditionalAttachment", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ListOfAttachment = data.ToList();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (ListOfAttachment, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfAttachment, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Users_Internal>, int, string)> GetTransferApplication(long ApplicationCode,string Query)
        {
            string ReturnMessage = "";
            int ReturnValue = 0;
            List<Users_Internal> tranferApplication = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Users_Internal>("SP_GET_Transfer_Application", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    tranferApplication = data.ToList();
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    return (tranferApplication, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (tranferApplication, 0, ex.Message + " " + ex.InnerException?.ToString());
            }

        }

 
    }
}
