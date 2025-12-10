using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class EOImposeECONillegalQuantum
    {
        public long EOImposeECONillegalQuantumId { get; set; }
        public long ApplicationCode { get; set; }
        public long QuantumKLD { get; set; }
        public int NoOfDays { get; set; }
      //  [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public string? FromDate1 { get; set; }
      //  [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public string? ToDate1 { get; set; }
        public DateTime? FromDate { get; set; } 
        public DateTime? ToDate { get; set; }

        public string SystemIP { get; set; } 
        public bool IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string JsonDataForIlligalQuantum { get; set; }
    }
}
