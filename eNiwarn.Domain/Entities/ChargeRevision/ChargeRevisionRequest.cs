using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace eNiwarn.Domain.Entities.ChargeRevision
{
    public class ChargeRevisionRequest
    {
        public long ChargeRevisionId { get; set; }
        [Required]
        public long ApplicationCode { get; set; }
        public string? ApplicationNumber { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ApplicationSubmitByPP { get; set; }
        public string? ApplicationType { get; set; }
        public string? ApplicationPurpose { get; set; }
        public string? ProjectName { get; set; }
        public decimal? QuantumKLD { get; set; }
        public decimal? QuantumKLY { get; set; }
        public  string? StateName { get; set; }
        public string? WeatherGWUtilizationDesc { get; set; }
        public string? AreaTypeCatDesc { get; set; }
        public string? OfficeName { get; set; }
        public string? SortName { get; set; }
        [Required]
        public long InvoiceId { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime RequestedDate { get; set; }
        public long RequestedBy { get; set; }
        [Required]
        [DataType(DataType.MultilineText)]
        public string RequestedRemarks { get; set; } 
        public int CRC_Action { get; set; }
        public long? AssignUserId { get; set; }
        public string hdnJsonData { get; set; }
        public long? NewInvoiceId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? RowNo { get; set; }
        public int? OfficeId { get; set; }
        public int? BulkWaterSupply { get; set; }
        public int? Industry { get; set; }
        public int? Infrastructure { get; set; }
        public int? Mining { get; set; }
        public int? ColumnTotal { get; set; }
        public string? CRC_Status { get; set; }
        public string? InternalUserName { get; set; }
        public string? PaymentHead { get; set; }
        public List<eNiwarn.Domain.Entities.ChargeRevision.ChargeRevisionDetails> ChargeRevisionDetails { get; set; }
       // public eNiwarn.Domain.Entities.ChargeRevision.CRCProcess objChargeRevisionProcess { get; set; }
        public ChargeRevisionRequest()
        {
            ChargeRevisionDetails = new List<ChargeRevisionDetails>();
           // objChargeRevisionProcess = new CRCProcess();
        }

    }
}
