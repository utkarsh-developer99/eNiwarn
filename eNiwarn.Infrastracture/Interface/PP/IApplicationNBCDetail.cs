using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationNBCDetail : IGenericRepository<NBCData>
    {
        Task<IEnumerable<NBCDataDetail>> GetAllAsyncWithId(long Id);
    }
}
