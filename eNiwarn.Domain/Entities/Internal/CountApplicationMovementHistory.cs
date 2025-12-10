using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class CountApplicationMovementHistory
    {
        public int Received { get; set; }
        public int Forward { get; set; }
        public int Return { get; set; }
        public int Approve { get; set; }
        public int Reject { get; set; }
        public int RaiseQuery { get; set; }

        public int Inbox { get; set; }
        public int OutBox { get; set; }
        public int ResponseReceived { get; set; }

        public int AllCount { get; set; }
        public int BulkWaterSupplyCount { get; set; }
        public int IndustryCount { get; set; }
        public int InfrastructureCount { get; set; }
        public int MiningCount { get; set; }

        public string? FilterName { get; set; }
        public int AllCountOutbox { get; set; }
    }
}
