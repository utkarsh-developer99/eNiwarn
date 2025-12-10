using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Mapping_Role_Applicationmenu : CommonDateByOn
    {
        public int Sid { get; set; }
        public int RoleId { get; set; }
        public string LinkName { get; set; }
        public string role { get; set; }

        public List<Int32> ApplicationLinkId { get; set; }

        public Mapping_Role_Applicationmenu()
        {
            ApplicationLinkId = new List<Int32>();
        }


    }
}
