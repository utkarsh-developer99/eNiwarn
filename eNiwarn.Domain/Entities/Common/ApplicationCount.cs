using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class ApplicationCount
    {
        public int CompletedApplication { get; set; }
        public int Draft { get; set; }
        public int Submitted { get; set; }
        public int AllApplication { get; set; }
        public int BulkWaterSupply { get; set; }
        public int Industry { get; set; }
        public int Infrastructure { get; set; }
        public int Mining { get; set; } 
        public int IndividualDomesticConsumer { get; set; } 
        public int AgricultureActivities { get; set; } 
        public string TypeValue{get; set; }
    }
}
