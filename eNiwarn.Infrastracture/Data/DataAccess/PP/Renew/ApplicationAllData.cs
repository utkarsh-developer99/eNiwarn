using Dapper;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.PP.Renew;
using eNiwarn.Infrastructure.Interface.PP.Renew;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP.Renew
{
    public class ApplicationAllData : IApplicationNOCAP
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationAllData(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(RenewNocapForApplication, int, string)> FindNocapRenewByNOCNumber(string nocNumber)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            RenewNocapForApplication nocapAllData = new RenewNocapForApplication();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strNOCNumber", nocNumber, DbType.String);
                    parameters.Add("@Query", "GET_NOC_NUMBER_FIND_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<RenewNocapForApplication>("sp_pp_ApplicationRenew", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    nocapAllData = data.FirstOrDefault();
                    return (nocapAllData, ReturnValue, ReturnMessage);
                }


            }
            catch (Exception ex)
            {
                return (nocapAllData, 0, ex.Message);
            }
        }

        public async Task<(NocapAllData, int, string)> GetNocapAllDataDetails(string nocNumber)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            NocapAllData nocapAllData = new NocapAllData();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strNOCNumber", nocNumber, DbType.String);
                    parameters.Add("@Query", "GET_NOC_DATA_FOR_NOC_NUMBER", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<NocapAllData>("sp_pp_ApplicationRenew", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    nocapAllData = data.FirstOrDefault();
                    return (nocapAllData, ReturnValue, ReturnMessage);
                }


            }
            catch (Exception ex)
            {
                return (nocapAllData, 0, ex.Message);
            }
        }

        public async Task<(long, int, string)> PostNocapDataFormAppBasicDetails(RenewNocapForApplication nocapForApplication)
        {
            long ReturnValueAppCode = 0;
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strNOCNumber", nocapForApplication.NOCNumber, DbType.String);
                    parameters.Add("@bintApplicationCode", nocapForApplication.ApplicationCode, DbType.Int64);
                    parameters.Add("@strApplicationNumber", nocapForApplication.ApplicationNumber, DbType.String);

                   /////////////// Add By Akash ----28/11/2024 -----------------------
                    parameters.Add("@TotalKLD_Abstraction", nocapForApplication.TotalKLD_Abstraction);
                    parameters.Add("@TotalKLY_Abstraction", nocapForApplication.TotalKLY_Abstraction);
                    parameters.Add("@TotalKLD_Dewatering", nocapForApplication.TotalKLD_Dewatering);
                    parameters.Add("@TotalKLY_Dewatering", nocapForApplication.TotalKLY_Dewatering);
                    parameters.Add("@TotalStructure", nocapForApplication.TotalStructure);
                    parameters.Add("@TotalNumberOfPZ", nocapForApplication.TotalNumberOfPZ);
                    parameters.Add("@TotalNumberOfDWLR", nocapForApplication.TotalNumberOfDWLR);
                    ///------------------------------------------------------------------------- 

                    parameters.Add("@strNocapNOCFilePathName", nocapForApplication.NocapNOCFilePathName, DbType.String);
                    parameters.Add("@SelfComplianceFilePathName", nocapForApplication.SelfComplianceFilePathName, DbType.String);


                    parameters.Add("@intNocapNOCFilePath", nocapForApplication.NocapNOCFilePathID, DbType.Int32);
                    parameters.Add("@intfComplianceFilePath", nocapForApplication.SelfComplianceFilePathID, DbType.Int32);


                    parameters.Add("@SelfComplianceSubmitted", nocapForApplication.SelfComplianceSubmitted, DbType.String);
                    parameters.Add("@Rebate", nocapForApplication.Rebate, DbType.String);
                    parameters.Add("@RebateFromDate", nocapForApplication.RebateFromDate, DbType.DateTime);
                    parameters.Add("@RebateToDate", nocapForApplication.RebateToDate, DbType.DateTime);
                    parameters.Add("@CreatedBy", nocapForApplication.uploadNOCFile.CreatedBy, DbType.Int32);

                    parameters.Add("@PenaltiesWaveOffRequest", nocapForApplication.PenaltiesWaveOffRequest);
                    parameters.Add("@ReasonForPenaltiesWaveOffRequest", nocapForApplication.ReasonForPenaltiesWaveOffRequest);
                    parameters.Add("@PenaltiesWaveOffRequestFilePathName", nocapForApplication.PenaltiesWaveOffRequestFilePathName);
                    parameters.Add("@PenaltiesWaveOffRequestFilePathID", nocapForApplication.PenaltiesWaveOffRequestFilePathID);
                    parameters.Add("@IsDoubleTaxationApplicable", nocapForApplication.IsDoubleTaxationApplicable);


                    parameters.Add("@Query", "POST_NOCAP_FOR_APP_BASIC_DETAILS", DbType.String);
              
                    parameters.Add("@OutputAppCode", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_pp_ApplicationRenew", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValueAppCode = Convert.ToInt32(parameters.Get<Int64>("@OutputAppCode"));
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValueAppCode, ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (ReturnValueAppCode, 0, ex.Message);
            }
        }

        public async Task<(int, string)> EditPostNocapDataFormAppBasicDetails(RenewNocapForApplication nocapForApplication)
        {
            long ReturnValueAppCode = 0;
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@strNOCNumber", nocapForApplication.NOCNumber, DbType.String);
                    parameters.Add("@bintApplicationCode", nocapForApplication.ApplicationCode, DbType.Int64);
                    parameters.Add("@strApplicationNumber", nocapForApplication.ApplicationNumber, DbType.String);

                    /////////////// Add By Akash ----28/11/2024 -----------------------
                    parameters.Add("@TotalKLD_Abstraction", nocapForApplication.TotalKLD_Abstraction);
                    parameters.Add("@TotalKLY_Abstraction", nocapForApplication.TotalKLY_Abstraction);
                    parameters.Add("@TotalKLD_Dewatering", nocapForApplication.TotalKLD_Dewatering);
                    parameters.Add("@TotalKLY_Dewatering", nocapForApplication.TotalKLY_Dewatering);
                    parameters.Add("@TotalStructure", nocapForApplication.TotalStructure);
                    parameters.Add("@TotalNumberOfPZ", nocapForApplication.TotalNumberOfPZ);
                    parameters.Add("@TotalNumberOfDWLR", nocapForApplication.TotalNumberOfDWLR);
                    ///------------------------------------------------------------------------- 

                    parameters.Add("@strNocapNOCFilePathName", nocapForApplication.NocapNOCFilePathName, DbType.String);
                    parameters.Add("@SelfComplianceFilePathName", nocapForApplication.SelfComplianceFilePathName, DbType.String);


                    parameters.Add("@intNocapNOCFilePath", nocapForApplication.NocapNOCFilePathID, DbType.Int32);
                    parameters.Add("@intfComplianceFilePath", nocapForApplication.SelfComplianceFilePathID, DbType.Int32);


                    parameters.Add("@SelfComplianceSubmitted", nocapForApplication.SelfComplianceSubmitted, DbType.String);
                    parameters.Add("@Rebate", nocapForApplication.Rebate, DbType.String);
                    parameters.Add("@RebateFromDate", nocapForApplication.RebateFromDate, DbType.DateTime);
                    parameters.Add("@RebateToDate", nocapForApplication.RebateToDate, DbType.DateTime);
                    parameters.Add("@CreatedBy", nocapForApplication.uploadNOCFile.CreatedBy, DbType.Int32);

                    parameters.Add("@Query", "UPDATED_NOCAP_FOR_APP_BASIC_DETAILS", DbType.String);
                 
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_pp_ApplicationRenew", parameters, commandType: CommandType.StoredProcedure);                   
                    ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return ( ReturnValue, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return ( 0, ex.Message);
            }
        }

        public async Task<(int, int, string)> UploadMasterFile(UploadFile uploadFile)
        {
            int filePathId = 0;
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", uploadFile.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileType", uploadFile.FileType, DbType.String);
                    parameters.Add("@FileDrive", uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", uploadFile.FolderPath, DbType.String);
                    parameters.Add("@bitIsActive", uploadFile.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", uploadFile.CreatedBy, DbType.Int64);

                    parameters.Add("@Query", "ADD_FILE_PATH_UM", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                    filePathId = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (filePathId, 1, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (filePathId, 0, ex.Message);
            }
        }

        public async Task<(int, string)> UploadMasterFileID(int fileId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intFileID", fileId, DbType.String);
                    parameters.Add("@Query", "DELETE_File_ID", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<NocapAllData>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();

                    return (ReturnValue, ReturnMessage);
                }

            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

        public async Task<(int, int, string)> RenewEditUploadMasterFile(UploadFile uploadFile)
        {
            int filePathId = 0;
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@intFileID", uploadFile.Id, DbType.Int64);
                    parameters.Add("@longApplicationCode", uploadFile.ApplicationCode, DbType.Int64);
                    parameters.Add("@FileType", uploadFile.FileType, DbType.String);
                    parameters.Add("@FileDrive", uploadFile.FileDrive, DbType.String);
                    parameters.Add("@FolderPath", uploadFile.FolderPath, DbType.String);
                    parameters.Add("@bitIsActive", uploadFile.isActive, DbType.Boolean);
                    parameters.Add("@intCreatedBy", uploadFile.CreatedBy, DbType.Int64);

                    parameters.Add("@Query", "RENEW_UPDATED_FILE_PATH_UM", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 5000);
                    var data = await connection.QueryAsync<Attachments>("sp_Pp_ApplicationsAttachmentForm", parameters, commandType: CommandType.StoredProcedure);
                    filePathId = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (filePathId, 1, ReturnMessage);
                };
            }
            catch (Exception ex)
            {
                return (filePathId, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<NoCapRenewDetail>, int, string)> GetAllNoCapRenewList()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<NoCapRenewDetail> dataList = new List<NoCapRenewDetail>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_ALL_PENDING_PAYMENT_DETAILS", DbType.String);
                    var data = await connection.QueryAsync<NoCapRenewDetail>("SP_Pp_Renewable_Pending_Payment", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    if (!data.IsNullOrEmpty())
                    {
                        dataList = data.AsEnumerable()
                            .Select(row => new NoCapRenewDetail
                            {
                                ApplicationCode = row.ApplicationCode,
                                ApplicationNumber = row.ApplicationNumber,
                                NOCNumber = row.NOCNumber,
                                ProjectName = row.ProjectName,
                                AppTypeDesc = row.AppTypeDesc,
                                AppPurposeDesc = row.AppPurposeDesc,
                                TotalChargeAmount = row.TotalChargeAmount,
                                TotalPaymentAmount = row.TotalPaymentAmount,
                                RemainingAmount = row.RemainingAmount,
                                StateCode = row.StateCode,
                            }).ToList();
                    }
                    connection.Close();
                    return (dataList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }

        public async Task<(int, string)> SP_Pp_ApplicationInvoiceOnlinePaymentDetails(long AppCode, int UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, dbType: DbType.Int64);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "UPDATE_APPLICATION_INVOICE_ONLINE_PAYMENT_DETAILS", DbType.String);
                    var data = await connection.QueryAsync("SP_Pp_ApplicationInvoiceOnlinePaymentDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }
        public async Task<(IList<dynamic>, int, string)> SP_Pp_ApplicationInvoicePaymentDetails(long AppCode, int UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var objList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, dbType: DbType.Int64);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_APPLICATION_INVOICE_ONLINE_PAYMENT_DETAILS", DbType.String);
                    dynamic data = await connection.QueryAsync("SP_Pp_ApplicationInvoiceOnlinePaymentDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objList, 0, ex.Message);
            }
        }
        public async Task<(int, int, string)> GetPendingPaymentCount(string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            int count = 0;
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", Query, DbType.String);
                    var data = await connection.QuerySingleOrDefaultAsync<int>("SP_Pp_Renewable_Pending_Payment", parameters, commandType: CommandType.StoredProcedure);
                    count = data;
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (count, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (count, 0, ex.Message);
            }
        }

        public async Task<(IList<dynamic>, int, string)> SP_Pp_ApplicationInvoicePaymentDetailsByAppCode(long AppCode, int UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var objList = new List<dynamic>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, dbType: DbType.Int64);
                    parameters.Add("@UserId", UserId, dbType: DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Query", "GET_APPLICATION_INVOICE_ONLINE_BY_APP_CODE", DbType.String);
                    dynamic data = await connection.QueryAsync("SP_Pp_ApplicationInvoiceOnlinePaymentDetails", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (objList, 0, ex.Message);
            }
        }
    }
}
