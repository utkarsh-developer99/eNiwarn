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
	public class FormLiftingDevice:SqlRepository<LiftingDevice>,IFormLiftingDevice
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormLiftingDevice(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
					parameters.Add("@intLiftingDeviceCode", id, DbType.Int32);
					parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
					// await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
					var data = await connection.QueryFirstOrDefaultAsync<LiftingDevice>("sp_M_GetAllLiftingDevice", parameters, commandType: CommandType.StoredProcedure);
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
                    parameters.Add("@intLiftingDeviceCode", id, DbType.Int32);
                    parameters.Add("@intModifiedByUC", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<LiftingDevice>("sp_M_GetAllLiftingDevice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<LiftingDevice> FindAsync(long id)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intLiftingDeviceCode", id, DbType.Int32);
					parameters.Add("@Query", "GETBYID_DATA", DbType.String);
					var data = await connection.QueryAsync<LiftingDevice>("sp_M_GetAllLiftingDevice", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.First();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public override async Task<IEnumerable<LiftingDevice>> GetAllAsync()
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
					var data = await connection.QueryAsync<LiftingDevice>("sp_M_GetAllLiftingDevice", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.ToList();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		}

        public override async void InsertAsync(LiftingDevice entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intLiftingDeviceCode", entity.LiftingDeviceCode, DbType.Int32);
                    parameters.Add("@strLiftingDeviceDesc", entity.LiftingDeviceDesc, DbType.String);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<LiftingDevice>("sp_M_GetAllLiftingDevice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }

        public override async void UpdateAsync(LiftingDevice entityToUpdate)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var existingEntity = await FindAsync(entityToUpdate.LiftingDeviceCode);

					var parameters = new DynamicParameters();
					if (existingEntity.LiftingDeviceCode == entityToUpdate.LiftingDeviceCode)
					{
						parameters.Add("@intLiftingDeviceCode", entityToUpdate.LiftingDeviceCode, DbType.Int64);
						parameters.Add("@strLiftingDeviceDesc", entityToUpdate.LiftingDeviceDesc, DbType.String);
						parameters.Add("@intModifiedByUC", entityToUpdate.ModifiedBy, DbType.Int32);
					}
					parameters.Add("@Query", "UPDATE_DATA", DbType.String);

					await connection.QueryAsync("sp_M_GetAllLiftingDevice", parameters, commandType: CommandType.StoredProcedure);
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
