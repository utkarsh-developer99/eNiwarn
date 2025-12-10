using eNiwarn.Domain.Entities.Internal.EvaluationProcess;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationChargeCalculator
    {
        public Task<(IEnumerable<ChargeCalculation>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> sp_CalculateCharges(ChargeCalculation entity);
        //public Task<(IEnumerable<ChargeCalculation>, int, string)> sp_PartialViewCalculateCharges(long AppCode);
        public Task<(IEnumerable<ChargeCalculation>, int, string)> sp_PartialViewCalculate(long AppCode, string Doubletaxation);
        public Task<(int, string,long)> sp_UPSERTCalculatePendingCharges(long AppCode, string SystemIP, long CreatedBy,bool IsFinalPaymentSubmit);
        public Task<(IEnumerable<ChargeCalculation>, IEnumerable<PFMS_HeadWiseFinalPayment>, int, string)> sp_PartialViewCalculateCharges(long AppCode);
    }
}
