using Dapper;
using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
    public class RenewChargeCalculator : IApplicationRenewChargeCalculator
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public RenewChargeCalculator(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(IEnumerable<Domain.Entities.PP.RenewChargeCalculator>, int, string)> GetExcessQuantumWithdrawal(Domain.Entities.PP.RenewChargeCalculator entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.RenewChargeCalculator> renewCharges = new List<Domain.Entities.PP.RenewChargeCalculator>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@FromDate", entity.NOCValidFromDate, DbType.DateTime);
                    parameters.Add("@ToDate", entity.NOCValidToDate, DbType.DateTime);
                    var data = await connection.QueryAsync("FromToDateSplit", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        renewCharges = data.AsEnumerable()
                            .Select(row => new Domain.Entities.PP.RenewChargeCalculator
                            {
                                NOCValidFromDate = row.StartDate,
                                NOCValidToDate = row.EndDate,

                            }).ToList();
                    }
                    connection.Close();
                    return (renewCharges, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (renewCharges, 0, ex.Message);
            }
        }
        public async Task<(IEnumerable<Domain.Entities.PP.RenewChargeCalculator>, IEnumerable<Domain.Entities.PP.PFMS_HeadWiseFinalPayment>, int, string)> GetRenewChargeCalculation(Domain.Entities.PP.RenewChargeCalculator entity)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.PP.RenewChargeCalculator> chargeCalculations = new List<Domain.Entities.PP.RenewChargeCalculator>();
            List<PFMS_HeadWiseFinalPayment> PFMS_HeadWiseFinalPayments = new List<PFMS_HeadWiseFinalPayment>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@AppPurposeCode", 2);
                    parameters.Add("@AppTypeCode", entity.AppTypeCode);
                    parameters.Add("@AppSubTypeCode", entity.ApplicationSubType);

                    parameters.Add("@StateCode", entity.StateCode);
                    parameters.Add("@DistrictCode", entity.DistrictCode);
                    parameters.Add("@SubDistrictCode", entity.SubDistrict);
                    parameters.Add("@CommercialUse", entity.CommercialUse);
                    parameters.Add("@DewateringUse", entity.DewateringUse);
                    parameters.Add("@DrinkingDomesticUse", entity.drinkingDomesticUse);
                    parameters.Add("@DateOfSubmission_SI", entity.DateofSubmission);
                    parameters.Add("@WaterQualityTypeCode", entity.WaterQualityTypeCode);
                    parameters.Add("@QuantumKLD", entity.RequantamKLD);
                    parameters.Add("@QuantumKLY", entity.RequantamKLY);
                    parameters.Add("@NOC_StartDate", entity.NOCValidFromDate);
                    parameters.Add("@NOC_EndDate", entity.NOCValidToDate);
                    parameters.Add("@WaterFlowMeterOutletType", entity.WaterFlowMeterOutletType);
                    parameters.Add("@NumberOfOutlets", entity.NumberOfOutlets);
                    parameters.Add("@WhetherWaterFlowMeterInstalled", entity.WhetherWaterFlowMeterInstalled);
                    parameters.Add("@NumberOfFlowMeter", entity.NumberOfFlowMeter);
                    parameters.Add("@PiezometerConstructed", entity.PiezometerConstructed);
                    parameters.Add("@TelemetryDetails", entity.TelemetryDetails);
                    parameters.Add("@WaterQualityAnalyzedByGovt", entity.WaterQualityAnalyzedByGovt);
                    parameters.Add("@NoOfDWLROfPiezometer", entity.NoOfDWLR);
                    parameters.Add("@WQNoOfSample", entity.WQNoOfSample);
                    parameters.Add("@NOC_NoOfStructure", entity.NocStructures);
                    parameters.Add("@NOC_QuantumKLD", entity.NocKLD);
                    parameters.Add("@NOC_QuantumKLY", entity.NocKLY);
                    parameters.Add("@SI_NoOfStructure", entity.selfinspectionstructures);
                    parameters.Add("@SI_QuantumKLD", entity.selfinspectionKLD);
                    parameters.Add("@SI_QuantumKLY", entity.selfinspectionKLY);
                    parameters.Add("@WQIsOk", entity.WaterQualityIsOk);
                    parameters.Add("@NOC_QuantumKLD_Dewatring", entity.NocKLD_Dewatering);
                    parameters.Add("@SI_QuantumKLD_Dewatring", entity.selfinspectionKLD_Dewatering);
                    parameters.Add("@NOC_QuantumKLY_Dewatring", entity.NocKLY_Dewatering);
                    parameters.Add("@SI_QuantumKLY_Dewatring", entity.selfinspectionKLY_Dewatering);

                    parameters.Add("@ExcessQuantumJson", entity.ExcessQuantumJson);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    //var data = await connection.QueryAsync<Domain.Entities.PP.RenewChargeCalculator>("sp_ChargeCalculation_Renewal", parameters, commandType: CommandType.StoredProcedure);
                    var Datas = await connection.QueryMultipleAsync("sp_ChargeCalculation_Renewal", parameters, commandType: CommandType.StoredProcedure);
                    chargeCalculations = Datas.Read<Domain.Entities.PP.RenewChargeCalculator>().ToList();
                    PFMS_HeadWiseFinalPayments = Datas.Read<PFMS_HeadWiseFinalPayment>().ToList();
                    int isExe = Datas.Read<Int32>().FirstOrDefault();
                    if (chargeCalculations != null)
                    {
                        ReturnValue = Convert.ToInt32(parameters.Get<Int32>("@OutputID"));
                        ReturnMessage = parameters.Get<string>("@Message");
                    }

                    connection.Close();
                    return (chargeCalculations, PFMS_HeadWiseFinalPayments, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (chargeCalculations, PFMS_HeadWiseFinalPayments, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }

    }
}
