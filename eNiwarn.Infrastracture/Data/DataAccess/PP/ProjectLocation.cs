using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ProjectLocation : IProjectLocation
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ProjectLocation(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }


        public async Task<(ApplicationBasicDetails, int, string)> GetAppProjectLocationDetails(long id)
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

                            applicationBasicDetails.DateOfCommencementExistingNOC = item.DateOfCommencementExistingNOC;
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

    }
}
