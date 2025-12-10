using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class GrievanceCategory
    {
        public int GrievanceCatCode { get; set; }
        public string? GrievanceCatDesc { get; set; }
        public bool? IsPublic { get; set; }
    }
}
