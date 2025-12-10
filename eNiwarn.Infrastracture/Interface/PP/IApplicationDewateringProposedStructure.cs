using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationDewateringProposedStructure : IGenericRepository<ApplicationDewateringProposedStructure>
    {
        Task<(IEnumerable<ApplicationDewateringProposedStructure>,int,string)> GetFindAsyncByUser(long AppCode);
        Task<(int, string)> sp_IN_ApplicationDewateringProposedStructure(List<ApplicationDewateringProposedStructureTr> applicationDewateringProposedStructure);
        Task<(IEnumerable<ApplicationDewateringProposedStructure>, int, string)> GetDewateringProposedStructurePP(long AppCode);
    }
}
