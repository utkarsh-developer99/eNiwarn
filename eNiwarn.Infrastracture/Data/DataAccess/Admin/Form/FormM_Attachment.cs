using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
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
    public class FormM_Attachment : IFormM_Attachement
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormM_Attachment(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public  async Task<(M_Attachment, int, string)> FindAsync(long id)
        {
            var attachment = new M_Attachment();
            try
            {
                
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AttachmentCode", id, DbType.Int32);
                    parameters.Add("@Query","GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync<M_Attachment>("Get_M_Attachment", parameters, commandType: CommandType.StoredProcedure);
                    //var ErrorMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    attachment=data.FirstOrDefault();
                }
                return (attachment, 1, "success");
            }
            catch (Exception ex)
            {
                return (attachment, 1, ex.Message);
            }
            
        }

        public async Task<(IEnumerable<M_Attachment>, int, string)> Getallasync()
        {
            List<M_Attachment> ListOfData = new List<M_Attachment>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();                    
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<M_Attachment>("Get_M_Attachment", parameters, commandType: CommandType.StoredProcedure);
                    var ErrorMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (data, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {

                return (ListOfData, 0, ex.Message);
            }
        }

        public async void UpdateAsync(M_Attachment m_Attachment)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(m_Attachment.AttachmentCode);

                var parameters = new DynamicParameters();
                if (m_Attachment.AttachmentCode == m_Attachment.AttachmentCode)
                {
                    parameters.Add("@AttachmentCode", m_Attachment.AttachmentCode, DbType.Int32);
                    parameters.Add("@MaxSize_MB",m_Attachment.MaxSize_MB, DbType.Int32);                   
                                      
                    parameters.Add("@ModifiedBy", m_Attachment.ModifiedBy, DbType.Int32);
                }
                 parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("Get_M_Attachment", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }

        }
    }
}
