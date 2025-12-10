using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
	public interface IFormWaterRequirementActivity:IGenericRepository<WaterRequirementActivity>
	{
        Task<IEnumerable<WaterRequirementActivity>> GetAllListByAppTypeCode(long AppCode);
    }
}
