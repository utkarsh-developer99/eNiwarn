using Dapper;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using static eNiwarn.Infrastructure.Utility.Utility;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using Newtonsoft.Json;


namespace eNiwarn.Infrastructure.Data.DataAccess
{
    public class CompanyCategoryRepository : SqlRepository<CompanyCategory>, ICompanyCategoryRepository
    {
        
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public CompanyCategoryRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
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
                parameters.Add("@intCompanyCategoryID", id, System.Data.DbType.Int64);
                parameters.Add("@Query", "DELETE_BYID_DATA", System.Data.DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<CompanyCategory>("sp_GetAllCompanyCategory", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public override async Task<CompanyCategory> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intCompanyCategoryID", id, System.Data.DbType.Int64);
                parameters.Add("@Query", "GETBYID_DATA", System.Data.DbType.String);
                var data =  await connection.QueryAsync<CompanyCategory>("sp_GetAllCompanyCategory", parameters, commandType: System.Data.CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public override async Task<IEnumerable<CompanyCategory>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", System.Data.DbType.String);
                var data = await connection.QueryAsync<CompanyCategory>("sp_GetAllCompanyCategory", parameters, commandType:  System.Data.CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public override async void InsertAsync(CompanyCategory entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@strCompanyCategoryName", entity.CompanyCategoryName, System.Data.DbType.String);
                parameters.Add("@bitIsActive", entity.isActive, System.Data.DbType.Byte);
                parameters.Add("@Query", "INSERT_DATA", System.Data.DbType.String);
                var data = await connection.QueryAsync<CompanyCategory>("sp_GetAllCompanyCategory", parameters, commandType: System.Data.CommandType.StoredProcedure);
                connection.Close();
               
            }
        }

        public Task<bool> MyCustomRepositoryMethodExampleAsync()
        {
            throw new NotImplementedException();
        }

        public override async void UpdateAsync(CompanyCategory entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(entityToUpdate.CompanyCategoryID);

                var parameters = new DynamicParameters();
                if (existingEntity.CompanyCategoryName != entityToUpdate.CompanyCategoryName)
                {                   
                    parameters.Add("@strCompanyCategoryName", entityToUpdate.CompanyCategoryName, DbType.String);
                    parameters.Add("@bitIsActive", entityToUpdate.isActive, DbType.Byte);
                }
                parameters.Add("@intCompanyCategoryID", entityToUpdate.CompanyCategoryID, DbType.Int64);
                parameters.Add("@Query", "UPDATE_DATA", System.Data.DbType.String);

                await connection.QueryAsync("sp_GetAllCompanyCategory", parameters, commandType: System.Data.CommandType.StoredProcedure);
                connection.Close();
            }
        }

        //public async Task<string> GetMinistryDetails()
        //{
        //    int ReturnValue = 0;
        //    string ReturnMessage = "";
        //    List<Comman_HeaderDetail> ObjApplicationInvoiceDetail = new List<Comman_HeaderDetail>();
        //    try
        //    {
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@Query", "GET_MINISTRY_DETAILS", DbType.String);
        //            parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
        //            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
        //            var Datas = await connection.QueryAsync<Comman_HeaderDetail>("sp_GetMinistryDetails", parameters, commandType: CommandType.StoredProcedure);
        //            ReturnValue = parameters.Get<int>("@OutputID");
        //            ReturnMessage = parameters.Get<string>("@Message");
        //            connection.Close();

        //            string json = JsonConvert.SerializeObject(Datas, Formatting.Indented);

        //            // Save JSON to file
        //            var workingDirectory = Environment.CurrentDirectory;
        //            string filePath = Path.Combine(workingDirectory + "\\wwwroot\\MinistryJson\\ministry.json");
        //            File.WriteAllText(filePath, json);

        //            return ReturnMessage;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return (ex.Message);
        //    }
        //}
    }
}
