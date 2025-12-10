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
    public class ApplicationGroundAbstractionStructureProposedPP : SqlRepository<ApplicationProposedGWStructure>, IApplicationGroundAbstractionStructureProposed
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationGroundAbstractionStructureProposedPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@bintAppProposedGWStructureID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    //var data = await connection.QueryFirstOrDefaultAsync<ApplicationProposedGWStructure>("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    //connection.Close();
                    var data = connection.Execute("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    string ErrorMessage = parameters.Get<string>("@Message");
                    Int64 OutputID = parameters.Get<Int64>("@OutputID");

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public async override Task<ApplicationProposedGWStructure> FindAsync(long id)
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
                    var data = await connection.QueryAsync<ApplicationProposedGWStructure>("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    if (Convert.ToInt32(((System.Collections.Generic.List<eNiwarn.Domain.Entities.PP.ApplicationProposedGWStructure>)data).Count) == 0)
                    {
                        ApplicationProposedGWStructure applicationProposedGWStructure = new ApplicationProposedGWStructure();
                        return applicationProposedGWStructure;
                    }

                    return data.First();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<IEnumerable<ApplicationProposedGWStructure>> GetAllAsync()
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
                    var data = await connection.QueryAsync<ApplicationProposedGWStructure>("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(IEnumerable<ApplicationProposedGWStructure>, int, string)> GetAllAsyncByAppCode(long AppCode)
        {
            List<ApplicationProposedGWStructure> ListData = new List<ApplicationProposedGWStructure>();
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
                    var data = await connection.QueryAsync<ApplicationProposedGWStructure>("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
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

        public override void InsertAsync(ApplicationProposedGWStructure entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@bintApplicationCode", entity.ApplicationCode, DbType.Int32);
                    parameters.Add("@intNumberOfProposedStructures", entity.NumberOfProposedStructures, DbType.Int32);
                    parameters.Add("@intTypeOfStructureProposed", entity.TypeOfStructureProposed, DbType.Int32);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Byte);                   
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@intModifiedBy", entity.ModifiedBy, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = connection.Execute("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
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

        public override async void UpdateAsync(ApplicationProposedGWStructure entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(Convert.ToInt64(entityToUpdate.ApplicationCode));

                    var parameters = new DynamicParameters();
                    if (existingEntity.ApplicationCode == entityToUpdate.ApplicationCode)
                    {
                        parameters.Add("@bintAppProposedGWStructureID", entityToUpdate.AppProposedGWStructureID, DbType.Int32);
                        parameters.Add("@intNumberOfProposedStructures", entityToUpdate.NumberOfProposedStructures, DbType.Int32);
                        parameters.Add("@bintApplicationCode", entityToUpdate.ApplicationCode, DbType.Int32);
                        parameters.Add("@intTypeOfStructureProposed", entityToUpdate.TypeOfStructureProposed, DbType.Int32);
                        parameters.Add("@bitisActive", entityToUpdate.isActive, DbType.Byte);
                        parameters.Add("@intCreatedBy", entityToUpdate.CreatedBy, DbType.Int64);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int64);
                        parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                        parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                        parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                        connection.Execute("sp_Pp_ApplicationProposedGWStructureForm", parameters, commandType: CommandType.StoredProcedure);
                    }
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
