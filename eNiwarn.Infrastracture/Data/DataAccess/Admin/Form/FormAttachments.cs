using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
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
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormAttachments : SqlRepository<Ad_Attachments>, IFormAttachments
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormAttachments(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override async void DeleteAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intAttachmentsCode", id, DbType.Int32);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_Attachments>("sp_Ad_Attachments", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override async Task<Ad_Attachments> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intAttachmentsCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_Attachments>("sp_Ad_Attachments", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Ad_Attachments>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();

                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Ad_Attachments>("sp_Ad_Attachments", parameters, commandType: CommandType.StoredProcedure);
                    var ErrorMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<Ad_Attachments>> GetAttachementsByAppCodeList(long AppCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bintApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@Query", "SELECT_LIST_BY_APPCODE_DATA", DbType.String);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Ad_Attachments>("sp_M_GetAllAttachments", parameters, commandType: CommandType.StoredProcedure);
                    var ErrorMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override void InsertAsync(Ad_Attachments entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intAttachmentsCode", entity.AttachmentsCode, DbType.Int32);
                    parameters.Add("@intFormCode", entity.FormCode, DbType.Int32);


                    parameters.Add("@strAttachmentName", entity.AttachmentName, DbType.String);
                    parameters.Add("@strAttachmentInfo", entity.AttachmentInfo, DbType.String);
                    parameters.Add("@chRequiredFeild", entity.RequiredFeild, DbType.String);
                    parameters.Add("@strAttachmentShortName", entity.AttachmentShortName, DbType.String);

                    parameters.Add("@bitIsActive", entity.isActive, DbType.Byte);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@intModifiedBy", entity.ModifiedBy, DbType.Int32);
                    parameters.Add("@Query", entity.ActionDetail, DbType.String);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = connection.Execute("sp_Ad_Attachments", parameters, commandType: CommandType.StoredProcedure);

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

        public override async void UpdateAsync(Ad_Attachments entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.AttachmentsCode);

                var parameters = new DynamicParameters();
                if (existingEntity.AttachmentsCode == entityToUpdate.AttachmentsCode)
                {
                    parameters.Add("@intAttachmentsCode", entityToUpdate.AttachmentsCode, DbType.Int32);
                    parameters.Add("@FormCode", entityToUpdate.FormCode, DbType.Int32);
                    parameters.Add("@strAttachmentName", entityToUpdate.AttachmentName, DbType.String);
                    parameters.Add("@strAttachmentInfo", entityToUpdate.AttachmentInfo, DbType.String);
                    parameters.Add("@chRequiredFeild", entityToUpdate.RequiredFeild, DbType.String);
                    parameters.Add("@strAttachmentShortName", entityToUpdate.AttachmentShortName, DbType.String);

                    parameters.Add("@bitIsActive", entityToUpdate.isActive, DbType.Byte);
                    parameters.Add("@intCreatedBy", entityToUpdate.CreatedBy, DbType.Int32);
                    parameters.Add("@intModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Ad_Attachments", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }


    }
}
