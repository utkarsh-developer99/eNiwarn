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
    public class FormGroundwaterAbstractionStructureExisting : SqlRepository<Ad_GroundwaterAbstractionStructureExisting>, IFormGroundwaterAbstractionStructureExisting
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormGroundwaterAbstractionStructureExisting(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                parameters.Add("@intGroundwaterAbstractionStructureExistingCode", id, DbType.Int32);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_GroundwaterAbstractionStructureExisting>("sp_Ad_GroundwaterAbstractionStructureExistingForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override  async Task<Ad_GroundwaterAbstractionStructureExisting> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intGroundwaterAbstractionStructureExistingCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_GroundwaterAbstractionStructureExisting>("sp_Ad_GroundwaterAbstractionStructureExistingForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Ad_GroundwaterAbstractionStructureExisting>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_GroundwaterAbstractionStructureExisting>("sp_Ad_GroundwaterAbstractionStructureExistingForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public override async void InsertAsync(Ad_GroundwaterAbstractionStructureExisting entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                parameters.Add("@bitDivChecked", entity.DivChecked, DbType.Byte);

                parameters.Add("@bitNumberOfExistingStructures", entity.NumberOfExistingStructures, DbType.Byte);
                parameters.Add("@bitTypeOfStructure", entity.TypeOfStructure, DbType.Byte);
                parameters.Add("@bitYearOfConstruction", entity.YearOfConstruction, DbType.Byte);
                parameters.Add("@bitDepthMeter", entity.DepthMeter, DbType.Byte);
                parameters.Add("@bitDiameterMM", entity.DiameterMM, DbType.Byte);
                parameters.Add("@bitDepthToWaterLevel", entity.DepthToWaterLevel, DbType.Byte);
                parameters.Add("@bitDischarge", entity.Discharge, DbType.Byte);
                parameters.Add("@bitOperationalDays", entity.OperationalDays, DbType.Byte);
                parameters.Add("@bitModeOfLift", entity.ModeOfLift, DbType.Byte);
                parameters.Add("@bitHorsePowerOfPump", entity.HorsePowerOfPump, DbType.Byte);
                parameters.Add("@bitWhetherFittedWithWaterMeter", entity.WhetherFittedWithWaterMeter, DbType.Byte);
                parameters.Add("@bitWhetherPermissionRegisteredWithCGWA", entity.WhetherPermissionRegisteredWithCGWA, DbType.Byte);
                parameters.Add("@bitIfSoDetailsThereOf", entity.IfSoDetailsThereOf, DbType.Byte);
                
               
                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_GroundwaterAbstractionStructureExisting>("sp_Ad_GroundwaterAbstractionStructureExistingForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();

            }
        }

        public override async void UpdateAsync(Ad_GroundwaterAbstractionStructureExisting entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.GroundwaterAbstractionStructureExistingCode);

                var parameters = new DynamicParameters();
                if (existingEntity.GroundwaterAbstractionStructureExistingCode == entityToUpdate.GroundwaterAbstractionStructureExistingCode)
                {
                    parameters.Add("@intGroundwaterAbstractionStructureExistingCode", entityToUpdate.GroundwaterAbstractionStructureExistingCode, DbType.Int32);
                    parameters.Add("@bitDivChecked", entityToUpdate.DivChecked, DbType.Byte);
                    parameters.Add("@bitNumberOfExistingStructures", entityToUpdate.NumberOfExistingStructures, DbType.Byte);
                    parameters.Add("@bitTypeOfStructure", entityToUpdate.TypeOfStructure, DbType.Byte);
                    parameters.Add("@bitYearOfConstruction", entityToUpdate.YearOfConstruction, DbType.Byte);
                    parameters.Add("@bitDepthMeter", entityToUpdate.DepthMeter, DbType.Byte);
                    parameters.Add("@bitDiameterMM", entityToUpdate.DiameterMM, DbType.Byte);
                    parameters.Add("@bitDepthToWaterLevel", entityToUpdate.DepthToWaterLevel, DbType.Byte);
                    parameters.Add("@bitDischarge", entityToUpdate.Discharge, DbType.Byte);
                    parameters.Add("@bitOperationalDays", entityToUpdate.OperationalDays, DbType.Byte);
                    parameters.Add("@bitModeOfLift", entityToUpdate.ModeOfLift, DbType.Byte);
                    parameters.Add("@bitHorsePowerOfPump", entityToUpdate.HorsePowerOfPump, DbType.Byte);
                    parameters.Add("@bitWhetherFittedWithWaterMeter", entityToUpdate.WhetherFittedWithWaterMeter, DbType.Byte);
                    parameters.Add("@bitWhetherPermissionRegisteredWithCGWA", entityToUpdate.WhetherPermissionRegisteredWithCGWA, DbType.Byte);
                    parameters.Add("@bitIfSoDetailsThereOf", entityToUpdate.IfSoDetailsThereOf, DbType.Byte);

                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Ad_GroundwaterAbstractionStructureExistingForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }
    }
}
