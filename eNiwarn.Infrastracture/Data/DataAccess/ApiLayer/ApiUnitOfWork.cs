 
using eNiwarn.Infrastructure.Interface.ApiLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Data.DataAccess.ApiLayer
{
    public class ApiUnitOfWork : IApiUnitOfWork
    {
        public ApiUnitOfWork(

            IFormNsws _formNsws
            )
        {
            formNsws = _formNsws;
        }
        public IFormNsws formNsws { get; set; }
    }
}
