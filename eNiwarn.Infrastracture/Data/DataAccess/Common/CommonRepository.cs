using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.EAC;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal.UsersAndRole;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Domain.ViewModel;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;
using static eNiwarn.Domain.Base.Comman;
using static eNiwarn.Infrastructure.Utility.Utility;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace eNiwarn.Infrastructure.Data.DataAccess.Common
{
    public class CommonRepository : ICommonReposotory
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;


        public CommonRepository(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<IEnumerable<M_PaymentHeads>> GetAllPaymentHeads(string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    //parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    var data = await connection.QueryAsync<M_PaymentHeads>("sp_M_PaymentHeads", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<IEnumerable<ApplicantType>> GetAllApplicantType()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var result = await connection.QueryAsync<ApplicantType>("GetAllApplicantType", null, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<ApplicationTypeCategory>> GetAllApplicationTypeCategories(int ApplicationSubTypeCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("intAppSubTypeCode", ApplicationSubTypeCode, DbType.Int32);
                    parameters.Add("Query", "GETBYID_DATA_AppSubTypeCode", DbType.String);
                    var result = await connection.QueryAsync<ApplicationTypeCategory>("sp_M_GetAllApplicationTypeCategory", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<ApplicationPurpose>> GetAllApplicationPurpose()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {

                    var result = await connection.QueryAsync<ApplicationPurpose>("GetAllApplicationPurpose", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public Task<IEnumerable<ApplicationStatus>> GetAllApplicationStatus()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<ApplicationType>> GetAllApplicationTypes()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<ApplicationType>("GetAllApplicationType", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public Task<IEnumerable<AreaTypeCategory>> GetAllAreaCategories()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<AreaType>> GetAllAreaTypes()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Blocks>> GetAllBlocks()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<Blocks>("GetAllBlocks", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<Districts>> GetAllDistricts(int stateCode, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("stateCode", stateCode, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    var result = await connection.QueryAsync<Districts>("GetAllDistricts", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<States>> GetAllStates(string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", Query, DbType.String);
                    var result = await connection.QueryAsync<States>("GetAllStates", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<Users>> GetAllUsers(int id)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("id", id, DbType.Int32);
                    var result = await connection.QueryAsync<Users>("GetAllUsers", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<WaterQuality>> GetAllWaterQuality()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<WaterQuality>("GetAllWaterQuality", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<MSMEType>> GetAllMSMEType()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<MSMEType>("GetAllMSMEType", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<GWUtilizationFor>> GetAllGWUtilizationFor()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<GWUtilizationFor>("GetAllWeatherGWUtilizationFor", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<SubDistrictBlocks>> GetAllSubDistrictBlocks(int stateCode, int districtCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("stateCode", stateCode, DbType.Int32);
                    parameters.Add("districtCode", districtCode, DbType.Int32);
                    var result = await connection.QueryAsync<SubDistrictBlocks>("GetAllSubDistrictBlocks", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<TypeOfAbstractionStructure>> GetAllTypeOfAbstractionStructure()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<TypeOfAbstractionStructure>("GetAllTypeOfAbstractionStructure", null, commandType: System.Data.CommandType.StoredProcedure).ConfigureAwait(false);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<LiftingDevice>> GetAllLiftingDevice()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var result = await connection.QueryAsync<LiftingDevice>("GetAllLiftingDevice", null, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<Forms>> GetAllForms()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Forms>("sp_Ad_GetAllFormsCodeForm", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<IEnumerable<M_IncomeCategory>> GetAllIncomeCategory()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<M_IncomeCategory>("sp_M_IncomeCategory", parameters, commandType: System.Data.CommandType.StoredProcedure);

                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<M_NBCAccommodationType>> GetAllNBCAccommodationType()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<M_NBCAccommodationType>("sp_M_NBCAccommodationType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<M_NBCBuildingType>> GetAllNBCBuildingType()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<M_NBCBuildingType>("sp_M_NBCBuildingType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<IEnumerable<NBCResidential>> GetResidentialWaterCapecity(int TotoalPopulation)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("TotoalPopulation", TotoalPopulation, DbType.Int32);
                    parameters.Add("Query", "Get_Capecity_PopulationWise", DbType.String);
                    var result = await connection.QueryAsync<NBCResidential>("GetResidentialWaterCapecity", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<IEnumerable<Office>> GetOffice()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<Office>("SP_M_Office", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList(); ;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public async Task<IEnumerable<UserRole>> GetUserRole()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<UserRole>("SP_M_UserRole", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList(); ;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<StagewiseActions>> GetActionStatus(long ApplicationCode, string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("ApplicationCode", ApplicationCode, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    var result = await connection.QueryAsync<StagewiseActions>("SP_M_ActionStatus", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList(); ;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<(IEnumerable<Users_Internal>, int, string)> SP_IN_GetUserAssignDetailFromEO(long ApplicationCode, string Query, int InternalActionStatus, int Geology)
        {
            List<Users_Internal> dataList = new List<Users_Internal>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InternalActionStatus", InternalActionStatus, DbType.Int32);
                    parameters.Add("@Geology", Geology, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_IN_GetUserAssignDetailFromEO", parameters, commandType: CommandType.StoredProcedure);

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Users_Internal objUsers_Internal = new Users_Internal();

                            objUsers_Internal.UserID = item.UserID;
                            objUsers_Internal.UserName = Convert.ToString(item.UserName);
                            dataList.Add(objUsers_Internal);
                        }

                    }
                    Int32 ReturnValue = parameters.Get<Int32>("@Message");
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (dataList.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (dataList.ToList(), 0, ex.Message);
            }
        }

        //public async Task<IEnumerable<Users_Internal>> SP_IN_GetUserAssignDetailFromEO(long ApplicationCode, string Query, int InternalActionStatus)
        //{
        //    try
        //    {
        //        using (var connection = _dapperApplicationContext.CreateConnection())
        //        {
        //            connection.Open();
        //            var parameters = new DynamicParameters();
        //            parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64); 
        //            parameters.Add("@InternalActionStatus", InternalActionStatus, DbType.Int32); 
        //            parameters.Add("Query", Query, DbType.String);
        //            var data = await connection.QueryAsync("SP_IN_GetUserAssignDetailFromEO", parameters, commandType: CommandType.StoredProcedure);
        //            List<Users_Internal> dataList = new List<Users_Internal>();
        //            if (!data.IsNullOrEmpty())
        //            {
        //                foreach (var item in data)
        //                {
        //                    Users_Internal objUsers_Internal = new Users_Internal();

        //                    objUsers_Internal.UserID = item.UserID;
        //                    objUsers_Internal.UserName = Convert.ToString(item.UserName);
        //                   // objUsers_Internal.Designation = Convert.ToString(item.Designation); 
        //                    dataList.Add(objUsers_Internal);
        //                }

        //            } 
        //            //var error = parameters.Get<string>("@Message");
        //            connection.Close(); 
        //            return dataList.ToList();
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        public async Task<IEnumerable<Users_Internal>> SP_IN_GetUserAssignDetailFromEOByGeology(long ApplicationCode, string Query, int InternalActionStatus, int Geology)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@InternalActionStatus", InternalActionStatus, DbType.Int32);
                    parameters.Add("@Geology", Geology, DbType.Int32);
                    parameters.Add("Query", Query, DbType.String);
                    var data = await connection.QueryAsync("SP_IN_GetUserAssignDetailFromEOByGeology", parameters, commandType: CommandType.StoredProcedure);
                    List<Users_Internal> dataList = new List<Users_Internal>();
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            Users_Internal objUsers_Internal = new Users_Internal();

                            objUsers_Internal.UserID = item.UserID;
                            objUsers_Internal.UserName = Convert.ToString(item.UserName);
                            // objUsers_Internal.Designation = Convert.ToString(item.Designation); 
                            dataList.Add(objUsers_Internal);
                        }

                    }
                    //var error = parameters.Get<string>("@Message");
                    connection.Close();
                    return dataList.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<EAC_Decisions>> SP_GET_IN_EACDecision(string Query, long ApplicationCode)
        {
            using (var connection = _dapperApplicationContext.CreateConnection())
            {

                try
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@EACDecisionCode", ApplicationCode, DbType.Int64);
                    parameters.Add("@Query", Query, DbType.String);
                    var data = await connection.QueryAsync<EAC_Decisions>("SP_GET_IN_EACDecision", parameters, commandType: CommandType.StoredProcedure);

                    List<EAC_Decisions> dataList = new List<EAC_Decisions>();

                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            EAC_Decisions rs_rs = new EAC_Decisions();
                            rs_rs.EAC_DecisionCode = Convert.ToInt32(item.EAC_DecisionCode);
                            rs_rs.EAC_Decision = Convert.ToString(item.EAC_Decision);
                            dataList.Add(rs_rs);
                        }

                    }
                    connection.Close();
                    return data.ToList();
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        public async Task<IEnumerable<M_ChargeHead>> GetChargeHead()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<M_ChargeHead>("Get_M_ChargeHead", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(IEnumerable<Wetland>, int, string)> sp_GetWetLandArea(int DistrictCode)
        {
            List<Wetland> ListData = new List<Wetland>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@DistrictCode", DistrictCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Wetland>("sp_GetWetLandArea", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<M_Geology>, int, string)> SP_M_GetGeology()
        {
            List<M_Geology> ListData = new List<M_Geology>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<M_Geology>("SP_M_GetGeology", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<Comman_Action>, int, string)> SP_Comman_Action(string UseFor, string ActionType, string Query)
        {
            List<Comman_Action> ListData = new List<Comman_Action>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@UseFor", UseFor);
                    parameters.Add("@Query", Query);
                    parameters.Add("@ActionType", ActionType);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Comman_Action>("SP_Comman_Action", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(List<Domain.Entities.Common.SelfCompliance.M_AquiferType>, int, string)> GetAquiferType()
        {
            List<Domain.Entities.Common.SelfCompliance.M_AquiferType> ListOfData = new List<Domain.Entities.Common.SelfCompliance.M_AquiferType>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@AquiferTypeCode", 0, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.M_AquiferType>("GetAquiferType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.Common.SelfCompliance.M_PrincipalAquifer>, int, string)> GetPrincipalAquifer()
        {
            List<Domain.Entities.Common.SelfCompliance.M_PrincipalAquifer> ListOfData = new List<Domain.Entities.Common.SelfCompliance.M_PrincipalAquifer>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PrincipalAquiferCode", 0, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.M_PrincipalAquifer>("GetPrincipalAquifer", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<Domain.Entities.Common.SelfCompliance.M_MajorAquifer>, int, string)> GetMajorAquifer()
        {
            List<Domain.Entities.Common.SelfCompliance.M_MajorAquifer> ListOfData = new List<Domain.Entities.Common.SelfCompliance.M_MajorAquifer>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@MajorAquiferCode", 0, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.M_MajorAquifer>("GetMajorAquifer", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.Common.SelfCompliance.SelfComp_DueDateCondition>, int, string)> GetSelfCompDueDateCondition()
        {
            List<Domain.Entities.Common.SelfCompliance.SelfComp_DueDateCondition> ListOfData = new List<Domain.Entities.Common.SelfCompliance.SelfComp_DueDateCondition>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.SelfComp_DueDateCondition>("GetSelfCompDueDateCondition", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<Domain.Entities.Common.SelfCompliance.SelfComp_WFMOutletType>, int, string)> GetSelfCompWFMOutletType()
        {
            List<Domain.Entities.Common.SelfCompliance.SelfComp_WFMOutletType> ListOfData = new List<Domain.Entities.Common.SelfCompliance.SelfComp_WFMOutletType>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.SelfComp_WFMOutletType>("GetSelfCompWFMOutletType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.Common.SelfCompliance.M_MonitoringType>, int, string)> GetMonitoringType()
        {
            List<Domain.Entities.Common.SelfCompliance.M_MonitoringType> ListOfData = new List<Domain.Entities.Common.SelfCompliance.M_MonitoringType>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@MonitoringTypeID", 0, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.M_MonitoringType>("GetMonitoringType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Domain.Entities.Common.SelfCompliance.M_MonitoringStructureType>, int, string)> GetMonitoringStructureType()
        {
            List<Domain.Entities.Common.SelfCompliance.M_MonitoringStructureType> ListOfData = new List<Domain.Entities.Common.SelfCompliance.M_MonitoringStructureType>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@@MonitoringStructureTypeID", 0, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Domain.Entities.Common.SelfCompliance.M_MonitoringStructureType>("GetMonitoringStructureType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(List<Blocks>, int, string)> GetAllLatitudeAndLongitude(int BlockCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@BlockCode", BlockCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Blocks>("sp_GetLatitudeAndLongitude", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    List<Blocks> resultList = result.ToList();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (resultList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (new List<Blocks>(), 0, ex.Message);
            }
        }

        public async Task<(IList<MeetingMode>, int, string)> GetAllMeetingMode(long AppCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", AppCode, DbType.Int64);
                    parameters.Add("@Query", "GET_ALL_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<MeetingMode>("sp_M_GetAllMeetingMode", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    List<MeetingMode> resultList = result.ToList();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();

                    return (resultList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (new List<MeetingMode>(), 0, ex.Message);
            }
        }

        public async Task<(List<NOCAP_Charge_Action>, int, string)> Get_NOCAP_Charge_Action(string SortName, string Query)
        {
            List<NOCAP_Charge_Action> resultList = new List<NOCAP_Charge_Action>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@SortName", SortName, DbType.String);
                    parameters.Add("@Query", Query, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<NOCAP_Charge_Action>("Get_NOCAP_Charge_Action", parameters, commandType: CommandType.StoredProcedure);
                    resultList = data.ToList();
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (resultList, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (resultList, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<(IEnumerable<M_RechargeStructureType>, int, string)> SP_M_RechargeStructureType()
        {
            List<M_RechargeStructureType> ListData = new List<M_RechargeStructureType>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<M_RechargeStructureType>("sp_M_RechargeStructureType", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<M_ComplianceStatus>, int, string)> SP_M_ComplianceStatus()
        {
            List<M_ComplianceStatus> ListData = new List<M_ComplianceStatus>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<M_ComplianceStatus>("sp_M_ComplianceStatus", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<M_Rebate_Action>, int, string)> GetListRebateAction()
        {
            List<M_Rebate_Action> ListData = new List<M_Rebate_Action>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "REBATE_ACTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<M_Rebate_Action>("sp_Rebate_Available_Site_Inspection", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(IEnumerable<EO_Action>, int, string)> GetListEOAction(long appCode)
        {
            List<EO_Action> ListData = new List<EO_Action>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@longApplicationCode", appCode, DbType.Int64);
                    parameters.Add("@Query", "REBATE_EO_DATA_SITE_INSPECTION", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<EO_Action>("sp_Rebate_Available_Site_Inspection", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    int ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                    string ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return (result.ToList(), ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListData, 0, ex.Message);
            }
        }

        public async Task<(long, long, string, int, string)> GetOldAndNewApplicationCodeByAppCode(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            long OldAppCode = 0;
            long NewApplicationCode = 0;
            string NOCNumber = null;
            ApplicationBasicDetails objABD = new ApplicationBasicDetails();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@OldAppCode", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@NewApplicationCode", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@NOC_Number", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<dynamic>("GetAppBasicDetailByAppCodeForRenewal", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    OldAppCode = parameters.Get<Int64>("@OldAppCode");
                    NewApplicationCode = parameters.Get<Int64>("@NewApplicationCode");
                    NOCNumber = parameters.Get<string>("@NOC_Number");
                }
                return (OldAppCode, NewApplicationCode, NOCNumber, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (OldAppCode, NewApplicationCode, NOCNumber, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

        public async Task<IEnumerable<Office>> GetState()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "StateList", DbType.String);
                    var data = await connection.QueryAsync<Office>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Office>> GetStateList()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<Office>("sp_M_GetAllOffice", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Office>> GetOfficeByState(int StateCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@StateCode", StateCode, DbType.Int32);
                    parameters.Add("Query", "OfficeByStateCode", DbType.String);
                    var result = await connection.QueryAsync<Office>("SP_M_Office", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList(); ;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<ApplicationAdminMove>> GetApplicationAdminMoveList()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    var data = await connection.QueryAsync<ApplicationAdminMove>("sp_M_GetApplicationAdminForMove", parameters, commandType: CommandType.StoredProcedure);
                    connection.Close();
                    return data.ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<UserRole>> GetUserRoleAppTransfer()
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "SELECT_USER_ROLE_LIST_DATA", DbType.String);
                    var result = await connection.QueryAsync<UserRole>("sp_M_GetApplicationAdminForMove", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    connection.Close();
                    return result.ToList(); ;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<(IEnumerable<M_Schemes>, int, string)> GetAllRebatePercentageScheme()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            var listData = new List<M_Schemes>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    //parameters.Add("@Query", "SELECT_LIST_DATA", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync<M_Schemes>("sp_M_Schemes", parameters, commandType: CommandType.StoredProcedure);
                    listData = data.ToList();
                    connection.Close();
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    return (listData, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (listData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }


        public async Task<IEnumerable<GrievanceCategory>> GetCommonAction(string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", Query, DbType.String);
                    var result = await connection.QueryAsync<GrievanceCategory>("GetAllGrievanceCat", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<IEnumerable<IssueCategory>> GetAllIssueCategory()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "PPCategory", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<IssueCategory>("GetAllIssueCategoryType", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<IEnumerable<IssueCategory>> GetAllIssueCategoryForInternal()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "InternalCategory", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<IssueCategory>("GetAllIssueCategoryType", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<(List<IntegratedType>, int, string)> GetIntegratedTypes(long IntegratedTypeId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<IntegratedType> ListOfIT = new List<IntegratedType>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@IntegratedTypeId", IntegratedTypeId);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                    var result = await connection.QueryAsync<IntegratedType>("GetIntegratedTypes", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    ListOfIT = result.ToList();
                    return (ListOfIT, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (ListOfIT, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<IEnumerable<GrievanceCategory>> GetAllGrievanceCat(string Query)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", Query, DbType.String);
                    var result = await connection.QueryAsync<GrievanceCategory>("GetAllGrievanceCat", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<IEnumerable<GrievanceSubCategory>> GetAllGrievanceSubCat(int int_GrievanceCatCode)
        {
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("intGrievanceCatCode", int_GrievanceCatCode, DbType.String);
                    var result = await connection.QueryAsync<GrievanceSubCategory>("GetAllGrievanceSubCat", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }


		public async Task<(List<UserHelpDesk>, int, string)> GetAllIssueTracker(string Query, UserHelpDesk userHelpDesk)
		{
			List<UserHelpDesk> ListOfData = new List<UserHelpDesk>();
			int ReturnValue = 0;
			string ReturnMessage = "";

			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();

					var parameters = new DynamicParameters();
					parameters.Add("@Query", Query);
					parameters.Add("@ToUserId", userHelpDesk.ToUserId);
					parameters.Add("@IssueName", userHelpDesk.IssueName);
					parameters.Add("@ComplaintType", userHelpDesk.ComplaintType);
                    parameters.Add("@TicketNoAppCode", userHelpDesk.IssueTicketId);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

					ListOfData = (await connection.QueryAsync<UserHelpDesk>("Get_IssueTracker", parameters, commandType: CommandType.StoredProcedure)).ToList();
					ReturnValue = parameters.Get<int>("@OutputID");
					ReturnMessage = parameters.Get<string>("@Message");
					connection.Close();
                    return (ListOfData, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (ListOfData, 0, ex.Message + " " + (ex.InnerException?.ToString() ?? ""));
			}
		}

        public async Task<IEnumerable<Blocks>> GetAllBlockGwre(int districtCode, string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@DistrictCode", districtCode, DbType.Int32);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<Blocks>("GetAllBlocks_GWRE", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public async Task<IEnumerable<ApplicationBasicDetails>> ATCategory_GWRE()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("Query", "");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<ApplicationBasicDetails>("Sp_ATCategory_GWRE", parameters, commandType: System.Data.CommandType.StoredProcedure);
                    ReturnValue = parameters.Get<int>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");

                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        
        public async Task<IEnumerable<IssueCategory>> SearchCategoryType()
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", "SearchCategory", DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<IssueCategory>("GetAllIssueCategoryType", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<IEnumerable<UserHelpDesk>> HelpDeskUser(string Query)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Query", Query);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var result = await connection.QueryAsync<UserHelpDesk>("GetAllIssueCategoryType", parameters, commandType: CommandType.StoredProcedure);

                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                    return result.ToList();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
