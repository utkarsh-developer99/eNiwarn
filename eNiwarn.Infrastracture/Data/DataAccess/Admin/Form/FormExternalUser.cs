using Dapper;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Common.SelfCompliance;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace eNiwarn.Infrastructure.Data.DataAccess.Admin.Form
{
    public class FormExternalUser : IExternalUser
    {
        private readonly IConfiguration _configuration;
        private readonly DapperApplicationContext _dapperApplicationContext;

        public FormExternalUser(IConfiguration configuration, DapperApplicationContext dapperApplicationContext)
        {
            _configuration = configuration;
            _dapperApplicationContext = dapperApplicationContext;
        }

        public async Task<(List<Users>, int, string)> GetExternalUser(string From,string ToDate)
        {
            List<Users> ListOfData = new List<Users>();
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@FromDate", From, DbType.DateTime);
                    parameters.Add("@ToDate", ToDate, DbType.DateTime);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("SP_GETALLEXTERNALUSER", parameters, commandType: CommandType.StoredProcedure);

                    if (data != null)
                    {
                        ListOfData = data.AsEnumerable()
                            .Select(row => new Users
							{
                                UserID = row.UserID,
                                ApplicantTypeName = row.ApplicantTypeName,
                                FirstName = row.USER_Name,
                                Email = row.Email,
                                Mobile = row.Mobile,
                                LastLogin = row.LastLogin,
                                PANCardNo = row.PANCardNo,
                                AddressLine1 = row.AddressLine1,
                                PinCode = row.PinCode,
                                StateName = row.StateName,
                                DistrictName = row.DistrictName,
                                Gender = row.Gender,
                                isactive=row.isActive,
                                CreatedOn = row.CreatedOn

                            }).ToList();
                    }
                    ReturnValue = parameters.Get<Int32>("@OutputID");
                    ReturnMessage = parameters.Get<string>("@Message");
                    connection.Close();
                }
                return (ListOfData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListOfData, 0, ex.Message);
            }
        }

    }
}

