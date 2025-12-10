using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationGroundAbstractionStructureProposed : IGenericRepository<ApplicationProposedGWStructure>
    {
        Task<(IEnumerable<ApplicationProposedGWStructure>,int,string)> GetAllAsyncByAppCode(long AppCode);
    }
}
