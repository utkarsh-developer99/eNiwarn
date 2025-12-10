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
    public class FormAquiferType: IFormAquiferType
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormAquiferType(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;

        } 
        public async Task<(List<M_AquiferType>, int, string)> GetAquiferType(long AquiferTypeCode)
        {
            List<M_AquiferType> ListOfData = new List<M_AquiferType>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();

                    var parameters = new DynamicParameters();

                    parameters.Add("@AquiferTypeCode", AquiferTypeCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("GetAquiferType", parameters, commandType: CommandType.StoredProcedure);
                    if (data != null)
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new M_AquiferType
                            {
                                AquiferTypeCode = row.AquiferTypeCode,
                                AquiferType = row.AquiferType,
                                isActive = row.isActive,
                                CreatedBy = row.CreatedBy,
                                CreatedOn = row.CreatedOn,
                                ModifiedBy = row.ModifiedBy,
                                ModifiedOn = row.ModifiedOn
                            }).ToList();
                    }
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }


        public async Task<(int, string)> UpsertM_AquiferType(M_AquiferType entityupdate)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AquiferTypeCode", entityupdate.AquiferTypeCode, DbType.Int32);
                    parameters.Add("@AquiferType", entityupdate.AquiferType, DbType.String);
                    parameters.Add("@CreatedBy", entityupdate.CreatedBy, DbType.Int32);
                    parameters.Add("@IsDeleted", entityupdate.IsDeleted, DbType.Boolean);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);
                    var data = await connection.QueryAsync("UpsertM_AquiferType", parameters, commandType: CommandType.StoredProcedure);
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
