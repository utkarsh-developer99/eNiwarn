using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP.DirectPayment
{
    public interface IDirectPayment
    {/// <summary>
     /// Add payment
     /// </summary>
     /// <param name="obj_OnlinePayment"></param>
     /// <param name="list"></param>
     /// <returns></returns>
        Task<(int, string)> Add(Domain.Entities.Payment.DirectPayment obj_DirectPayment);
        Task<(int, string)> Update(Domain.Entities.Payment.DirectPaymentExt obj_DirectPayment);
        Task<(List<eNiwarn.Domain.Entities.Payment.DirectPaymentExt>, int, string)> GetListForToUserID(long ToUserID);
        Task<(List<eNiwarn.Domain.Entities.Payment.DirectPaymentExt>, int, string)> GetListForToInternalUser(Int32 ToInternalUserID);
        Task<(eNiwarn.Domain.Entities.Payment.DirectPaymentExt, int, string)> PopulateByTransStausUserID(string TransactionNumber, bool status, Int32 ToInternalUserID);
    }
}
