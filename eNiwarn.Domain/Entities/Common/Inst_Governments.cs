using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace eNiwarn.Domain.Entities.Common
{
    public class Inst_Governments : CommonDateByOn
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameInHindi { get; set; }
        public string Description { get; set; }
        public string? ImagePath { get; set; }
        public bool IsDeleted { get; set; }



    }
}
