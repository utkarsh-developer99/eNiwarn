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
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormAreaTypeCategory : SqlRepository<AreaTypeCategory>, IFormAreaTypeCategory
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormAreaTypeCategory(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@intAreaTypeCatCode", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<AreaTypeCategory>("sp_M_GetAllAreaTypeCategory", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intAreaTypeCatCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<AreaTypeCategory>("sp_M_GetAllAreaTypeCategory", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<AreaTypeCategory> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAreaTypeCatCode", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<AreaTypeCategory>("sp_M_GetAllAreaTypeCategory", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<AreaTypeCategory>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<AreaTypeCategory>("sp_M_GetAllAreaTypeCategory", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void InsertAsync(AreaTypeCategory entity)
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAreaTypeCatCode", entity.AreaTypeCatCode, DbType.Int32);
                    parameters.Add("@strAreaTypeCatDesc", entity.AreaTypeCatDesc, DbType.String);
                    parameters.Add("@intAreaTypeCode", entity.AreaTypeCode, DbType.Int32);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<AreaTypeCategory>("sp_M_GetAllAreaTypeCategory", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }

        public override async void UpdateAsync(AreaTypeCategory entityToUpdate)
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.AreaTypeCatCode);

                    var parameters = new DynamicParameters();
                    if (existingEntity.AreaTypeCatCode == entityToUpdate.AreaTypeCatCode)
                    {
                        parameters.Add("@intAreaTypeCatCode", entityToUpdate.AreaTypeCatCode, DbType.Int64);
                        parameters.Add("@strAreaTypeCatDesc", entityToUpdate.AreaTypeCatDesc, DbType.String);
                        parameters.Add("@intAreaTypeCode", entityToUpdate.AreaTypeCode, DbType.Int64);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
						parameters.Add("@Query", "UPDATE_DATA", DbType.String);
						connection.Execute("sp_M_GetAllAreaTypeCategory", parameters, commandType: CommandType.StoredProcedure);
					}
                    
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
