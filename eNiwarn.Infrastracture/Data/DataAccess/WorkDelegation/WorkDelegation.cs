using Dapper;
using eNiwarn.Domain.Entities.PP.Renew;
using eNiwarn.Infrastructure.Interface.WorkDelegation;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.WorkDelegation
{
    public class WorkDelegation : IWorkDelegation
    {
        private readonly DapperApplicationContext _dapperApplicationContext;
        public WorkDelegation(DapperApplicationContext dapperApplicationContext)
        {
            _dapperApplicationContext = dapperApplicationContext;
        }
        public async Task<(int, string)> UpsertWorkDelegation(Domain.Entities.Internal.WorkDelegation.WorkDelegation objWD)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", objWD.Id);
                    parameters.Add("@UserId", objWD.UserId);
                    parameters.Add("@FromDate", objWD.FromDate);
                    parameters.Add("@ToDate", objWD.ToDate);
                    parameters.Add("@Remarks", objWD.Remarks);
                    parameters.Add("@CreateBy", objWD.CreateBy);
                    parameters.Add("@IsApproved", objWD.IsApproved);
                    parameters.Add("@ApprovedBy", objWD.ApprovedBy);
                    parameters.Add("@ApprovalRemarks", objWD.ApprovalRemarks);
                    parameters.Add("@AssignUserId", objWD.AssignUserId);
                    parameters.Add("@DelegationPassword", objWD.DelegationPassword);
                    parameters.Add("@Query", objWD.QueryType, DbType.String);
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("UpsertWorkDelegation", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                }
                return (ReturnValue, ReturnMessage);

            }
            catch (Exception ex)
            {
                return (0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>, int, string)> GetWorkDelegation(long UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.WorkDelegation.WorkDelegation> ListofData = new List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId); 
                    parameters.Add("@Query", "GET_DATA_BY_OFFICE");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("UpsertWorkDelegation", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListofData = data.AsEnumerable()
                         .Select(row => new Domain.Entities.Internal.WorkDelegation.WorkDelegation
                         {
                             Id = row.Id,
                             UserId = row.UserId,
                             OfficeID = row.OfficeID,
                             UserName = row.UserName,
                             Designation = row.Designation,
                             Email = row.Email,
                             Mobile = row.Mobile,
                             FromDate = row.FromDate,
                             ToDate = row.ToDate,
                             Remarks=row.Remarks,
                             CreateBy = row.CreateBy,
                             CreationOn = row.CreationOn,
                             IsApproved = row.IsApproved,
                             ApprovedBy = row.ApprovedBy,
                             ApprovedDate = row.ApprovedDate,
                             ApprovalRemarks = row.ApprovalRemarks,
                             AssignUserId=row.AssignUserId,
                             AssignUserEmail=row.AssignUserEmail,
                             AssignUserMobile=row.AssignUserMobile,
                             AssignUserName=row.AssignUserName,
                         }).ToList();
                    }
                }
                return (ListofData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListofData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>, int, string)> GetWorkDelegationByUserId(long UserId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.WorkDelegation.WorkDelegation> ListofData = new List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@UserId", UserId); 
                    parameters.Add("@Query", "GET_DATA_BY_USER_ID");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("UpsertWorkDelegation", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListofData = data.AsEnumerable()
                         .Select(row => new Domain.Entities.Internal.WorkDelegation.WorkDelegation
                         {
                             Id = row.Id,
                             UserId = row.UserId,
                             OfficeID = row.OfficeID,
                             UserName = row.UserName,
                             Designation = row.Designation,
                             Email = row.Email,
                             Mobile = row.Mobile,
                             FromDate = row.FromDate,
                             ToDate = row.ToDate,
                             Remarks = row.Remarks,
                             CreateBy = row.CreateBy,
                             CreationOn = row.CreationOn,
                             IsApproved = row.IsApproved,
                             ApprovedBy = row.ApprovedBy,
                             ApprovedDate = row.ApprovedDate,
                             ApprovalRemarks = row.ApprovalRemarks,
                             AssignUserId = row.AssignUserId,
                             AssignUserEmail = row.AssignUserEmail,
                             AssignUserMobile = row.AssignUserMobile,
                             AssignUserName = row.AssignUserName,
                             ApprovedByUserName = row.ApprovedByUserName,
                             ApprovedByUserMobile = row.ApprovedByUserMobile,
                         }).ToList();
                    }
                }
                return (ListofData, ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListofData, 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
        public async Task<(Domain.Entities.Internal.WorkDelegation.WorkDelegation, int, string)> GetWorkDelegationById(long DelegationId)
        {
            int ReturnValue = 0;
            string ReturnMessage = "";
            List<Domain.Entities.Internal.WorkDelegation.WorkDelegation> ListofData = new List<Domain.Entities.Internal.WorkDelegation.WorkDelegation>();
            try
            {
                using (var connection = _dapperApplicationContext.CreateConnection())
                {
                    connection.Open();
                    var parameters = new DynamicParameters();
                    parameters.Add("@Id", DelegationId); 
                    parameters.Add("@Query", "GET_DATA_BY_DELEGATION_ID");
                    parameters.Add("@OutputID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                    var data = await connection.QueryAsync("UpsertWorkDelegation", parameters, commandType: CommandType.StoredProcedure);
                    ReturnMessage = parameters.Get<string>("@Message");
                    ReturnValue = parameters.Get<int>("@OutputID");
                    connection.Close();
                    if (!data.IsNullOrEmpty())
                    {
                        ListofData = data.AsEnumerable()
                         .Select(row => new Domain.Entities.Internal.WorkDelegation.WorkDelegation
                         {
                             Id = row.Id,
                             UserId = row.UserId,
                             OfficeID = row.OfficeID,
                             UserName = row.UserName,
                             Designation = row.Designation,
                             Email = row.Email,
                             Mobile = row.Mobile,
                             FromDate = row.FromDate,
                             ToDate = row.ToDate,
                             Remarks = row.Remarks,
                             CreateBy = row.CreateBy,
                             CreationOn = row.CreationOn,
                             IsApproved = row.IsApproved,
                             ApprovedBy = row.ApprovedBy,
                             ApprovedDate = row.ApprovedDate,
                             ApprovalRemarks = row.ApprovalRemarks,
                             AssignUserId = row.AssignUserId,
                             AssignUserEmail = row.AssignUserEmail,
                             AssignUserMobile = row.AssignUserMobile,
                             AssignUserName = row.AssignUserName,
                         }).ToList();
                    }
                }
                return (ListofData.FirstOrDefault(), ReturnValue, ReturnMessage);
            }
            catch (Exception ex)
            {
                return (ListofData.FirstOrDefault(), 0, ex.Message + " " + ex.InnerException?.ToString());
            }
        }
    }
}
