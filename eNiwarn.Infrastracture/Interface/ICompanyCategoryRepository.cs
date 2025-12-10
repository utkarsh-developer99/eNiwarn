using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface
{
    public interface ICompanyCategoryRepository : IGenericRepository<CompanyCategory>
    {
        Task<bool> MyCustomRepositoryMethodExampleAsync();
        //Task<(IEnumerable<Comman_HeaderDetail>, int, string)> GetMinistryDetails();
    }
}

