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
    public class FormWaterRequirementOfDetails : SqlRepository<Ad_WaterRequirementOfDetails> , IFormWaterRequirementOfDetails
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormWaterRequirementOfDetails(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                parameters.Add("@intWaterRequirementOfDetailsCode", id, DbType.Int64);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_WaterRequirementOfDetails>("sp_Ad_WaterRequirementOfDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override async Task<Ad_WaterRequirementOfDetails> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intWaterRequirementOfDetailsCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_WaterRequirementOfDetails>("sp_Ad_WaterRequirementOfDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Ad_WaterRequirementOfDetails>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_WaterRequirementOfDetails>("sp_Ad_WaterRequirementOfDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public override async void InsertAsync(Ad_WaterRequirementOfDetails entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                parameters.Add("@bitDivChecked", entity.DivChecked, DbType.Byte);

                parameters.Add("@bitGroundWaterRequirement", entity.GroundWaterRequirement, DbType.Byte);
                parameters.Add("@bitSurfaceWaterAvailable", entity.SurfaceWaterAvailable, DbType.Byte);
                parameters.Add("@bitWaterSupplyFromAnyAgency", entity.WaterSupplyFromAnyAgency, DbType.Byte);
                parameters.Add("@bitRecycledWaterUsage", entity.RecycledWaterUsage, DbType.Byte);
                


                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_WaterRequirementOfDetails>("sp_Ad_WaterRequirementOfDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();

            }
        }

        public override async void UpdateAsync(Ad_WaterRequirementOfDetails entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.WaterRequirementOfDetailsCode);

                var parameters = new DynamicParameters();
                if (existingEntity.WaterRequirementOfDetailsCode == entityToUpdate.WaterRequirementOfDetailsCode)
                {
                    parameters.Add("@intWaterRequirementOfDetailsCode", entityToUpdate.WaterRequirementOfDetailsCode, DbType.Int32);
                    parameters.Add("@intStateCode", entityToUpdate.StateCode, DbType.Int32);
                    parameters.Add("@bitDivChecked", entityToUpdate.DivChecked, DbType.Byte);
                    parameters.Add("@bitGroundWaterRequirement", entityToUpdate.GroundWaterRequirement, DbType.Byte);
                    parameters.Add("@bitSurfaceWaterAvailable", entityToUpdate.SurfaceWaterAvailable, DbType.Byte);
                    parameters.Add("@bitWaterSupplyFromAnyAgency", entityToUpdate.WaterSupplyFromAnyAgency, DbType.Byte);
                    parameters.Add("@bitRecycledWaterUsage", entityToUpdate.RecycledWaterUsage, DbType.Byte);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Ad_WaterRequirementOfDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }
    }
}
