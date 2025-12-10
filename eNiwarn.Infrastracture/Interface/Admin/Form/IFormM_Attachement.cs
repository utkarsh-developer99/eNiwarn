using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormM_Attachement
    {
        Task<(IEnumerable<M_Attachment>, int, string)> Getallasync();
        Task<(M_Attachment,int,string)> FindAsync(long id);
        void UpdateAsync(M_Attachment m_Attachment);
    }
}
