using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class ApplicationNBCDetail : SqlRepository<NBCData>, IApplicationNBCDetail
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationNBCDetail(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public override void DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public async override Task<NBCData> FindAsync(long id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    DataSet Ds = new DataSet();
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", id, DbType.Int64);
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var Datas = await connection.QueryMultipleAsync("sp_Pp_ApplicationNBCResidential", parameters, commandType: CommandType.StoredProcedure);
                    // var data = await connection.ExecuteReaderAsync("sp_Pp_ApplicationNBCResidential", parameters, commandType: CommandType.StoredProcedure);
                    NBCData ObjNBCData = new NBCData();

                    ObjNBCData.NBCDataDetails = Datas.Read<NBCDataDetail>().ToList();
                    ObjNBCData.NonNBCDataDetails = Datas.Read<NonNBCDataDetail>().ToList();
                    connection.Close();
                    return ObjNBCData;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override Task<IEnumerable<NBCData>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<NBCDataDetail>> GetAllAsyncWithId(long Id)
        {
            throw new NotImplementedException();
        }

        public async override void InsertAsync(NBCData entity)
        {
            try
            {

                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    if(entity.NonNBCDataDetails.Exists(x=>x.RateFreshWaterLPCD.ToLower().Replace(" ", "") == "asperactual"))
                    {
                        entity.NonNBCDataDetails.Where(X => X.RateFreshWaterLPCD.ToLower().Replace(" ", "") == "asperactual").ToList().ForEach(X => { X.RateFreshWaterLPCD = "300";X.RateTreatedWaterLPCD = "150"; });
                    }

                    DataTable DtTblNBCDataDetails = GenericListToDataTableConverter.ConvertToDataTable<NBCDataDetail>(entity.NBCDataDetails);
                    DataTable DtTblNonNBCDataDetails = GenericListToDataTableConverter.ConvertToDataTable<NonNBCDataDetail>(entity.NonNBCDataDetails);
                    DtTblNBCDataDetails.Columns.Remove("DecodeId");
                    DtTblNonNBCDataDetails.Columns.Remove("DecodeId");

                    connection.Open();
                    if (entity.NBCDataDetails[0].Population.ToString() != "" && entity.NBCDataDetails[0].AccommodationTypeCode.ToString() != "-1" && entity.NBCDataDetails[0].DemandFreshWaterLPCD.ToString() != "" && entity.NBCDataDetails[0].TotalFreshWaterRequirementKLD != "" && entity.NBCDataDetails[0].IncomeCategoryCode.ToString() != "")
                    {


                        var parameters = new DynamicParameters(new
                        {
                            @UserDefineApplicationNBCResidentialTable = DtTblNBCDataDetails.AsTableValuedParameter(),
                            Query = "DELETE_INSERT_DATA",
                            IsActive = entity.NBCDataDetails[0].isActive,
                            IsDeleted = entity.NBCDataDetails[0].IsDeleted,
                            CreatedBy = entity.NBCDataDetails[0].CreatedBy
                        });
                        await connection.QueryAsync(sql: "sp_Pp_ApplicationNBCResidential", param: parameters, commandType: CommandType.StoredProcedure);

                    }

                    if (entity.NonNBCDataDetails[0].Population != "" && entity.NonNBCDataDetails[0].BuildingTypeCode != "-1" && entity.NonNBCDataDetails[0].RateFreshWaterLPCD != "" && entity.NonNBCDataDetails[0].TotalFreshWaterRequirementKLD != "")
                    {


                        var parameters = new DynamicParameters(new
                        {
                            @UserDefineApplicationNBCNonResidentialTable = DtTblNonNBCDataDetails.AsTableValuedParameter(),
                            Query = "DELETE_INSERT_DATA",
                            IsActive = entity.NBCDataDetails[0].isActive,
                            IsDeleted = entity.NBCDataDetails[0].IsDeleted,
                            CreatedBy = entity.NBCDataDetails[0].CreatedBy
                        });
                        await connection.QueryAsync(sql: "sp_Pp_ApplicationNBCNonResidential", param: parameters, commandType: CommandType.StoredProcedure);

                    }
                    connection.Close();

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public override void UpdateAsync(NBCData entityToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}
