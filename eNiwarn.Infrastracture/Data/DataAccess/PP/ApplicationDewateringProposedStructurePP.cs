using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationDewateringProposedStructurePP : SqlRepository<ApplicationDewateringProposedStructure>, IApplicationDewateringProposedStructure
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationDewateringProposedStructurePP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@bigintAppProposedInfraDewateringStructureID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationDewateringProposedStructure>("sp_Pp_ApplicationDewateringProposedStructure", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<ApplicationDewateringProposedStructure> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintAppProposedInfraDewateringStructureID", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationDewateringProposedStructure>("sp_Pp_ApplicationDewateringProposedStructure", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override Task<IEnumerable<ApplicationDewateringProposedStructure>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<(IEnumerable<ApplicationDewateringProposedStructure>, int, string)> GetFindAsyncByUser(long AppCode)
        {
            List<ApplicationDewateringProposedStructure> ListData = new List<ApplicationDewateringProposedStructure>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GETBYAllID_USER_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationDewateringProposedStructure>("sp_Pp_ApplicationDewateringProposedStructure", parameters, commandType: CommandType.StoredProcedure);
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

        public async override void InsertAsync(ApplicationDewateringProposedStructure entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", entity.ApplicationCode, DbType.Int64);
                    //  parameters.Add("@intNumberofExistingStructures", entity.NumberofExistingStructures, DbType.Int32);
                    parameters.Add("@intTypeOfStructureProposed", entity.TypeOfStructureProposed, DbType.Int32);

                    parameters.Add("@bitisActive", true, DbType.Byte);

                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@intModifiedBy", entity.ModifiedBy, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = connection.Execute("sp_Pp_ApplicationDewateringProposedStructure", parameters, commandType: CommandType.StoredProcedure);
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

        public override void UpdateAsync(ApplicationDewateringProposedStructure entityToUpdate)
        {
            throw new NotImplementedException();
        }



        public async Task<(IEnumerable<ApplicationDewateringProposedStructure>, int, string)> GetDewateringProposedStructurePP(long AppCode)
        {
            List<ApplicationDewateringProposedStructure> ObjList = new List<ApplicationDewateringProposedStructure>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = await connection.QueryAsync("GetDewateringProposedStructurePP", parameters, commandType: CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ApplicationDewateringProposedStructure applicationDewateringProposedStructure;
                        foreach (var item in data)
                        {
                            applicationDewateringProposedStructure = new ApplicationDewateringProposedStructure();
                            applicationDewateringProposedStructure.ApplicationCode = item.ApplicationCode;
                            applicationDewateringProposedStructure.TypeOfAbstStructCode = item.TypeOfAbstStructCode;
                            applicationDewateringProposedStructure.TypeOfAbstStructDesc = item.TypeOfAbstStructDesc;
                            applicationDewateringProposedStructure.StructureCount = item.StructureCount;
                            ObjList.Add(applicationDewateringProposedStructure);
                        }
                    }

                    return (ObjList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (ObjList.ToList(), 0, ex.Message);
            }
        }

        public async Task<(int, string)> sp_IN_ApplicationDewateringProposedStructure(List<ApplicationDewateringProposedStructureTr> applicationDewateringProposedStructure)
        {
            try
            {
                string ReturnMessage = "";
                int ReturnValue = 0;
                using (var connection = _dapperApplicationContext.CreateConnection())
                {


                    DataTable DtTblAbstractionStructure = GenericListToDataTableConverter.ConvertToDataTable<ApplicationDewateringProposedStructureTr>(applicationDewateringProposedStructure);
                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @ApplicationDewateringProposedStructure = DtTblAbstractionStructure.AsTableValuedParameter(),
                        ApplicationCode = applicationDewateringProposedStructure[0].ApplicationCode,
                        CreatedBy = applicationDewateringProposedStructure[0].CreatedBy
                    });
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    await connection.QueryAsync(sql: "sp_IN_ApplicationDewateringProposedStructure", param: parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {

                return (0, ex.Message);
            }
        }
    }
}
