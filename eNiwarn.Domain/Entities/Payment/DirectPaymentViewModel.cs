using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class DirectPaymentViewModel
    {
        public DirectPayment DirectPayment { get; set; } = new DirectPayment();
        public List<DirectPaymentExt> DirectPaymentList { get; set; } = new List<DirectPaymentExt>();
    }
}
