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
	public class FormWaterAvailability:SqlRepository<WaterAvailability>,IFormWaterAvailability
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormWaterAvailability(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
					parameters.Add("@intWACode", id, DbType.Int32);
					parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
					// await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
					var data = await connection.QueryFirstOrDefaultAsync<WaterAvailability>("sp_M_GetAllWaterAvailability", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intWACode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<WaterAvailability>("sp_M_GetAllWaterAvailability", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<WaterAvailability> FindAsync(long id)
		{

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intWACode", id, DbType.Int32);
					parameters.Add("@Query", "GETBYID_DATA", DbType.String);
					var data = await connection.QueryAsync<WaterAvailability>("sp_M_GetAllWaterAvailability", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.First();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async Task<IEnumerable<WaterAvailability>> GetAllAsync()
		{

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
					var data = await connection.QueryAsync<WaterAvailability>("sp_M_GetAllWaterAvailability", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.ToList();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void InsertAsync(WaterAvailability entity)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intWACode", entity.WACode, DbType.Int32);
					parameters.Add("@strWAName", entity.WAName, DbType.String);
					parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
					parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
					parameters.Add("@Query", "INSERT_DATA", DbType.String);
					var data = await connection.QueryAsync<WaterAvailability>("sp_M_GetAllWaterAvailability", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();

				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void UpdateAsync(WaterAvailability entityToUpdate)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var existingEntity = await FindAsync(entityToUpdate.WACode);

					var parameters = new DynamicParameters();
					if (existingEntity.WACode == entityToUpdate.WACode)
					{
						parameters.Add("@intWACode", entityToUpdate.WACode, DbType.Int64);
						parameters.Add("@strWAName", entityToUpdate.WAName, DbType.String);
						parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
					}
					parameters.Add("@Query", "UPDATE_DATA", DbType.String);

					await connection.QueryAsync("sp_M_GetAllWaterAvailability", parameters, commandType: CommandType.StoredProcedure);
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
