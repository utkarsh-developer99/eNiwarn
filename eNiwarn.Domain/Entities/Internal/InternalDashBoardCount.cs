using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class InternalDashBoardCount
    {
        public int TotalApplicationCount { get; set; }
        public string ApplicationStage { get; set; }
        public int StageID { get; set; }
    }
}
