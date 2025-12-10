using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.Company
{
    public interface ICompanyProfileRepository
    {
        Task<IEnumerable<CompanyProfile>> GetAllCompanyProfile();
        Task<CompanyProfile> GetUserByIDCompanyList(long UserID);
        Task<CompanyProfile> GetUserByIDAppCodeCompanyList(long AppCode);
        public Task<CompanyProfile> CreateCompany(CompanyProfile companyProfile);
        public Task<CompanyProfile> UpdateCompany(CompanyProfile companyProfile);
        public void DeleteByID(long UserID);
        Task<(IEnumerable<Comman_HeaderDetail>, int, string)> GetMinistryDetails();
    }
}
