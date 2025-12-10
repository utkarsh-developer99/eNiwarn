using Dapper;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationDeWateringDetailsExistingPP : SqlRepository<ApplicationDewateringExistingDetails>, IApplicationDeWateringDetailsExisting
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationDeWateringDetailsExistingPP(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override void DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async override Task<ApplicationDewateringExistingDetails> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", id, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                    var data = await connection.QueryAsync("sp_Pp_ApplicationInfraDewateringDetails", parameters, commandType: CommandType.StoredProcedure);
                    ApplicationDewateringExistingDetails objDewateringDetails = new ApplicationDewateringExistingDetails();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            objDewateringDetails.ApplicationCode = Convert.ToInt32(item.ApplicationCode);
                            objDewateringDetails.ApplicationInfraDewateringCode = Convert.ToInt32(item.ApplicationInfraDewateringCode);
                            objDewateringDetails.DepthToWaterLevelMBGL = Convert.ToDecimal(item.DepthToWaterLevelMBGL);
                            objDewateringDetails.DepthDewateringProposedMBGL = Convert.ToDecimal(item.DepthDewateringProposedMBGL);
                            objDewateringDetails.ProposedUtilizationOfDewatering = Convert.ToString(item.ProposedUtilizationOfDewatering);
                            objDewateringDetails.DeWateringGWIntersected = Convert.ToInt32(item.DeWateringGWIntersected);
                            objDewateringDetails.NoOfMinePitsExisting = Convert.ToInt32(item.NoOfMinePitsExisting);
                            objDewateringDetails.NoOfMinePitsProposed = Convert.ToInt32(item.NoOfMinePitsProposed);
                            objDewateringDetails.TotalAreaOfPits = Convert.ToDecimal(item.TotalAreaOfPits);
                            //  objDewateringDetails.NoDaysForDewatering = Convert.ToInt32(item.NoDaysForDewatering);
                            //  objDewateringDetails.EstimatedGWQtyDewateredPerDay = Convert.ToDecimal(item.EstimatedGWQtyDewateredPerDay);
                            //  objDewateringDetails.EstimatedGWQtyDewateredPerYear = Convert.ToDecimal(item.EstimatedGWQtyDewateredPerYear);

                            //objDewateringDetails.NoOfExistingDewateringStructures = Convert.ToInt32(item.NoOfExistingDewateringStructures);
                            // objDewateringDetails.NoOfProposedDewateringStructures = Convert.ToInt32(item.NoOfProposedDewateringStructures);



                            objDewateringDetails.isActive = Convert.ToBoolean(item.isActive);
                            objDewateringDetails.CreatedBy = Convert.ToInt32(item.CreatedBy);
                            objDewateringDetails.CreatedOn = Convert.ToDateTime(item.CreatedOn);
                            objDewateringDetails.ModifiedBy = Convert.ToInt64(item.ModifiedBy);
                            objDewateringDetails.ModifiedOn = Convert.ToDateTime(item.ModifiedOn);
                        }
                    }
                    var newDataGet = objDewateringDetails;
                    var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return newDataGet;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override Task<IEnumerable<ApplicationDewateringExistingDetails>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public override void InsertAsync(ApplicationDewateringExistingDetails entity)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", entity.ApplicationCode, DbType.Int64);
                    parameters.Add("@intDeWateringGWIntersected", entity.DeWateringGWIntersected, DbType.Int32);
                    parameters.Add("@bigintApplicationInfraDewateringCode", entity.ApplicationInfraDewateringCode, DbType.Int64);
                    parameters.Add("@decimalDepthToWaterLevelMBGL", entity.DepthToWaterLevelMBGL, DbType.Decimal);
                    parameters.Add("@decimalDepthDewateringProposedMBGL", entity.DepthDewateringProposedMBGL, DbType.Decimal);
                    parameters.Add("@strProposedUtilizationOfDewatering", entity.ProposedUtilizationOfDewatering, DbType.String);
                    parameters.Add("@NoOfMinePitsExisting", entity.NoOfMinePitsExisting, DbType.Int32);
                    parameters.Add("@NoOfMinePitsProposed", entity.NoOfMinePitsProposed, DbType.Int32);
                    parameters.Add("@TotalAreaOfPits", entity.TotalAreaOfPits, DbType.Decimal);

                    // parameters.Add("@intNoDaysForDewatering", entity.NoDaysForDewatering, DbType.Int32);
                    // parameters.Add("@decimalEstimatedGWQtyDewateredPerDay", entity.EstimatedGWQtyDewateredPerDay, DbType.Decimal);
                    //  parameters.Add("@decimalEstimatedGWQtyDewateredPerYear", entity.EstimatedGWQtyDewateredPerYear, DbType.Decimal); 
                    //  parameters.Add("@intNumberofExistingStructures", entity.NumberofExistingStructures, DbType.Int32);

                    parameters.Add("@bitisActive", true, DbType.Byte);

                    parameters.Add("@intCreatedBy", entity.CreatedBy, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "INSERT_DATA", DbType.String);
                    var data = connection.Execute("sp_Pp_ApplicationInfraDewateringDetails", parameters, commandType: CommandType.StoredProcedure);
                    entity.ErrorMessage = parameters.Get<string>("@Message");
                    entity.OutputID = parameters.Get<long>("@OutputID");
                    connection.Close();


                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override void UpdateAsync(ApplicationDewateringExistingDetails entityToUpdate)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@bigintApplicationCode", entityToUpdate.ApplicationCode, DbType.Int64);
                    parameters.Add("@intDeWateringGWIntersected", entityToUpdate.DeWateringGWIntersected, DbType.Int32);
                    parameters.Add("@bigintApplicationInfraDewateringCode", entityToUpdate.ApplicationInfraDewateringCode, DbType.Int64);
                    parameters.Add("@decimalDepthToWaterLevelMBGL", entityToUpdate.DepthToWaterLevelMBGL, DbType.Decimal);
                    parameters.Add("@decimalDepthDewateringProposedMBGL", entityToUpdate.DepthDewateringProposedMBGL, DbType.Decimal);
                    parameters.Add("@strProposedUtilizationOfDewatering", entityToUpdate.ProposedUtilizationOfDewatering, DbType.String);
                    parameters.Add("@NoOfMinePitsExisting", entityToUpdate.NoOfMinePitsExisting, DbType.Int32);
                    parameters.Add("@NoOfMinePitsProposed", entityToUpdate.NoOfMinePitsProposed, DbType.Int32);
                    parameters.Add("@TotalAreaOfPits", entityToUpdate.TotalAreaOfPits, DbType.Decimal);
                    // parameters.Add("@intNoDaysForDewatering", entityToUpdate.NoDaysForDewatering, DbType.Int32);
                    // parameters.Add("@decimalEstimatedGWQtyDewateredPerDay", entityToUpdate.EstimatedGWQtyDewateredPerDay, DbType.Decimal);
                    // parameters.Add("@decimalEstimatedGWQtyDewateredPerYear", entityToUpdate.EstimatedGWQtyDewateredPerYear, DbType.Decimal);


                    //  parameters.Add("@intNumberofExistingStructures", entity.NumberofExistingStructures, DbType.Int32);

                    parameters.Add("@bitisActive", true, DbType.Byte);

                    parameters.Add("@intCreatedBy", entityToUpdate.CreatedBy, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

                    parameters.Add("@Query", "UPDATE_DATA", DbType.String);
                    var data = connection.Execute("sp_Pp_ApplicationInfraDewateringDetails", parameters, commandType: CommandType.StoredProcedure);
                    entityToUpdate.ErrorMessage = parameters.Get<string>("@Message");
                    entityToUpdate.OutputID = parameters.Get<long>("@OutputID");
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