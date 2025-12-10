using Dapper;
using eNiwarn.Domain.Entities.Common;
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
    public class FormEvaluationStageValidate : SqlRepository<EvaluationStageValidate>, IFormEvaluationStageValidate
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormEvaluationStageValidate(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override async void DeleteAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@IN_Is_EvaluationStageDetails_ID", id, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<EvaluationStageValidate>("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async void DeleteAsync(long id, long DeleteBy)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@IN_Is_EvaluationStageDetails_ID", id, DbType.Int32);
                    parameters.Add("@ModifiedBy", DeleteBy, DbType.Int32);
                    parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                    // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                    var data = await connection.QueryFirstOrDefaultAsync<EvaluationStageValidate>("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override async Task<EvaluationStageValidate> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@IN_Is_EvaluationStageDetails_ID", id, DbType.Int32);
                    parameters.Add("@Query", "GETBYID_EDITDATA", DbType.String);
                    var data = await connection.QueryAsync<EvaluationStageValidate>("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.First();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async Task<IEnumerable<EvaluationStageValidate>> GetAllAsync()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "GETBYAllID_USER_DATA", DbType.String);
                    var data = await connection.QueryAsync<EvaluationStageValidate>("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public override async void InsertAsync(EvaluationStageValidate entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@IN_Is_EvaluationStageDetails_ID", entity.IN_Is_EvaluationStageDetails_ID, DbType.Int32);
                    parameters.Add("@AppTypeCode", entity.AppTypeCode, DbType.Int32);
                    parameters.Add("@AppPurposeCode", entity.AppPurposeCode, DbType.Int32);
                    parameters.Add("@IsMSME", entity.IsMSME, DbType.Boolean);
                    parameters.Add("@IsAreaType", entity.IsAreaType, DbType.Boolean);
                    parameters.Add("@IsAreaTypeCategory", entity.IsAreaTypeCategory, DbType.Boolean);
                    parameters.Add("@Is_RechargeProposed", entity.Is_RechargeProposed, DbType.Boolean);
                    parameters.Add("@Is_isSiteFallsInSpecialArea", entity.Is_isSiteFallsInSpecialArea, DbType.Boolean);
                    parameters.Add("@Is_isMeasureToRechargeProposed", entity.Is_isMeasureToRechargeProposed, DbType.Boolean);
                    parameters.Add("@Is_isExploitationOfAquifersRecommended", entity.Is_isExploitationOfAquifersRecommended, DbType.Boolean);
                    parameters.Add("@Is_isProposedAbstractionHasNegativeImpact", entity.Is_isProposedAbstractionHasNegativeImpact, DbType.Boolean);
                    parameters.Add("@isActive", entity.isActive, DbType.Boolean);
                    parameters.Add("@CreatedBy", entity.CreatedBy, DbType.Int32);
                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = await connection.QueryAsync<EvaluationStageValidate>("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public override async void UpdateAsync(EvaluationStageValidate entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var existingEntity = await FindAsync(entityToUpdate.IN_Is_EvaluationStageDetails_ID);

                    var parameters = new DynamicParameters();
                    if (existingEntity.IN_Is_EvaluationStageDetails_ID == entityToUpdate.IN_Is_EvaluationStageDetails_ID)
                    {
                        parameters.Add("@IN_Is_EvaluationStageDetails_ID", entityToUpdate.IN_Is_EvaluationStageDetails_ID, DbType.Int64);
                        parameters.Add("@AppTypeCode", entityToUpdate.AppTypeCode, DbType.Int32);
                        parameters.Add("@AppPurposeCode", entityToUpdate.AppPurposeCode, DbType.Int32);
                        parameters.Add("@IsMSME", entityToUpdate.IsMSME, DbType.Boolean);
                        parameters.Add("@IsAreaType", entityToUpdate.IsAreaType, DbType.Boolean);
                        parameters.Add("@IsAreaTypeCategory", entityToUpdate.IsAreaTypeCategory, DbType.Boolean);
                        parameters.Add("@Is_RechargeProposed", entityToUpdate.Is_RechargeProposed, DbType.Boolean);
                        parameters.Add("@Is_isSiteFallsInSpecialArea", entityToUpdate.Is_isSiteFallsInSpecialArea, DbType.Boolean);
                        parameters.Add("@Is_ChemicalQualityGW", entityToUpdate.Is_ChemicalQualityGW, DbType.Boolean);
                        parameters.Add("@Is_Hydrogeology", entityToUpdate.Is_Hydrogeology, DbType.Boolean);
                        parameters.Add("@Is_isSiteFallsInSensitiveArea", entityToUpdate.Is_isSiteFallsInSensitiveArea, DbType.Boolean);
                        parameters.Add("@Is_isMeasureToRechargeProposed", entityToUpdate.Is_isMeasureToRechargeProposed, DbType.Boolean);
                        parameters.Add("@Is_isExploitationOfAquifersRecommended", entityToUpdate.Is_isExploitationOfAquifersRecommended, DbType.Boolean);
                        parameters.Add("@Is_isProposedAbstractionHasNegativeImpact", entityToUpdate.Is_isProposedAbstractionHasNegativeImpact, DbType.Boolean);
                        parameters.Add("@ModifiedBy", entityToUpdate.ModifiedBy, DbType.Int32);
                    }
                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                    connection.Execute("SP_M_GetEvaluationStageDetailValidate", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
