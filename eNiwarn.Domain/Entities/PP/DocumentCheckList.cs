using eNiwarn.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class DocumentCheckList : CommonDateByOn
    {
        public long ApplicationCode { get; set; }
        public int AppTypeCode { get; set; }
        public int AppSubTypeCode { get; set; }
        public int AppPurposeCode { get; set; }
        public int GWUtilizationPurposeCode { get; set; }
        public decimal QuantamKLD { get; set; }
        public Nullable<char> isMSME { get; set; }
        public int StateCode { get; set; }
        public int DistrictCode { get; set; }
        public int SubDistrict { get; set; }
        public Nullable<char> WhetherUtilizationforDewatering { get; set; }
        public char PeripheryofWetlandArea { get; set; }
        public int WaterQualityTypeCode { get; set; }
        public int Geology {  get; set; }
		public bool CommercialUse { get; set; }
		public bool drinkingDomesticUse { get; set; }
		public bool DewateringUse { get; set; }
		public int SNo { get; set; }
        public string AttachmentName { get; set; }

    }
}
