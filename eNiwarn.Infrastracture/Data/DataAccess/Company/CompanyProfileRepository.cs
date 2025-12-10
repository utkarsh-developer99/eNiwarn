using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface.Company;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.Company
{
    public class CompanyProfileRepository : ICompanyProfileRepository
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public CompanyProfileRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<CompanyProfile> CreateCompany(CompanyProfile companyProfile)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", companyProfile.UserID, DbType.Int64);
                    parameters.Add("@strCompanyName", companyProfile.CompanyName, DbType.String);
                    parameters.Add("@strCompanyMobileNo", companyProfile.CompanyMobileNo, DbType.String);

                    parameters.Add("@strCompanyGSTNo", companyProfile.CompanyGSTNo, DbType.String);
                    parameters.Add("@strCompanyPANCardNo", companyProfile.CompanyPANCardNo, DbType.String);

                    parameters.Add("@strCompanyEmail", companyProfile.CompanyEmail, DbType.String);
                    parameters.Add("@strPostalAddress", companyProfile.PostalAddress, DbType.String);

                    parameters.Add("@intStateCode", companyProfile.StateCode, DbType.Int32);
                    parameters.Add("@intDistrictCode", companyProfile.DistrictCode, DbType.Int32);
                    parameters.Add("@intPinCode", companyProfile.PinCode, DbType.Int32);

                    parameters.Add("@bitisActive", true, DbType.Byte);
                    parameters.Add("@intCreatedBy", companyProfile.CreatedBy, DbType.Int32);

                    parameters.Add("@Query", "INSERT_DATA", DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var companyID = connection.Execute("sp_Pp_ApplicationCompanyProfile", parameters, commandType: System.Data.CommandType.StoredProcedure);

                    companyProfile.ErrorMessage = parameters.Get<string>("@Message");
                    companyProfile.OutputID = parameters.Get<long>("@OutputID");

                    return companyProfile;


                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async void DeleteByID(long UserID)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", UserID, DbType.Int64);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    var result = await connection.QueryAsync<CompanyProfile>("sp_Pp_ApplicationCompanyProfile", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<CompanyProfile>> GetAllCompanyProfile()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<CompanyProfile>("sp_Pp_ApplicationCompanyProfile", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<CompanyProfile> GetUserByIDCompanyList(long UserID)
        {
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

                throw;
            }
        }

        public async Task<CompanyProfile> UpdateCompany(CompanyProfile companyProfile)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintCompanyID", companyProfile.CompanyID, DbType.Int64);
                    parameters.Add("@bintUserID", companyProfile.UserID, DbType.Int64);
                    parameters.Add("@strCompanyName", companyProfile.CompanyName, DbType.String);
                    parameters.Add("@strCompanyMobileNo", companyProfile.CompanyMobileNo, DbType.String);

                    parameters.Add("@strCompanyGSTNo", companyProfile.CompanyGSTNo, DbType.String);
                    parameters.Add("@strCompanyPANCardNo", companyProfile.CompanyPANCardNo, DbType.String);

                    parameters.Add("@strCompanyEmail", companyProfile.CompanyEmail, DbType.String);
                    parameters.Add("@strPostalAddress", companyProfile.PostalAddress, DbType.String);

                    parameters.Add("@intStateCode", companyProfile.StateCode, DbType.Int32);
                    parameters.Add("@intDistrictCode", companyProfile.DistrictCode, DbType.Int32);
                    parameters.Add("@intPinCode", companyProfile.PinCode, DbType.Int32);

                    parameters.Add("@bitisActive", companyProfile.isActive, DbType.Byte);
                    parameters.Add("@intCreatedBy", companyProfile.CreatedBy, DbType.Int32);

                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var companyID = connection.Execute("sp_Pp_ApplicationCompanyProfile", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    companyProfile.ErrorMessage = parameters.Get<string>("@Message");
                    companyProfile.OutputID = parameters.Get<long>("@OutputID");

                    return companyProfile;


                }

            }
            catch (Exception ex)
            {

                throw;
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

        public async Task<CompanyProfile> GetUserByIDAppCodeCompanyList(long AppCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintUserID", AppCode, DbType.Int64);
                    parameters.Add("@Query", "GETBYID_DATA_APP_CODE", DbType.String);
                    var result = await connection.QueryAsync<CompanyProfile>("sp_Pp_ApplicationCompanyProfile", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
