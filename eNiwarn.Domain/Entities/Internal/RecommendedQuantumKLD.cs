using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal
{
    public class RecommendedQuantumKLD
    {
        
        public long ID { get; set; }
        public long ApplicationCode { get; set; }
        public int ApplicationPurposeCode { get; set; }
        public string? AppPurposeDesc { get; set; }
        public string? ProjectName { get; set; }
        public string? ApplicationNumber { get; set; }
        public string? FullAddress { get; set; }
        public string? AppSubTypeName { get; set; }
        public string? ActionName { get; set; }
        public int ApplicationTypeCode { get; set; }
        public string? AppTypeDesc { get; set; }
        public int AppMovementHistoryID { get; set; }
        public int ToUserID { get; set; }
        public int OfficeID { get; set; }
        public int ToHOD_ID { get; set; }
		[Required(ErrorMessage = "This field is mandatory to fill.")]
		public int? ActionByHOD { get; set; }
		[Required(ErrorMessage = "This field is mandatory to fill.")]
		public string? Remarks { get; set; }      
        public DateTime ReceiptDate { get; set; }        
        public decimal QuantumKLD { get; set; }     
        public decimal QuantumKLY { get; set; }       
        public decimal DeWateringQuantumKLD { get; set; }       
        public decimal DeWateringQuantumKLY { get; set; }
        public decimal SwimmingPoolQuantum_KLD { get; set; }
        public decimal SwimmingPoolQuantum_KLY { get; set; }
        public bool IsQuantumChange { get; set; }
        public decimal Applied_QuantumKLD { get; set; }
        public decimal Applied_QuantumKLY { get; set; }        
        public decimal TotalQuantumKLD { get; set; }        
        public decimal TotalQuantumKLY { get; set; }        
        public string? QuantumChangeRemarks { get; set; }
        public string? QuantumChangeHODRemarks { get; set; }
        public DateTime? ToUserCreateOn { get; set; }
        public DateTime? HodCreadedOn { get; set; }
        public int Comman_ActionId { get; set; }
        public bool? IsEAC_QuantumChange { get; set; }

    }
}
