using Dapper;
using eNiwarn.Domain.Entities.Common;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormApplicationLink : SqlRepository<ApplicationMenu>, IFormApplicationLink
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormApplicationLink(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@intApplicationLinkID", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationMenu>("sp_M_GetAllApplicationMenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async void DeleteAsync(long id, long DeleteBy)
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intApplicationLinkID", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<ApplicationMenu>("sp_M_GetAllApplicationLink", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<ApplicationMenu> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intApplicationLinkID", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationMenu>("sp_M_GetAllApplicationMenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        //    public override async Task<IEnumerable<ApplicationMenu>> GetAllAsync()
        //    {
        //    try
        //    {
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
        //            var data = await connection.QueryAsync<ApplicationMenu>("sp_M_GetAllApplicationMenu", parameters, commandType: CommandType.StoredProcedure);
        //            connection.Close();
        //            return data.ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}
        public override async Task<IEnumerable<ApplicationMenu>> GetAllAsync()
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationMenu>("sp_M_GetAllApplicationMenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void InsertAsync(ApplicationMenu entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intApplicationLinkID", entity.ApplicationLinkID, DbType.Int32);
                    parameters.Add("@strLinkName", entity.LinkName, DbType.String);
                    parameters.Add("@strPath", entity.Path, DbType.String);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationMenu>("sp_M_GetAllApplicationMenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void UpdateAsync(ApplicationMenu entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.ApplicationLinkID);

                    var parameters = new DynamicParameters();
                    if (existingEntity.ApplicationLinkID == entityToUpdate.ApplicationLinkID)
                    {
                        parameters.Add("@intApplicationLinkID", entityToUpdate.ApplicationLinkID, DbType.Int64);
                        parameters.Add("@strLinkName", entityToUpdate.LinkName, DbType.String);
                        parameters.Add("@strPath", entityToUpdate.Path, DbType.String);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    connection.Execute("sp_M_GetAllApplicationMenu", parameters, commandType: CommandType.StoredProcedure);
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
