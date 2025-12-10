using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP.DirectPayment
{
    public  interface IDirectPaymentRequestAction
    {
        Task<(List<eNiwarn.Domain.Entities.Payment.DirectPaymentRequestAction>, int, string)> GetList();
    }
}
