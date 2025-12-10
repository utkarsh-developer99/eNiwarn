using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormWaterRequirementActivity : SqlRepository<WaterRequirementActivity>, IFormWaterRequirementActivity
    {

        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormWaterRequirementActivity(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@intWaterRequirementActivityCode", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<WaterRequirementActivity>("sp_M_GetAllWaterRequirementActivity", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<WaterRequirementActivity> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intWaterRequirementActivityCode", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<WaterRequirementActivity>("sp_M_GetAllWaterRequirementActivity", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<WaterRequirementActivity>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<WaterRequirementActivity>("sp_M_GetAllWaterRequirementActivity", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<IEnumerable<WaterRequirementActivity>> GetAllListByAppTypeCode(long AppCode)
        {
            try
            {
                List<WaterRequirementActivity> objWaterList = new List<WaterRequirementActivity>();

                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintAppCode", AppCode, DbType.Int64);
                    parameters.Add("@Query", "GETBY_APPTYPECODE_LIST", DbType.String);
                    var data = await connection.QueryAsync<WaterRequirementActivity>("sp_M_GetAllWaterRequirementActivity", parameters, commandType: CommandType.StoredProcedure);

                    //if (!data.IsNullOrEmpty())
                    //{
                    //    foreach (var item in data)
                    //    {
                    //        WaterRequirementActivity waterRequirementActivity = new WaterRequirementActivity();

                    //       // waterRequirementActivity.app = item.WaterRequirementActivityCode;
                    //        waterRequirementActivity.WaterRequirementActivityCode = item.WaterRequirementActivityCode;
                    //        waterRequirementActivity.WaterRequirementActivityName = item.WaterRequirementActivityName;
                    //        waterRequirementActivity.WaterRequirementCategoryCode = item.WaterRequirementCategoryCode;

                    //        waterRequirementActivity.AppTypeCode = item.AppTypeCode;
                    //        waterRequirementActivity.AppTypeDesc = item.AppTypeDesc;
                    //        waterRequirementActivity.WaterRequirementCategoryName = item.WaterRequirementCategoryName;
                    //        objWaterList.Add(waterRequirementActivity);

                    //    }

                    //}
                    connection.Close();

                    return data.ToList();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        //public Task<IEnumerable<WaterRequirementActivity>> GetAllListByAppTypeCode(long AppCode)
        //{
        //    throw new NotImplementedException();
        //}

        public override async void InsertAsync(WaterRequirementActivity entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strWaterRequirementActivityName", entity.WaterRequirementActivityName, DbType.String);
                    parameters.Add("@intWaterRequirementCategoryCode", entity.WaterRequirementCategoryCode, DbType.Int32);
                    parameters.Add("@intAppTypeCode", entity.AppTypeCode, DbType.Int32);
                    parameters.Add("@bitisActive", true, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<WaterRequirementActivity>("sp_M_GetAllWaterRequirementActivity", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void UpdateAsync(WaterRequirementActivity entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.WaterRequirementActivityCode);

                    var parameters = new DynamicParameters();
                    if (existingEntity.WaterRequirementActivityCode == entityToUpdate.WaterRequirementActivityCode)
                    {
                        parameters.Add("@intWaterRequirementActivityCode", entityToUpdate.WaterRequirementActivityCode, DbType.Int64);
                        parameters.Add("@strWaterRequirementActivityName", entityToUpdate.WaterRequirementActivityName, DbType.String);
                        parameters.Add("@intWaterRequirementCategoryCode", entityToUpdate.WaterRequirementCategoryCode, DbType.Int32);
                        parameters.Add("@intAppTypeCode", entityToUpdate.AppTypeCode, DbType.Int32);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    await connection.QueryAsync("sp_M_GetAllWaterRequirementActivity", parameters, commandType: CommandType.StoredProcedure);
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
