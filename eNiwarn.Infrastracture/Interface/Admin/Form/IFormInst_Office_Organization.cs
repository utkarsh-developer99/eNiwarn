using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormInst_Office_Organization:IGenericRepository<Inst_Office_Organization>
    {
        void DeleteAsync(long id, long DeleteBy);
    }
}
