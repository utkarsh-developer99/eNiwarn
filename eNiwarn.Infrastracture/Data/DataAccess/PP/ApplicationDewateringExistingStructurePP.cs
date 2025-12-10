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

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationDewateringExistingStructurePP : SqlRepository<ApplicationDewateringExistingStructure>, IApplicationDewateringExistingStructure
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationDewateringExistingStructurePP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async override void DeleteAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintAppExistingInfraDewateringStructure_ID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationDewateringExistingStructure>("sp_Pp_ApplicationDewateringExistingStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<ApplicationDewateringExistingStructure> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintAppExistingInfraDewateringStructure_ID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationDewateringExistingStructure>("sp_Pp_ApplicationDewateringExistingStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<IEnumerable<ApplicationDewateringExistingStructure>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public override void InsertAsync(ApplicationDewateringExistingStructure entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", entity.ApplicationCode, DbType.Int64);
                  //  parameters.Add("@intNumberofExistingStructures", entity.NumberofExistingStructures, DbType.Int32);
                    parameters.Add("@intTypeofStructure", entity.TypeofStructure, DbType.Int32);
                    parameters.Add("@intYearOfConstruction", entity.YearOfConstruction, DbType.Int32);
                    parameters.Add("@dcDepthMeter", entity.DepthMeter, DbType.Decimal);
                   
                    parameters.Add("@bitisActive", true, DbType.Byte);

                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@intModifiedBy", entity.ModifiedBy, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = connection.Execute("sp_Pp_ApplicationDewateringExistingStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();


                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override void UpdateAsync(ApplicationDewateringExistingStructure entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(Convert.ToInt32(entityToUpdate.ApplicationCode));

                    var parameters = new DynamicParameters();
                    if (existingEntity.ApplicationCode == entityToUpdate.ApplicationCode)
                    {
                        parameters.Add("@bintAppExistingInfraDewateringStructure_ID", entityToUpdate.AppExistingInfraDewateringStructure_ID, DbType.Int64);
                        parameters.Add("@bintApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
                        //parameters.Add("@intNumberofExistingStructures", entityToUpdate.NumberofExistingStructures, DbType.Int32);
                        parameters.Add("@intTypeofStructure", entityToUpdate.TypeofStructure, DbType.Int32);
                        parameters.Add("@intYearOfConstruction", entityToUpdate.YearOfConstruction, DbType.Int32);
                        parameters.Add("@dcDepthMeter", entityToUpdate.DepthMeter, DbType.Decimal);
                       
                        parameters.Add("@bitisActive", entityToUpdate.isActive, DbType.Byte); 
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int64);
                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                        parameters.Add("@Query", "UPDATE_DATA", DbType.String);
                        connection.Execute("sp_Pp_ApplicationDewateringExistingStructureForm", parameters, commandType: CommandType.StoredProcedure);
                        entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
                        entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
                    }

                    connection.Close();

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    
        public async Task<(IEnumerable<ApplicationDewateringExistingStructure>, int, string)> GetFindAsyncByUser(long AppCode)
        {
            List<ApplicationDewateringExistingStructure> ListData = new List<ApplicationDewateringExistingStructure>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", AppCode, DbType.Int64);                  
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYAllID_USER_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationDewateringExistingStructure>("sp_Pp_ApplicationDewateringExistingStructureForm", parameters, commandType: CommandType.StoredProcedure);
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

       
    }
}
