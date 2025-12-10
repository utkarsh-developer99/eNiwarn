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
	public class FormTypeOfAbstractionStructure:SqlRepository<TypeOfAbstractionStructure>, IFormTypeOfAbstractionStructure
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormTypeOfAbstractionStructure(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
					parameters.Add("@intTypeOfAbstStructCode", id, DbType.Int32);
					parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
					// await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
					var data = await connection.QueryFirstOrDefaultAsync<TypeOfAbstractionStructure>("sp_M_GetAllTypeOfAbstractionStructure", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intTypeOfAbstStructCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<TypeOfAbstractionStructure>("sp_M_GetAllTypeOfAbstractionStructure", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<TypeOfAbstractionStructure> FindAsync(long id)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intTypeOfAbstStructCode", id, DbType.Int32);
					parameters.Add("@Query", "GETBYID_DATA", DbType.String);
					var data = await connection.QueryAsync<TypeOfAbstractionStructure>("sp_M_GetAllTypeOfAbstractionStructure", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.First();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async Task<IEnumerable<TypeOfAbstractionStructure>> GetAllAsync()
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
					var data = await connection.QueryAsync<TypeOfAbstractionStructure>("sp_M_GetAllTypeOfAbstractionStructure", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.ToList();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void InsertAsync(TypeOfAbstractionStructure entity)
		{

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intTypeOfAbstStructCode", entity.TypeOfAbstStructCode, DbType.Int32);
					parameters.Add("@strTypeOfAbstStructDesc", entity.TypeOfAbstStructDesc, DbType.String);
					parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
					parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
					parameters.Add("@Query", "INSERT_DATA", DbType.String);
					var data = await connection.QueryAsync<TypeOfAbstractionStructure>("sp_M_GetAllTypeOfAbstractionStructure", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();

				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async void UpdateAsync(TypeOfAbstractionStructure entityToUpdate)
		{

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var existingEntity = await FindAsync(entityToUpdate.TypeOfAbstStructCode);

					var parameters = new DynamicParameters();
					if (existingEntity.TypeOfAbstStructCode == entityToUpdate.TypeOfAbstStructCode)
					{
						parameters.Add("@intTypeOfAbstStructCode", entityToUpdate.TypeOfAbstStructCode, DbType.Int64);
						parameters.Add("@strTypeOfAbstStructDesc", entityToUpdate.TypeOfAbstStructDesc, DbType.String);
						parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
					}
					parameters.Add("@Query", "UPDATE_DATA", DbType.String);

					await connection.QueryAsync("sp_M_GetAllTypeOfAbstractionStructure", parameters, commandType: CommandType.StoredProcedure);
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
