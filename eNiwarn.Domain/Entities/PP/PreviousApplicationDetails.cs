using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class PreviousApplicationDetails
    {
        public long? Previous_ApplicationCode { get; set; }
        public string? Previous_NocNumber { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? Previous_NocValidFrom {  get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? Previous_NocValidTo { get; set; }
        public decimal? Previous_QuantumKLD {  get; set; }
        public decimal? Previous_QuantumKLY { get;set; }
    }
}
