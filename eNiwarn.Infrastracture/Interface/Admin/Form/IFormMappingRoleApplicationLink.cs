using eNiwarn.Domain.Entities.Common;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormMappingRoleApplicationLink : IGenericRepository<Mapping_Role_Applicationmenu>
    {
        void DeleteAsync(long id, long DeleteBy);
    }
}
