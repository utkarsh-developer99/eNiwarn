using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using static Dapper.SqlMapper;
using static eNiwarn.Domain.Base.Comman;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormApplicationBasicDetails : SqlRepository<Ad_ApplicationBasicDetails>, IFormApplicationBasicDetails
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormApplicationBasicDetails(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override async void DeleteAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intApplicationBasicDetailsCode", id, DbType.Int32);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_ApplicationBasicDetails>("sp_GetAllApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override async Task<Ad_ApplicationBasicDetails> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intApplicationBasicDetailsCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_ApplicationBasicDetails>("sp_GetAllApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Ad_ApplicationBasicDetails>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_ApplicationBasicDetails>("sp_GetAllApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public override async void InsertAsync(Ad_ApplicationBasicDetails entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                parameters.Add("@bitDivChecked", entity.DivChecked, DbType.Byte);
                parameters.Add("@bitCompanyName", entity.CompanyName, DbType.Byte);
                parameters.Add("@bitAppPurposeCode", entity.AppPurposeCode, DbType.Byte);
                parameters.Add("@bitAppTypeCode", entity.AppTypeCode, DbType.Byte);
                parameters.Add("@bitWaterQualityType", entity.WaterQualityType, DbType.Byte);
                parameters.Add("@bitAppTypeCategory", entity.AppTypeCategory, DbType.Byte);
                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_ApplicationBasicDetails>("sp_GetAllApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();

            }
        }

        public Task<bool> MyCustomRepositoryMethodExampleAsync()
        {
            throw new NotImplementedException();
        }

        public override async void UpdateAsync(Ad_ApplicationBasicDetails entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.ApplicationBasicDetailsCode);

                var parameters = new DynamicParameters();
                if (existingEntity.ApplicationBasicDetailsCode == entityToUpdate.ApplicationBasicDetailsCode)
                {
                    parameters.Add("@intApplicationBasicDetailsCode", entityToUpdate.ApplicationBasicDetailsCode, DbType.Int64);
                    parameters.Add("@intStateCode", entityToUpdate.StateCode, DbType.Int32);
                    parameters.Add("@bitDivChecked", entityToUpdate.DivChecked, DbType.Byte);
                    parameters.Add("@bitCompanyName", entityToUpdate.CompanyName, DbType.Byte);
                    parameters.Add("@bitAppPurposeCode", entityToUpdate.AppPurposeCode, DbType.Byte);
                    parameters.Add("@bitAppTypeCode", entityToUpdate.AppTypeCode, DbType.Byte);
                    parameters.Add("@bitWaterQualityType", entityToUpdate.WaterQualityType, DbType.Byte);
                    parameters.Add("@bitAppTypeCategory", entityToUpdate.AppTypeCategory, DbType.Byte);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_GetAllApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllApplicationListForDelete()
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
                    parameters.Add("@Query", "DRAFT_APPLICATION_DELETED", DbType.String);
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

        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetAllApplicationListForUpdateGeology()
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
                    parameters.Add("@Query", "RETURN_APPLICATION_LIST", DbType.String);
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
                            applicationBasicDetails.evaluationStageDetail.Geology = Convert.ToInt32(item.Geology);
                            applicationBasicDetails.evaluationStageDetail.GeologyName = item.GeologyName;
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

        public async Task<(int, string)> UpdateGeology(Int64 applicationCode, int Geology)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", applicationCode, DbType.Int64);
                    parameters.Add("@intGeology", Geology, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_GEOLOGY", DbType.String);
                    var data = await connection.QueryAsync<dynamic>("sp_Pp_ApplicationBasicDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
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


        public async Task<(IEnumerable<PendancyReport>, int, string)> Rpt_GetOrgDashBoard_office_State_DistrictWise(int OfficeId, int StateCode, int DistrictCode, int ApplicationTypeCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.PendancyReport> dataList = new List<Domain.Entities.Internal.PendancyReport>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OfficeId", OfficeId);
                    parameters.Add("@StateCode", StateCode);
                    parameters.Add("@DistrictCode", DistrictCode);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_Rpt_GetOrgDashBoard_office_State_DistrictWise_Count", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {

                        dataList = data.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Internal.PendancyReport
                            {
                                OfficeId = row.OfficeId,
                                DistrictCode = row.DistrictCode,
                                StateCode = row.StateCode,
                                OfficeName = row.OfficeName,
                                StateName = row.StateName,
                                DistrictName = row.DistrictName,
                                BulKWaterSuppy = row.BulKWaterSuppy,
                                Industry = row.Industry,
                                Infrastructure = row.Infrastructure,
                                Mining = row.Mining,
                                IndividualDomestic = row.IndividualDomestic,
                                AgricultureActivities = row.AgricultureActivities,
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


        public async Task<(IEnumerable<PendancyReport>, int, string)> Sp_Get_office_State_DistrictWiseDetails(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int StateCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendancyReport> list_datas = new List<PendancyReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@OfficeId", OfficeId, DbType.Int32);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int64);
                    parameters.Add("@ApplicationStatus", ApplicationStatus, DbType.Int64);
                    parameters.Add("@DistrictCode", DistrictCode, DbType.Int64);
                    parameters.Add("@StateCode", StateCode, DbType.Int64);
                    parameters.Add("@Query", "OfficeWiseDetails", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BetweenDate", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {

                        list_datas = data.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Internal.PendancyReport
                            {
                                OfficeName = row.OfficeName,
                                ProjectName = row.ProjectName,
                                ApplicationNumber = row.ApplicationNumber,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                AreaTypeCatDesc = row.AreaTypeCatDesc,
                                InternalFromUserName = row.InternalFromUserName,
                                InternalTOUserName = row.InternalToUserName,
                                StageName = row.StageName,
                                ApplicationCode = row.ApplicationCode
                            }).ToList();

                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (list_datas.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_datas.ToList(), ReturnValue, ex.Message);
            }
        }


        public async Task<(IEnumerable<PendancyReport>, int, string)> PendingReportDetails(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int UserID, int StateCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendancyReport> list_datas = new List<PendancyReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@OfficeId", OfficeId, DbType.Int32);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int64);
                    parameters.Add("@ApplicationStatus", ApplicationStatus, DbType.Int64);
                    parameters.Add("@DistrictCode", DistrictCode, DbType.Int64);
                    parameters.Add("@UserID", UserID, DbType.Int64);
                    parameters.Add("@StateCode", StateCode, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BetweenDate", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {

                        list_datas = data.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Internal.PendancyReport
                            {
                                OfficeName = row.OfficeName,
                                ProjectName = row.ProjectName,
                                ApplicationNumber = row.ApplicationNumber,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                AreaTypeCatDesc = row.AreaTypeCatDesc,
                                InternalFromUserName = row.InternalFromUserName.ToString(),
                                InternalTOUserName = row.InternalToUserName,
                                StageName = row.StageName,
                                ApplicationCode = row.ApplicationCode,
                                QuantumKLD = row.QuantumKLD,
                                SubmittedDate = row.SubmittedDate,
                                ReceiptDate = row.ReceiptDate  
                            }).ToList();

                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (list_datas.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_datas.ToList(), ReturnValue, ex.Message);
            }
        }

        public async Task<(IEnumerable<PendancyReport>, int, string)> GetOfficerDetailsByOffice(string FromDate, string ToDate, int OfficeId, int ApplicationTypeCode, int ApplicationStatus, int DistrictCode, int StateCode, string Query, int RoleID)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<PendancyReport> list_datas = new List<PendancyReport>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@OfficeId", OfficeId, DbType.Int32);
                    parameters.Add("@ApplicationTypeCode", ApplicationTypeCode, DbType.Int64);
                    parameters.Add("@ApplicationStatus", ApplicationStatus, DbType.Int64);
                    parameters.Add("@DistrictCode", DistrictCode, DbType.Int64);
                    parameters.Add("@StateCode", StateCode, DbType.Int64);
					parameters.Add("@RoleId", RoleID == 0 ? (object)DBNull.Value : RoleID, DbType.Int64);
					parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_RPT_Get_ApplicationDetail_OfficeWise_With_BetweenDate", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {

                        list_datas = data.AsEnumerable()
                            .Select(row => new eNiwarn.Domain.Entities.Internal.PendancyReport
                            {
                                BulkWaterSupply = row.BulkWaterSupply,
                                Industry = row.Industry,
                                Infrastructure = row.Infrastructure,
                                Mining = row.Mining,
                                UserName = row.UserName,
                                UserID = row.UserID,
                                OfficeName = row.OfficeName,
                                OfficeId= row.OfficeId,
                                ColumnTotal=row.ColumnTotal,
                                NOCAP_ChargeVerification=row.NOCAPChargeVerification,
                                SiteInspection=row.SiteInspection,
                                QueryRaise=row.QueryRaise
                            }).ToList();

                    }
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (list_datas.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (list_datas.ToList(), ReturnValue, ex.Message);
            }
        }
        
        public async Task<(List<UserHelpDesk>, int, string)> IssueMovementHistory(int To_UserId, string Query)
        {
            List<UserHelpDesk> ListOfData = new List<UserHelpDesk>();
            int ReturnValue = 0;
            string ReturnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", To_UserId);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    ListOfData = (await connection.QueryAsync<UserHelpDesk>("SP_Issue_Movement_History", parameters, commandType: CommandType.StoredProcedure)).ToList();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();

                    return (ListOfData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + (ex.InnerException?.ToString() ?? ""));
            }
        }
        public async Task<(DateDetailsForInvoice, int, string)> ApplicationDetailsBYAppCode(Int64 ApplicationCode)
        {
            DateDetailsForInvoice appBasicDetails = new DateDetailsForInvoice();
            int ReturnValue = 0;
            string ReturnMessage = "";

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", " ", DbType.String);

                    var data = await connection.QueryMultipleAsync("SP_Get_Details_BY_ApplicationCode", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        var item = data.Read().FirstOrDefault(); 
                        if (item != null)
                        {
                            appBasicDetails.ApplicationCode = item.ApplicationCode;
                            appBasicDetails.ProjectName = item.ProjectName;
                            appBasicDetails.AppSubTypeName = item.AppSubTypeName;
                            appBasicDetails.RefNOCNumber = item.RefNOCNumber;
                            appBasicDetails.CreatedOn = item.CreatedOn;
                            appBasicDetails.AppTypeDesc = item.AppTypeDesc;
                        }
                    }

                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();
                    return (appBasicDetails, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (appBasicDetails, 0, ex.Message);
            }
        }

        public async Task<IEnumerable<ApplicationBasicDetails>> EAC_Modification_Log(Int64 ApplicationCode, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_EAC_MODIFY_LOGS", parameters, commandType: CommandType.StoredProcedure);
                    List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            ApplicationBasicDetails applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.ApplicationCode = item.ApplicationCode;
                            applicationBasicDetails.ApplicationNumber = Convert.ToString(item.ApplicationNumber);
                            applicationBasicDetails.FilePath = item.FilePath;
                            applicationBasicDetails.CreatedOn = item.CreatedOn;
                            applicationBasicDetails.EAC_Details.EORemarks = item.EORemarks;
                            applicationBasicDetails.EAC_Details.RequestedBy= item.RequestedBy;
                            applicationBasicDetails.EAC_Details.ApprovedBy = item.ApprovedBy;
                            applicationBasicDetails.EAC_Details.HODRemarks= item.HODRemarks;
                            applicationBasicDetails.EAC_Details.ModifiedValue =item.ModifiedValue;
                            applicationBasicDetails.EAC_Details.PreviousValue = item.PreviousValue;
                            applicationBasicDetails.EAC_Details.ModifyCategory = item.ModifyCategory;
                            applicationBasicDetails.ModifiedOn = item.ModifiedOn;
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

        public async Task<string> GetApplicationWorkflow(long applicationCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", applicationCode, DbType.Int64);
                    string sqlQuery = "SELECT dbo.fn_GetApplicationWorkFlow(@ApplicationCode)";
                    var result = await connection.ExecuteScalarAsync<string>(sqlQuery, parameters);
                    connection.Close();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}

