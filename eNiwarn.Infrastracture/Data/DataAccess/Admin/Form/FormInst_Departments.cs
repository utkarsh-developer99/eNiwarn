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
    public class FormInst_Departments:SqlRepository<Inst_Departments>,IFormInst_Departments
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormInst_Departments(IConfiguration configuration, DapperApplicationContext context)
        {
            _configuration = configuration;
            _dapperApplicationContext = context;
        }

        public override async void DeleteAsync(long id)
        {
            try
            {
                using(var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("id", id,DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    var data = await connection.QueryFirstOrDefaultAsync<Inst_Departments>("sp_M_GetAllInst_Departments", parameters, commandType: CommandType.StoredProcedure);                  
                    connection.Close();
                }
            }
            catch(Exception ex)
            {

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
                    parameters.Add("@intId", id, DbType.Int32);
                    parameters.Add("@intModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);                    
                    var data = await connection.QueryFirstOrDefaultAsync<Inst_Departments>("sp_M_GetAllInst_Departments", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<Inst_Departments> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<Inst_Departments>("sp_M_GetAllInst_Departments", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<Inst_Departments>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Inst_Departments>("sp_M_GetAllInst_Departments", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void InsertAsync(Inst_Departments entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", entity.Id, DbType.Int32);
                    parameters.Add("@intMinistryId", entity.MinistryId, DbType.Int32);
                    parameters.Add("@strName", entity.Name, DbType.String);
                    parameters.Add("@strNameInHindi", entity.NameInHindi, DbType.String);
                    parameters.Add("@strAddress", entity.Address, DbType.String);
                    parameters.Add("@strAddressInHindi", entity.AddressInHindi, DbType.String);
                    parameters.Add("@strContactPersonName", entity.ContactPersonName, DbType.String);
                    parameters.Add("@strContactPersonNameInHindi", entity.ContactPersonNameInHindi, DbType.String);
                    parameters.Add("@strEmail", entity.Email, DbType.String);
                    parameters.Add("@strContactNo", entity.ContactNo, DbType.String);
                    parameters.Add("@strWebsiteUrl", entity.WebsiteUrl, DbType.String);
                    parameters.Add("@strFaceBookLink ", entity.FaceBookLink, DbType.String);
                    parameters.Add("@strTwitterLink ", entity.TwitterLink, DbType.String);
                    parameters.Add("@strInstagramLink ", entity.InstagramLink, DbType.String);
                    parameters.Add("@bitisActive",1, DbType.Boolean);
                    parameters.Add("@bitIsDeleted", entity.IsDeleted, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<Inst_Departments>("sp_M_GetAllInst_Departments", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void UpdateAsync(Inst_Departments entityToUpdate)
        {

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.Id);

                    var parameters = new DynamicParameters();
                    if (existingEntity.Id == entityToUpdate.Id)
                    {
                        parameters.Add("@intId", entityToUpdate.Id, DbType.Int64);
                        parameters.Add("@intMinistryId", entityToUpdate.MinistryId, DbType.Int32);
                        parameters.Add("@strName", entityToUpdate.Name, DbType.String);
                        parameters.Add("@strNameInHindi", entityToUpdate.NameInHindi, DbType.String);
                        parameters.Add("@strAddress", entityToUpdate.Address, DbType.String);
                        parameters.Add("@strAddressInHindi", entityToUpdate.AddressInHindi, DbType.String);
                        parameters.Add("@strContactPersonName", entityToUpdate.ContactPersonName, DbType.String);
                        parameters.Add("@strContactPersonNameInHindi", entityToUpdate.ContactPersonNameInHindi, DbType.String);
                        parameters.Add("@strEmail", entityToUpdate.Email, DbType.String);
                        parameters.Add("@strContactNo", entityToUpdate.ContactNo, DbType.String);
                        parameters.Add("@strWebsiteUrl", entityToUpdate.WebsiteUrl, DbType.String);
                        parameters.Add("@strFaceBookLink ", entityToUpdate.FaceBookLink, DbType.String);
                        parameters.Add("@strTwitterLink ", entityToUpdate.TwitterLink, DbType.String);
                        parameters.Add("@strInstagramLink ", entityToUpdate.InstagramLink, DbType.String);
                        parameters.Add("@bitisActive", entityToUpdate.isActive, DbType.Byte);
                        parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    await connection.QueryAsync("sp_M_GetAllInst_Departments", parameters, commandType: CommandType.StoredProcedure);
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
