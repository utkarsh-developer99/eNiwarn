using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormPrincipalAquifer
    {
        Task<(List<M_PrincipalAquifer>, int, string)> GetPrincipalAquifers(long PrincipalAquiferCode);
        Task<(int, string)> UpsertM_PrincipalAquifer(M_PrincipalAquifer entityupdate);

    }
}
