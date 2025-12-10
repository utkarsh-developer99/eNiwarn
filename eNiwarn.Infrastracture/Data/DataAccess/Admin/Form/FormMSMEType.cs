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
    public class FormMSMEType : SqlRepository<MSMEType>, IFormMSMEType
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormMSMEType(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@intMSMETypeCode", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<MSMEType>("sp_M_GetAllMSMEType", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intMSMETypeCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<MSMEType>("sp_M_GetAllMSMEType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<MSMEType> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intMSMETypeCode", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<MSMEType>("sp_M_GetAllMSMEType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<MSMEType>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<MSMEType>("sp_M_GetAllMSMEType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void InsertAsync(MSMEType entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strMSMETypeDesc", entity.MSMETypeDesc, DbType.String);
                    parameters.Add("@bitisActive", true, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<MSMEType>("sp_M_GetAllMSMEType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void UpdateAsync(MSMEType entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.MSMETypeCode);

                    var parameters = new DynamicParameters();
                    if (existingEntity.MSMETypeCode == entityToUpdate.MSMETypeCode)
                    {
                        parameters.Add("@intMSMETypeCode", entityToUpdate.MSMETypeCode, DbType.Int64);
                        parameters.Add("@strMSMETypeDesc", entityToUpdate.MSMETypeDesc, DbType.String);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    await connection.QueryAsync("sp_M_GetAllMSMEType", parameters, commandType: CommandType.StoredProcedure);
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
