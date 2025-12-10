using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class ChargeRevisionDetails
    {
        public long ChargeRevisionDetailId { get; set; }
        public long ChargeRevisionId { get; set; } 
        public int PaymentHeadId { get; set; }
        public string? PaymentHead { get; set; }
        public bool IsRequested { get; set; }
        public string RequestedRemarks { get; set; }
        public IFormFile PdfFilePath { get; set; }
        public string RequestedFilePath { get; set; }
        [Required]
        [DataType(DataType.MultilineText)]
        public string? CRCRemarks { get; set; }
        public long? CRCUserId { get; set; }
        public DateTime? CRCProcessDate { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        
    }
}
