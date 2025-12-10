using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Data.DataAccess.PP
{
	public class ApplicationChargeCalculator : IApplicationChargeCalculator
	{
		private readonly IConfiguration _configuration;
		private readonly DapperApplicationContext _dapperApplicationContext;

		public ApplicationChargeCalculator(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
		{
			_configuration = configuration;
			_dapperApplicationContext = dapperApplicationContext;
		}





		public async Task<(IEnumerable<ChargeCalculation>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> sp_CalculateCharges(ChargeCalculation entity)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
			List<PFMS_HeadWiseFinalPayment> PFMS_HeadWiseFinalPayments = new List<PFMS_HeadWiseFinalPayment>();
			try
			{
				if (entity.ApplicationCode != 0)
				{
					var RetAppPurposeCode = await Get_ApplicationPurposeCode_By_AppCode(entity.ApplicationCode, "");
					if (RetAppPurposeCode.Item1 == 1)
					{
						var RetData = await sp_CalculateCharges1(entity);
						return (RetData.Item1, RetData.Item2, RetData.Item3, RetData.Item4);
					}
					else if (RetAppPurposeCode.Item1 == 2)
					{
						var RetData = await sp_ChargeCalculation_Renewal(entity);
						return ( RetData.Item1, RetData.Item2 , RetData.Item3, RetData.Item4);
					}
					return (chargeCalculations, PFMS_HeadWiseFinalPayments, 0, "");
				}
				else
				{
					var RetData = await sp_CalculateCharges1(entity);
					return (RetData.Item1, RetData.Item2, RetData.Item3, RetData.Item4);
				}
			}
			catch (Exception ex)
			{
				return (chargeCalculations, PFMS_HeadWiseFinalPayments, 0, ex.Message);
			}
		}


		public async Task<(IEnumerable<ChargeCalculation>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> sp_CalculateCharges1(ChargeCalculation entity)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
            List<PFMS_HeadWiseFinalPayment> PFMS_HeadWiseFinalPayments = new List<PFMS_HeadWiseFinalPayment>();

            try
            {
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
					parameters.Add("@AppPurposeCode", entity.AppPurposeCode, DbType.Int32);
					parameters.Add("@AppTypeCode", entity.AppTypeCode, DbType.Int32);
					parameters.Add("@AppSubTypeCode", entity.ApplicationSubType, DbType.Int32);
					parameters.Add("@GWUtilizationFor", entity.GWUtilizationPurposeCode, DbType.Int32);
					parameters.Add("@QuantumKLD", entity.TotalQuantumKld, DbType.Decimal);
					parameters.Add("@QuantumKLY", entity.TotalQuantumKly, DbType.Decimal);
					parameters.Add("@isMSME", entity.isMSME, DbType.String);
					parameters.Add("@MSMETypeCode", entity.MSMETypeCode, DbType.Int32);
					parameters.Add("@StateCode", entity.StateCode, DbType.Int32);
					parameters.Add("@DistrictCode", entity.DistrictCode, DbType.Int32);
					parameters.Add("@SubDistrictCode", entity.SubDistrict, DbType.Int32);
					parameters.Add("@ConstructionUse", entity.ConstructionUse, DbType.Boolean);
					parameters.Add("@DewateringUse", entity.DewateringUse, DbType.Boolean);
					parameters.Add("@DrinkingDomesticUse", entity.drinkingDomesticUse, DbType.Boolean);
					parameters.Add("@DateOfCommencement", entity.DateofCommencement, DbType.Date);
					parameters.Add("@WaterQualityTypeCode", entity.WaterQualityTypeCode, DbType.Int32);
					parameters.Add("@isGWConstructionUse", entity.WhetherGroundwaterConstruction, DbType.Boolean);
					parameters.Add("@isNOCConstructionUse", entity.NOCTaken, DbType.Boolean);
					parameters.Add("@ConstructionStartDate", entity.StartDateConstruction, DbType.Date);
					parameters.Add("@ConstructionEndDate", entity.DateOfCompletion, DbType.Date);
					parameters.Add("@QuantumKLD_Construction", entity.ConstructionQuantum, DbType.Decimal);
					parameters.Add("@ExistingQuantumKld", entity.ExistingQuantumKld, DbType.Decimal);
					parameters.Add("@ExistingQuantumKly", entity.ExistingQuantumKly, DbType.Decimal);
					parameters.Add("@ProposedQuantumKld", entity.ProposedQuantumKld, DbType.Decimal);
					parameters.Add("@ProposedQuantumKly", entity.ProposedQuantumKly, DbType.Decimal);
					if (entity.ApplicationCode != null && entity.ApplicationCode != 0)
					{
						parameters.Add("@DateOfSubmission", null, DbType.DateTime);
					}
					else
					{
						parameters.Add("@DateOfSubmission", entity.DateOfSubmission, DbType.DateTime);
					}
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    var Datas = await connection.QueryMultipleAsync("sp_CalculateCharges", parameters, commandType: CommandType.StoredProcedure);
                    
                    chargeCalculations = Datas.Read<ChargeCalculation>().ToList();
                    PFMS_HeadWiseFinalPayments = Datas.Read<PFMS_HeadWiseFinalPayment>().ToList();
                    int isExe = Datas.Read<Int32>().FirstOrDefault();
                    if (chargeCalculations != null)
                    {
                        ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                        ReturnMessage = parameters.Get<string>("@Message");
                       // ReturnMessage = parameters.Get<string>("@Message");
                    }

                    connection.Close();

                    return (chargeCalculations, PFMS_HeadWiseFinalPayments, ReturnValue, ReturnMessage);
                }
			}
			catch (Exception ex)
			{
				return (chargeCalculations, PFMS_HeadWiseFinalPayments, 0, ex.Message);
			}
		}

		public async Task<(IEnumerable<ChargeCalculation>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> sp_ChargeCalculation_Renewal(ChargeCalculation entity)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			var RetAppPurposeCode = await Get_ApplicationPurposeCode_By_AppCode(entity.ApplicationCode, "");
			List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
			List<PFMS_HeadWiseFinalPayment> PFMS_HeadWiseFinalPayments = new List<PFMS_HeadWiseFinalPayment>();
			if (entity.IsUseTestParameter == false)
			{
				entity.DateOfSubmissionSelfInspection = System.DateTime.Now;
				entity.DateOfSubmission = System.DateTime.Now;
				entity.NOCAPPendingChargeApprovalDate = System.DateTime.Now;
			}
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int64);
					parameters.Add("@IsUseTestParameter", entity.IsUseTestParameter, DbType.Boolean);
					parameters.Add("@DateOfSubmission_SI_Test", entity.DateOfSubmissionSelfInspection, DbType.DateTime);
					parameters.Add("@DateOfSubmission_Test", entity.DateOfSubmission, DbType.DateTime);
					parameters.Add("@NOCAP_Pending_Charges_Approval_Date_Test", entity.NOCAPPendingChargeApprovalDate, DbType.DateTime);

					parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					//var data = await connection.QueryAsync<ChargeCalculation>("sp_ChargeCalculation_Renewal", parameters, commandType: CommandType.StoredProcedure);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
					var Datas = await connection.QueryMultipleAsync("sp_ChargeCalculation_Renewal", parameters, commandType: CommandType.StoredProcedure); 
					chargeCalculations = Datas.Read<ChargeCalculation>().ToList();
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
				return (chargeCalculations, PFMS_HeadWiseFinalPayments, 0, ex.Message);
			}
		}

		public async Task<(int, int, string)> Get_ApplicationPurposeCode_By_AppCode(long ApplicationCode, string Query)
		{
			int ReturnValue = 0;
			int ApplicationPurposeCode = 0;
			string ReturnMessage = "";
			List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@ApplicationCode", ApplicationCode, DbType.Int64);
					parameters.Add("@Query", Query, DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
					parameters.Add("@ApplicationPurposeCode", dbType: DbType.Int32, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					var data = await connection.QueryAsync<ChargeCalculation>("Get_ApplicationPurposeCode_By_AppCode", parameters, commandType: CommandType.StoredProcedure);

					if (data != null)
					{
						ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
						ApplicationPurposeCode = Convert.ToInt32(parameters.Get<Int32>("@ApplicationPurposeCode"));
						ReturnMessage = parameters.Get<string>("@Message");
					}
					connection.Close();

					return (ApplicationPurposeCode, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (0, 0, ex.Message);
			}
		}

		//public async Task<(IEnumerable<ChargeCalculation>, int, string)> sp_PartialViewCalculateCharges(long AppCode)
		//{
		//	int ReturnValue = 0;
		//	string ReturnMessage = "";
		//	List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
		//	try
		//	{
		//		using (var connection = _dapperApplicationContext.CreateConnection())
		//		{
		//			connection.Open();
		//			var parameters = new DynamicParameters();
		//			parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
		//			parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
		//			parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

		//			var data = await connection.QueryMultipleAsync("CalculatePendingCharges", parameters, commandType: CommandType.StoredProcedure);
		//			var ListData = data.Read<ChargeCalculation>().ToList();

		//			if (ListData != null)
		//			{
		//				ReturnValue = 1;
		//				ReturnMessage = parameters.Get<string>("@Message");
		//			}


		//			connection.Close();

		//			return (ListData, ReturnValue, ReturnMessage);
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		return (chargeCalculations, 0, ex.Message);
		//	}
		//}


		/// <summary>
		/// Add By Narendra 14-12-24
		/// </summary>
		/// <param name="AppCode"></param>
		/// <returns></returns>
        public async Task<(IEnumerable<ChargeCalculation>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> sp_PartialViewCalculateCharges(long AppCode)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
            List<PFMS_HeadWiseFinalPayment> PFMS_HeadWiseFinalPayments = new List<PFMS_HeadWiseFinalPayment>();

            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var Datas = await connection.QueryMultipleAsync("CalculatePendingCharges", parameters, commandType: CommandType.StoredProcedure);

                    chargeCalculations = Datas.Read<ChargeCalculation>().ToList();
                    PFMS_HeadWiseFinalPayments = Datas.Read<PFMS_HeadWiseFinalPayment>().ToList();
                    //int isExe = Datas.Read<Int32>().FirstOrDefault();
                    if (chargeCalculations != null)
                    {
                        ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID"));
                        ReturnMessage = parameters.Get<string>("@Message");
                    }

                    connection.Close();

                    return (chargeCalculations, PFMS_HeadWiseFinalPayments, ReturnValue, ReturnMessage);
                }
            }
            catch (Exception ex)
            {
                return (chargeCalculations, PFMS_HeadWiseFinalPayments, 0, ex.Message);
            }
        }



        public async Task<(int, string,long)> sp_UPSERTCalculatePendingCharges(long AppCode, string SystemIP, long CreatedBy,bool IsFinalPaymentSubmit)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
			long ReturnInvoiceId = 0;
           
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
                    parameters.Add("@SystemIP", SystemIP);
                    parameters.Add("@CreatedBy", CreatedBy);
                    parameters.Add("@IsFinalPaymentSubmit", IsFinalPaymentSubmit);
                    parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
					parameters.Add("@ReturnInvoiceId", dbType: DbType.Int64, direction: ParameterDirection.Output);
					var data = await connection.QueryAsync("CalculatePendingCharges", parameters, commandType: CommandType.StoredProcedure); 
                    if (data != null)
                    {
                        ReturnValue = Convert.ToInt32(parameters.Get<Int64>("@OutputID")); 
                        ReturnMessage = parameters.Get<string>("@Message");
						ReturnInvoiceId = parameters.Get<long>("@ReturnInvoiceId");
                    }


                    connection.Close();

                    return ( ReturnValue, ReturnMessage, ReturnInvoiceId);
                }
            }
            catch (Exception ex)
            {
                return ( 0, ex.Message,0);
            }
        }

        public async Task<(IEnumerable<ChargeCalculation>, int, string)> sp_PartialViewCalculate(long AppCode, string Doubletaxation)
		{
			int ReturnValue = 0;
			string ReturnMessage = "";
			List<ChargeCalculation> chargeCalculations = new List<ChargeCalculation>();
			try
			{
				using (var connection = _dapperApplicationContext.CreateConnection())
				{
					connection.Open();
					var parameters = new DynamicParameters();
					parameters.Add("@ApplicationCode", AppCode, DbType.Int64);
					parameters.Add("@DoubleTaxationStatus", Doubletaxation, DbType.String);
					parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
					parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

					var data = await connection.QueryMultipleAsync("CalculatePendingCharges", parameters, commandType: CommandType.StoredProcedure);


					var ListData = data.Read<ChargeCalculation>().ToList();

					if (ListData != null)
					{
						ReturnValue = 1;
						ReturnMessage = parameters.Get<string>("@Message");
					}


					connection.Close();

					return (ListData, ReturnValue, ReturnMessage);
				}
			}
			catch (Exception ex)
			{
				return (chargeCalculations, 0, ex.Message);
			}
		}
	}
}
