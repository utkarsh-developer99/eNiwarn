using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;

namespace eNiwarn.Domain.Entities.Internal
{
    public class EvaluvationFormDetails
    {
        public dynamic QuantumChanges { get; set; }
        public dynamic ApplicationNonCompliancePenalty { get; set; }
        public dynamic ExcessQuantumWDDetail { get; set; }
        public dynamic EOGWStructure { get; set; }
    }
}
