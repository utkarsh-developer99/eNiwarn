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
	public class FormApplicationTypeCategory:SqlRepository<ApplicationTypeCategory>,IFormApplicationTypeCategory
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormApplicationTypeCategory(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
					parameters.Add("@intAppTypeCatCode", id, DbType.Int32);
					parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
					// await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
					var data = await connection.QueryFirstOrDefaultAsync<ApplicationTypeCategory>("sp_M_GetAllApplicationTypeCategory", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intAppTypeCatCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationTypeCategory>("sp_M_GetAllApplicationTypeCategory", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<ApplicationTypeCategory> FindAsync(long id)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intAppTypeCatCode", id, DbType.Int32);
					parameters.Add("@Query", "GETBYID_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicationTypeCategory>("sp_M_GetAllApplicationTypeCategory", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.First();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async Task<IEnumerable<ApplicationTypeCategory>> GetAllAsync()
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicationTypeCategory>("sp_M_GetAllApplicationTypeCategory", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.ToList();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void InsertAsync(ApplicationTypeCategory entity)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intAppTypeCatCode", entity.AppTypeCatCode, DbType.Int32);
					parameters.Add("@strAppTypeCatDesc", entity.AppTypeCatDesc, DbType.String);
					parameters.Add("@intAppTypeCode", entity.AppTypeCode, DbType.Int32);
					parameters.Add("@chWaterBased",entity.WaterBased,DbType.String);
					parameters.Add("@chExemptionAllow",entity.ExemptionAllow,DbType.String);
					parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
					parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
					parameters.Add("@Query", "INSERT_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicationTypeCategory>("sp_M_GetAllApplicationTypeCategory", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();

				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void UpdateAsync(ApplicationTypeCategory entityToUpdate)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var existingEntity = await FindAsync(entityToUpdate.AppTypeCatCode);

					var parameters = new DynamicParameters();
					if (existingEntity.AppTypeCatCode == entityToUpdate.AppTypeCatCode)
					{
						parameters.Add("@intAppTypeCatCode", entityToUpdate.AppTypeCatCode, DbType.Int64);
						parameters.Add("@strAppTypeCatDesc", entityToUpdate.AppTypeCatDesc, DbType.String);
						parameters.Add("@intAppTypeCode", entityToUpdate.AppTypeCode, DbType.Int32);
						parameters.Add("@chWaterBased", entityToUpdate.WaterBased, DbType.String);
						parameters.Add("@chExemptionAllow", entityToUpdate.ExemptionAllow, DbType.String);
						parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                        parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                        await connection.QueryAsync("sp_M_GetAllApplicationTypeCategory", parameters, commandType: CommandType.StoredProcedure);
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
