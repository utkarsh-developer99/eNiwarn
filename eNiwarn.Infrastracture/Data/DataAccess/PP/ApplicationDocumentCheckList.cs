using Dapper;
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
    public class ApplicationDocumentCheckList : IApplicationDocumentCheckList
    {

        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public ApplicationDocumentCheckList(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<DocumentCheckList>, int, string)> sp_documentchecklist(DocumentCheckList entity)
        {
            List<DocumentCheckList> dataList = new List<DocumentCheckList>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@ApplicationCode", entity.ApplicationCode, DbType.Int32);
                    parameters.Add("@AppTypeCode", entity.AppTypeCode, DbType.Int32);
                    parameters.Add("@AppSubTypeCode", entity.AppSubTypeCode, DbType.Int32);
                    parameters.Add("@AppPurposeCode", entity.AppPurposeCode, DbType.Int32);
                    parameters.Add("@GWUtilizationFor", entity.GWUtilizationPurposeCode, DbType.Int32);
                    parameters.Add("@QuantumKLD", entity.QuantamKLD, DbType.Decimal);
                    parameters.Add("@StateCode", entity.StateCode, DbType.Int32);
                    parameters.Add("@DistrictCode", entity.DistrictCode, DbType.Int32);
                    parameters.Add("@SubDistrictCode", entity.SubDistrict, DbType.Int32);
                    parameters.Add("@isMSME", Convert.ToString(entity.isMSME));
                    parameters.Add("@isWetLandArea", Convert.ToString(entity.PeripheryofWetlandArea));
                    parameters.Add("@isDewateringProject", Convert.ToString(entity.WhetherUtilizationforDewatering));
                    parameters.Add("@WaterQualityTypeCode", entity.WaterQualityTypeCode, DbType.Int32);
                    parameters.Add("@Geology", entity.Geology, DbType.Int32);
					parameters.Add("@isCommercialUse", entity.CommercialUse);
					parameters.Add("@isDewateringProject", entity.DewateringUse);
					parameters.Add("@isDrinkingDomesticUse", entity.drinkingDomesticUse);
					parameters.Add("@OutputID", dbType: DbType.Int64, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("sp_GetDocumentCheckList", parameters, commandType: CommandType.StoredProcedure);
                    if (!data.IsNullOrEmpty())
                    {
                        foreach (var item in data)
                        {
                            DocumentCheckList documentCheckList = new DocumentCheckList();
                            documentCheckList.SNo = Convert.ToInt32(item.SNo);
                            documentCheckList.AttachmentName = item.AttachmentName;

                            dataList.Add(documentCheckList); // Add each DocumentCheckList to the list
                        }
                    }
                    string ReturnMessage = parameters.Get<string>("@Message");
                    int ReturnValue = Convert.ToInt32(parameters.Get<long>("@OutputID"));
                    connection.Close();
                    return (dataList, ReturnValue, ReturnMessage); // Return the list instead of a single DocumentCheckList
                }
            }
            catch (Exception ex)
            {
                return (dataList, 0, ex.Message);
            }
        }
    }
}

