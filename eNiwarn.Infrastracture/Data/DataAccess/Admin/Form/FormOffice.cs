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
    public class FormOffice : SqlRepository<Office>, IFormOffice
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormOffice(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@intOfficeID", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicantType>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intOfficeID", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<Office>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<Office> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intOfficeID", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<Office>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<Office>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Office>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void InsertAsync(Office entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intOfficeID", entity.OfficeID, DbType.Int32);
                    parameters.Add("@intOfficeTypeID", entity.OfficeTypeID, DbType.Int32);
                    parameters.Add("@strOfficeName", entity.OfficeName, DbType.String);
                    parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                    parameters.Add("@intDistrictCode", entity.DistrictCode, DbType.Int32);
                    parameters.Add("@strPinCode", entity.PinCode, DbType.String);
                    parameters.Add("@strEmailID", entity.EmailID, DbType.String);
                    parameters.Add("@strMobileNumber", entity.MobileNumber, DbType.String);
                    parameters.Add("@strAuthorisedOfficer", entity.AuthorisedOfficer, DbType.String);
                    parameters.Add("@strAddress", entity.Address, DbType.String);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicantType>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void UpdateAsync(Office entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.OfficeID);

                    var parameters = new DynamicParameters();
                    if (existingEntity.OfficeID == entityToUpdate.OfficeID)
                    {
                        parameters.Add("@intOfficeID", entityToUpdate.OfficeID, DbType.Int64);
                        parameters.Add("@intOfficeTypeID", entityToUpdate.OfficeTypeID, DbType.Int64);
                        parameters.Add("@strOfficeName", entityToUpdate.OfficeName, DbType.String);
                        parameters.Add("@intStateCode", entityToUpdate.StateCode, DbType.Int32);
                        parameters.Add("@intDistrictCode", entityToUpdate.DistrictCode, DbType.Int32);
                        parameters.Add("@strPinCode", entityToUpdate.PinCode, DbType.String);
                        parameters.Add("@strEmailID", entityToUpdate.EmailID, DbType.String);
                        parameters.Add("@strMobileNumber", entityToUpdate.MobileNumber, DbType.String);
                        parameters.Add("@strAuthorisedOfficer", entityToUpdate.AuthorisedOfficer, DbType.String);
                        parameters.Add("@strAddress", entityToUpdate.Address, DbType.String);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    connection.Execute("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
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
