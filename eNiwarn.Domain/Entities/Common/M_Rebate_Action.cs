using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class M_Rebate_Action
    {
        public int ActionId { get; set; }
        public string? ActionName { get; set; }
        public string? SortName { get; set; }
    }

    public class EO_Action
    {
        public int UserID { get; set; }
        public string? UserName { get; set; }
       
    }
}
