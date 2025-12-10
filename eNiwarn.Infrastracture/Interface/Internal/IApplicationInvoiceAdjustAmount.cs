using eNiwarn.Domain.Entities.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Internal
{
    public interface IApplicationInvoiceAdjustAmount
    {
        Task<(List<ApplicationInvoiceAdjustAmount>, int, String)> GetApplicationInvoiceAdjustAmount(string Mode);
        Task<(List<eNiwarn.Domain.Entities.Internal.ApplicationInvoiceAdjustAmount>, int, string)> GetInvoiceAdjustAmount(long? RefAppCode);
        Task<(IList<dynamic>, int, string)> InvoicePaymentDetails_Import(long AppCode);
    }
}
