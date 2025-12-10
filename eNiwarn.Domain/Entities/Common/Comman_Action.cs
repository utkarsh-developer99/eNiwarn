using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class Comman_Action
    {
        public int? Id { get; set; }
        public int? ActionId { get; set; }
        public string? Name { get; set; }
        public string? UseFor { get; set; }
        public string? ActionType { get; set; }
    }
}
