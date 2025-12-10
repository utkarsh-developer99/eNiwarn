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
	public class FormApplicationType:SqlRepository<ApplicationType>,IFormApplicationType
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormApplicationType(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
					parameters.Add("@intAppTypeCode", id, DbType.Int32);
					parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
					// await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
					var data = await connection.QueryFirstOrDefaultAsync<ApplicationType>("sp_M_GetAllApplicationType", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intAppTypeCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationType>("sp_M_GetAllApplicationType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<ApplicationType> FindAsync(long id)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intAppTypeCode", id, DbType.Int32);
					parameters.Add("@Query", "GETBYID_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicationType>("sp_M_GetAllApplicationType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.First();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async Task<IEnumerable<ApplicationType>> GetAllAsync()
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicationType>("sp_M_GetAllApplicationType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.ToList();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void InsertAsync(ApplicationType entity)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intAppTypeCode", entity.AppTypeCode, DbType.Int32);
					parameters.Add("@strAppTypeDesc", entity.AppTypeDesc, DbType.String);
					parameters.Add("@strAppTypeShortName", entity.AppTypeShortName, DbType.String);
					parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
					parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
					parameters.Add("@Query", "INSERT_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicationType>("sp_M_GetAllApplicationType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();

				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void UpdateAsync(ApplicationType entityToUpdate)
		{

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var existingEntity = await FindAsync(entityToUpdate.AppTypeCode);

					var parameters = new DynamicParameters();
					if (existingEntity.AppTypeCode == entityToUpdate.AppTypeCode)
					{
						parameters.Add("@intAppTypeCode", entityToUpdate.AppTypeCode, DbType.Int64);
						parameters.Add("@strAppTypeDesc", entityToUpdate.AppTypeDesc, DbType.String);
						parameters.Add("@strAppTypeShortName", entityToUpdate.AppTypeShortName, DbType.String);
						parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
					}
					parameters.Add("@Query", "UPDATE_DATA", DbType.String);

					await connection.QueryAsync("sp_M_GetAllApplicationType", parameters, commandType: CommandType.StoredProcedure);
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
