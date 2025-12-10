using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormMajorAquifer
    {
        Task<(List<M_MajorAquifer>, int, string)> GetMajorType(long MajorAquiferCode);
        Task<(int, string)> UpsertM_MajorAquifer(M_MajorAquifer entityupdate);

    }
}
