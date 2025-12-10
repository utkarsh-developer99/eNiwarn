using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.Internal.EvaluationProcess
{
    public class EO_AttachmentRemarks
    {
        public long? AttachmentID { get; set; }
        public long? ApplicationCode { get; set; }
        public string? AttachmentName { get; set; }
        public int StateCode { get; set; }
        public string? FilePath { get; set; }
        public string? NewFilePath { get; set; }

        [Required(ErrorMessage = "EO Remarks is required")]
        public string EO_Remarks { get; set; } 
        public bool EO_IsValid { get; set; }
        public bool EO_IsRaisedQuery { get; set; }
        public string? QueryRemarks { get; set; }
        public Int32? QueryRaisedBy { get; set; }
        public Int32? AppMovementHistryId { get; set; }
        [Required(ErrorMessage = "Response is required")]
        public string? QueryResponse { get; set; }
        public bool? QueryStatus { get; set; }
        public string Remark { get; set; }
        public int MaxSize_MB { get; set; }
        public string? RequiredFeild { get; set; }
        public string AttachmentTypeCode { get; set; }
        public string ApplicationNumber { get; set; }
        public int EO_IsValidAndRaiseQuery { get; set; }
        public string? JsonData { get; set; }
        public string? FileAttName { get; set; }
        public IFormFile DataFiles { get; set; }
    } 
}
