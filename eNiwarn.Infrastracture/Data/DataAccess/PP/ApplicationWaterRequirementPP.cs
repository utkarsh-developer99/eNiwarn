using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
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
    public class ApplicationWaterRequirementPP : SqlRepository<ApplicationWaterRequirements>, IApplicationWaterRequirement
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationWaterRequirementPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override void DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }



        public override Task<IEnumerable<ApplicationWaterRequirements>> GetAllAsync()
        {
            throw new NotImplementedException();
        }


        public override void UpdateAsync(ApplicationWaterRequirements entityToUpdate)
        {
            throw new NotImplementedException();
        }


        public override async Task<ApplicationWaterRequirements> FindAsync(long id)
        {
            try
            {
                using IDbConnection connection = _dapperApplicationContext.CreateConnection();
                connection.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@bintApplicationCode", id, DbType.Int64);
                parameters.Add("@OutputID", null, DbType.Int64, ParameterDirection.Output);
                parameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 200, null, null);
                parameters.Add("@Query", "GETBYAll_APP_CODE_DATA", DbType.String);
                CommandType? commandType = CommandType.StoredProcedure;
                SqlMapper.GridReader Datas = await connection.QueryMultipleAsync("sp_Pp_ApplicationWaterRequirementForm", parameters, null, null, commandType);
                ApplicationWaterRequirements ObjManApplicationWaterRequirement = new ApplicationWaterRequirements
                {
                    GroundWaterRequirement = Datas.Read<ApplicationWaterRequirement>().ToList(),
                    WaterAvailability = Datas.Read<ApplicationWaterRequirement>().ToList(),
                    WaterUsage = Datas.Read<ApplicationWaterRequirement>().ToList()
                };
                connection.Close();
                return ObjManApplicationWaterRequirement;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async override void InsertAsync(ApplicationWaterRequirements entity)
        {
            throw new NotImplementedException();
        }

        public async Task<(ApplicationWaterRequirements, int, string)> InsertAsyncs(ApplicationWaterRequirements entity)
        {
            //ApplicationWaterRequirements Obj = new ApplicationWaterRequirements();
            try
            {

                using IDbConnection connection = _dapperApplicationContext.CreateConnection();
                DataTable DtGroundWaterRequirement = GenericListToDataTableConverter.ConvertToDataTable(entity.GroundWaterRequirement);
                DataTable DtWaterAvailability = GenericListToDataTableConverter.ConvertToDataTable(entity.WaterAvailability);
                DataTable DtWaterUsage = GenericListToDataTableConverter.ConvertToDataTable(entity.WaterUsage);

                DtGroundWaterRequirement.Columns.Remove("DecodeId");
                DtWaterAvailability.Columns.Remove("DecodeId");
                DtWaterUsage.Columns.Remove("DecodeId");

                DtGroundWaterRequirement.Columns.Remove("AppTypeCode");
                DtGroundWaterRequirement.Columns.Remove("SortOrder");
                DtGroundWaterRequirement.Columns.Remove("GroupOrder");
                DtGroundWaterRequirement.Columns.Remove("ActivityClass");

                DtWaterAvailability.Columns.Remove("AppTypeCode");
                DtWaterAvailability.Columns.Remove("SortOrder");
                DtWaterAvailability.Columns.Remove("GroupOrder");
                DtWaterAvailability.Columns.Remove("ActivityClass");

                DtWaterUsage.Columns.Remove("AppTypeCode");
                DtWaterUsage.Columns.Remove("SortOrder");
                DtWaterUsage.Columns.Remove("GroupOrder");
                DtWaterUsage.Columns.Remove("ActivityClass");

                connection.Open();
                DynamicParameters parameters = new DynamicParameters(new
                {
                    UserDefineGroundWaterRequirement = DtGroundWaterRequirement.AsTableValuedParameter(),
                    UserDefineWaterAvailability = DtWaterAvailability.AsTableValuedParameter(),
                    UserDefineWaterUsage = DtWaterUsage.AsTableValuedParameter(),
                    Query = "INSERT_DATA",
                    IsActive = entity.isActive,
                    IsDeleted = entity.IsDeleted,
                    intCreatedBy = entity.CreatedBy
                });
                parameters.Add("@str_Remark", dbType: DbType.String, direction: ParameterDirection.Output, size: 1000);
                parameters.Add("@str_Status", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                CommandType? commandType = CommandType.StoredProcedure;
                await connection.QueryAsync("sp_Pp_ApplicationWaterRequirementForm", parameters, null, null, commandType);

                entity.ErrorMessage = parameters.Get<string>("@Message");
                entity.Remark = parameters.Get<string>("@str_Remark");
                entity.Status = parameters.Get<string>("@str_Status");
                connection.Close();
                return (entity, 1, entity.ErrorMessage);
            }
            catch (Exception ex)
            {
                return (entity, 0, ex.Message);
            }

        }
    }
}
