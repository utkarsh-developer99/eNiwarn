using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class UploadFileMaster : IUploadFileMaster
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public UploadFileMaster(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        #region Upload File Procedure 
        public async Task<(UploadFile, int, string)> sp_UploadFileMaster(UploadFile uploadFile)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", uploadFile.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileDrive", uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", uploadFile.FileType, DbType.String);
                    parameters.Add("@IsDeleted", uploadFile.IsDeleted, DbType.Byte);
                    parameters.Add("@isActive", uploadFile.isActive, DbType.Byte);
                    parameters.Add("@CreatedBy", uploadFile.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "sp_UploadFileMaster", param: parameters, commandType: CommandType.StoredProcedure);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (uploadFile, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (uploadFile, 0, ex.Message);
            }

        }

        public async Task<(UploadFile, int, string)> sp_GetUploadFileDetail(long ApplicationCode)
        {
            UploadFile uploadFile = new UploadFile();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_DATA", DbType.String);
                    var data = await connection.QueryAsync("sp_UploadFileMaster", param: parameters, commandType: CommandType.StoredProcedure);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));

                    if (data != null && data.Count() > 0)
                    {
                        foreach (var item in data)
                        {
                            uploadFile.ApplicationCode = item.ApplicationCode;
                            uploadFile.FileDrive = item.FileDrive;
                            uploadFile.FolderPath = item.FolderPath;
                        }
                    }
                    else
                    {
                        uploadFile.ErrorMessage = parameters.Get<string>("@Message");
                        uploadFile.OutputID = parameters.Get<Int64>("@OutputID");
                    }
                    connection.Close();
                    return (uploadFile, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (uploadFile, 0, ex.Message);
            }
        }

        public async Task<(UploadFile, int, string)> sp_UploadInvoiceFileMaster(UploadFile uploadFile)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", uploadFile.ApplicationCode);
                    parameters.Add("@FolderPath", uploadFile.FolderPath);
                    parameters.Add("@FileDrive", uploadFile.FileDrive);
                    parameters.Add("@ReceiptId", uploadFile.ReceiptId, DbType.String);
                    parameters.Add("@FileType", uploadFile.FileType);
                    parameters.Add("@isActive", uploadFile.isActive);
                    parameters.Add("@IsDeleted", uploadFile.IsDeleted);
                    parameters.Add("@CreatedBy", uploadFile.CreatedBy);
					parameters.Add("@InvoiceId", uploadFile.InvoiceId);
					parameters.Add("@Query", "INSERT_INVOICE_DATA");
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "sp_UploadFileMaster", param: parameters, commandType: CommandType.StoredProcedure);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (uploadFile, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (uploadFile, 0, ex.Message);
            }

        }

        public async Task<(UploadFile, int, string)> sp_UploadGenerateInvoice(UploadFile uploadFile)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", uploadFile.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileDrive", uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", uploadFile.FileType, DbType.String);
                    parameters.Add("@IsDeleted", uploadFile.IsDeleted, DbType.Byte);
                    parameters.Add("@isActive", uploadFile.isActive, DbType.Byte);
                    parameters.Add("@CreatedBy", uploadFile.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_GENERATE_NOC", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "sp_UploadFileMaster", param: parameters, commandType: CommandType.StoredProcedure);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (uploadFile, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (uploadFile, 0, ex.Message);
            }

        }

		public async Task<(UploadFile, int, string)> sp_UploadReceiptFileMaster(UploadFile uploadFile)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", uploadFile.ApplicationCode, DbType.Int64);
					parameters.Add("@ReceiptId", uploadFile.ReceiptId, DbType.String);
                    parameters.Add("@FileDrive", uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", uploadFile.FolderPath, DbType.String);
                    parameters.Add("@FileType", uploadFile.FileType, DbType.String);
                    parameters.Add("@IsDeleted", uploadFile.IsDeleted, DbType.Byte);
                    parameters.Add("@isActive", uploadFile.isActive, DbType.Byte);
                    parameters.Add("@CreatedBy", uploadFile.CreatedBy, DbType.Int32);
					parameters.Add("@Query", "INSERT_RECEIPT_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    await connection.ExecuteAsync(sql: "sp_UploadFileMaster", param: parameters, commandType: CommandType.StoredProcedure);
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (uploadFile, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (uploadFile, 0, ex.Message);
            }

        }

        #endregion
    }
}
