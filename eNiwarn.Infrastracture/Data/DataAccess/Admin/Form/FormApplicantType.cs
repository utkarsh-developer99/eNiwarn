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
	public class FormApplicantType : SqlRepository<ApplicantType>, IFormApplicantType
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public FormApplicantType(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
					parameters.Add("@intApplicantTypeCode", id, DbType.Int32);
					parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
					// await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
					var data = await connection.QueryFirstOrDefaultAsync<ApplicantType>("sp_M_GetAllApplicantType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
				}
			}
			catch (Exception ex) {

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
                    parameters.Add("@intApplicantTypeCode", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicantType>("sp_M_GetAllApplicantType", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<ApplicantType> FindAsync(long id)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intApplicantTypeCode", id, DbType.Int32);
					parameters.Add("@Query", "GETBYID_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicantType>("sp_M_GetAllApplicantType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.First();
				}
			}
			catch (Exception ex)
			{
				throw;
			}
		} 

		public override async Task<IEnumerable<ApplicantType>> GetAllAsync()
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicantType>("sp_M_GetAllApplicantType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
					return data.ToList();
				}
			}
			catch (Exception ex)
			{
				throw;
			}

		}

		public override async void InsertAsync(ApplicantType entity)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@intApplicantTypeCode", entity.ApplicantTypeCode, DbType.Int32);
					parameters.Add("@strApplicantTypeName", entity.ApplicantTypeName, DbType.String);
					parameters.Add("@bitisActive",entity.isActive, DbType.Boolean);
					parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
					parameters.Add("@Query", "INSERT_DATA", DbType.String);
					var data = await connection.QueryAsync<ApplicantType>("sp_M_GetAllApplicantType", parameters, commandType: CommandType.StoredProcedure);
					connection.Close();
				}
			}
			catch (Exception ex) {
				throw;
			}
		}
		public override async void UpdateAsync(ApplicantType entityToUpdate)
		{
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var existingEntity = await FindAsync(entityToUpdate.ApplicantTypeCode);

					var parameters = new DynamicParameters();
					if (existingEntity.ApplicantTypeCode == entityToUpdate.ApplicantTypeCode)
					{
						parameters.Add("@intApplicantTypeCode", entityToUpdate.ApplicantTypeCode, DbType.Int64);
						parameters.Add("@strApplicantTypeName", entityToUpdate.ApplicantTypeName, DbType.String);
						parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
					}
					parameters.Add("@Query", "UPDATE_DATA", DbType.String);

					 connection.Execute("sp_M_GetAllApplicantType", parameters, commandType: CommandType.StoredProcedure);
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
