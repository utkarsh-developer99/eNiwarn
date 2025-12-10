using eNiwarn.Infrastructure.Interface.ApiLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.ApiLayer
{
    public interface IApiUnitOfWork
    {
        IFormNsws formNsws { get; }
    }
}
