using eNiwarn.Domain.Entities.PP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Infrastructure.Interface.PP
{
    public interface IApplicationDocumentCheckList
    {
        public Task<(List<DocumentCheckList>,int,string)> sp_documentchecklist(DocumentCheckList entity);

    }
}
