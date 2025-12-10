using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Company
{
    public class CompanyCategory : CommonDateByOn
    {
        public long CompanyCategoryID { get; set; }
        public string CompanyCategoryName { get; set;}
        public bool isActive { get; set; }

    }
}
