using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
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
    public class FormLocationDetails : IFormLocationDetails
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormLocationDetails(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async void DeleteAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intLocationDetailsCode", id, DbType.Int32);
                parameters.Add("@Query", "DELETE_BYID_DATA", DbType.String);
                // await connection.QueryFirstOrDefaultAsync<Users>(sql, parameters);
                var data = await connection.QueryFirstOrDefaultAsync<Ad_ApplicationBasicDetails>("sp_Ad_GetAllLocationDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }

        public async Task<Ad_LocationDetails> FindAsync(long id)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intLocationDetailsCode", id, DbType.Int32);
                parameters.Add("@Query", "GETBYID_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_LocationDetails>("sp_Ad_GetAllLocationDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.First();
            }
        }

        public async Task<IEnumerable<Ad_LocationDetails>> GetAllAsync()
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_LocationDetails>("sp_Ad_GetAllLocationDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
                return data.ToList();
            }
        }

        public async void InsertAsync(Ad_LocationDetails entity)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@intStateCode", entity.StateCode, DbType.Int32);
                parameters.Add("@bitDivChecked", entity.DivChecked, DbType.Byte);
                parameters.Add("@bitAddress", entity.Address, DbType.Byte);
                parameters.Add("@bitState", entity.State, DbType.Byte);
                parameters.Add("@bitDistrict", entity.District, DbType.Byte);
                parameters.Add("@bitSubDistrict", entity.SubDistrict, DbType.Byte);
                parameters.Add("@bitVillage", entity.Village, DbType.Byte);

                parameters.Add("@bitTown", entity.Town, DbType.Byte);
                parameters.Add("@bitLatitude", entity.Latitude, DbType.Byte);
                parameters.Add("@bitLongitude", entity.Longitude, DbType.Byte);
                parameters.Add("@bitMSME", entity.MSME, DbType.Byte);
                parameters.Add("@bitWetlandArea", entity.WetLandArea, DbType.Byte);
                parameters.Add("@bitMSMEType", entity.MSMEType, DbType.Byte);
                parameters.Add("@bitGroundWaterUtilization", entity.GroundWaterUtilization, DbType.Byte);
                parameters.Add("@bitDateOfCommencement", entity.DateOfCommencement, DbType.Byte);
                parameters.Add("@bitIsActive", entity.isActive, DbType.Byte);
                parameters.Add("@bitCreatedBy", entity.CreatedBy, DbType.Byte);
                parameters.Add("@Query", "INSERT_DATA", DbType.String);
                var data = await connection.QueryAsync<Ad_LocationDetails>("sp_Ad_GetAllLocationDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();

            }
        }

        public async void UpdateAsync(Ad_LocationDetails entityToUpdate)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {
                connection.Open();
                var existingEntity = await FindAsync(Convert.ToInt32(entityToUpdate.LocationDetailsCode));

                var parameters = new DynamicParameters();
                if (existingEntity.LocationDetailsCode == entityToUpdate.LocationDetailsCode)
                {
                    parameters.Add("@intLocationDetailsCode", entityToUpdate.LocationDetailsCode, DbType.Int32);
                    parameters.Add("@intStateCode", entityToUpdate.StateCode, DbType.Int32);
                    parameters.Add("@bitDivChecked", entityToUpdate.DivChecked, DbType.Byte);
                    parameters.Add("@bitAddress", entityToUpdate.Address, DbType.Byte);
                    parameters.Add("@bitState", entityToUpdate.State, DbType.Byte);
                    parameters.Add("@bitDistrict", entityToUpdate.District, DbType.Byte);
                    parameters.Add("@bitSubDistrict", entityToUpdate.SubDistrict, DbType.Byte);
                    parameters.Add("@bitVillage", entityToUpdate.Village, DbType.Byte);

                    parameters.Add("@bitTown", entityToUpdate.Town, DbType.Byte);
                    parameters.Add("@bitLatitude", entityToUpdate.Latitude, DbType.Byte);
                    parameters.Add("@bitLongitude", entityToUpdate.Longitude, DbType.Byte);
                    parameters.Add("@bitMSME", entityToUpdate.MSME, DbType.Byte);
                    parameters.Add("@bitWetlandArea", entityToUpdate.WetLandArea, DbType.Byte);
                    parameters.Add("@bitMSMEType", entityToUpdate.MSMEType, DbType.Byte);
                    parameters.Add("@bitGroundWaterUtilization", entityToUpdate.GroundWaterUtilization, DbType.Byte);
                    parameters.Add("@bitNOCObtained", entityToUpdate.NOCObtained, DbType.Byte);
                    parameters.Add("@bitDateOfCommencement", entityToUpdate.DateOfCommencement, DbType.Byte);
                    parameters.Add("@bitIsActive", entityToUpdate.isActive, DbType.Byte);
                    parameters.Add("@bitCreatedBy", entityToUpdate.CreatedBy, DbType.Byte);
                }
                parameters.Add("@Query", "UPDATE_DATA", DbType.String);

                await connection.QueryAsync("sp_Ad_GetAllLocationDetailsForm", parameters, commandType: CommandType.StoredProcedure);
                connection.Close();
            }
        }
    }
}
