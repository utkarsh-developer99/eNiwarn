using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormApplicationSubType : IGenericRepository<ApplicationSubType>
    {
        void DeleteAsync(long id, long DeleteBy);
        Task<IEnumerable<ApplicationSubType>> GetAllApplicationSubType(int ApplicationTypeCode);
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> GetGWREReport(int StateCode, int DistrictCode);
        Task<(IEnumerable<ApplicationBasicDetails>, int, string)> ChangeGWREAppType(ApplicationBasicDetails applicationBasicDetails, string Query);
    }
}
