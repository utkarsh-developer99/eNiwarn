using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormRegionalOffice:SqlRepository<RegionalOffice>,IFormRegionalOffice
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormRegionalOffice(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async override void DeleteAsync(long id)
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intRegionalOffCode", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<RegionalOffice>("sp_M_GetAllRegionalOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async void DeleteAsync(long id, long DeleteBy)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intRegionalOffCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<RegionalOffice>("sp_M_GetAllRegionalOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<RegionalOffice> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intRegionalOffCode", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<RegionalOffice>("sp_M_GetAllRegionalOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }   
        }

        public override async Task<IEnumerable<RegionalOffice>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<RegionalOffice>("sp_M_GetAllRegionalOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void InsertAsync(RegionalOffice entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intRegionalOffCode", entity.RegionalOffCode, DbType.Int32);
                    parameters.Add("@strRegionalOffName", entity.RegionalOffName, DbType.String);
                    parameters.Add("@strRegionalOffShortName", entity.RegionalOffShortName, DbType.String);
                    parameters.Add("@strAuthorisedOfficer", entity.AuthorisedOfficer, DbType.String);
                    parameters.Add("@strAddressLine", entity.AddressLine, DbType.String);
                    parameters.Add("@intAddressStateCode", entity.AddressStateCode, DbType.String);
                    parameters.Add("@intAddressDistrictCode", entity.AddressDistrictCode, DbType.String);
                    parameters.Add("@intPinCode", entity.PinCode, DbType.String);
                    parameters.Add("@strEmailID", entity.EmailID, DbType.String);
                    parameters.Add("@strMobileNumber", entity.MobileNumber, DbType.String);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<RegionalOffice>("sp_M_GetAllRegionalOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void UpdateAsync(RegionalOffice entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.RegionalOffCode);

                    var parameters = new DynamicParameters();
                    if (existingEntity.RegionalOffCode == entityToUpdate.RegionalOffCode)
                    {
                        parameters.Add("@intRegionalOffCode", entityToUpdate.RegionalOffCode, DbType.Int64);
                        parameters.Add("@strRegionalOffName", entityToUpdate.RegionalOffName, DbType.String);
                        parameters.Add("@strRegionalOffShortName", entityToUpdate.RegionalOffShortName, DbType.String);
                        parameters.Add("@strAuthorisedOfficer", entityToUpdate.AuthorisedOfficer, DbType.String);
                        parameters.Add("@strAddressLine", entityToUpdate.AddressLine, DbType.String);
                        parameters.Add("@intAddressStateCode", entityToUpdate.AddressStateCode, DbType.String);
                        parameters.Add("@intAddressDistrictCode", entityToUpdate.AddressDistrictCode, DbType.String);
                        parameters.Add("@intPinCode", entityToUpdate.PinCode, DbType.String);
                        parameters.Add("@strEmailID", entityToUpdate.EmailID, DbType.String);
                        parameters.Add("@strMobileNumber", entityToUpdate.MobileNumber, DbType.String);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    await connection.QueryAsync("sp_M_GetAllRegionalOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
