using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eNiwarn.Domain.Entities.PP
{
    public class ECAndPenaltyRemoval
    {
        public long Id { get; set; }
        public long ApplicationCode { get; set; }
        public bool IsECRemoved {  get; set; }
        public bool IsLatePenaltyRemoved {  get; set; }
        public string Remarks { get; set; }
        public IFormFile FilePathPdf { get; set; }
        public string FilePath { get; set; }
        public long PP_AppliedBy { get; set; }
        public string PP_AppliedBy_Email { get; set; }
        public string PP_AppliedBy_Mobile { get; set; }
        public int PP_AppliedBy_StateCode { get; set; }

        public DateTime PP_AppliedDate { get; set; }
        public long ApprovalUserId { get; set; }
        public string ApprovalUser_Email { get; set; }
        public string ApprovalUser_Mobile { get; set; }
		public bool? IsECRemoved_Approved { get; set; }
        public bool? IsLatePanaltyRemoved_Approved { get; set; }
        public string? ApprovalRemarks { get; set; }
        public IFormFile? ApprovalFilePathPdf { get; set; }
        public string? ApprovalFilePath { get; set; }
        public bool? IsApprove { get; set; }
        public DateTime? ApprovalDate { get; set;}
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? Mode { get; set; }
    }
}
