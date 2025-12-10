using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationGroundAbstractionStructureExistingPP : SqlRepository<ApplicationExistingGWStructure>, IApplicationGroundAbstractionStructureExisting
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationGroundAbstractionStructureExistingPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@bintAppExistingGWStructure_ID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationExistingGWStructure>("sp_Pp_ApplicationExistingGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public async override Task<ApplicationExistingGWStructure> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationExistingGWStructure>("sp_Pp_ApplicationExistingGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    if (Convert.ToInt32(((System.Collections.Generic.List<eNiwarn.Domain.Entities.PP.ApplicationExistingGWStructure>)data).Count) == 0)
                    {
                        ApplicationExistingGWStructure applicationExistingGWStructure = new ApplicationExistingGWStructure();
                        return applicationExistingGWStructure;
                    }

                    return data.First();

                }
            }

            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<IEnumerable<ApplicationExistingGWStructure>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationExistingGWStructure>("sp_Pp_ApplicationExistingGWStructureForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(IEnumerable<ApplicationExistingGWStructure>, int, string)> GetAllAsyncByAppCode(long AppCode)
        {
            List<ApplicationExistingGWStructure> ListData = new List<ApplicationExistingGWStructure>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "SELECT_LIST_ByAppCode", DbType.String);
                    var data = await connection.QueryAsync<ApplicationExistingGWStructure>("sp_Pp_ApplicationExistingGWStructureForm", parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (data.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public override void InsertAsync(ApplicationExistingGWStructure entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@bintApplicationCode", entity.ApplicationCode, DbType.Int64);
                parameters.Add("@intNumberofExistingStructures", entity.NumberofExistingStructures, DbType.Int32);
                parameters.Add("@intTypeofStructure", entity.TypeofStructure, DbType.Int32);
                parameters.Add("@intYearOfConstruction", entity.YearOfConstruction, DbType.Int32);
                parameters.Add("@dcDepthMeter", entity.DepthMeter, DbType.Decimal);
                parameters.Add("@bitWhetherFittedWithWaterMeter", entity.WhetherFittedWithWaterMeter, DbType.String);
                parameters.Add("@bitisActive", true, DbType.Byte);

                parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int64);
                parameters.Add("@intModifiedBy", entity.ModifiedBy, DbType.Int64);
                parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = connection.Execute("sp_Pp_ApplicationExistingGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                entity.ErrorMessage = parameters.Get<string>("@Message");
                entity.OutputID = parameters.Get<long>("@OutputID");
                connection.Close();


            }
        }

        public override async void UpdateAsync(ApplicationExistingGWStructure entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(Convert.ToInt32(entityToUpdate.ApplicationCode));

                var parameters = new DynamicParameters();
                if (existingEntity.ApplicationCode == entityToUpdate.ApplicationCode)
                {
                    parameters.Add("@bintAppExistingGWStructure_ID", entityToUpdate.AppExistingGWStructure_ID, DbType.Int64);
                    parameters.Add("@bintApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
                    parameters.Add("@intNumberofExistingStructures", entityToUpdate.NumberofExistingStructures, DbType.Int32);
                    parameters.Add("@intTypeofStructure", entityToUpdate.TypeofStructure, DbType.Int32);
                    parameters.Add("@intYearOfConstruction", entityToUpdate.YearOfConstruction, DbType.Int32);
                    parameters.Add("@dcDepthMeter", entityToUpdate.DepthMeter, DbType.Decimal);
                    parameters.Add("@bitWhetherFittedWithWaterMeter", entityToUpdate.WhetherFittedWithWaterMeter, DbType.String);
                    parameters.Add("@bitisActive", entityToUpdate.isActive, DbType.Byte);
                    parameters.Add("@intCreatedBy", entityToUpdate.CreatedBy, DbType.Int64);
                    parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);
                    connection.Execute("sp_Pp_ApplicationExistingGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
                    entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
                }

                connection.Close();

            }
        }


    }
}
