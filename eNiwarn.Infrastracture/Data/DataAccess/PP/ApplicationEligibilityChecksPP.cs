using Dapper;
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

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationEligibilityChecksPP : SqlRepository<ApplicationEligibilityChecks>, IApplicationEligibilityChecks
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationEligibilityChecksPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override void DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public override Task<ApplicationEligibilityChecks> FindAsync(long id)
        {
            throw new NotImplementedException();
        }

        public override Task<IEnumerable<ApplicationEligibilityChecks>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public override void InsertAsync(ApplicationEligibilityChecks entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppTypeCode", entity.AppTypeCode, DbType.Int32);
                    parameters.Add("@AppPurposeCode", entity.AppPurposeCode, DbType.Int32);
                    parameters.Add("@AppSubTypeCode", entity.AppSubTypeCode, DbType.Int32);
                    parameters.Add("@AppTypeCatCode", entity.AppTypeCatCode, DbType.Int32);
                    parameters.Add("@GWUtilizationPurposeCode", entity.GWUtilizationPurposeCode, DbType.Int32);
                    parameters.Add("@QuantumTotal", entity.QuantumTotal, DbType.Decimal);
                    parameters.Add("@QuantumProposed", entity.QuantamProposed, DbType.Decimal);
                    parameters.Add("@isMSME", entity.isMSME, DbType.String);
                    parameters.Add("@MSMETypeCode", entity.MSMETypeCode, DbType.String);
                    parameters.Add("@SubDistrict", entity.SubDistrict, DbType.Int32);

                    parameters.Add("@isWaterIntensive", entity.isPackagedIndustry, DbType.String);
                    parameters.Add("@AppTypeCatCode", entity.AppTypeCatCode, DbType.Int32);
                    parameters.Add("@isDrinkingDomesticUse", entity.isDrinkingDomesticUse, DbType.String);
                    parameters.Add("@WaterQualityCode", entity.WaterQualityCode, DbType.Int32);

                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Status", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Remark", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    var data = connection.Execute("spCheckAppEligibility", parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.Status = parameters.Get<string>("@Status");
                    entity.Remark = parameters.Get<string>("@Remark");

                    connection.Close();


                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override void UpdateAsync(ApplicationEligibilityChecks entityToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
