using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IProjectLocation
    {
       public Task<(ApplicationBasicDetails, int, string)> GetAppProjectLocationDetails(long appCode);
        public Task<CompanyProfile> GetUserByIDCompanyList(int UserID);

    }
}
