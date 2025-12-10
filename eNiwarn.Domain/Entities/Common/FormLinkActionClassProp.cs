using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Common
{
    public class FormLinkActionClassProp
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public int AppCode { get; set; }
        public bool AppBasicDetails { get; set; }
        public bool AppLocationDetails { get; set; }
        public bool WaterRequirement { get; set; }
        public bool GWStructureExisting { get; set; }
        public bool GWStructureProposed { get; set; }
        public bool NBCDetail { get; set; }
        public bool DeWateringExisting { get; set; }
        public bool DeWateringProposed { get; set; }
        public bool Attachments { get; set; }
        public bool RateCalculation { get; set; }
        public bool Final { get; set; }
        public bool GWCONSTRUCTION { get; set; }
        public bool ApplicationInfraDewateringDetails { get; set; }
    }
}
