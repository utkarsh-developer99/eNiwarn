using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class IssuesApplication
	{
        public int? Id { get; set; }
        public long? ApplicationCode { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? AppCode { get; set; }
    }
}
