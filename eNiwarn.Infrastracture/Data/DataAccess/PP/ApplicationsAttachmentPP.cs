using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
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
    public class ApplicationsAttachmentPP : SqlRepository<Attachments>, IApplicationsAttachment
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationsAttachmentPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                parameters.Add("@longAttachmentID", id, DbType.Int64);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public async void DeleteAsyncWithAppCodeAndFileCode(long AppCode, string FileName)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@longApplicationCode", AppCode, DbType.Int64);
                parameters.Add("@strAttachmentTypeCode", FileName, DbType.String);
                parameters.Add("@Query", "DELETE_BYAppCode_FileCode", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            };
        }

        public override async Task<Attachments> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@longAttachmentID", id, DbType.Int64);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<Attachments>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public async Task<(IEnumerable<Attachments>, int, string)> GetAllAsyncByAppCode(int appCode)
        {
            IEnumerable<Attachments> ListData = new List<Attachments>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@Query", "SELECT_LIST_DATA_BY_AppCode", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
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

        public override async void InsertAsync(Attachments entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                try
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longAttachmentID", entity.AttachmentID, DbType.Int64);
                    parameters.Add("@longApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@strAttachmentTypeCode", entity.AttachmentTypeCode, DbType.String);
                    parameters.Add("@strFileName", entity.NewFileName, DbType.String);

                    parameters.Add("@strFilePath", entity.FilePath, DbType.String);
                    parameters.Add("@bitIsActive", true, DbType.Byte);
                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);

                    parameters.Add("@FileDrive", entity.uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", entity.uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", entity.uploadFile.FileType, DbType.String);

                    var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
                catch (Exception Ex)
                {

                    throw;
                }


            }
        }

        public override async void UpdateAsync(Attachments entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(Convert.ToInt32(entityToUpdate.AttachmentID));

                var parameters = new DynamicParameters();
                if (existingEntity.AttachmentID != entityToUpdate.AttachmentID)
                {
                    parameters.Add("@longAttachmentID", entityToUpdate.AttachmentID, DbType.Int64);
                    parameters.Add("@longApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
                    // parameters.Add("@intAttachmentTypeCode ", entityToUpdate.AttachmentTypeCode, DbType.Int32);
                    parameters.Add("@strFileName", entityToUpdate.FileName, DbType.String);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public void UpdateAsyncRemarks(Attachments entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = FindAsync(Convert.ToInt32(entityToUpdate.AttachmentID));

                var parameters = new DynamicParameters();


                parameters.Add("@longApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
                parameters.Add("@strAttachmentTypeCode", entityToUpdate.AttachmentTypeCode, DbType.String);
                parameters.Add("@strRemark", entityToUpdate.Remark, DbType.String);

                parameters.Add("@Query", "REMARKS_UPDATE_DATA", DbType.String);

                connection.Execute("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public void DeleteApplicationAttachment(string attachmentIds)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@strAttachmentID", attachmentIds, DbType.String);
                parameters.Add("@Query", "DELETE_ATTACHMENT_DATA", DbType.String);
                connection.Execute("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }
    }
}
