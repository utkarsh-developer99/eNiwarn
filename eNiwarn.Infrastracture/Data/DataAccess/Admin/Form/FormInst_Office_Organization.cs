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
    public class FormInst_Office_Organization:SqlRepository<Inst_Office_Organization>,IFormInst_Office_Organization
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormInst_Office_Organization(IConfiguration configuration, DapperApplicationContext context)
        {
            _configuration = configuration;
            _dapperApplicationContext = context;
        }

        public override async void DeleteAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("id", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    var data = await connection.QueryFirstOrDefaultAsync<Inst_Office_Organization>("sp_M_GetAllInst_Office_Organization", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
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
                    var data = await connection.QueryFirstOrDefaultAsync<Inst_Office_Organization>("sp_M_GetAllInst_Office_Organization", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<Inst_Office_Organization> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<Inst_Office_Organization>("sp_M_GetAllInst_Office_Organization", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<Inst_Office_Organization>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Inst_Office_Organization>("sp_M_GetAllInst_Office_Organization", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void InsertAsync(Inst_Office_Organization entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intId", entity.Id, DbType.Int32);
                    parameters.Add("@intDepartmentId", entity.DepartmentId, DbType.Int32);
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
                    parameters.Add("@bitisActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@bitIsDeleted", entity.IsDeleted, DbType.Boolean);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<Inst_Office_Organization>("sp_M_GetAllInst_Office_Organization", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void UpdateAsync(Inst_Office_Organization entityToUpdate)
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
                        parameters.Add("@intDepartmentId", entityToUpdate.DepartmentId, DbType.Int32);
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

                    await connection.QueryAsync("sp_M_GetAllInst_Office_Organization", parameters, commandType: CommandType.StoredProcedure);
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
