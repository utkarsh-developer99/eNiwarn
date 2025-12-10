using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eNiwarn.Domain.Entities.PP;

namespace eNiwarn.Domain.Entities.Common
{
    public class TypeOfAbstractionStructure : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public int TypeOfAbstStructCode { get; set; }
        public string? TypeOfAbstStructDesc { get; set; }
        public int StructureCount { get; set; }

    }

    public class TypeOfAbstractionStructureUpSert
    {
        public long ApplicationCode { get; set; }
        public string DecodeId { get; set; }
        public int TypeOfAbstStructCode { get; set; }       
        public int StructureCount { get; set; }
        public long CreatedBy { get; set; }       
    }
}
