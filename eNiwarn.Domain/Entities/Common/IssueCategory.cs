using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class IssueCategory : CommonDateByOn
    {
        public int? CategoryId { get; set; }
        public string? IssueName { get; set; }
        public int UserTypeID { get; set; }
        public string? EmailID { get; set; }
    }
}
