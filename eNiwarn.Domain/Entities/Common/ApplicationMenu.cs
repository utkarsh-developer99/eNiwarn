using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationMenu : CommonDateByOn
    {
        public int ApplicationLinkID { get; set; }
        public string LinkName { get; set; }
        public string Path { get; set; }

    }

    public class ApplicationAdminMove : CommonDateByOn
    {
        public int ApplicationMoveCode { get; set; }
        public string? ApplicationMoveName { get; set; }
      
    }
}
