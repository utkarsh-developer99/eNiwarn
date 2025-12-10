using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class RenewChargeCalculator
    {
        public int AppTypeCode { get; set; }
        public int ApplicationSubType { get; set; }
        public bool CommercialUse { get; set; }
        public bool drinkingDomesticUse { get; set; }
        public bool DewateringUse { get; set; }
        public int StateCode { get; set; }
        public int DistrictCode { get; set; }
        public int SubDistrict { get; set; }
        public int WaterQualityTypeCode { get; set; }
        public DateTime DateofSubmission { get; set; }
        public decimal RequantamKLD { get; set; }
        public decimal RequantamKLY { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime NOCValidFromDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime NOCValidToDate { get; set; }

        public string NOCFromDate { get { return NOCValidFromDate.Date.ToString("dd/MM/yyyy"); } }
        public string NOCToDate { get { return NOCValidToDate.Date.ToString("dd/MM/yyyy"); } }

        public int WaterFlowMeterOutletType { get; set; }
        public int NumberOfOutlets { get; set; }
        public bool WhetherWaterFlowMeterInstalled { get; set; }
        public int NumberOfFlowMeter { get; set; }
        public int PiezometerConstructed { get; set; }
        public bool TelemetryDetails { get; set; }
        public bool WaterQualityAnalyzedByGovt { get; set; }
        public int NocStructures { get; set; }
        public int selfinspectionstructures { get; set; }
        public decimal NocKLD { get; set; }
        public decimal selfinspectionKLD { get; set; }
        public decimal NocKLY { get; set; }
        public decimal selfinspectionKLY { get; set; }
        public int? NoOfDWLR { get; set; }
        public int? WQNoOfSample { get; set; }
        public bool WaterQualityIsOk { get; set; }
        public decimal NocKLD_Dewatering { get; set; }
        public decimal selfinspectionKLD_Dewatering { get;set; }
        public decimal NocKLY_Dewatering { get; set; }
        public decimal selfinspectionKLY_Dewatering { get ; set; }

		public List<ExcessQuantumData> ExcessQData { get; set; }
        public string ExcessQuantumJson { get; set; }
        public RenewChargeCalculator()
        {
            ExcessQData = new List<ExcessQuantumData>();
        }
		public string C1 { get; set; }
		public string C2 { get; set; }
		public string C3 { get; set; }
		public string C4 { get; set; }
		public string C5 { get; set; }
		public string C6 { get; set; }
		public string C7 { get; set; }
		public string C8 { get; set; }
		public string C9 { get; set; }
		public string C10 { get; set; }
		public string C11 { get; set; }
		public string C12 { get; set; }
		public string C13 { get; set; }
	}

    public class ExcessQuantumData
    {
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }
        public decimal ExcessQuantumkLD { get; set; }
        public int NoOfDays { get; set; }
    }
}