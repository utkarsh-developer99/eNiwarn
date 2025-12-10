using Dapper;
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
    public class FormMajorAquifer: IFormMajorAquifer
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormMajorAquifer(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<M_MajorAquifer>, int, string)> GetMajorType(long MajorAquiferCode)
        {
            List<M_MajorAquifer> ListOfData = new List<M_MajorAquifer>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@MajorAquiferCode", MajorAquiferCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetMajorAquifer", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new M_MajorAquifer
                            {
                                MajorAquiferCode = row.MajorAquiferCode,
                                MajorAquifer = row.MajorAquifer,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn
                            }).ToList();
                    }

                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }

        public async Task<(int, string)> UpsertM_MajorAquifer(M_MajorAquifer entityupdate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@MajorAquiferCode", entityupdate.MajorAquiferCode, DbType.Int32);
                    parameters.Add("@MajorAquifer", entityupdate.MajorAquifer, DbType.String);
                    parameters.Add("@CreatedBy", entityupdate.CreatedBy, DbType.Int32);
                    parameters.Add("@IsDeleted", entityupdate.IsDeleted, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertM_MajorAquifer", parameters, commandType: CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (0, ex.Message);
            }
        }

    }
}
