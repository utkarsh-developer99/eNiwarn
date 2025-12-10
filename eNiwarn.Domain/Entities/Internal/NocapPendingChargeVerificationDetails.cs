using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class NocapPendingChargeVerificationDetails
    {
        public long ApplicationCode { get; set; }
        public int ApplicationTypeCode { get; set; }
        public int AppSubTypeCode { get; set; }
        public int PaymentHeadCode { get; set; }
        public bool IsDrinkingDomesticUse { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public decimal QuantumKLD { get; set; }
        public decimal QuantumKLY { get; set; }
        public decimal AppliedRebate { get; set; }


        public string Category { get; set; }
        public string GWAbstractionRate { get; set; }
        public string Period_Days_Years { get; set; }
        public string GWCharges { get; set; }
        public string FinalGWCharges { get; set; }
        public string ECRate { get; set; }
        public string ECPeriod_Years { get; set; }
        public string DeterrenceFactor { get; set; }
        public string EC { get; set; }
        public int WaterQualityCode { get; set; }
         
    }
}
