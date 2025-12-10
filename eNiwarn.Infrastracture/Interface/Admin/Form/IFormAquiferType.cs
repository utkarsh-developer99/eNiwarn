using eNiwarn.Domain.Entities.Common.SelfCompliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormAquiferType
    {
        Task<(List<M_AquiferType>, int, string)> GetAquiferType(long AquiferTypeCode);
        Task<(int, string)> UpsertM_AquiferType(M_AquiferType entityupdate);

    }
}
