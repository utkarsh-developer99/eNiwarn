using eNiwarn.Domain.Entities.Admin.Form;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormAttachments :  IGenericRepository<Ad_Attachments>
    {
        Task<IEnumerable<Ad_Attachments>> GetAttachementsByAppCodeList(long AppCode);
    }
}
