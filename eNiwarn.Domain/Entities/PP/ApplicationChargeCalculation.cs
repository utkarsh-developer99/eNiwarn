using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ApplicationChargeCalculation
    {
        public long ApplicationCode { get; set; }
        public string ApplicationNumber { get; set; }
        public string SubmittedDate { get; set; }
        public string ApplicationTypeCode { get; set; }
        public string ApplicationPurposeCode { get; set; }
        public string DateOfCommencement { get; set; }
        public string AreaTypeCatCode { get; set; }
        public string QuantumKLD { get; set; }
        public string QuantumKLDY { get; set; }
        public decimal ProcessingFees { get; set; }




        public string ExistingApplicationCharge { get; set; }


        public string GWAbstractionRates { get; set; }
        public string GWAbstractionCharge { get; set; }


        public string ECYear { get; set; }
        public string TotalDays { get; set; }
        public string AreaTypeCode { get; set; }


        public string RateECKLD { get; set; }
        public string DeterrenceFactor { get; set; }
       
        
    }
  
}
