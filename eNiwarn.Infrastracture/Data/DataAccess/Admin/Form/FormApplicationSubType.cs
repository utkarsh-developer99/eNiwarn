using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Admin.Form;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormApplicationSubType : SqlRepository<ApplicationSubType>, IFormApplicationSubType
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormApplicationSubType(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async void DeleteAsync(long id, long DeleteBy)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAppSubTypeCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicantType>("sp_M_ApplicationSubType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override void DeleteAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAppSubTypeCode", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicantType>("sp_M_ApplicationSubType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<ApplicationSubType> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAppSubTypeCode", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationSubType>("sp_M_ApplicationSubType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<ApplicationSubType>> GetAllApplicationSubType(int ApplicationTypeCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAppTypeCode", ApplicationTypeCode, DbType.Int32);
                    parameters.Add("Query", "GETBYID_DATA_AppTypeCode", DbType.String);
                    var result = await connection.QueryAsync<ApplicationSubType>("sp_M_ApplicationSubType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<IEnumerable<ApplicationSubType>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationSubType>("sp_M_ApplicationSubType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void InsertAsync(ApplicationSubType entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAppSubTypeCode", entity.AppSubTypeCode, DbType.Int32);
                    parameters.Add("@intAppTypeCode", entity.AppTypeCode, DbType.Int32);
                    parameters.Add("@strAppSubTypeName", entity.AppSubTypeName, DbType.String);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationSubType>("sp_M_ApplicationSubType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void UpdateAsync(ApplicationSubType entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.AppSubTypeCode);

                    var parameters = new DynamicParameters();
                    if (existingEntity.AppSubTypeCode == entityToUpdate.AppSubTypeCode)
                    {
                        parameters.Add("@intAppSubTypeCode", entityToUpdate.AppSubTypeCode, DbType.Int32);
                        parameters.Add("@intAppTypeCode", entityToUpdate.AppTypeCode, DbType.Int32);
                        parameters.Add("@strAppSubTypeName", entityToUpdate.AppSubTypeName, DbType.String);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    connection.Execute("sp_M_ApplicationSubType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetGWREReport(int StateCode, int DistrictCode)
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@StateCode", StateCode);
                    parameters.Add("@DistrictCode", DistrictCode);
                    parameters.Add("@Query", "", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    
                    var data = await connection.QueryAsync<dynamic>("SP_GWREREPORTS", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationBasicDetails applicationBasicDetails;
                        foreach (var item in data)
                        {
                            applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.StateName = item.StateName;
                            applicationBasicDetails.DistrictName = item.DistrictName;

                            applicationBasicDetails.BlockName = item.BlockName;
                            applicationBasicDetails.companyProfile.CompanyName = item.CompanyName;

                            applicationBasicDetails.gwrequirement.GWRE24 = item.GWRE24;
                            applicationBasicDetails.gwrequirement.GWRE23 = item.GWRE23;
                            applicationBasicDetails.gwrequirement.GWRE22 = item.GWRE22;
                            applicationBasicDetails.gwrequirement.GWRE20 = item.GWRE20;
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
        public async Task<(IEnumerable<ApplicationBasicDetails>, int, string)> ChangeGWREAppType(ApplicationBasicDetails applicationBasic,string Query)
        {
            List<ApplicationBasicDetails> dataList = new List<ApplicationBasicDetails>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@StateCode", applicationBasic.StateCode);
                    parameters.Add("@DistrictCode", applicationBasic.DistrictCode);
                    parameters.Add("@SubDistrictCode ", applicationBasic.BlockCode);
                    parameters.Add("@OldAreaTypeCatCode", applicationBasic.AreaTypeCatCode);
                    parameters.Add("@NewAreaTypeCatCode", applicationBasic.gwrequirement.NewAreaTypeCatCode);
                    parameters.Add("@TicketReference", applicationBasic.gwrequirement.TicketReference);
                    parameters.Add("@AreaTypeCode", applicationBasic.AreaTypeCode);//@GWREYear
                    parameters.Add("@GWREYear", applicationBasic.GWREYears);
                    parameters.Add("@CreatedBy", applicationBasic.UserID);
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync<dynamic>("SP_InUPDATE_Logs_GWRE", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationBasicDetails applicationBasicDetails;
                        foreach (var item in data)
                        {
                            applicationBasicDetails = new ApplicationBasicDetails();
                            applicationBasicDetails.GWREYearDesc = item.GWREYearDesc;
                            applicationBasicDetails.StateCode = item.StateCode;
                            applicationBasicDetails.StateName = item.StateName;
                            applicationBasicDetails.DistrictCode = item.DistrictCode;
                            applicationBasicDetails.DistrictName = item.DistrictName;
                            applicationBasicDetails.BlockName = item.BlockName;
                            applicationBasicDetails.BlockCode = item.SubDistrictCode;
                            applicationBasicDetails.AreaTypeCatCode = item.AreaTypeCatCode;
                            applicationBasicDetails.AreaTypeCatDesc = item.AreaTypeCatDesc;
                            applicationBasicDetails.AreaTypeCode = item.AreaTypeCode;
                            applicationBasicDetails.UserID = item?.UserID ?? 0;
                            applicationBasicDetails.gwrequirement.NewAreaTypeCatCode = item.NewAreaTypeCatCode;
                            applicationBasicDetails.gwrequirement.TicketReference = item.TicketReference;
                            applicationBasicDetails.GWREYears = item?.GWREYearss ?? 0;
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


    }
}
