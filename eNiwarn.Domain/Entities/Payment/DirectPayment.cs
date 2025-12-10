using eNiwarn.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Payment
{
    public class DirectPayment
    {
        [Required]
        public long ApplicationCode { get; set; }
        [Required]

        public string TransactionRefNo { get; set; }
        public decimal? ChargeAmount { get; set; }
        public decimal? PenaltyAmount { get; set; }
        public decimal? ECAmount { get; set; }
        [Required]

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public int? OfficeID { get; set; }
        public int? ToUserID { get; set; }
        public string ExUserRemark { get; set; } = string.Empty;
        public string InUserRemark { get; set; } = string.Empty;
        public int? ActionID { get; set; }
        public bool? Status { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = new DateTime();
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public IFormFile ExternalFile { get; set; }
        public string InternalFileName { get; set; } = string.Empty;
        public string ExternalFileName { get; set; } = string.Empty;



    }
}
