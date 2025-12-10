using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;

namespace eNiwarn.Infrastructure.Interface.Admin.Form
{
    public interface IFormEAC
    {
        public Task<(ApplicationBasicDetails, int, string)> SP_IN_EAC_CountUpgrade(ApplicationBasicDetails app, long ApplicationCode, int EACCount);
        public Task<(IEnumerable<ApplicationBasicDetails>, int, string)> SP_IN_EAC_CountUpgrade(long AppCode, string AppNo);
        //public Task<(IEnumerable<dynamic>, int, string)> SP_IN_Rebate_All();
        public Task<(IEnumerable<dynamic>, int, string)> SP_IN_Rebate_All(string ApplicationCode,string FromDate, string ToDate);
        public Task<(IEnumerable<dynamic>, int, string)> SP_IN_RecommendedChangeQuantum_All(string ApplicationCode,string FromDate, string ToDate);
    }
}
