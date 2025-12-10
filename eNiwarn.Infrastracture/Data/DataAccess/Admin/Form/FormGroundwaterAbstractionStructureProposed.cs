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
    public class FormGroundwaterAbstractionStructureProposed : SqlRepository<Ad_GroundwaterAbstractionStructureProposed>, IFormGroundwaterAbstractionStructureProposed
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormGroundwaterAbstractionStructureProposed(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                parameters.Add("@intGroundwaterAbstractionStructureProposedCode", id, DbType.Int32);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_GroundwaterAbstractionStructureProposed>("sp_Ad_GroundwaterAbstractionStructureProposedForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override async Task<Ad_GroundwaterAbstractionStructureProposed> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intGroundwaterAbstractionStructureProposedCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_GroundwaterAbstractionStructureProposed>("sp_Ad_GroundwaterAbstractionStructureProposedForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Ad_GroundwaterAbstractionStructureProposed>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_GroundwaterAbstractionStructureProposed>("sp_Ad_GroundwaterAbstractionStructureProposedForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public override async void InsertAsync(Ad_GroundwaterAbstractionStructureProposed entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                parameters.Add("@bitDivChecked", entity.DivChecked, DbType.Byte);

                parameters.Add("@bitNumberOfProposedStructures", entity.NumberOfProposedStructures, DbType.Byte);
                parameters.Add("@bitTypeOfStructureProposed", entity.TypeOfStructureProposed, DbType.Byte);
                parameters.Add("@bitYearOfConstructionProposed", entity.YearOfConstructionProposed, DbType.Byte);
                parameters.Add("@bitDepthMeterProposed", entity.DepthMeterProposed, DbType.Byte);
                parameters.Add("@bitDiameterMMProposed", entity.DiameterMMProposed, DbType.Byte);
                parameters.Add("@bitDepthToWaterLevelProposed", entity.DepthToWaterLevelProposed, DbType.Byte);
                parameters.Add("@bitDischargeProposed", entity.DischargeProposed, DbType.Byte);
                parameters.Add("@bitOperationalHoursProposed", entity.OperationalHoursProposed, DbType.Byte);
                parameters.Add("@bitOperationalDaysProposed", entity.OperationalDaysProposed, DbType.Byte);
                parameters.Add("@bitModeOfLiftProposed", entity.ModeOfLiftProposed, DbType.Byte);
                parameters.Add("@bitHorsePowerOfPumpProposed", entity.HorsePowerOfPumpProposed, DbType.Byte);
                parameters.Add("@bitWhetherFittedWithWaterMeterProposed", entity.WhetherFittedWithWaterMeterProposed, DbType.Byte);
                parameters.Add("@bitWhetherPermissionRegisteredWithCGWAProposed", entity.WhetherPermissionRegisteredWithCGWAProposed, DbType.Byte);
                parameters.Add("@bitIfSoDetailsThereOfProposed", entity.IfSoDetailsThereOfProposed, DbType.Byte);


                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_GroundwaterAbstractionStructureProposed>("sp_Ad_GroundwaterAbstractionStructureProposedForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();

            }
        }

        public override async void UpdateAsync(Ad_GroundwaterAbstractionStructureProposed entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.GroundwaterAbstractionStructureProposedCode);

                var parameters = new DynamicParameters();
                if (existingEntity.GroundwaterAbstractionStructureProposedCode == entityToUpdate.GroundwaterAbstractionStructureProposedCode)
                {
                    parameters.Add("@intGroundwaterAbstractionStructureProposedCode", entityToUpdate.GroundwaterAbstractionStructureProposedCode, DbType.Int32);
                    parameters.Add("@intStateCode", entityToUpdate.StateCode, DbType.Int32);
                    parameters.Add("@bitDivChecked", entityToUpdate.DivChecked, DbType.Byte);
                    parameters.Add("@bitNumberOfProposedStructures", entityToUpdate.NumberOfProposedStructures, DbType.Byte);
                    parameters.Add("@bitTypeOfStructureProposed", entityToUpdate.TypeOfStructureProposed, DbType.Byte);
                    parameters.Add("@bitYearOfConstructionProposed", entityToUpdate.YearOfConstructionProposed, DbType.Byte);
                    parameters.Add("@bitDepthMeterProposed", entityToUpdate.DepthMeterProposed, DbType.Byte);
                    parameters.Add("@bitDiameterMMProposed", entityToUpdate.DiameterMMProposed, DbType.Byte);
                    parameters.Add("@bitDepthToWaterLevelProposed", entityToUpdate.DepthToWaterLevelProposed, DbType.Byte);
                    parameters.Add("@bitDischargeProposed", entityToUpdate.DischargeProposed, DbType.Byte);
                    parameters.Add("@bitOperationalHoursProposed", entityToUpdate.OperationalHoursProposed, DbType.Byte);
                    parameters.Add("@bitOperationalDaysProposed", entityToUpdate.OperationalDaysProposed, DbType.Byte);
                    parameters.Add("@bitModeOfLiftProposed", entityToUpdate.ModeOfLiftProposed, DbType.Byte);
                    parameters.Add("@bitHorsePowerOfPumpProposed", entityToUpdate.HorsePowerOfPumpProposed, DbType.Byte);
                    parameters.Add("@bitWhetherFittedWithWaterMeterProposed", entityToUpdate.WhetherFittedWithWaterMeterProposed, DbType.Byte);
                    parameters.Add("@bitWhetherPermissionRegisteredWithCGWAProposed", entityToUpdate.WhetherPermissionRegisteredWithCGWAProposed, DbType.Byte);
                    parameters.Add("@bitIfSoDetailsThereOfProposed", entityToUpdate.IfSoDetailsThereOfProposed, DbType.Byte);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Ad_GroundwaterAbstractionStructureProposedForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }
    }
}
