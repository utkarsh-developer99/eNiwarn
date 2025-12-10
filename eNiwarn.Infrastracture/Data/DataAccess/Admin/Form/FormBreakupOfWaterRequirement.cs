using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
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
    public class FormBreakupOfWaterRequirement : SqlRepository<Ad_BreakupOfWaterRequirement>, IFormBreakupOfWaterRequirement
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormBreakupOfWaterRequirement(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override async void DeleteAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intBreakupOfWaterRequirementCode", id, DbType.Int32);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_BreakupOfWaterRequirement>("sp_Ad_BreakupOfWaterRequirementForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override async Task<Ad_BreakupOfWaterRequirement> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intBreakupOfWaterRequirementCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_BreakupOfWaterRequirement>("sp_Ad_BreakupOfWaterRequirementForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Ad_BreakupOfWaterRequirement>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_BreakupOfWaterRequirement>("sp_Ad_BreakupOfWaterRequirementForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public override async void InsertAsync(Ad_BreakupOfWaterRequirement entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                parameters.Add("@bitDivChecked", entity.DivChecked, DbType.Byte);
                parameters.Add("@bitIndustrialActivity", entity.IndustrialActivity, DbType.Byte);
                parameters.Add("@bitResidentialDomestic", entity.ResidentialDomestic, DbType.Byte);
                parameters.Add("@bitGreenbeltDevelopment_EnvironmentMaintenance", entity.GreenbeltDevelopment_EnvironmentMaintenance, DbType.Byte);
                parameters.Add("@bitOtherUse", entity.OtherUse, DbType.Byte);
               
                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_BreakupOfWaterRequirement>("sp_Ad_BreakupOfWaterRequirementForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();

            }
        }

        public override async void UpdateAsync(Ad_BreakupOfWaterRequirement entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.BreakupOfWaterRequirementCode);

                var parameters = new DynamicParameters();
                if (existingEntity.BreakupOfWaterRequirementCode == entityToUpdate.BreakupOfWaterRequirementCode)
                {
                    parameters.Add("@intBreakupOfWaterRequirementCode", entityToUpdate.BreakupOfWaterRequirementCode, DbType.Int32);
                    parameters.Add("@intStateCode", entityToUpdate.StateCode, DbType.Int32);
                    parameters.Add("@bitDivChecked", entityToUpdate.DivChecked, DbType.Byte);
                    parameters.Add("@bitIndustrialActivity", entityToUpdate.IndustrialActivity, DbType.Byte);
                    parameters.Add("@bitResidentialDomestic", entityToUpdate.ResidentialDomestic, DbType.Byte);
                    parameters.Add("@bitGreenbeltDevelopment_EnvironmentMaintenance", entityToUpdate.GreenbeltDevelopment_EnvironmentMaintenance, DbType.Byte);
                    parameters.Add("@bitOtherUse", entityToUpdate.OtherUse, DbType.Byte);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Ad_BreakupOfWaterRequirementForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }
    }
}
