using Dapper;
using eNiwarn.Domain.Entities.ApiLayer;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Interface.ApiLayer;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.ApiLayer
{
    public class FormNEWSUSER : IFormNsws
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormNEWSUSER(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<NSWSUser> InsertData(NSWSUser entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();

                var parameters = new DynamicParameters();

                parameters.Add("@strInvestorSwsId", entity.InvestorSwsId, DbType.String);
                parameters.Add("@strInvestorReqId", entity.InvestorReqId, DbType.String);
                parameters.Add("@strProjectId", entity.ProjectId, DbType.String);
                parameters.Add("@strApprovalId", entity.ApprovalId, DbType.String);
                parameters.Add("@strUserFirstName", entity.UserFirstName, DbType.String);
                parameters.Add("@strUserLastName", entity.UserLastName, DbType.String);
                parameters.Add("@strCompanyName", entity.CompanyName, DbType.String);
                parameters.Add("@strCompanyEmailId", entity.CompanyEmailId, DbType.String);
                parameters.Add("@strCompanyMobileNumber", entity.CompanyMobileNumber, DbType.String); ;
                parameters.Add("@strCompanyPanNumber", entity.CompanyPanNumber, DbType.String);
                parameters.Add("@strCompanyGstNumber", entity.CompanyGstNumber, DbType.String);
                parameters.Add("@strCompanyAddress", entity.CompanyAddress, DbType.String);
                parameters.Add("@intCompanyStateId", entity.CompanyStateId, DbType.Int32);
                parameters.Add("@intCompanyDistrictId", entity.CompanyDistrictId, DbType.Int32);
                parameters.Add("@intCompanyPinCode", entity.CompanyPinCode, DbType.Int32);

                parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                parameters.Add("@Query", "INSERT_DATA", DbType.String);

                connection.Execute("ApiUserNsws", parameters, commandType: CommandType.StoredProcedure);

                entity.ErrorMessage = parameters.Get<string>("@Message");
                entity.OutputID = parameters.Get<Int32>("@OutputID");

                connection.Close();
                return entity;
            }
        }

        public async Task<int> InsertDataLog(string EntryPoint, string StatusCode, string Error)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@EntryPoint", EntryPoint, DbType.String);
                parameters.Add("@StatusCode", StatusCode, DbType.String);
                parameters.Add("@Error", Error, DbType.String);


                parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                parameters.Add("@Query", "INSERT_DATA", DbType.String);

                connection.Execute("ApiUserNswsLog", parameters, commandType: CommandType.StoredProcedure);

                var ErrorMessage = parameters.Get<string>("@Message");
                int OutputID = parameters.Get<Int32>("@OutputID");

                connection.Close();
                return OutputID;
            }
        }

    }

}
