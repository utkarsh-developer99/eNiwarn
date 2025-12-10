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
    public class FormMappingRoleApplicationLink : SqlRepository<Mapping_Role_Applicationmenu>, IFormMappingRoleApplicationLink
    {

        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormMappingRoleApplicationLink(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                    parameters.Add("@intSid", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<Mapping_Role_Applicationmenu>("sp_GetAllMapping_Role_Applicationmenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async void DeleteAsync(long RoleID, long DeleteBy)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intRoleId", RoleID, DbType.Int32);
                    parameters.Add("@intCreatedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<Mapping_Role_Applicationmenu>("sp_GetAllMapping_Role_Applicationmenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async override Task<Mapping_Role_Applicationmenu> FindAsync(long RoleId)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intRoleId", RoleId, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryMultipleAsync("sp_GetAllMapping_Role_Applicationmenu", parameters, commandType: CommandType.StoredProcedure);
                    Mapping_Role_Applicationmenu mapping_Role = new Mapping_Role_Applicationmenu();
                    mapping_Role = data.Read<Mapping_Role_Applicationmenu>().FirstOrDefault();
                    mapping_Role.ApplicationLinkId = data.Read<Int32>().ToList();
                    connection.Close();
                    return mapping_Role;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override Task<IEnumerable<Mapping_Role_Applicationmenu>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Mapping_Role_Applicationmenu>("sp_GetAllMapping_Role_Applicationmenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void InsertAsync(Mapping_Role_Applicationmenu entity)
        {
            try
            {
                DataTable dtmenu = new DataTable();
                dtmenu.Columns.Add("ApplicationLinkId", typeof(Int32));
                foreach (var item in entity.ApplicationLinkId)
                {
                    dtmenu.Rows.Add(item);
                }
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    connection.Open();
                    var parameters = new DynamicParameters(new
                    {
                        @intApplicationLinkId = dtmenu.AsTableValuedParameter(),
                    });
                    //parameters.Add("@intSid", entity.Sid, DbType.Int32);
                    parameters.Add("@intRoleId", entity.RoleId, DbType.Int32);
                    //parameters.Add("@intApplicationLinkId", entity.ApplicationLinkId, DbType.Int32);
                    //parameters.Add("@intApplicationLinkId", dtmenu.AsTableValuedParameter("dbo.ApplicationLinkIdTableType"), DbType.Object);
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);
                    var data = await connection.QueryAsync<Mapping_Role_Applicationmenu>("sp_GetAllMapping_Role_Applicationmenu", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async override void UpdateAsync(Mapping_Role_Applicationmenu entityToUpdate)
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.Sid);

                    var parameters = new DynamicParameters();
                    if (existingEntity.Sid == entityToUpdate.Sid)
                    {
                        parameters.Add("@intSid", entityToUpdate.Sid, DbType.Int64);
                        parameters.Add("@intRoleId", entityToUpdate.RoleId, DbType.Int64);
                        parameters.Add("@intApplicationLinkId", entityToUpdate.ApplicationLinkId, DbType.Int64);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    connection.Execute("sp_GetAllMapping_Role_Applicationmenu", parameters, commandType: CommandType.StoredProcedure);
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
