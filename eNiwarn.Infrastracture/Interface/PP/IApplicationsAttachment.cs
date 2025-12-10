using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Data.DataAccess.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dapper.SqlMapper;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationsAttachment : IGenericRepository<Attachments>
    {
        Task<(IEnumerable<Attachments>,int,string)> GetAllAsyncByAppCode(int appCode);

        void DeleteAsyncWithAppCodeAndFileCode(long AppCode, string FileName);
        void UpdateAsyncRemarks(Attachments attachment);
        void DeleteApplicationAttachment(string attachmentIds);
    }
}
